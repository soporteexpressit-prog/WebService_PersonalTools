using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApiOperaciones.AppCosecha.Models
{
    public class Avance_co_aa
    {

        public string lista_avance { get; set; }
        public string lista_avance_jabero { get; set; }
        public string codjabero { get; set; }
        public string codacopiador { get; set; }
        public string imei { get; set; }
        public string msj { get; set; }
        public string codcaporal { get; set; }

    }

    public class ListaAvanceInsertdaBD_co_aa
    {

        public string id { get; set; }

    }
    public class ListaAvanceNoInsertdaBD_co_aa
    {

        public string id { get; set; }

    }
}
