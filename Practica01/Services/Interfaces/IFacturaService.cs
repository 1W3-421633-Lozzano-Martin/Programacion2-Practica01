using Practica01.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01.Services.Interfaces
{
    public interface IFacturaService
    {
        List<Factura> ObtenerFacturas();
        Factura? ObtenerFactura(int id);
        bool AgregarFactura(Factura factura);
    }
}
