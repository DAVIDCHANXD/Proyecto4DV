using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Runtime.InteropServices;


namespace Proyecto4DV.Consulta
{

    public partial class Venta : Form
    {


        public Venta()
        {
            InitializeComponent();
            this.Load += Venta_Load;

            AplicarPlaceholder(textBox1, "Nombre del producto");
            AplicarPlaceholder(textBox2, "Precio");
        }

        private void AplicarPlaceholder(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            txt.GotFocus += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }

        private void Venta_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }


        private void Regresar_Click(object sender, EventArgs e)
        {
            Form form = new Inicio();
            form.Show();
            this.Hide();
        }

        private void Vender_Click(object sender, EventArgs e)
        {
            string nombreProducto = textBox1.Text.Trim();
            string precio = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(nombreProducto) || string.IsNullOrEmpty(precio))
            {
                MessageBox.Show("Ingresa nombre de producto y precio.");
                return;
            }

            try
            {
                using (var conn = Consulta.AbrirConexion())
                {
                    string sql = "INSERT INTO Productos (Producto, Precio) VALUES (@producto, @precio)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@producto", nombreProducto);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Producto guardado correctamente.");
                CargarDatos(); // refresca la tabla
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
        private void CargarDatos()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (var conn = Consulta.AbrirConexion())
                {
                    string sql = "SELECT Producto, Precio FROM Productos";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataGridView1.Rows.Add(
                                reader["Producto"].ToString(),
                                reader["Precio"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando datos: " + ex.Message);
            }
        }
    }
}
