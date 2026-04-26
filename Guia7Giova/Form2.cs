using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Guia7Giova
{
    public partial class Form2 : Form
    {
        private SqlConnection conn;
        private string sCn;

        public Form2()
        {
            InitializeComponent();

            conexion cn = new conexion();
            cn.conec();

            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
            conn.Open();
        }

        private void insertar2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "INSERT INTO Participantes " +
                             "(Codigo, Nombres, Apellidos, Edad) " +
                             "VALUES (@Codigo, @Nombres, @Apellidos, @Edad)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", textcod2.Text);
                    cmd.Parameters.AddWithValue("@Nombres", textnom2.Text);
                    cmd.Parameters.AddWithValue("@Apellidos", textape12.Text);
                    cmd.Parameters.AddWithValue("@Edad", Convert.ToInt32(textedad2.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registro guardado correctamente");

                textcod2.Clear();
                textnom2.Clear();
                textape12.Clear();
                textedad2.Clear();
                textcod2.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void buscar2_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}
