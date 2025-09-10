using Microsoft.Data.SqlClient;
using Practica01.Data.Interfaces;
using Practica01.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica01.Data.Implementation
{
    public class ArticuloRepository : IArticuloRepository
    {
        public List<Articulo> GetAll()
        {
            List<Articulo> lst = new List<Articulo>();

            DataTable dataTable = new DataTable();
            dataTable = DBHelper.GetIntance().Consultar("SP_RECUPERAR_ARTICULOS");

            foreach (DataRow row in dataTable.Rows)
            {
                int id = (int)row["id"];
                string name = (string)row["nombre"];
                double precioUnitario = (double)row["precio_Unitario"];
                bool activo = (int)row["esta_activo"] == 0 ? false : true;

                Articulo a = new Articulo(id, name, precioUnitario, activo);

                lst.Add(a);
            }
           
            return lst;
        }
        public Articulo GetById(int id)
        {
            Articulo a = new Articulo();

            List<SqlParameter> p = new List<SqlParameter>()
            { 
                new SqlParameter("@id", id)
            };

            DataTable dataTable = DBHelper.GetIntance().Consultar("SP_RECUPERAR_ARTICULOS_POR_ID", p);

            foreach (DataRow row in dataTable.Rows)
            {
                a.Id = (int)row["id"];
                a.Name = (string)row["nombre"];
                a.Price = (double)row["precio_Unitario"];
                a.Active = (int)row["esta_activo"] == 0 ? false : true;
            }
            return a;
        }
        public bool Save(Articulo articulo)
        {
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@nombre", articulo.Name),
                new SqlParameter("@precio_unitario", articulo.Price),
                new SqlParameter("@esta_activo", articulo.Active)
            };

            return DBHelper.GetIntance().Actualizar("SP_GUARDAR_ARTICULO", parameters);
        }
        public bool Delete(int id)
        {
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@id", id)
            };

            return DBHelper.GetIntance().Actualizar("SP_ELIMINAR_ARTICULO", parameters);
        }
    }
}
