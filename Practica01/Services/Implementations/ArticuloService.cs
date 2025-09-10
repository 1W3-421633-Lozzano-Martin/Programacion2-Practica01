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
    internal class ArticuloService : IArticuloService
    {
        private IArticuloRepository _articuloRepository;

        public ArticuloService()
        {
            _articuloRepository = new ArticuloRepository();
        }
        public List<Articulo> ObtenerArticulos()
        {
            return _articuloRepository.GetAll();
        }
        public Articulo ObtenerArticulo(int id)
        {
            return _articuloRepository.GetById(id);
        }
        public bool AgregarArticulo(Articulo articulo)
        {
            return _articuloRepository.Save(articulo);
        }
        public bool EliminarArticulo(int id)
        {
            return _articuloRepository.Delete(id);
        }
    }
}
