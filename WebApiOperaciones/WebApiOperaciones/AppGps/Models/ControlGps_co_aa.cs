using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApiOperaciones.AppGps.Models
{
    public class ControlGps_co_aa
    {

    }

    public class UsuariosCGPS_co_aa
    {
        public string dni { get; set; }
        public string clave { get; set; }
        public string datos { get; set; }
        public string modulo { get; set; }
    }

    public class ListaAsignacionAgentes_co_aa
    {
        public string agente { get; set; }
        public string fundo { get; set; }
        public string lugar { get; set; }
    }
}
