using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
using WebApiAppAlmacen.AccesoDatos;
using WebApiAppAlmacen.Models;

namespace WebApiAppAlmacen.Controllers
{
    [ApiController]
    [Route("Test")]
    //[Authorize]
    public class Test_cc_aa : Controller
    {

        [HttpGet("Test")]
        public async Task<IActionResult> TestServidor()
        {
            AccesoDatos.Test_cd_aa cd = new();
            return Ok(JsonSerializer.Serialize(cd.GuardarDescuento()));
        }
        
    }
}
