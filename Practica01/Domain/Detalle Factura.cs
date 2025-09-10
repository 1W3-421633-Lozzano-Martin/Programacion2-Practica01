using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01.Domain
{
    public class Detalle_Factura
    {
        public int Nro_detalle { get; set; }
        public int Cantidad { get; set; }
        public Articulo Articulo { get; set; }
        public Factura Factura { get; set; }
        public double Precio_total { get; set; }

        public Detalle_Factura() 
        {
            this.Nro_detalle = 0;
            this.Articulo = new Articulo();
            this.Cantidad = 1;
            this.Factura = new Factura();
            this.Precio_total = 1;
        }

        public Detalle_Factura(int nro_detalle, Articulo articulo, int cantidad, Factura factura, double precio_total)
        {
            this.Nro_detalle = nro_detalle;
            this.Articulo = articulo;
            this.Cantidad = cantidad;
            this.Factura = factura;
            this.Precio_total = precio_total;
        }
    }
}
