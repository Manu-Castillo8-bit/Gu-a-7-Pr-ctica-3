using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GUÍA_7
{
    public partial class Form2 : Form
    { private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form2()
        {
            InitializeComponent();
            //Usando la clase conexión
            //Creo un nuevo objeto de tipo conexión y lo asigno  en cn
            conexion cn=new conexion();
            //Acceso a la función conec de la clase conexión
            cn.conec();
            //Agrego la variable scn a la cadena de conexión
            sCn = cn.cadena;
            //Creo la conexión  pensandole como argumento la cadena
            conn= new SqlConnection(sCn);
            //abro la conexión
            conn.Open();
        }

        private void insertar2_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO Participantes(Codigo,Nombre,Apellidos,Edad) VALUES(@Carnet,@Nombre,@Apellido,@Edad)";

            try
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@Carnet", SqlDbType.VarChar)).Value = textcod2.Text;
                    cmd.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.VarChar)).Value = textnom2.Text;
                    cmd.Parameters.Add(new SqlParameter("@Apellido", SqlDbType.VarChar)).Value = textapel2.Text;

                    if (!int.TryParse(textedad2.Text, out int edad))
                    {
                        MessageBox.Show("Edad inválida");
                        return;
                    }
                    cmd.Parameters.Add(new SqlParameter("@Edad", SqlDbType.Int)).Value = edad;

                    cmd.ExecuteNonQuery();
                }

                textcod2.Text = "";
                textnom2.Text = "";
                textapel2.Text = "";
                textedad2.Text = "";
                MessageBox.Show("Registro agregado");
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error SQL ({ex.Number}): {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void buscar2_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1(); //Instanciamos un objeto de tipo
            formu1.Show();
            this.Hide(); //Ocultamos el Form2



        }

        private void Eliminar_Click(object sender, EventArgs e)
        {
      
            try
            {
                // Verificar que haya un código para eliminar
                if (string.IsNullOrEmpty(textcod2.Text))
                {
                    MessageBox.Show("Por favor, ingrese el código del participante a eliminar");
                    return;
                }

                // Confirmar la eliminación
                DialogResult resultado = MessageBox.Show($"¿Está seguro que desea eliminar al participante con código: {textcod2.Text}?",
                                                          "Confirmar Eliminación",
                                                          MessageBoxButtons.YesNo,
                                                          MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    // Reabrir conexión si está cerrada
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // Consulta SQL para eliminar
                    string eliminarParticipante = "DELETE FROM Participantes WHERE Codigo = @Codigo";

                    SqlCommand comandoEliminar = new SqlCommand(eliminarParticipante, conn);
                    comandoEliminar.Parameters.AddWithValue("@Codigo", textcod2.Text);

                    int filasAfectadas = comandoEliminar.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Registro eliminado correctamente");
                        // Limpiar los textbox
                        textcod2.Clear();
                        textnom2.Clear();
                        textapel2.Clear();
                        textedad2.Clear();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró un participante con ese código");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
 }

