using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DescuentoProductos_.Clases
{
    public class GeneralDesc : Producto
    {
        public double general = 5; 

        public override double CalcularDescuento()
        {
            return Precio * (1 - general / 100);
        }
    }
}
