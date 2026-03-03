using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CASO_DESARROLLADO_5
{
    public partial class Venta_de_productos_al_contado : Form
    {
        //Inicialización del arreglo de productos
        static string[] productos = { "Lavadora", "Refrigeradora","Licuadora",
        "Extractora", "Radiograbadora", "DVD", "BluRay"};

        //Creando el objeto de la clase ArrayList
        ArrayList aProductos = new ArrayList(productos);

        //Variable acumuladora de totales
        double tSubtotal = 0;
        public Venta_de_productos_al_contado()
        {
            InitializeComponent();
        }

        private void Venta_de_productos_al_contado_Load(object sender, EventArgs e)
        {
            cboProducto.DataSource = aProductos;
            mostrarFecha();
            mostrarHora();

        }
       
        private void btnAdquirir_Click(object sender, EventArgs e)
        {
            //Objeto de la clase Contado
            Contado objc = new Contado();

            //Datos del cliente
            objc.cliente = txtCliente.Text;
            objc.ruc = txtRuc.Text;
            objc.fecha = DateTime.Parse(lblFecha.Text);
            objc.hora = DateTime.Parse(lblHora.Text);

            //Datos del producto
            objc.producto = cboProducto.Text;
            objc.cantidad = int.Parse(txtCantidad.Text);

            //Imprimiendo en la lista
            ListViewItem fila = new ListViewItem(objc.getN().ToString());
            fila.SubItems.Add(objc.producto);
            fila.SubItems.Add(objc.cantidad.ToString());
            fila.SubItems.Add(objc.asignaPrecio().ToString("C"));
            fila.SubItems.Add(objc.calculaSubtotal().ToString());
            lvDetalle.Items.Add(fila);

            listado(objc);
        }
        void mostrarFecha()
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }
        void mostrarHora()
        {

            lblHora.Text = DateTime.Now.ToShortTimeString();
        }
      
        
        void listado(Contado objC)
        {
            tSubtotal += objC.calculaSubtotal();
            lstResumen.Items.Clear();
            lstResumen.Items.Add("** RESUMEN DE VENTA **");
            lstResumen.Items.Add("-------------------------------------------------------");
            lstResumen.Items.Add("CLIENTE: " + objC.cliente);
            lstResumen.Items.Add("RUC: " + objC.ruc);
            lstResumen.Items.Add("FECHA: " + objC.fecha);
            lstResumen.Items.Add("HORA: " + objC.hora);
            lstResumen.Items.Add("-------------------------------------------------------");

            lstResumen.Items.Add("SUBTOTAL: " + tSubtotal.ToString("C"));

            double descuento = objC.calculaDescuento(tSubtotal);
            double neto = objC.calculaNeto(tSubtotal, descuento);

            lstResumen.Items.Add("DESCUENTO: " + descuento.ToString("C"));
            lstResumen.Items.Add("NETO: " + neto.ToString("C"));

            //Hallar el monto total sin descuento
            lblMonto.Text = neto.ToString("C");
        }
    }
 }
