using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            persona obj = new persona();    
            obj.mostrardatos();
            carro obj2 = new carro();
            obj2.mostrardatos();

        }
    }
}
public class persona 
{ 
    public persona ()
    {}
    public string nombre { get; set; }
    public int edad { get; set; }
    public double peso { get; set; }
    public int mes { get; set; }
    public int dia { get; set; }
    public void obtenerdatos()
    {
        Console.WriteLine("Ingresa tu nombre: ");
        nombre = Console.ReadLine();
        Console.WriteLine("Ingresa tu edad: ");
        edad = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ingresa tu peso: ");
        peso = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingresa mes de nacimiento: ");
        mes = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ingresa dia de nacimiento: ");
        dia = Convert.ToInt32(Console.ReadLine());
    }
    public void mostrardatos()
    {
        obtenerdatos();
        calcularsigno();
        Console.WriteLine($"Hola {nombre}, tienes {edad} años y tu peso es de {peso} kg");

    }
    public void calcularsigno()
    {
        string signo = "";

        if ((mes == 3 && dia >= 21) || (mes == 4 && dia <= 19))
            signo = "Aries";
        else if ((mes == 4 && dia >= 20) || (mes == 5 && dia <= 20))
            signo = "Tauro";
        else if ((mes == 5 && dia >= 21) || (mes == 6 && dia <= 20))
            signo = "Géminis";
        else if ((mes == 6 && dia >= 21) || (mes == 7 && dia <= 22))
            signo = "Cáncer";
        else if ((mes == 7 && dia >= 23) || (mes == 8 && dia <= 22))
            signo = "Leo";
        else if ((mes == 8 && dia >= 23) || (mes == 9 && dia <= 22))
            signo = "Virgo";
        else if ((mes == 9 && dia >= 23) || (mes == 10 && dia <= 22))
            signo = "Libra";
        else if ((mes == 10 && dia >= 23) || (mes == 11 && dia <= 21))
            signo = "Escorpio";
        else if ((mes == 11 && dia >= 22) || (mes == 12 && dia <= 21))
            signo = "Sagitario";
        else if ((mes == 12 && dia >= 22) || (mes == 1 && dia <= 19))
            signo = "Capricornio";
        else if ((mes == 1 && dia >= 20) || (mes == 2 && dia <= 18))
            signo = "Acuario";
        else if ((mes == 2 && dia >= 19) || (mes == 3 && dia <= 20))
            signo = "Piscis";

        Console.WriteLine("Tu signo es: " + signo);
    }
}



public class carro
{
    public string marca { get; set; }
    public int modelo { get; set; }
    public int matricula { get; set; }
    public string tipo { get; set; }
    public carro()
    { }
    public void obtenerdatos()
    {
        Console.WriteLine("Ingresa la marca del carro: ");
        marca = Console.ReadLine();
        Console.WriteLine("Ingresa el modelo del carro (año): ");
        modelo = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ingresa la matricula del carro: ");
        matricula = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ingresa el tipo del carro (sedan,camioneta,deportivo): ");
        tipo = Console.ReadLine();
    }
    public void mostrardatos()
    {
        obtenerdatos();
        Capacidad();
        Console.WriteLine($"El carro es un {marca} del año {modelo}, con matricula {matricula} y es de tipo {tipo}");
    }

    public void Capacidad()
    {
        if (tipo == "sedan")
            Console.WriteLine("capacidad de 5 personas");
        else if (tipo == "camioneta")
            Console.WriteLine("capacidad de 7 personas");
        else if (tipo == "deportivo")
            Console.WriteLine("capacidad de 2 personas");
        else
            Console.WriteLine("Tipo no válido");
    }
}
