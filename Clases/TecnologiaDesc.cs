using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DescuentoProductos_.Clases
{
    public class TecnologiaDesc : Producto
    {
        public double descuentotec = 10;

        public override double CalcularDescuento()
        {
            return Precio * (1 - descuentotec / 100);
        }
    }
}
