class Mecinfo : Pasante
{
    public override void Mostrardatosp()
    {
        base.Mostrardatosp();
        Console.WriteLine("=====================(/-__-)/================================");
        Console.WriteLine($"SOY EL RECLUTA:{nombre} {apellido} TENGO EL GRADO DE:{grado}");
    }
    public override void Presentarsep()
    {
        Console.WriteLine("SOY PASANTE MECANICO INFORMATICO");
        Console.WriteLine("=============================================================");
    }
}
class Meceqfij : Pasante
{
    public override void Mostrardatosp()
    {
        base.Mostrardatosp();
        Console.WriteLine("=====================(/-__-)/================================");
        Console.WriteLine($"SOY EL RECLUTA:{nombre} {apellido} TENGO EL GRADO DE:{grado}");
    }
    public override void Presentarsep()
    {
        Console.WriteLine("SOY PASANTE MECANICO DE EQUIPOS FIJOS");
        Console.WriteLine("=============================================================");
    }
}

class Instrinfo : Instructor
{
    public override void Mostrardatosi()
    {
        base.Mostrardatosi();
        Console.WriteLine("=====================(/-__-)/================================");
        Console.WriteLine($"SOY EL INSTRUCTOR:{nombre} {apellido} TENGO EL GRADO DE:{grado}");
    }
    public override void presentarsei()
    {
        Console.WriteLine("MI ESPECIALIDAD ES LA INFORMATICA");
        Console.WriteLine("=============================================================");
    }
}

class ElmasCrack : Instructor
{
    public override void Mostrardatosi()
    {
        base.Mostrardatosi();
        Console.WriteLine("=====================(/-__-)/================================");
        Console.WriteLine($"SOY EL MAS CRACKS:{nombre} {apellido} TENGO EL GRADO DE:{grado}");
    }
    public override void presentarsei()
    {
        Console.WriteLine("MI ESPECIALIDAD ES LA DE SUPER AGENTE 77");
        Console.WriteLine("=============================================================");
    }
}