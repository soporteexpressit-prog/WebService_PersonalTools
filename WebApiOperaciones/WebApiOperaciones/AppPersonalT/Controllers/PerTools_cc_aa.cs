using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
using WebApiAppAlmacen.AccesoDatos;
using WebApiAppAlmacen.Models;

namespace WebApiAppAlmacen.Controllers
{
    [ApiController]
    [Route("AppPerTools")]
    public class Pertools_cc_aa : Controller
    {

        [HttpPost("ListarMaestroMasivo")]
        public async Task<IActionResult> ReporteMaestroMasivo(ParametrosMaestroCosecha objparam)
        {
            AccesoDatos.PerTools_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.Listar_Maestro_Masivo(objparam)));
        }

        [HttpPost("RegistrarQuejas")]
        public async Task<IActionResult> RegistrarQuejas(Quejas_co_aa obj)
        {
            PerTools_cd_aa cn = new();
            return Ok(JsonSerializer.Serialize(cn.RegistrarQuejas(obj)));
        }

    }
}
