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
    public class FacturaRepository : IFacturaRepository
    {
        public List<Factura> GetAll()
        {
            DataTable dt = DBHelper.GetIntance().Consultar("SP_RECUPERAR_FACTURAS");
            List<Factura> lst = new List<Factura>();

            foreach (DataRow row in dt.Rows)
            {
                int nro = int.Parse(row["nro_Factura"].ToString());
                DateTime fec = DateTime.Parse(row["fecha"].ToString());
                int formaPago = (int)row["id_forma_pago"];
                string cliente = row["cliente"].ToString();

                Factura factura = new Factura()
                {
                    NroFactura = nro,
                    Fecha = fec,
                    Forma_pago = new Forma_Pago()
                    {
                       Id = formaPago
                    },
                    Cliente = cliente
                };

                lst.Add(factura);
            }

            return lst;
        }
        public Factura? GetById(int id)
        {
            Factura factura = new Factura();

            List<SqlParameter> p = new List<SqlParameter>()
            {
                new SqlParameter("@id", id)
            };

            DataTable dt = DBHelper.GetIntance().Consultar("SP_RECUPERAR_FACTURAS", p);

            foreach (DataRow row in dt.Rows)
            {
                factura.NroFactura = (int)row["id"];
                factura.Fecha = (DateTime)row["fecha"];
                factura.Forma_pago = (Forma_Pago)row["id_forma_Pago"];
                factura.Cliente = row["cliente"].ToString();
            }

            return factura;
        }
        public bool Save(Factura factura)
        {
            bool aux = true;
            SqlConnection connection = DBHelper.GetIntance().GetConnection();
            SqlTransaction t = null;

            try
            {
                connection.Open();
                t = connection.BeginTransaction();
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_MAESTRO_FACTURAS", connection, t);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p = new SqlParameter("id", SqlDbType.Int);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);
                cmd.Parameters.AddWithValue("@id_forma_pago", factura.Forma_pago);
                cmd.Parameters.AddWithValue("@cliente", factura.Cliente);

                int nroFactura = (int)p.Value;

                foreach (Detalle_Factura det in factura.ListaDetalle)
                {
                    SqlCommand cmd2 = new SqlCommand("SP_AGREGAR_DETALLE", connection, t);
                    cmd2.CommandType = CommandType.StoredProcedure;
                    cmd2.Parameters.AddWithValue("@id_factura", nroFactura);
                    cmd2.Parameters.AddWithValue("@id_articulo", det.Articulo.Id);
                    cmd2.Parameters.AddWithValue("@cantidad", det.Cantidad);
                    cmd2.Parameters.AddWithValue("@precio_vendido", det.Precio_total);
                    cmd2.ExecuteNonQuery();
                }
                t.Commit();
            }
            catch(Exception ex) 
            {
                if(t != null)
                {
                    aux = false;
                    t.Rollback();
                }            
            }
            finally
            {
                if(connection != null && connection.State != ConnectionState.Open)
                        connection.Close();
            }
            return aux;
        }
    }
}
