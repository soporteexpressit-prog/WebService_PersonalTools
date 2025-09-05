
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using WebApiAppAlmacen.Models;

namespace WebApiAppAlmacen.AccesoDatos
{
    public class Test_cd_aa
    {

        public async Task<IEnumerable<Test_co_aa>> GuardarDescuento()
        {
            var lista = new List<Test_co_aa>();
            SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("[pa_test_servidor]", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();

                Test_co_aa out_obj = new Test_co_aa();
                out_obj.msj = cmd.Parameters["@msj"].Value.ToString();
                lista.Add(out_obj);
                con.Close();

            }
            catch (Exception)
            {
                throw;
            }
            return lista;
        }
    }

}

