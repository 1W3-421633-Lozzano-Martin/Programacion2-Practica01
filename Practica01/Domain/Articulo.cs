using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Practica01.Domain
{
    public class Articulo
    {
        public int Id { set; get; }
        public string Name { get; set; }
        public double Price { get; set; }
        public bool Active { get; set; }

        public Articulo()
        {
            this.Id = 0;
            this.Name = "";
            this.Price = 1;
            this.Active = false;
        }
        public Articulo(int id, string name, double price, bool active)
        {
            this.Id = id;
            this.Name = name;
            this.Price = price;
            this.Active = active;
        }
    }
}
