using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01.Domain
{
    public class Factura
    {
        public int NroFactura { get; set; }
        public DateTime Fecha { get; set; }
        public Forma_Pago Forma_pago { get; set; }
        public List<Detalle_Factura> ListaDetalle { get; set; }
        public string Cliente { get; set; }

        public Factura()
        {
            this.NroFactura = 0;
            this.Fecha = DateTime.Now;
            this.Forma_pago = new Forma_Pago();
            this.Cliente = "";
            this.ListaDetalle = new List<Detalle_Factura>();
        }

        public Factura(int nroFactura, DateTime fecha, Forma_Pago forma_pago, string cliente, List<Detalle_Factura> listaDetalle)
        {
            this.NroFactura = nroFactura;
            this.Fecha = fecha;
            this.Forma_pago = forma_pago;
            this.Cliente = cliente;
            this.ListaDetalle = listaDetalle;
        }
    }
}
