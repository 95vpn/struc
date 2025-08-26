using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struc
{
    public class Empleado
    {
        public double salarioBase, comison;

        public Empleado(int salarioBase, int comision)
        {
            this.salarioBase = salarioBase;
            this.comison = comision;
        }

        public override string ToString()
        {
            return string.Format("Salario y comision del empleado ({0},{1})", this.salarioBase, this.comison);
        }

        public void CambiarSalario(Empleado emp, double incremento)
        {
            emp.salarioBase += incremento;

            emp.comison += incremento;
        }
    }
}
