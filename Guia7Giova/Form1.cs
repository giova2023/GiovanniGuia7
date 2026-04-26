using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Guia7Giova
{
    public partial class Form1 : Form
    {
        private SqlConnection conn;
        private string sCn;

        public Form1()
        {
            InitializeComponent();

            conexion cn = new conexion();
            cn.conec();

            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
            conn.Open();

            textnom1.Visible = false;
            textape11.Visible = false;
            textedad1.Visible = false;
            modificar1.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
        
            try
            {
                string sql = "UPDATE Participantes " +
                             "SET Nombres = @Nombres, " +
                             "Apellidos = @Apellidos, " +
                             "Edad = @Edad " +
                             "WHERE Codigo = @Codigo";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", textcod1.Text);
                    cmd.Parameters.AddWithValue("@Nombres", textnom1.Text);
                    cmd.Parameters.AddWithValue("@Apellidos", textape11.Text);
                    cmd.Parameters.AddWithValue("@Edad", Convert.ToInt32(textedad1.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registro actualizado correctamente");

                textcod1.Clear();
                textnom1.Clear();
                textape11.Clear();
                textedad1.Clear();

                textnom1.Visible = false;
                textape11.Visible = false;
                textedad1.Visible = false;
                modificar1.Visible = false;

                textcod1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        

        private void buscar1_Click(object sender, EventArgs e)
        {
           
            try
            {
                string sql = "SELECT * FROM Participantes WHERE Codigo = @Codigo";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", textcod1.Text);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        textnom1.Visible = true;
                        textape11.Visible = true;
                        textedad1.Visible = true;
                        modificar1.Visible = true;

                        textnom1.Text = dr["Nombres"].ToString();
                        textape11.Text = dr["Apellidos"].ToString();
                        textedad1.Text = dr["Edad"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Registro no encontrado");
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    
}