using System;
using System.Security.Permissions;
using System.Xml.Schema;


namespace Principios.Dry
{
    public class dry
    {
       
        public decimal SalarioBase {  get; set; }
        public decimal SalarioXHora { get; set; }

        public decimal HorasTrabajadas { get; set; }

        public decimal salario {  get; set; }

        public void DatosEmpleado()
        {
            Console.WriteLine("seleccione el tipo de empleado (1: Tiempo completo, 2: Medio tiempo): ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Inserte el salario base: ");
                    SalarioBase = decimal.Parse(Console.ReadLine());
                    salario = SalarioBase;
                    break;
                case "2":
                    Console.WriteLine("Ingrese el sueldo por hora: ");
                    SalarioXHora = decimal.Parse(Console.ReadLine());

                    Console.WriteLine("Ingrese las horas trabajadas: ");
                    HorasTrabajadas = decimal.Parse(Console.ReadLine());
                    salario = SalarioXHora*HorasTrabajadas;
                    break;
                default:
                    break;
            }
            decimal calcularSalario = CalculateSalary(salario);

            Console.WriteLine($"Salario neto después de impuestos y bono: {calcularSalario}");


        }
        private decimal LeerDecimal(string mensaje, string mensajeError)
        {
            decimal valor;
            while (true)
            {
                Console.Write(mensaje);
                string input = Console.ReadLine();
                try
                {
                    valor = decimal.Parse(input);
                    break;
                }
                catch
                {
                    Console.WriteLine(mensajeError);
                }
            }
            return valor;
        }
        public decimal CalculateSalary(decimal salario)
        {
                decimal tax = salario * 0.18m;
                decimal bonus = salario * 0.05m;
                return salario - tax + bonus;
    
           
        }
        
    }
}
