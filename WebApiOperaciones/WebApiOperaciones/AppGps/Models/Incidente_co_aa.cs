using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApiOperaciones.AppGps.Models
{
    public class Incidente_co_aa
    {
        public string imei { get; set; }
        public string dniagente { get; set; }
        public string incidente { get; set; }
        public string accion { get; set; }
        public string latitud { get; set; }
        public string longitud { get; set; }
        public string fechagps { get; set; }
        public string img1 { get; set; }
        public string img2 { get; set; }
    }
}
