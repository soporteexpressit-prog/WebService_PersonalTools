using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
using WebApiAppAlmacen.AccesoDatos;
using WebApiAppAlmacen.Models;
using WebApiOperaciones.AppCosecha.Models;

namespace WebApiAppAlmacen.Controllers
{
    [ApiController]
    [Route("AppCultivo")]
    public class Arandano_cc_aa : Controller
    {
        [HttpPost("ReporteUltSincronizacion")]
        public async Task<IActionResult> Listar_UltSincronizacionCosecha(ParametrosResumenAvance objparam)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_UltSincronizacionCosecha(objparam)));
        }

        [HttpPost("ListarAvance")]
        public async Task<IActionResult> ResumenAvance(ParametrosResumenAvance objparam)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_AvancesCosecha_Arandano(objparam)));
        }

        [HttpPost("ListarMaestroCosecha")]
        public async Task<IActionResult> ReportePersonalObreroActivo2(ParametrosMaestroCosecha objparam)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_Maestro_AppCosecha(objparam)));
        }

        [HttpPost("ListarMaestroMasivoCosecha")]
        public async Task<IActionResult> ReporteMaestroMasivo(ParametrosMaestroCosecha objparam)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_Maestro_Masivo_AppCosecha(objparam)));
        }

        [HttpGet("ListarUsuariosCosecha")]
        public async Task<IActionResult> ListarUsuariosCosecha()
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_Usuarios_AppCosecha()));
        }
     
        [HttpPost("SincronizarAvancev3")]
        public async Task<IActionResult> RegistrarAvancev3(Avance_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.RegistrarAvancev3(obj)));
        }
        [HttpPost("ValidarAvance")]
        public async Task<IActionResult> ValidarAvance(Avance_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.ValidarAvance(obj)));
        }

        [HttpPost("ReportarCosechador")]
        public async Task<IActionResult> ReportarCosechador(Bloqueos_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.ReportarCosechador(obj)));
        }


        [HttpPost("ListarAvanceEscaneador")]
        public async Task<IActionResult> ListarAvanceEscaneador(ParametrosResumenAvance obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_AvancesCosechaEscaneador(obj)));
        }

        [HttpPost("CompartirAvanceAcopiador")]
        public async Task<IActionResult> CompartirAvanceAcopiador(AvanceAcopiador_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.CompartirAvanceAcopiadorSimple(obj)));

        }

        [HttpPost("ListarAvanceTransportista")]
        public async Task<IActionResult> Listar_AvancesTransportista(ParametrosResumenAvance obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_AvancesTransportista(obj)));
        }

        [HttpPost("RecepcionGuiasAlmacen")]
        public async Task<IActionResult> RecepcionGuiasAlmacen(AvanceAcopiador_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.RecepcionGuiasAlmacen(obj)));

        }

        [HttpPost("MarcacionSeguridadGuiasTransporte")]
        public async Task<IActionResult> MarcacionSeguridadGuiasTransporte(MarcacionGuiaAgente_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.MarcacionSeguridadGuiasTransporte(obj)));

        }
        [HttpPost("MarcacionPacking")]
        public async Task<IActionResult> MarcacionPacking(MarcacionGuiaAgente_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.MarcacionPacking(obj)));

        }

        [HttpPost("ListarGuiasPendientesGenerar")]
        public async Task<IActionResult> ListarGuiasPendientesCreacion(ParametrosResumenAvance obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.ListarGuiasPendientesCreacion(obj)));
        }

        [HttpGet("ListarPaletsLanzadoMateria")]
        public async Task<IActionResult> Listar_Palets_Lanzado_Materia()
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_Palets_Lanzado_Materia()));
        }


        [HttpPost("RegistrarNuevoPalet")]
        public async Task<IActionResult> RegistrarNuevoPaletFormato(AvanceAcopiador_co_aa obj)
        {
            AccesoDatos.Arandano_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.RegistrarNuevoPaletFormato(obj)));

        }


    }
}
