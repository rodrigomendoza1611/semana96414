using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mibiblioteca;

namespace semana96414
{
    internal class Program
    {
        static void Main(string[] args)
        {
            calculadora C = new calculadora();
            Class1 xd = new Class1();
            Console.WriteLine("ingrese N1°. ");
            int numero1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese N2°. ");
            int numero2 = int.Parse(Console.ReadLine());
            int resultado = 0;
            C.sumar(numero1, numero2);
            C.restar(numero1, numero2);
            C.multiplicar(numero1, numero2, ref resultado);
            Console.WriteLine("el resultado de la multiplicacion es: " + resultado);
            C.division(numero1, numero2,out resultado);
            Console.WriteLine("el resultado de la division es: " + resultado);

        }
    }
}
