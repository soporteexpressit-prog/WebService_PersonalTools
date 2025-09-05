
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using WebApiAppAlmacen.Models;
using WebApiOperaciones.AppCosecha.Models;

namespace WebApiAppAlmacen.AccesoDatos
{
    public class PerTools_cd_aa
    {


        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_Maestro_Masivo(ParametrosMaestroCosecha objparam)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            try
            {
                using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await cn1.OpenAsync();

                    //string query1 = @"SELECT IDCODIGOGENERAL as Dni,APENOM as Datos FROM V_PERSONAL_ACTIVO where IDPLANILLA='OBR'";
                    string query1 = @"SELECT [Dni],([Nombre] + ' '+[ApePaterno]+' '+ [ApeMaterno]) as Dato FROM [dbo].[v1_tbpersonas]";

                    using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                    {
                        DataTable data1 = new DataTable();
                        da2.Fill(data1);

                        foreach (DataRow row in data1.Rows)
                        {
                            Personal_co_aa oCabecera = new Personal_co_aa();
                            oCabecera.dni = row[0].ToString();
                            oCabecera.datos = row[1].ToString();
                            resu_obj.objPersonal.Add(oCabecera);
                        }
                    }
                }

               

                using (SqlConnection cn4 = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await cn4.OpenAsync();

                    string query3 = string.Format(@"select s.codigo,a.Descripcion +' - '+ s.descripcion as comunidad from [v1_tbcomunidades] s inner join v1_tbdistrito a on s.coddistrito=a.codigo
	                                                order by s.descripcion asc");

                    using (SqlDataAdapter da4 = new SqlDataAdapter(query3, cn4))
                    {
                        DataTable data3 = new DataTable();
                        da4.Fill(data3);

                        foreach (DataRow row in data3.Rows)
                        {
                            Variedad_co_aa oCabecera = new Variedad_co_aa();
                            oCabecera.codlote = row[0].ToString();
                            oCabecera.variedad = row[1].ToString();
                            resu_obj.objVariedad.Add(oCabecera);
                        }
                    }
                }


                using (SqlConnection cn5 = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await cn5.OpenAsync();

                    string query5 = @"
            select * from [vista_usuarios_app_personaltools]";

                    using (SqlDataAdapter da5 = new SqlDataAdapter(query5, cn5))
                    {
                        DataTable data5 = new DataTable();
                        da5.Fill(data5);

                        foreach (DataRow row in data5.Rows)
                        {
                            UsuariosCosecha_co_aa oCabecera = new UsuariosCosecha_co_aa();
                            oCabecera.dni = row[0].ToString();
                            oCabecera.clave = row[1].ToString();
                            oCabecera.datos = row[2].ToString();
                            oCabecera.modulo = row[3].ToString();
                            resu_obj.objUsuariosCosecha.Add(oCabecera);

                        }
                    }
                }



                using (SqlConnection cn5 = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await cn5.OpenAsync();

                    string query5 = @"SELECT s.Codigo,s.Descripcion,u.dniusuario FROM v1_tbsucursales_por_usuario u inner join v1_tbsedes s on u.ruc=s.RucEmpresa";

                    using (SqlDataAdapter da5 = new SqlDataAdapter(query5, cn5))
                    {
                        DataTable data5 = new DataTable();
                        da5.Fill(data5);

                        foreach (DataRow row in data5.Rows)
                        {
                            Sedes_co_aa oCabecera = new Sedes_co_aa();
                            oCabecera.codigo = row[0].ToString();
                            oCabecera.descripcion = row[1].ToString();
                            oCabecera.dni = row[2].ToString();
                            resu_obj.objSedes.Add(oCabecera);

                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return resu_obj;
        }

        public async Task<IEnumerable<Quejas_co_aa>> RegistrarQuejas(Quejas_co_aa obj)
        {
            var lista = new List<Quejas_co_aa>();
            SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion_test);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("pa_v1_regitrar_queja_appmovil", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@dniemisor", SqlDbType.Char).Value = obj.dniemisor;
                cmd.Parameters.AddWithValue("@dnisolicitante", SqlDbType.Char).Value = obj.dnisolicitante;
                cmd.Parameters.AddWithValue("@lista_items", SqlDbType.VarChar).Value = obj.listadnis;
                cmd.Parameters.AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.descripcion;
                cmd.Parameters.AddWithValue("@codsede", SqlDbType.Int).Value = obj.codsede;
                cmd.Parameters.AddWithValue("@codcomunidad", SqlDbType.Int).Value = obj.codcomunidad;
                cmd.Parameters.AddWithValue("@dniuser", SqlDbType.Char).Value = obj.dniuser;
                cmd.Parameters.AddWithValue("@medio_recepcion", SqlDbType.VarChar).Value = obj.mediorecepcion;
                cmd.Parameters.AddWithValue("@tipoqueja1", SqlDbType.VarChar).Value = obj.tipoqueja1;
                cmd.Parameters.AddWithValue("@tipoqueja2", SqlDbType.VarChar).Value = obj.tipoqueja2;
                cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();


                Quejas_co_aa out_obj = new Quejas_co_aa();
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

