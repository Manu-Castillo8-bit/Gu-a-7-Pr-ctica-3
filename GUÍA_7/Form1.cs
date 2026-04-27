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

namespace GUÍA_7
{
    public partial class Form1 : Form
    {
        //Defino una variable de tipo Connection
        private SqlConnection conn1;
        //Defino una variable de tipo DataAdapter
        private SqlDataAdapter da1;
        //Defino una variable de tipo DataReader
        private SqlDataReader dr1;
        //Defino una variable que contendrá la cadena de conexión
        private string sCn1;
        //Instancio una variable OleDbConnection
        private OleDbConnection cnn;

        public Form1()
        {
            InitializeComponent();
                //Instanciar cnn antes de usarla
                cnn = new OleDbConnection();
                //Línea de conexión con el servidor de la base de datos SQL por OLEDB
                cnn.ConnectionString = "Provider=SQLOLEDB; Server=DESKTOP-AMT4TK3\\SQLEXPRESS; Database=BD_2788218; Uid=sa; Pwd=123456";
                //Ocultamos el botón modificar
                modificar1.Visible = false;
                //Conexión por medio de SQLCLIENT
                conexion cn1 = new conexion();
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

            // Consulta parametrizada (evita inyección SQL)
            string seleccion = "SELECT Nombre, Apellidos, Edad FROM Participantes WHERE Codigo = @Codigo";
            da1 = new SqlDataAdapter(seleccion, conn1);
            da1.SelectCommand.Parameters.AddWithValue("@Codigo", textcod1.Text);

            using (SqlDataReader reader = da1.SelectCommand.ExecuteReader())
            {
                if (reader.Read())
                {
                    textnom1.Text = reader["Nombre"]?.ToString();
                    textapel1.Text = reader["Apellidos"]?.ToString();
                    textedad1.Text = reader["Edad"]?.ToString();
                    MessageBox.Show("Datos encontrados");
                }
                else
                {
                    MessageBox.Show("No se encontraron datos para el código proporcionado.");
                    // opcional: ocultar campos si no hay datos
                }
            }
        }

        private void modificar1_Click(object sender, EventArgs e)
        {
            // Usar comando parametrizado y SqlCommand (conn1 es SqlConnection)
            string actualizar = "UPDATE Participantes SET Nombres = @Nombres, Apellidos = @Apellidos, Edad = @Edad WHERE Codigo = @Codigo";

            using (SqlCommand cmd = new SqlCommand(actualizar, conn1))
            {
                cmd.Parameters.AddWithValue("@Nombres", textnom1.Text);
                cmd.Parameters.AddWithValue("@Apellidos", textapel1.Text);
                cmd.Parameters.AddWithValue("@Edad", textedad1.Text);
                cmd.Parameters.AddWithValue("@Codigo", textcod1.Text);

                // Asegurar que la conexión esté abierta
                if (conn1.State != ConnectionState.Open)
                    conn1.Open();

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    MessageBox.Show("Registro actualizado");
                else
                    MessageBox.Show("No se actualizó ningún registro (verifique el Código).");
            }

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
            //Ocultamos el Form1
            this.Hide();
        }

        private void Regresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 formu2 = new Form2();
            formu2.Show();
        }
    }
}