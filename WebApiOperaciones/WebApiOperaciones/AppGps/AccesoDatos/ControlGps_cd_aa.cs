
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using WebApiAppAlmacen.Models;
using WebApiOperaciones.AppCosecha.Models;
using WebApiOperaciones.AppGps.Models;

namespace WebApiAppAlmacen.AccesoDatos
{
    public class ControlGps_cd_aa
    {

       

        public async Task<DetalleResultCGPS_co_aa> Listar_Maestro_Masivo(ParametrosMaestroCosecha objparam)
        {
            var resu_obj = new DetalleResultCGPS_co_aa();

            try
            {
                              using (SqlConnection cn5 = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await cn5.OpenAsync();

                    string query5 = @"
            select
            u.dni,
            u.clave,
            (u.Nombre+' '+u.ApePaterno+' '+u.ApeMaterno) as datos,
            upper(c.nombre) as modulo
            from tbpermisos_asignados p
            inner join tbclasificacion_permisos c on p.id=c.id and c.id in(1109,1110)
            inner join tbusuarios u on p.dni_usuario=u.Dni";

                    using (SqlDataAdapter da5 = new SqlDataAdapter(query5, cn5))
                    {
                        DataTable data5 = new DataTable();
                        da5.Fill(data5);

                        foreach (DataRow row in data5.Rows)
                        {
                            UsuariosCGPS_co_aa oCabecera = new UsuariosCGPS_co_aa();
                            oCabecera.dni = row[0].ToString();
                            oCabecera.clave = row[1].ToString();
                            oCabecera.datos = row[2].ToString();
                            oCabecera.modulo = row[3].ToString();
                            resu_obj.objUsuarios.Add(oCabecera);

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



        public async Task<IEnumerable<Gps_co_aa>> RegistrarGps(Gps_co_aa obj)
        {
            List<Gps_co_aa> lista = new List<Gps_co_aa>();

            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("pa_registrar_gps_agente", con))
                    {
                        cmd.CommandTimeout = 100;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@lista", SqlDbType.VarChar).Value = obj.lista_avance;
                        cmd.Parameters.AddWithValue("@imei", SqlDbType.VarChar).Value = obj.imei;
                        cmd.Parameters.AddWithValue("@dni", SqlDbType.VarChar).Value = obj.dni;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        Gps_co_aa out_obj = new Gps_co_aa();
                        out_obj.msj = cmd.Parameters["@msj"].Value.ToString();

                        lista.Add(out_obj);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return lista;
        }


        public async Task<IEnumerable<AsignacionAleatorio_co_aa>> AsignacionAleatorioAgente(AsignacionAleatorio_co_aa obj)
        {
            List<AsignacionAleatorio_co_aa> lista = new List<AsignacionAleatorio_co_aa>();

            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_proc_asignacion_aleatorio_agentes_appmovil", con))
                    {
                        cmd.CommandTimeout = 100;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@dniuser", SqlDbType.VarChar).Value = obj.dniuser;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        AsignacionAleatorio_co_aa out_obj = new AsignacionAleatorio_co_aa();
                        out_obj.msj = cmd.Parameters["@msj"].Value.ToString();

                        lista.Add(out_obj);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return lista;
        }


        public async Task<DetalleResultCGPS_co_aa> Lista_Asignacion_Agentes(ParametrosMaestroCosecha objparam)
        {
            var resu_obj = new DetalleResultCGPS_co_aa();

            try
            {
                using (SqlConnection cn5 = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await cn5.OpenAsync();

                    string query5 =String.Format(@"
                    select (u.Nombre+' '+u.ApePaterno+' '+u.ApeMaterno) as agente,f.Descripcion as fundo,l.Descripcion as lugar from tbareas_trabajo t
                    inner join tblugar l on t.CodAt=l.CodAt
                    inner join tbasignacion_seguridad a on l.CodAt=a.codareatrabajo
                    inner join tbfundo f on t.CodFundo=f.CodFundo
                    inner join tbusuarios u on a.dniagente=u.Dni
                    where a.dnisupervisor='{0}' and CAST(a.fecha as date)=CAST('{1}' as date) order by 1", objparam.dni,objparam.fecha);

                    using (SqlDataAdapter da5 = new SqlDataAdapter(query5, cn5))
                    {
                        DataTable data5 = new DataTable();
                        da5.Fill(data5);

                        foreach (DataRow row in data5.Rows)
                        {
                            ListaAsignacionAgentes_co_aa oCabecera = new ListaAsignacionAgentes_co_aa();
                            oCabecera.agente = row[0].ToString();
                            oCabecera.fundo = row[1].ToString();
                            oCabecera.lugar = row[2].ToString();
                            resu_obj.objListaAsignacionAgentes.Add(oCabecera);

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



        public async Task<IEnumerable<AsignacionAleatorio_co_aa>> RegistrarIncidente(Incidente_co_aa obj)
        {
            List<AsignacionAleatorio_co_aa> lista = new List<AsignacionAleatorio_co_aa>();

            try
            {
                // Convert the Base64-encoded image string to a byte array.
                //byte[] imagenBytes = Convert.FromBase64String(obj.Imagen);

                byte[] imagenBytes1 = Convert.FromBase64String(obj.img1);
                byte[] imagenBytes2 = Convert.FromBase64String(obj.img2);


                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion_test))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_proc_guardar_incidente_appmovil", con))
                    {
                        cmd.CommandTimeout = 100;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@imei", SqlDbType.VarChar).Value = obj.imei;
                        cmd.Parameters.AddWithValue("@dniagente", SqlDbType.VarChar).Value = obj.dniagente;
                        cmd.Parameters.AddWithValue("@incidente", SqlDbType.VarChar).Value = obj.incidente;
                        cmd.Parameters.AddWithValue("@accion", SqlDbType.VarChar).Value = obj.accion;
                        cmd.Parameters.AddWithValue("@latitud", SqlDbType.VarChar).Value = obj.latitud;
                        cmd.Parameters.AddWithValue("@longitud", SqlDbType.VarChar).Value = obj.longitud;
                        cmd.Parameters.AddWithValue("@fecha_gps", SqlDbType.VarChar).Value = obj.fechagps;
                        cmd.Parameters.AddWithValue("@img1", SqlDbType.VarBinary).Value = imagenBytes1;
                        cmd.Parameters.AddWithValue("@img2", SqlDbType.VarBinary).Value = imagenBytes2;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        AsignacionAleatorio_co_aa out_obj = new AsignacionAleatorio_co_aa();
                        out_obj.msj = cmd.Parameters["@msj"].Value.ToString();

                        lista.Add(out_obj);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return lista;
        }



    }

}

