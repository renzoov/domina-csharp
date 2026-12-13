// Lo que el compilador genera para un método async, muy simplificado
var m = new MaquinaSumar();
m.MoveNext();               // corre hasta el primer await
Console.WriteLine("(el llamador sigue)");
m.MoveNext();               // el await terminó: retoma donde quedó
m.MoveNext();

class MaquinaSumar
{
    private int estado = 0;
    private int total;           // las variables locales pasan a ser campos

    public void MoveNext()
    {
        switch (estado)
        {
            case 0:
                total = 1;
                Console.WriteLine($"estado 0: total = {total}, espero la primera tarea");
                estado = 1;
                return;           // «await»: se suspende
            case 1:
                total += 10;
                Console.WriteLine($"estado 1: total = {total}, espero la segunda");
                estado = 2;
                return;
            case 2:
                total += 100;
                Console.WriteLine($"estado 2: total = {total}, terminé");
                estado = -1;
                return;
        }
    }
}
