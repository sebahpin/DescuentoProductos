using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DescuentoProductos_.Clases
{
    public abstract class Producto
    {
        public double Precio { get; set; }
        public string Nombre { get; set; }

        public abstract double CalcularDescuento();

    }
}
