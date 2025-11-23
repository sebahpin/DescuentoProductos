using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DescuentoProductos_.Clases;

namespace DescuentoProductos_
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

     

        private void button1_Click(object sender, EventArgs e)
        {
            String tipo = cbTipoProducto.Text;

            int precio =int.Parse(txtPrecio.Text);


            if(precio <= 0)
            {
                MessageBox.Show("Ingrese un numero mayor a 0");
                return;
            }

            Producto producto;

            if (tipo == "Tecnologia")
            {
                producto = new TecnologiaDesc();
            }
            else if (tipo == "Alimento")
            {
                producto = new AlimentosDesc();
            }
            else
            {
                producto = new GeneralDesc();
            }

            producto.Precio = precio;

            double precioFinal = producto.CalcularDescuento();

            label3.Text = $"Precio final: {precioFinal:C}";
        }

        private void txtNombrePro_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
