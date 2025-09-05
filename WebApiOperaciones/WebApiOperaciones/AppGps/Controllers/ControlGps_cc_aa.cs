using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using WebApiAppAlmacen.AccesoDatos;
using WebApiAppAlmacen.Models;
using WebApiOperaciones.AppCosecha.Models;
using WebApiOperaciones.AppGps.Models;

namespace WebApiAppAlmacen.Controllers
{
    [ApiController]
    [Route("AppControlGps")]
    public class ControlGps_cc_aa : Controller
    {
        [HttpPost("ListarDatosMaestros")]
        public async Task<IActionResult> Listar_Maestro_Masivo(ParametrosMaestroCosecha objparam)
        {
            AccesoDatos.ControlGps_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_Maestro_Masivo(objparam)));
        }
        
        [HttpPost("RegistrarGps")]
        public async Task<IActionResult> RegistrarGps(Gps_co_aa obj)
        {
            AccesoDatos.ControlGps_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.RegistrarGps(obj)));
        }
        

        [HttpPost("AsignacionAleatorioAgentes")]
        public async Task<IActionResult> AsignacionAleatorioAgente(AsignacionAleatorio_co_aa obj)
        {
            AccesoDatos.ControlGps_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.AsignacionAleatorioAgente(obj)));
        }

        [HttpPost("ListarAsignacionAgentes")]
        public async Task<IActionResult> Lista_Asignacion_Agentes(ParametrosMaestroCosecha objparam)
        {
            AccesoDatos.ControlGps_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Lista_Asignacion_Agentes(objparam)));
        }

        [HttpPost("RegistrarIncidente")]
        public async Task<IActionResult> RegistrarIncidente(Incidente_co_aa obj)
        {
            AccesoDatos.ControlGps_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.RegistrarIncidente(obj)));
        }

       

    }
}
