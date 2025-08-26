using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struc
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Empleado empleado1 = new Empleado(1200, 250);

            empleado1.CambiarSalario(empleado1, 100);

            Console.WriteLine(empleado1);
        }
    }
}
