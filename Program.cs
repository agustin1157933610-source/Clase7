//clase de herencia y polimorfismo, 
//simple y demasiado corto para poner en practica el orden de archivos primeramente, cada cual hace lo suyo
//cada subclase hereda los atributos basicos de la clase padre en este caso pasante e instructor
//polimorfismo con la linea de override que nos ayuda a sobreescribir el metodo de la superclase
//dependiendo de los parametros de cada objeto creado en el programa principal.
//todo con atributos publicos.


using System.Runtime;

public class Program
{
    public static void Main()
    {
        Mecinfo p1 = new Mecinfo
        {
            id = '1',
            grado = "CB",
            nombre = "agustin",
            apellido = "acosta",
            dni = "43915901"
        };
        p1.Mostrardatosp();
        p1.Presentarsep();


        Instrinfo I1 = new Instrinfo
        {
            id = '2',
            grado = "CB",
            nombre = "Valentina",
            apellido = "SILKE",
            dni = "44543990"
        };
        I1.Mostrardatosi();
        I1.presentarsei();

        ElmasCrack rdom = new ElmasCrack
        {
            id = '3',
            grado = "SM",
            nombre = "Rodrigo",
            apellido = "Dominguez",
            dni = "44011478"
        };
        rdom.Mostrardatosi();
        rdom.presentarsei();
    }
}