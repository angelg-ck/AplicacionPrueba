using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionPrueba.Entities
{
    class RespuestaJsonEntity:Model.RespuestaJsonModel
    {
        #region VARIABLES
        private DataAccess.RespuestaJsonDataAccess oRespuestaJsonDataAccess;
        #endregion

        public RespuestaJsonEntity()
        {
            try
            {
                this.oRespuestaJsonDataAccess = new DataAccess.RespuestaJsonDataAccess();
            }
            catch (System.Exception ex)
            { throw ex; }
        }

        public void Guardar(Model.RespuestaJsonModel oRespuestaJsonModel)
        {
            try
            {
                this.oRespuestaJsonDataAccess.RespuestaJson_Ins(oRespuestaJsonModel);
            }
            catch (System.Exception ex)
            { throw ex; }
        }
        public string Borrar()
        {
            try
            {
                string Respuesta=this.oRespuestaJsonDataAccess.RespuestaJson_Del();
                return Respuesta;
            }
            catch (System.Exception ex)
            { throw ex; }
        }
    }
}
