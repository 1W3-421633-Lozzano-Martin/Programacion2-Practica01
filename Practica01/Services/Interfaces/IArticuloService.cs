using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Practica01.Data.Interfaces;
using Practica01.Domain;

namespace Practica01.Services.Interfaces
{
    public interface IArticuloService
    {
        List<Articulo> ObtenerArticulos();
        Articulo ObtenerArticulo(int id);
        bool AgregarArticulo(Articulo articulo);
        bool EliminarArticulo(int id);
    }
}
