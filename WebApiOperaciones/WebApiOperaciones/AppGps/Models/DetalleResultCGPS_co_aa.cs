using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApiOperaciones.AppGps.Models
{
    public class DetalleResultCGPS_co_aa
    {

        
        public List<UsuariosCGPS_co_aa> objUsuarios { get; set; }
        public List<ListaAsignacionAgentes_co_aa> objListaAsignacionAgentes { get; set; }

        public DetalleResultCGPS_co_aa()
        {
            objUsuarios = new List<UsuariosCGPS_co_aa>();
            objListaAsignacionAgentes = new List<ListaAsignacionAgentes_co_aa>();
        }
       

    }


}
