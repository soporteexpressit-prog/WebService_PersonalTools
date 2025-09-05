using System.Collections.Generic;
using System.Data;
using WebApiAppAlmacen.Models;

namespace WebApiOperaciones.AppCosecha.Models
{
    public class Detalle_Grupos_Items_Result_co_aa
    {
        public List<ResumenAvanceCosecha_co_aa> objResumenAvanceCosecha { get; set; }
        public List<ReporteResumenUltSincronizacion_co_aa> objReporteResumenUltSincronizacion { get; set; }
        public List<UsuariosCosecha_co_aa> objUsuariosCosecha { get; set; }


        public List<Personal_co_aa> objPersonal { get; set; }
        public List<Variedad_co_aa> objVariedad { get; set; }
        public List<CosechadoresBloquos_co_aa> objCosechadorBloqueo { get; set; }
        public List<ProgramacionPersonalLotes_co_aa> objProgramacionPersonalLotes { get; set; }
        public List<ListaAvanceEscaneador_co_aa> objAvanceEscaneador { get; set; }

        public List<Placas_co_aa> objPlacas { get; set; }


        public List<ListaAvanceTransportista_co_aa> objListaAvanceTransportista_co_aa { get; set; }
        public List<ListaGuiasPendientes_co_aa> objListaGuiasPendientes_co_aa { get; set; }
        public List<ListaLotesGuiasPendientes_co_aa> objListaLotesGuiasPendientes_co_aa { get; set; }
        //public List<ListaGuiasEmitidas_co_aa> objListaGuiasEmitidas_co_aa { get; set; }
        public List<ListaCholocalesGuiasPendientes_co_aa> objListaCholocalesGuiasPendientes_co_aa { get; set; }


        public List<FormatosPacking_co_aa> objFormatosPacking { get; set; }
        public List<ListaPalet_Materia_Prima_co_aa> objListaPalet_Materia_Prima_co_aa { get; set; }
        public List<ControlPaletconFormato_co_aa> objControlPaletconFormato_co_aa { get; set; }
        public List<Sedes_co_aa> objSedes { get; set; }

        public List<ListaAvanceInsertdaBD_co_aa> objAvanceInsertBD { get; set; }
        public List<ListaAvanceNoInsertdaBD_co_aa> objAvanceNoInsertBD { get; set; }
        public Detalle_Grupos_Items_Result_co_aa()
        {
            objReporteResumenUltSincronizacion = new List<ReporteResumenUltSincronizacion_co_aa>();
            objResumenAvanceCosecha = new List<ResumenAvanceCosecha_co_aa>();
            objUsuariosCosecha = new List<UsuariosCosecha_co_aa>();
            objPersonal = new List<Personal_co_aa>();
            objVariedad = new List<Variedad_co_aa>();
            objProgramacionPersonalLotes = new List<ProgramacionPersonalLotes_co_aa>();
            objCosechadorBloqueo = new List<CosechadoresBloquos_co_aa>();
            objAvanceEscaneador = new List<ListaAvanceEscaneador_co_aa>();
            objPlacas = new List<Placas_co_aa>();
            objListaAvanceTransportista_co_aa = new List<ListaAvanceTransportista_co_aa>();
            objListaGuiasPendientes_co_aa = new List<ListaGuiasPendientes_co_aa>();
            objListaLotesGuiasPendientes_co_aa = new List<ListaLotesGuiasPendientes_co_aa>();
            //objListaGuiasEmitidas_co_aa = new List<ListaGuiasEmitidas_co_aa>();
            objListaCholocalesGuiasPendientes_co_aa = new List<ListaCholocalesGuiasPendientes_co_aa>();
            objFormatosPacking = new List<FormatosPacking_co_aa>();
            objListaPalet_Materia_Prima_co_aa = new List<ListaPalet_Materia_Prima_co_aa>();
            objControlPaletconFormato_co_aa = new List<ControlPaletconFormato_co_aa>();
            objSedes = new List<Sedes_co_aa>();
            objAvanceInsertBD = new List<ListaAvanceInsertdaBD_co_aa>();
            objAvanceNoInsertBD = new List<ListaAvanceNoInsertdaBD_co_aa>();
        }
    }
}
