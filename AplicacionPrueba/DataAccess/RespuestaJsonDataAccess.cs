using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace AplicacionPrueba.DataAccess
{
    class RespuestaJsonDataAccess
    {
        #region VARIABLES
        string connectionString = "Data source=DESKTOP-AD0N7EP\\SQLEXPRESS;Initial Catalog=PruebaDB;Integrated Security=true";
        SqlConnection oConexion = new SqlConnection();
        #endregion

        #region CONSTRUCTORES
        public RespuestaJsonDataAccess()
        {
            oConexion.ConnectionString = connectionString;
        }
        #endregion

        #region METODOSPUBLICOS
        public void RespuestaJson_Ins(Model.RespuestaJsonModel oRespuestaJsonModel)
        {
            try
            {
                SqlCommand oCmd = new SqlCommand("RespuestaJson_Ins", oConexion);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.AddWithValue("userId", oRespuestaJsonModel.userId);
                oCmd.Parameters.AddWithValue("id", oRespuestaJsonModel.id);
                oCmd.Parameters.AddWithValue("title", oRespuestaJsonModel.title);
                oCmd.Parameters.AddWithValue("body", oRespuestaJsonModel.body);
                oConexion.Open();
                oCmd.ExecuteNonQuery();
                oConexion.Close();
            }
            catch (System.Exception ex)
            { throw ex; }
        }
        public string RespuestaJson_Del()
        {
            try
            {
                SqlCommand oCmd = new SqlCommand("RespuestaJson_Del", oConexion);
                oCmd.CommandType = CommandType.StoredProcedure;
                oConexion.Open();
                int RowsAffected = oCmd.ExecuteNonQuery();
                oConexion.Close();
                return RowsAffected.ToString();
            }
            catch (System.Exception ex)
            { throw ex; }
        }
        #endregion
    }
}