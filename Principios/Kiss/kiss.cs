using System;
using System.Linq;
using System.Security.Cryptography;

namespace Principios.Kiss
{
    public class kiss
    {
        public decimal[] platosprices;
        public decimal? tipPercentaje;

        public void DatosPrecios()
        {
            Console.WriteLine("¿Cuántos platos pidió el cliente?");
            int cantidad = int.Parse(Console.ReadLine());
            platosprices = new decimal[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"Ingresa el precio del plato #{i + 1}: ");
                platosprices[i] = decimal.Parse(Console.ReadLine());
            }
        }

        public void Porcentaje()
        {
            Console.WriteLine("Desea agregar una propina personalizada? (s/n)");
            string opcion = Console.ReadLine();

            if (opcion.ToLower() == "s")
            {
                Console.WriteLine("Inserte la propina: ");
                tipPercentaje = decimal.Parse(Console.ReadLine());
            }
            else
            {
                Console.WriteLine("Se le aplicara propina de 10% de ley");
                tipPercentaje = null;
            }
        }

        public decimal CalculateTotal(decimal[] prices, decimal? tipPercentage)
        {
            decimal total = prices.Sum();

            if (tipPercentage.HasValue)
            {
                total += total * (tipPercentage.Value / 100);
                Console.WriteLine($"Total a pagar (con propina del {tipPercentage}): {total} ");
            }
            else
            {
                total += total * 0.10m;
                Console.WriteLine($"Total a pagar(con propina del 10 %): {total} ");
            }
            return total;
        }
    }
}
