using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace CRUD1_nico6932077
{
    public partial class Form1 : Form
    {
        private SqlConnection conn1;
        private SqlDataAdapter da1;
        private SqlDataReader dr1;
        public string sCn1;
        OleDbConnection cnn = new OleDbConnection();
        public Form1()
        {
            InitializeComponent();
            //línea de conexión con el servidor de base de datos SQL por OLEDB
            cnn.ConnectionString =
            @"PROVIDER=SQLOLEDB;Server=KIKITA\SQLEXPRESS;Database=BD_6932077;Uid=sa;Pwd=123456";
            // ocultamos el botón modificar
            modificar1.Visible = false;
            //conexión por medio de SQLCLIENT
            conexion cn1 = new
            conexion();
            cn1.conec();
            sCn1 = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();
        }

        private void buscar1_Click(object sender, EventArgs e)
        {
            //Mostramos los textbox ocultos
            textedad1.Visible = true;
            textnom1.Visible = true;
            textapel1.Visible = true;
            modificar1.Visible = true;
            eliminar.Visible = true;

            //variable que tendrá la consulta.
            string seleccion;
            seleccion = "Select *From Participantes where Codigo= '" + textcod1.Text + "'";
            da1 = new SqlDataAdapter(seleccion, conn1);
            SqlParameter prm = new SqlParameter("Codigo", SqlDbType.VarChar);
            prm.Value = textcod1.Text;
            da1.SelectCommand.Parameters.Add(prm); dr1 = da1.SelectCommand.ExecuteReader();
            while (dr1.Read())
            {
                textnom1.Text = dr1["Nombres"].ToString().Trim();
                textapel1.Text = dr1["Apellidos"].ToString().Trim();
                textedad1.Text = dr1["Edad"].ToString().Trim();
            }
            if (dr1 != null)
            {
                MessageBox.Show("Datos Encontrados");
                dr1.Close();
            }
        }

        private void modificar1_Click(object sender, EventArgs e)
        {
            string actualizar;
            actualizar = "update Participantes set ";
            actualizar += " Nombres= '" + textnom1.Text + "', Apellidos= '" +
            textapel1.Text;

            actualizar += "', Edad=" + textedad1.Text + " where Codigo= '" + textcod1.Text + "'";
            OleDbCommand datos = new OleDbCommand(actualizar, cnn);
            cnn.Open();
            //mandando sql a base de datos
            datos.ExecuteNonQuery();
            cnn.Close();
            MessageBox.Show("REGISTRO ACTUALIZADO");
            Reset();
        }

        private void Reset()
        {
            textcod1.Text = "";
            textnom1.Text = "";
            textapel1.Text = "";
            textedad1.Text = "";
            textedad1.Visible = false;
            textnom1.Visible = false;
            textapel1.Visible = false;
            modificar1.Visible = false;
            Form2 formu2 = new Form2();
            //Mostramos el Form2
            formu2.Show();
            // ocultamos el Form1
            this.Hide();
        }

        private void eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                // Creamos la variable que tendrá la consulta SQL para eliminar
                string eliminarQuery = "DELETE FROM Participantes WHERE Codigo = @codigo";

                // Usamos SqlCommand (asumiendo que tu conexión activa se llama conn1 como en el botón de buscar)
                SqlCommand cmdEliminar = new SqlCommand(eliminarQuery, conn1);

                // Agregamos el parámetro para el código (es más seguro que concatenar)
                cmdEliminar.Parameters.Add(new SqlParameter("@codigo", SqlDbType.VarChar));
                cmdEliminar.Parameters["@codigo"].Value = textcod1.Text;

                // Ejecutamos la consulta
                // Nota: Si la conexión no está abierta aquí, debes poner conn1.Open() antes de esta línea.
                cmdEliminar.ExecuteNonQuery();

                // Mostramos mensaje de éxito
                MessageBox.Show("REGISTRO ELIMINADO");

                // Llamamos a la función que ya creaste para limpiar los campos y ocultarlos
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
