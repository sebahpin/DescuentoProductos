using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DescuentoProductos_.Clases
{
    public class AlimentosDesc : Producto
    {
        public double descuentoAli = 2; 

        public override double CalcularDescuento()
        {
            return Precio * (1 - descuentoAli / 100);
        }
    }
}
