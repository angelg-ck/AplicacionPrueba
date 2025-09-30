using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Globalization;


namespace AplicacionPrueba
{
    public partial class Form1 : Form
    {
        #region VARIABLES
        DataSet oDS = new DataSet();
        #endregion

        #region CONSTRUCTORES
        public Form1()
        {
            InitializeComponent();
        }
        #endregion
        
        private void Form1_Load(object sender, EventArgs e)
        {
            FormatoDataSet();
        }

        #region METODOSPRIVADOS
        private void FormatoDataSet()
        {
            try
            {
                oDS.Tables.Add();
                oDS.Tables[0].Columns.Add("userId", typeof(int));
                oDS.Tables[0].Columns.Add("id", typeof(int));
                oDS.Tables[0].Columns.Add("title", typeof(string));
                oDS.Tables[0].Columns.Add("body", typeof(string));
            }
            catch (System.Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void btnConsultaJson_Click(object sender, EventArgs e)
        {
            try
            {
                oDS.Tables[0].Rows.Clear();
                string JsonRespuesta = "";
                using (WebClient oWC = new WebClient())
                {
                    JsonRespuesta = oWC.DownloadString("https://jsonplaceholder.typicode.com/posts");
                }

                List<Model.RespuestaJsonModel> oRespuestasJson = JsonSerializer.Deserialize<List<Model.RespuestaJsonModel>>(@JsonRespuesta);

                foreach (Model.RespuestaJsonModel oRespuesta in oRespuestasJson)
                {
                    oDS.Tables[0].Rows.Add(new object[] { oRespuesta.userId, oRespuesta.id, oRespuesta.title, oRespuesta.body });
                }

                grdLista.DataSource = oDS.Tables[0];
                MessageBox.Show("Se cargaron " + (oDS.Tables[0].Rows.Count).ToString() + " registros", "Consulta exitosa");
            }
            catch (System.Exception ex)
            { MessageBox.Show("Revise su conexión a internet ó si el servicio sigue en línea. \n" + ex.Message, "Error de consulta de datos"); }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                String Filtro = "";
                if (txtBuscar.Text.Trim() != "")
                {
                    Filtro += "title like '%" + txtBuscar.Text.Trim() + "%' OR body like '%" + txtBuscar.Text.Trim() + "%'";
                    if (txtBuscar.Text.All(char.IsNumber))
                    {
                        Filtro += " or userId = " + txtBuscar.Text.Trim() + " or id = " + txtBuscar.Text.Trim();
                    }
                }

                (grdLista.DataSource as DataTable).DefaultView.RowFilter = Filtro;
                lblNotas.Text = "Se encontraron " + (grdLista.DataSource as DataTable).DefaultView.Count + " registros.";
                if (string.IsNullOrEmpty(Filtro))
                { lblNotas.Text = ""; }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (oDS.Tables.Count > 0 && oDS.Tables[0].Rows.Count > 0)
                {
                    int RegistrosGuardados = 0;
                    for (int Indx = 0; Indx <= oDS.Tables[0].Rows.Count - 1; Indx++)
                    {
                        Entities.RespuestaJsonEntity oRespuestaJson = new Entities.RespuestaJsonEntity();
                        oRespuestaJson.userId = Convert.ToInt32(oDS.Tables[0].Rows[Indx]["userId"].ToString());
                        oRespuestaJson.id = Convert.ToInt32(oDS.Tables[0].Rows[Indx]["id"].ToString());
                        oRespuestaJson.title = oDS.Tables[0].Rows[Indx]["title"].ToString();
                        oRespuestaJson.body = oDS.Tables[0].Rows[Indx]["body"].ToString();
                        oRespuestaJson.Guardar(oRespuestaJson);
                        RegistrosGuardados = Indx + 1;
                    }
                    MessageBox.Show("Se han guardado " + RegistrosGuardados.ToString() + " registros en la base de datos", "Proceso exitoso.");
                }
                else { throw new System.Exception("No hay información en la tabla."); }
            }
            catch (System.Exception ex)
            { MessageBox.Show(ex.Message, "Error al Guardar a BD"); }
        }
        private void btnLimpiarBD_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("¿Está seguro de eliminar todos los datos de la tabla en la base de datos?", "¡Alerta!",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Entities.RespuestaJsonEntity oRespuestaJson = new Entities.RespuestaJsonEntity();
                string Respuesta = oRespuestaJson.Borrar();
                MessageBox.Show("Se borraron " + Respuesta + " registros de la base de datos.");
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            btnBuscar_Click(sender, e);
        }
        #endregion


    }
}
