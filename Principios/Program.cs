using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Principios.Kiss;
using Principios.Dry;

namespace Principios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            kiss kiss = new kiss();

            kiss.DatosPrecios();
            kiss.Porcentaje();
            Console.WriteLine(kiss.CalculateTotal(kiss.platosprices, kiss.tipPercentaje));

            //dry dry = new dry();
            //dry.DatosEmpleado();



        }
    }
}
