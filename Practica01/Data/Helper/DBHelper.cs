using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace Practica01.Data
{
    public class DBHelper
    {
        private static DBHelper instance = null;
        private SqlConnection conn = null;


        private DBHelper()
        {
            conn = new SqlConnection("Data Source=DESKTOP-7AQ8D7D;Initial Catalog=Practica01;Integrated Security=True;Encrypt=False");
        }

        public static DBHelper GetIntance()
        {
            if(instance == null)
                instance = new DBHelper();

            return instance;
        }

        public SqlConnection GetConnection()
        {
            return conn;
        }

        public DataTable Consultar(string nombreSP, List<SqlParameter>? parameters = null)
        {
            DataTable dt = new DataTable();

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(nombreSP, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.Add(param);
                    }
                }

                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                dt = null;
                throw new Exception("Error al consultar la BD", ex);
            }
            finally
            {
                if(conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            return dt;
        }

        public bool Actualizar(string nombreSP, List<SqlParameter>? parameters = null)
        {
            bool result = true;

            conn.Open();
            SqlCommand cmd = new SqlCommand(nombreSP, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            if(parameters != null)
            {
                foreach (var param in parameters)
                {
                    cmd.Parameters.Add(param);
                }
            }

            int affectedRows = cmd.ExecuteNonQuery();

            return result = affectedRows > 0;
        }
    }
}
