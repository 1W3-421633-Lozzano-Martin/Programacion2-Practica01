using Practica01.Data.Implementation;
using Practica01.Data.Interfaces;
using Practica01.Domain;
using Practica01.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01.Services.Implementations
{
    public class FacturaService : IFacturaService
    {
        private IFacturaRepository _facturaRepository;

        public FacturaService()
        {
            _facturaRepository = new FacturaRepository();
        }
        public List<Factura> ObtenerFacturas()
        {
            return _facturaRepository.GetAll();
        }
        public Factura? ObtenerFactura(int id)
        {
            return _facturaRepository.GetById(id);
        }
        public bool AgregarFactura(Factura factura)
        {
            return _facturaRepository.Save(factura);
        }
    }
}
