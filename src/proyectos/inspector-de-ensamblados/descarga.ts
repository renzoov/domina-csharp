import type { GuiaDescarga } from '../tipos';

export default {
  intro: 'Un <code>.dll</code> no es código de máquina: es una tabla de <b>metadatos</b> (qué tipos hay, qué métodos, qué usa de otros ensamblados) y el <b>IL</b> de cada método, que el JIT compila recién al ejecutarlo. Vas a escribir una herramienta que lo lee byte por byte con <code>System.Reflection.Metadata</code>, como ILSpy o el propio compilador, y que encuentra lo que <b>Native AOT</b> no va a poder compilar de antemano.',
  ejemplo: `$ dotnet run --project src/Inspector -- muestra/bin/Release/net11.0/Muestra.dll il Muestra.Calculadora.Saludo
IL_0000: ldstr "Hola, "
IL_0005: ldarg.0
IL_0006: call System.String.Concat
IL_000b: ret
$ dotnet run --project src/Inspector -- muestra/bin/Release/net11.0/Muestra.dll aot
Muestra.Fabrica.Crear llama a System.Type.GetType
Muestra.Fabrica.Crear llama a System.Activator.CreateInstance
Muestra.Fabrica.Lista llama a System.Type.MakeGenericType
Muestra.Fabrica.Lista llama a System.Activator.CreateInstance`,
  aprender: ['metadatos y tablas', 'tokens', 'IL y la pila', 'saltos y offsets', 'Debug contra Release', 'Native AOT y el recorte'],
  comandos: [
    { comando: 'dotnet build muestra -c Release', para: 'Compilar la biblioteca de muestra en Release (dotnet test ya la deja en Debug)' },
    { comando: 'dotnet run --project src/Inspector -- muestra/bin/Release/net11.0/Muestra.dll il Muestra.Calculadora.Factorial', para: 'Ver el IL de un método; cambia Release por Debug y compara' },
    { comando: 'dotnet publish muestra -c Release -r win-x64 -p:PublishAot=true', para: 'Al final: lo que dice el compilador de AOT (usa linux-x64 u osx-arm64 según tu sistema)' },
  ],
  tareas: [
    {
      titulo: 'Abrir el ensamblado',
      archivo: 'src/Inspector/Inspector.cs',
      pruebas: 'EnsambladoTests',
      consigna: 'El constructor ya abre el archivo con un <code>PEReader</code> y te deja el <code>MetadataReader</code> en <code>_md</code>. Lee el <b>nombre</b>, la <b>versión</b> y los <b>ensamblados que usa</b>, ordenados. Fíjate que los nombres no están como texto en cada tabla: son <i>handles</i> que apuntan a un montón de strings compartido.',
      pistas: [
        '<code>_md.GetAssemblyDefinition()</code> tiene <code>Name</code> (un <code>StringHandle</code>) y <code>Version</code>. <code>_md.GetString(handle)</code> te da el texto.',
        'Las referencias: <code>_md.AssemblyReferences</code> son handles; cada uno con <code>_md.GetAssemblyReference(h).Name</code>. Ordena con <code>StringComparer.Ordinal</code>.',
      ],
    },
    {
      titulo: 'Tipos y métodos',
      archivo: 'src/Inspector/Inspector.cs',
      pruebas: 'TiposTests',
      consigna: 'Recorre la tabla de tipos: los de primer nivel, sin los que inventa el compilador (tienen <code>&lt;</code> en el nombre, como las clausuras), con su clase (<b>clase, struct, interfaz o enum</b>) y sus métodos con el tamaño de su IL. Un método abstracto o de interfaz no tiene cuerpo: mide 0.',
      pistas: [
        '<code>_md.TypeDefinitions.Select(_md.GetTypeDefinition)</code>; <code>t.GetDeclaringType().IsNil</code> si no está anidado. Para el nombre completo ya tienes <code>NombreDe(t)</code>.',
        'Interfaz: <code>(t.Attributes &amp; TypeAttributes.Interface) != 0</code>. Struct y enum se reconocen por el tipo base: <code>NombreDeTipo(t.BaseType)</code> es <code>System.ValueType</code> o <code>System.Enum</code>. El tamaño: <code>_pe.GetMethodBody(m.RelativeVirtualAddress).Size</code>, si la dirección no es 0.',
      ],
    },
    {
      titulo: 'Leer el IL',
      archivo: 'src/Inspector/Inspector.cs',
      pruebas: 'ILTests',
      consigna: 'Decodifica el cuerpo de un método: cada instrucción es un código de uno o dos bytes y, según el código, un operando de 0, 1, 2, 4 u 8 bytes. Los <b>saltos</b> son relativos al <b>final</b> de la instrucción: conviértelos en la etiqueta de destino (<code>IL_000e</code>). Los textos de <code>ldstr</code> están en otro montón, el de los strings del usuario.',
      pistas: [
        '<code>var il = _pe.GetMethodBody(rva).GetILReader();</code> y un <code>while (il.RemainingBytes &gt; 0)</code>. Si el primer byte es <code>0xFE</code>, el código tiene dos: <code>(ushort)(0xFE00 | il.ReadByte())</code>. <code>TablaDeOpCodes.Buscar</code> te da el <code>OpCode</code>, con su <code>Name</code> y su <code>OperandType</code>.',
        'Un <code>switch</code> sobre <code>codigo.OperandType</code>: <code>ShortInlineBrTarget</code> es un <code>sbyte</code> (después de leerlo, <code>il.Offset + salto</code> es el destino), <code>InlineString</code> es un token para <code>_md.GetUserString(MetadataTokens.UserStringHandle(token &amp; 0xFFFFFF))</code>, y los que son tokens de métodos, campos o tipos van a <code>NombreDeToken</code>.',
      ],
    },
    {
      titulo: 'Tokens con nombre',
      archivo: 'src/Inspector/Inspector.cs',
      pruebas: 'NombresTests',
      consigna: 'Un <code>call</code> no guarda el nombre del método: guarda un <b>token</b>, un número que dice a qué tabla mirar y qué fila. Resuélvelo: un método de este ensamblado, uno de otro (una <i>referencia</i>), un genérico ya instanciado o un tipo. Lo que antes era <code>0x0A00000C</code> pasa a ser <code>System.String.Concat</code>.',
      pistas: [
        '<code>MetadataTokens.EntityHandle(token)</code> y un <code>switch</code> sobre su <code>Kind</code>: <code>MethodDefinition</code> (tipo con <code>GetDeclaringType()</code>), <code>MemberReference</code> (tipo en <code>Parent</code>), <code>MethodSpecification</code> (resuelve su <code>Method</code>), <code>FieldDefinition</code> y los tres de tipos.',
        'Para los tipos ya tienes <code>NombreDeTipo(handle)</code>, que también entiende los genéricos como <code>List&lt;int&gt;</code>. Después compila <code>muestra</code> en Debug y en Release y compara: en Debug hay <code>nop</code> y variables de más, para que el depurador pueda pararse en cada línea.',
      ],
    },
    {
      titulo: 'Lo que Native AOT no perdona',
      archivo: 'src/Inspector/Inspector.cs',
      pruebas: 'AotTests',
      consigna: 'Native AOT compila todo antes de ejecutar y <b>recorta</b> lo que nadie usa. Un tipo elegido con un texto mientras corre (<code>Type.GetType("…")</code>, <code>Activator.CreateInstance</code>, <code>MakeGenericType</code>) no se puede prever. Busca en todos los métodos las llamadas a <code>Peligrosos</code> y repórtalas, en orden. Después corre <code>dotnet publish</code> con AOT y compara con lo que dice el compilador.',
      pistas: [
        'Reutiliza el decodificador de la tarea 3 para cada método con cuerpo, y mira las instrucciones <code>call</code>, <code>callvirt</code> y <code>newobj</code>: gracias a la tarea 4, su operando ya es un nombre que puedes comparar.',
        'El compilador de AOT hace lo mismo, pero mucho mejor: sigue los valores. <code>Type.GetType("System.String")</code> con un texto fijo sí lo resuelve; con un parámetro, avisa <b>IL2057</b>. Y <code>MakeGenericType</code> avisa <b>IL3050</b>: necesitaría generar código nuevo mientras corre.',
      ],
    },
  ],
} satisfies GuiaDescarga;
