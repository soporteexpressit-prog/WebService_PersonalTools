
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using WebApiAppAlmacen.Models;
using WebApiOperaciones.AppCosecha.Models;

namespace WebApiAppAlmacen.AccesoDatos
{
    public class Arandano_cd_aa
    {

        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_Maestro_Masivo_AppCosecha(ParametrosMaestroCosecha objparam)
    {
        var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

        try
        {
            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();

                    //string query1 = @"SELECT IDCODIGOGENERAL as Dni,APENOM as Datos FROM V_PERSONAL_ACTIVO where IDPLANILLA='OBR'";
                    string query1 = @"select Dni,Nombre+' '+ApePaterno+' '+ApeMaterno as 'Datos' from tbusuarios where CodCargo=182";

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

            using (SqlConnection cn2 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn2.OpenAsync();

                string query2 = string.Format(@"select * from v1_vista_lotes_por_cultivo where cultivo='ARÁNDANO' order by 1 asc
                                                   ", objparam.dni, objparam.fecha);

                using (SqlDataAdapter da3 = new SqlDataAdapter(query2, cn2))
                {
                    DataTable data2 = new DataTable();
                    da3.Fill(data2);

                    foreach (DataRow row in data2.Rows)
                    {
                        ProgramacionPersonalLotes_co_aa oCabecera = new ProgramacionPersonalLotes_co_aa();
                        oCabecera.codlote = row[0].ToString();
                        oCabecera.dni = row[1].ToString();
                        oCabecera.fecha = row[2].ToString();
                        resu_obj.objProgramacionPersonalLotes.Add(oCabecera);
                    }
                }
            }

            using (SqlConnection cn4 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn4.OpenAsync();

                string query3 = string.Format(@"select * from v1_vista_programacion_variedades_lotes_ult_30dias where cultivo='ARÁNDANO'");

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


            using (SqlConnection cn5 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn5.OpenAsync();

                string query5 = @"
            select * from [v1_vista_usuarios_app_cosecha_arandano]";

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

            using (SqlConnection cn6 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn6.OpenAsync();

                string query6 = string.Format(@"SELECT dni,estado FROM v1_tbbloqueos_cosechadores where cultivo='ARÁNDANO'");

                using (SqlDataAdapter da6 = new SqlDataAdapter(query6, cn6))
                {
                    DataTable data6 = new DataTable();
                    da6.Fill(data6);

                    foreach (DataRow row in data6.Rows)
                    {
                        CosechadoresBloquos_co_aa oCabecera = new CosechadoresBloquos_co_aa();
                        oCabecera.dni = row[0].ToString();
                        oCabecera.estado = row[1].ToString();
                        resu_obj.objCosechadorBloqueo.Add(oCabecera);
                    }
                }
            }


            using (SqlConnection cn6 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn6.OpenAsync();

                string query6 = "select placa from tbunidades where estado='A' and cultivo='ARÁNDANO'";

                using (SqlDataAdapter da6 = new SqlDataAdapter(query6, cn6))
                {
                    DataTable data6 = new DataTable();
                    da6.Fill(data6);

                    foreach (DataRow row in data6.Rows)
                    {
                        Placas_co_aa oCabecera = new Placas_co_aa();
                        oCabecera.placa = row[0].ToString();
                        resu_obj.objPlacas.Add(oCabecera);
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
        public async Task<IEnumerable<AvanceAcopiador_co_aa>> RecepcionGuiasAlmacen(AvanceAcopiador_co_aa obj)
    {
        List<AvanceAcopiador_co_aa> lista = new List<AvanceAcopiador_co_aa>();

        try
        {
            using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await con.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("v1_pa_proc_recepcion_guias_almacen_appmovil", con))
                {
                    cmd.CommandTimeout = 100;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@codtransportista", SqlDbType.VarChar).Value = obj.codtransportista;
                    cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    await cmd.ExecuteNonQueryAsync();

                    AvanceAcopiador_co_aa out_obj = new AvanceAcopiador_co_aa();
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
        public async Task<IEnumerable<MarcacionGuiaAgente_co_aa>> MarcacionSeguridadGuiasTransporte(MarcacionGuiaAgente_co_aa obj)
        {
            List<MarcacionGuiaAgente_co_aa> lista = new List<MarcacionGuiaAgente_co_aa>();

            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("v1_pa_proc_marcacion_agente_guia_cosecha_appmovil", con))
                    {
                        cmd.CommandTimeout = 100;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@imei", SqlDbType.VarChar).Value = obj.imei;
                        cmd.Parameters.AddWithValue("@dniuser", SqlDbType.VarChar).Value = obj.codagente;
                        cmd.Parameters.AddWithValue("@dnichofer", SqlDbType.VarChar).Value = obj.dnichofer;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        MarcacionGuiaAgente_co_aa out_obj = new MarcacionGuiaAgente_co_aa();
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
        public async Task<IEnumerable<MarcacionGuiaAgente_co_aa>> MarcacionPacking(MarcacionGuiaAgente_co_aa obj)
        {
            List<MarcacionGuiaAgente_co_aa> lista = new List<MarcacionGuiaAgente_co_aa>();

            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("pa_proc_marcacion_pallet_packing_appmovil", con))
                    {
                        cmd.CommandTimeout = 100;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@imei", SqlDbType.VarChar).Value = obj.imei;
                        cmd.Parameters.AddWithValue("@dniuser", SqlDbType.VarChar).Value = obj.codagente;
                        cmd.Parameters.AddWithValue("@codigo", SqlDbType.Int).Value = obj.codigo;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        MarcacionGuiaAgente_co_aa out_obj = new MarcacionGuiaAgente_co_aa();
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

        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_UltSincronizacionCosecha(ParametrosResumenAvance objparam)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();

                string query1 = string.Format(@"
SELECT Jabero, Totalkilos, FechaHoraMinuto, 'Hace '+
    CASE
        WHEN MinutosNoSincroniza < 60 THEN CAST(MinutosNoSincroniza AS VARCHAR(10)) + ' minutos'
        ELSE CAST(MinutosNoSincroniza / 60 AS VARCHAR(10)) + ' horas'
    END AS TiempoNoSincroniza
FROM (
    SELECT DISTINCT
        co.Nombre+' '+co.ApePaterno+' '+co.ApeMaterno as Jabero,
        SUM(1) OVER (PARTITION BY co.Nombre, co.ApePaterno, co.ApeMaterno) as Totalkilos,
         CONVERT(varchar(5), a.fechahora_reg_db, 108) AS FechaHoraMinuto,
        DATEDIFF(MINUTE, a.fechahora_reg_db, GETDATE()) as MinutosNoSincroniza,
        ROW_NUMBER() OVER (PARTITION BY co.Nombre, co.ApePaterno, co.ApeMaterno ORDER BY a.fechahora_reg_db DESC) as rn
    FROM v1_tbavance_appmovil a
    inner join tbusuarios co ON a.codcaporal = co.Dni
    WHERE CAST(a.fechahora AS DATE) = CAST('{0}' AS DATE)
) subquery
WHERE rn = 1
ORDER BY FechaHoraMinuto DESC;
", objparam.fecha);

                using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                {
                    DataTable data1 = new DataTable();
                    da2.Fill(data1);

                    foreach (DataRow row in data1.Rows)
                    {
                        ReporteResumenUltSincronizacion_co_aa oCabecera = new ReporteResumenUltSincronizacion_co_aa();
                        oCabecera.datos = row[0].ToString();
                        oCabecera.total_kilos = row[1].ToString();
                        oCabecera.ulthora = row[2].ToString();
                        oCabecera.transcurrido = row[3].ToString();
                        resu_obj.objReporteResumenUltSincronizacion.Add(oCabecera);
                    }
                }
            }

            return resu_obj;
        }
        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_AvancesCosecha_Arandano(ParametrosResumenAvance objparam)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();

                string query1 = string.Format(@"
select * from v1_vista_avance_cosecha_arandano_appmovil
where Cosechador +' '+codcosechador like '%{0}%' and cast(fecha as date)=cast('{1}' as date)
order by 3 desc;
", objparam.datos, objparam.fecha);

                using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                {
                    DataTable data1 = new DataTable();
                    da2.Fill(data1);

                    foreach (DataRow row in data1.Rows)
                    {
                        ResumenAvanceCosecha_co_aa oCabecera = new ResumenAvanceCosecha_co_aa();
                        oCabecera.dni = row[0].ToString();
                        oCabecera.datos = row[1].ToString();
                        oCabecera.total_kilos = row[2].ToString();
                        oCabecera.lote = row[3].ToString();
                        oCabecera.caporal = row[4].ToString();
                        oCabecera.duracion = row[6].ToString();
                        oCabecera.estado = row[7].ToString();
                        resu_obj.objResumenAvanceCosecha.Add(oCabecera);
                    }
                }
            }

            return resu_obj;
        }
      
        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_Usuarios_AppCosecha()
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();

                string query1 = @"
            select
            u.dni,
            u.clave,
            (u.Nombre+' '+u.ApePaterno+' '+u.ApeMaterno) as datos,
            upper(c.nombre) as modulo
            from tbpermisos_asignados p
            inner join tbclasificacion_permisos c on p.id=c.id and c.id in(2170,2169,2168,2167,2166,2165,2164)
            inner join tbusuarios u on p.dni_usuario=u.Dni";

                using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                {
                    DataTable data1 = new DataTable();
                    da2.Fill(data1);

                    foreach (DataRow row in data1.Rows)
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

            return resu_obj;
        }


        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_Maestro_AppCosecha(ParametrosMaestroCosecha objparam)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            try
            {
                using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn1.OpenAsync();

                    //string query1 = @"SELECT IDCODIGOGENERAL as Dni,APENOM as Datos FROM V_PERSONAL_ACTIVO where IDPLANILLA='OBR'";
                    string query1 = @"select Dni,Nombre+' '+ApePaterno+' '+ApeMaterno as 'Datos' from tbusuarios where CodCargo=182";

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

                using (SqlConnection cn2 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn2.OpenAsync();

                    string query2 = string.Format(@"select (l.MODULO+'-'+l.TURNO+'-'+l.LOTE) as codlote,dnipersona,cast(fecha AS nvarchar) as fecha from v1_tbprogramacioncaporal p
                                                    inner join tblotes_nav_gelocalizacion l on p.codlote=l.CODIGO where p.dnipersona='{0}' and p.fecha=cast('{1}' as date) order by 1 asc
                                                   ", objparam.dni, objparam.fecha);

                    using (SqlDataAdapter da3 = new SqlDataAdapter(query2, cn2))
                    {
                        DataTable data2 = new DataTable();
                        da3.Fill(data2);

                        foreach (DataRow row in data2.Rows)
                        {
                            ProgramacionPersonalLotes_co_aa oCabecera = new ProgramacionPersonalLotes_co_aa();
                            oCabecera.codlote = row[0].ToString();
                            oCabecera.dni = row[1].ToString();
                            oCabecera.fecha = row[2].ToString();
                            resu_obj.objProgramacionPersonalLotes.Add(oCabecera);
                        }
                    }
                }

                using (SqlConnection cn4 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn4.OpenAsync();

                    string query3 = string.Format(@"select (l.MODULO+'-'+l.TURNO+'-'+l.LOTE) as codlote,v.variedad from tbvariedades_lotes v inner join tblotes_nav_gelocalizacion l on v.codlotenavgeoloc=l.CODIGO where l.CODIGO in(select codlote from v1_tbprogramacioncaporal where dnipersona='{0}' and fecha=cast('{1}' as date))", objparam.dni, objparam.fecha);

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

                using (SqlConnection cn5 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn5.OpenAsync();

                    string query5 = string.Format(@"SELECT dni,estado FROM v1_tbbloqueos_cosechadores WHERE cultivo='ARÁNDANO'");

                    using (SqlDataAdapter da5 = new SqlDataAdapter(query5, cn5))
                    {
                        DataTable data5 = new DataTable();
                        da5.Fill(data5);

                        foreach (DataRow row in data5.Rows)
                        {
                            CosechadoresBloquos_co_aa oCabecera = new CosechadoresBloquos_co_aa();
                            oCabecera.dni = row[0].ToString();
                            oCabecera.estado = row[1].ToString();
                            resu_obj.objCosechadorBloqueo.Add(oCabecera);
                        }
                    }
                }



                using (SqlConnection cn6 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn6.OpenAsync();

                    string query6 = "select placa from tbunidades where estado='A' and cultivo='ARÁNDANO'";

                    using (SqlDataAdapter da6 = new SqlDataAdapter(query6, cn6))
                    {
                        DataTable data6 = new DataTable();
                        da6.Fill(data6);

                        foreach (DataRow row in data6.Rows)
                        {
                            Placas_co_aa oCabecera = new Placas_co_aa();
                            oCabecera.placa = row[0].ToString();
                            resu_obj.objPlacas.Add(oCabecera);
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


     

        public async Task<IEnumerable<Bloqueos_co_aa>> ReportarCosechador(Bloqueos_co_aa obj)
        {
            List<Bloqueos_co_aa> lista = new List<Bloqueos_co_aa>();

            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("v1_pa_reportar_appcosecha", con))
                    {
                        cmd.CommandTimeout = 900;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Dni", SqlDbType.VarChar).Value = obj.dni;
                        cmd.Parameters.AddWithValue("@dniresponsable", SqlDbType.VarChar).Value = obj.dniresponsable;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 300).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("@coderror", SqlDbType.Int).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        Bloqueos_co_aa out_obj = new Bloqueos_co_aa();
                        out_obj.msj = cmd.Parameters["@msj"].Value.ToString();
                        out_obj.error = cmd.Parameters["@coderror"].Value.ToString();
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




        public async Task<Detalle_Grupos_Items_Result_co_aa> RegistrarAvancev3(Avance_co_aa obj)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();
            try
            {
           
                using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn1.OpenAsync();

                    // Configura el comando para ejecutar el procedimiento almacenado
                    using SqlCommand cmd = new SqlCommand("pa_reg_avance_cosecha_appmovilv3", cn1)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@imei", SqlDbType.VarChar).Value = obj.imei;
                    cmd.Parameters.AddWithValue("@lista_avance", SqlDbType.VarChar).Value = obj.lista_avance;
                    cmd.Parameters.AddWithValue("@codacopiador", SqlDbType.VarChar).Value = obj.lista_avance_jabero;

                    // Ejecuta el comando y usa SqlDataReader para procesar ambos resultados
                    using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                    // Procesar el primer conjunto de resultados (Resumen de Cartera)
                    while (await reader.ReadAsync())
                    {
                        var resumen = new ListaAvanceInsertdaBD_co_aa
                        {
                            id = reader["id"].ToString(),
                        };
                        resu_obj.objAvanceInsertBD.Add(resumen);
                    }
                            }
            }
            catch (Exception)
            {
                throw;
            }

            return resu_obj;
        }

        public async Task<Detalle_Grupos_Items_Result_co_aa> ValidarAvance(Avance_co_aa obj)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();
            try
            {

                using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn1.OpenAsync();

                    // Configura el comando para ejecutar el procedimiento almacenado
                    using SqlCommand cmd = new SqlCommand("pa_validar_avance_cosecha_appmovilv3", cn1)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                   //cmd.Parameters.AddWithValue("@imei", SqlDbType.VarChar).Value = obj.imei;
                    cmd.Parameters.AddWithValue("@lista_avance", SqlDbType.VarChar).Value = obj.lista_avance;
                    cmd.Parameters.AddWithValue("@dniescaneador", SqlDbType.VarChar).Value = obj.codcaporal;

                    // Ejecuta el comando y usa SqlDataReader para procesar ambos resultados
                    using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                    // Procesar el primer conjunto de resultados (Resumen de Cartera)
                    while (await reader.ReadAsync())
                    {
                        var resumen = new ListaAvanceNoInsertdaBD_co_aa
                        {
                            id = reader["id"].ToString(),
                        };
                        resu_obj.objAvanceNoInsertBD.Add(resumen);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return resu_obj;
        }
        public async Task<IEnumerable<AvanceAcopiador_co_aa>> CompartirAvanceAcopiadorSimple(AvanceAcopiador_co_aa obj)
        {
            List<AvanceAcopiador_co_aa> lista = new List<AvanceAcopiador_co_aa>();

            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("v1_pa_proc_registrar_guias_simple_appmovil", con))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codacopiador", SqlDbType.VarChar).Value = obj.codacopiador;
                        cmd.Parameters.AddWithValue("@codtransportista", SqlDbType.VarChar).Value = obj.codtransportista;
                        cmd.Parameters.AddWithValue("@placa", SqlDbType.VarChar).Value = obj.placa;
                        cmd.Parameters.AddWithValue("@observacion", SqlDbType.VarChar).Value = obj.observacion;
                        cmd.Parameters.AddWithValue("@numeroviaje", SqlDbType.Int).Value = obj.numviaje;
                        cmd.Parameters.AddWithValue("@cliente", SqlDbType.VarChar).Value = obj.cliente;
                        cmd.Parameters.AddWithValue("@fundo", SqlDbType.VarChar).Value = obj.fundo;
                        cmd.Parameters.AddWithValue("@categoria", SqlDbType.VarChar).Value = obj.categoria;
                        cmd.Parameters.AddWithValue("@variedad", SqlDbType.VarChar).Value = obj.variedad;
                        cmd.Parameters.AddWithValue("@cholocal", SqlDbType.VarChar).Value = obj.cholocal;
                        cmd.Parameters.AddWithValue("@lotes", SqlDbType.VarChar).Value = obj.lotes;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        AvanceAcopiador_co_aa out_obj = new AvanceAcopiador_co_aa();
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


        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_AvancesCosechaEscaneador(ParametrosResumenAvance objparam)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();

                string query1 = string.Format(@"
SELECT
SUM(1) AS total_kilos,
--case when left(d.categoria,1)='E' then 'EXPORTACIÓN' else 'NACIONAL' end as categoria,
--a.variedad,
co.Nombre+' '+co.ApePaterno+' '+co.ApeMaterno as Escaneador,
case when a.fechahora_transportista IS NULL then 'PENDIENTE' else 'COMPARTIDO' end estado
FROM
v1_tbavance_appmovil a
left join tbusuarios co ON a.codjavero=co.dni
where a.codacopiador like '%{0}%' and cast(a.fechahora as date)=cast('{1}' as date)
group by
cast(a.fechahora as date),
co.Nombre+' '+co.ApePaterno+' '+co.ApeMaterno,
a.fechahora_transportista
", objparam.datos, objparam.fecha);

                using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                {
                    DataTable data1 = new DataTable();
                    da2.Fill(data1);

                    foreach (DataRow row in data1.Rows)
                    {
                        ListaAvanceEscaneador_co_aa oCabecera = new ListaAvanceEscaneador_co_aa();
                        oCabecera.totalkilos = row[0].ToString();
                        oCabecera.escaneador = row[1].ToString();
                        oCabecera.estado = row[2].ToString();
                        resu_obj.objAvanceEscaneador.Add(oCabecera);
                    }
                }
            }

            return resu_obj;
        }


        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_AvancesTransportista(ParametrosResumenAvance objparam)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();

                string query1 = string.Format(@"
select FUNDO,CATEGORIA,VARIEDAD,sum([PESO BRUTO]),sum([TOTAL JABAS]) as totaljabas,estado AS 'ESTADO' from v1_vista_resumen_guias_conductor
where dniachofer like '%{0}%' and cast(fecha as date)=cast('{1}' as date)
GROUP by FUNDO,CATEGORIA,VARIEDAD,estado
", objparam.datos, objparam.fecha);

                using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                {
                    DataTable data1 = new DataTable();
                    da2.Fill(data1);

                    foreach (DataRow row in data1.Rows)
                    {
                        ListaAvanceTransportista_co_aa oCabecera = new ListaAvanceTransportista_co_aa();
                        oCabecera.fundo = row[0].ToString();
                        oCabecera.categoria = row[1].ToString();
                        oCabecera.variedad = row[2].ToString();
                        oCabecera.peso_bruto = Decimal.Parse(row[3].ToString());
                        oCabecera.total_jabas = Decimal.Parse(row[4].ToString());
                        oCabecera.estado = row[5].ToString();
                        resu_obj.objListaAvanceTransportista_co_aa.Add(oCabecera);
                    }
                }
            }

            return resu_obj;
        }


        

        

        public async Task<Detalle_Grupos_Items_Result_co_aa> ListarGuiasPendientesCreacion(ParametrosResumenAvance objparam)
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();
                /*
                string query1 = string.Format(@"
                 SELECT
                        FUNDO,
                        categoria,
                        variedad,
                        CULTIVO,
                        cast(SUM(total_kilos ) as int) AS total_jarras,
		                ROUND(cast(SUM(total_kilos ) as int)/7,1) AS total_jabas
                    FROM
                        [vista_resumen_cosecha_para_guias_pendientes_de_transporte]
                    WHERE
                        CAST(fechahora AS DATE) = CAST('{0}' as date)
		                GROUP BY
                        FUNDO, CULTIVO, categoria, variedad;
"
                */
                string query1 = string.Format(@"
select distinct  FUNDO,
                        categoria,
                        variedad,
                        CULTIVO,
						0 AS total_jarras,
		                0 AS total_jabas
						from  [vista_resumen_cosecha_para_guias_pendientes_de_transporte]

                ", objparam.fecha, objparam.datos);

                using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                {
                    DataTable data1 = new DataTable();
                    da2.Fill(data1);

                    foreach (DataRow row in data1.Rows)
                    {
                        ListaGuiasPendientes_co_aa oCabecera = new ListaGuiasPendientes_co_aa();
                        oCabecera.fundo = row[0].ToString();
                        oCabecera.categoria = row[1].ToString();
                        oCabecera.variedad = row[2].ToString();
                        oCabecera.cultivo = row[3].ToString();
                        oCabecera.total_jarras = Decimal.Parse(row[4].ToString());
                        oCabecera.total_jabas = Decimal.Parse(row[5].ToString());
                        resu_obj.objListaGuiasPendientes_co_aa.Add(oCabecera);
                    }
                }


                using (SqlConnection cn6 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn6.OpenAsync();

                    string query6 = string.Format(@"
                 SELECT
                        distinct
                        codlote,
                        variedad,
                        categoria
                    FROM
                        [vista_resumen_cosecha_para_guias_pendientes_de_transporte]
                ", objparam.fecha, objparam.datos);

                    using (SqlDataAdapter da6 = new SqlDataAdapter(query6, cn6))
                    {
                        DataTable data6 = new DataTable();
                        da6.Fill(data6);

                        foreach (DataRow row in data6.Rows)
                        {
                            ListaLotesGuiasPendientes_co_aa oCabecera = new ListaLotesGuiasPendientes_co_aa();
                            oCabecera.codlote = row[0].ToString();
                            oCabecera.variedad = row[1].ToString();
                            oCabecera.categoria = row[2].ToString();
                            resu_obj.objListaLotesGuiasPendientes_co_aa.Add(oCabecera);
                        }
                    }
                }



                using (SqlConnection cn7 = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await cn7.OpenAsync();

                    string query7 = string.Format(@"
                 SELECT
                        distinct
                        cholocal,
                        variedad,
                        categoria
                    FROM
                        [vista_resumen_cosecha_para_guias_pendientes_de_transporte]
                ", objparam.fecha, objparam.datos);

                    using (SqlDataAdapter da7 = new SqlDataAdapter(query7, cn7))
                    {
                        DataTable data7 = new DataTable();
                        da7.Fill(data7);

                        foreach (DataRow row in data7.Rows)
                        {
                            ListaCholocalesGuiasPendientes_co_aa oCabecera = new ListaCholocalesGuiasPendientes_co_aa();
                            oCabecera.cholocal = row[0].ToString();
                            oCabecera.variedad = row[1].ToString();
                            oCabecera.categoria = row[2].ToString();
                            resu_obj.objListaCholocalesGuiasPendientes_co_aa.Add(oCabecera);
                        }
                    }
                }
            }

            return resu_obj;
        }

        

        public async Task<Detalle_Grupos_Items_Result_co_aa> Listar_Palets_Lanzado_Materia()
        {
            var resu_obj = new Detalle_Grupos_Items_Result_co_aa();

            using (SqlConnection cn1 = new SqlConnection(Conexion.conexion_appoperacion))
            {
                await cn1.OpenAsync();

                string query1 = @"select * from vista_palet_lanzado_materia_prima";

                using (SqlDataAdapter da2 = new SqlDataAdapter(query1, cn1))
                {
                    DataTable data1 = new DataTable();
                    da2.Fill(data1);

                    foreach (DataRow row in data1.Rows)
                    {
                        ListaPalet_Materia_Prima_co_aa oCabecera = new ListaPalet_Materia_Prima_co_aa();
                        oCabecera.codpalet = row[0].ToString();
                        oCabecera.variedad = row[1].ToString();
                        oCabecera.cliente = row[2].ToString();
                        resu_obj.objListaPalet_Materia_Prima_co_aa.Add(oCabecera);
                    }
                }
            }

            return resu_obj;
        }


        public async Task<IEnumerable<AvanceAcopiador_co_aa>> RegistrarNuevoPaletFormato(AvanceAcopiador_co_aa obj)
        {
            List<AvanceAcopiador_co_aa> lista = new List<AvanceAcopiador_co_aa>();

            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion_appoperacion))
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("pa_proc_registrar_nuevo_palet", con))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@dni", SqlDbType.VarChar).Value = obj.dniuser;
                        cmd.Parameters.AddWithValue("@codformato", SqlDbType.Int).Value = obj.codformato;
                        cmd.Parameters.AddWithValue("@cant_cajas", SqlDbType.Int).Value = obj.cantcajas;
                        cmd.Parameters.AddWithValue("@palets", SqlDbType.VarChar).Value = obj.palets;
                        cmd.Parameters.Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                        await cmd.ExecuteNonQueryAsync();

                        AvanceAcopiador_co_aa out_obj = new AvanceAcopiador_co_aa();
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

