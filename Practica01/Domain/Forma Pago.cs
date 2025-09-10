using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Practica01.Domain
{
    public class Forma_Pago
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Forma_Pago() 
        {
            this.Id = 0;
            this.Name = "";
        }

        public Forma_Pago(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }       
    }
}
