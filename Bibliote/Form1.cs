using Microsoft.IdentityModel.Protocols;
using System;
using System.Configuration;         // para ConfigurationManager
using System.Data;
using System.Data.SqlClient;        // proveedor SQL Server
using System.Windows.Forms;

namespace Bibliote
{
    public partial class Form1 : Form
    {
        // Lee la cadena de conexión del App.config:
        // <add name="BibliotecaDB" connectionString="Data Source=.;Initial Catalog=BibliotecaDB;Integrated Security=True;TrustServerCertificate=True" providerName="System.Data.SqlClient" />
        private readonly string cnStr =
            ConfigurationManager.ConnectionStrings["BibliotecaDB"].ConnectionString;

        public Form1()
        {
            InitializeComponent();

            // Eventos
            this.Load += Form1_Load;

            // Si quieres que al hacer clic en una fila se carguen los TextBox:
            this.dataGridView1.CellClick += dataGridView1_CellClick;
        }

        // ================== EVENTOS ==================

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CargarLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando datos: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAutor.Text))
                {
                    MessageBox.Show("Título y Autor son obligatorios.");
                    return;
                }

                if (!int.TryParse(txtAnio.Text, out int anio))
                {
                    MessageBox.Show("Año debe ser un número válido.");
                    return;
                }

                using (var cn = new SqlConnection(cnStr))
                using (var cmd = new SqlCommand(
                    "INSERT INTO Libros (Titulo, Autor, Genero, AnioPublicacion) VALUES (@t,@a,@g,@y)", cn))
                {
                    cmd.Parameters.AddWithValue("@t", txtTitulo.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", txtAutor.Text.Trim());
                    cmd.Parameters.AddWithValue("@g", txtGenero.Text.Trim());
                    cmd.Parameters.AddWithValue("@y", anio);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                LimpiarCampos();
                CargarLibros();
                MessageBox.Show("Libro agregado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona un libro de la lista.");
                    return;
                }

                if (!int.TryParse(txtAnio.Text, out int anio))
                {
                    MessageBox.Show("Año debe ser un número válido.");
                    return;
                }

                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                using (var cn = new SqlConnection(cnStr))
                using (var cmd = new SqlCommand(
                    "UPDATE Libros SET Titulo=@t, Autor=@a, Genero=@g, AnioPublicacion=@y WHERE Id=@id", cn))
                {
                    cmd.Parameters.AddWithValue("@t", txtTitulo.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", txtAutor.Text.Trim());
                    cmd.Parameters.AddWithValue("@g", txtGenero.Text.Trim());
                    cmd.Parameters.AddWithValue("@y", anio);
                    cmd.Parameters.AddWithValue("@id", id);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                LimpiarCampos();
                CargarLibros();
                MessageBox.Show("Libro actualizado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona un libro de la lista.");
                    return;
                }

                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                if (MessageBox.Show("¿Eliminar el libro seleccionado?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                using (var cn = new SqlConnection(cnStr))
                using (var cmd = new SqlCommand("DELETE FROM Libros WHERE Id=@id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                LimpiarCampos();
                CargarLibros();
                MessageBox.Show("Libro eliminado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // Rellena los TextBox al seleccionar/clicar una fila en la grilla (útil para editar)
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // encabezado
            var r = dataGridView1.Rows[e.RowIndex];

            txtTitulo.Text = r.Cells["Titulo"].Value?.ToString();
            txtAutor.Text = r.Cells["Autor"].Value?.ToString();
            txtGenero.Text = r.Cells["Genero"].Value?.ToString();
            txtAnio.Text = r.Cells["AnioPublicacion"].Value?.ToString();
        }

        // ================== LÓGICA ==================

        private void CargarLibros()
        {
            using (var cn = new SqlConnection(cnStr))
            using (var da = new SqlDataAdapter(
                "SELECT Id, Titulo, Autor, Genero, AnioPublicacion FROM Libros ORDER BY Id DESC", cn))
            {
                var dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                // Opcional: ajustar columnas
                if (dataGridView1.Columns["Id"] != null)
                    dataGridView1.Columns["Id"].Width = 60;
            }
        }

        private void LimpiarCampos()
        {
            txtTitulo.Clear();
            txtAutor.Clear();
            txtGenero.Clear();
            txtAnio.Clear();
            txtTitulo.Focus();
        }
    }
}
