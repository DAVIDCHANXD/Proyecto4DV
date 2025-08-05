using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto4DV.Consulta
{
    public partial class Compra : Form
    {
        public Compra()
        {
            InitializeComponent();
            this.Comprar.Click += Comprar_Click;
            this.Load += Compra_Load; // conecta el evento Load

            AplicarPlaceholder(textBox1, "Nombre del producto"); // si tienes estos textboxes

        }

        private void Compra_Load(object sender, EventArgs e)
        {
            CargarDatos();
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

        private void Regresar_Click(object sender, EventArgs e)
        {
            Form form = new Inicio();
            form.Show();
            this.Hide();
        }

        private void Comprar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto para comprar.");
                return;
            }

            // Obtiene el producto seleccionado (de la primera columna, índice 0)
            string productoComprado = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

            try
            {
                using (var conn = Consulta.AbrirConexion())
                {
                    string sql = "DELETE FROM Productos WHERE Producto = @producto";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@producto", productoComprado);
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show($"¡Compraste {productoComprado}!");
                            CargarDatos(); // refresca la tabla
                        }
                        else
                        {
                            MessageBox.Show("No se pudo completar la compra.");
                        }
                    }
                }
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
