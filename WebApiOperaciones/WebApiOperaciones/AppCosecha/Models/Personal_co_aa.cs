
namespace WebApiAppAlmacen.Models
{
  

    public class Personal_co_aa
    {
        public string dni { get; set; }
        public string datos { get; set; }
    }

    public class ParametrosMaestroCosecha
    {
        public string dni { get; set; }
        public string fecha { get; set; }
    }
    public class ParametrosResumenAvance
    {
        public string datos { get; set; }
        public string fecha { get; set; }
    }

    public class ProgramacionPersonalLotes_co_aa
    {
        public string codlote { get; set; }
        public string dni { get; set; }
        public string fecha { get; set; }
    }
    public class UsuariosCosecha_co_aa
    {
        public string dni { get; set; }
        public string clave { get; set; }
        public string datos { get; set; }
        public string modulo { get; set; }
    }
    
    public class Variedad_co_aa
    {
        public string codlote { get; set; }
        public string variedad { get; set; }
    }

    public class ResumenAvanceCosecha_co_aa
    {
        public string dni { get; set; }
        public string datos { get; set; }
        public string total_kilos        {get; set;}
        public string lote { get; set; }
        public string caporal { get; set; }
        public string duracion { get; set; }
        public string estado { get; set; }
    }
    public class ReporteResumenUltSincronizacion_co_aa
    {
        public string datos { get; set; }
        public string total_kilos
        {
            get; set;
        }
        public string ulthora
        {
            get; set;
        }
        public string transcurrido
        {
            get; set;
        }
    }
   
      public class CosechadoresBloquos_co_aa
    {
        public string dni { get; set; }
        public string estado { get; set; }
    }

    public class Placas_co_aa
    {
        public string placa { get; set; }
    }

    public class ListaAvanceEscaneador_co_aa
    {
        public string totalkilos { get; set; }
        public string escaneador { get; set; }
        public string estado { get; set; }
    }

    public class ListaAvanceTransportista_co_aa
    {
        public string fundo { get; set; }
        public string categoria { get; set; }
        public string variedad { get; set; }
        public decimal peso_bruto { get; set; }
        public decimal total_jabas { get; set; }
        public string estado { get; set; }
    }

    public class ListaGuiasPendientes_co_aa
    {
        public string fundo { get; set; }
        public string categoria { get; set; }
        public string variedad { get; set; }
        public string cultivo { get; set; }
        public decimal total_jarras { get; set; }
        public decimal total_jabas { get; set; }
    }
    public class ListaLotesGuiasPendientes_co_aa
    {
        public string codlote { get; set; }
        public string variedad { get; set; }
        public string categoria { get; set; }
    }

    public class ListaCholocalesGuiasPendientes_co_aa
    {
        public string cholocal { get; set; }
        public string variedad { get; set; }
        public string categoria { get; set; }
    }

    public class FormatosPacking_co_aa
    {
        public string cod { get; set; }
        public string cliente { get; set; }
        public string formato { get; set; }
        public string pesonetocaja { get; set; }
    }

    public class ListaPalet_Materia_Prima_co_aa
    {
        public string codpalet { get; set; }
        public string variedad { get; set; }
        public string cliente { get; set; }
    }

    public class ControlPaletconFormato_co_aa
    {
        public string codpalet { get; set; }
        public string cliente { get; set; }
        public string formato { get; set; }
        public string pesonetocaja { get; set; }
        public string numcajas { get; set; }
        public string totalpesoneto { get; set; }
    }

    public class Sedes_co_aa
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string dni { get; set; }
    }

}
