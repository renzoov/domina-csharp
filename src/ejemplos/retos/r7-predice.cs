A x = new B();
x.Hablar();
Console.WriteLine(x.Nombre());

class A
{
    public A() => Console.WriteLine("construyo A");
    public virtual void Hablar() => Console.WriteLine("A habla");
    public string Nombre() => "soy A";
}

class B : A
{
    public B() => Console.WriteLine("construyo B");
    public override void Hablar()
    {
        base.Hablar();
        Console.WriteLine("B habla");
    }
    public new string Nombre() => "soy B";
}
