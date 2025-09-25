using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace Bibliote
{
    public partial class Form1 : Form
    {
        // Cadena de conexión desde App.config
        private readonly string cnStr = ConfigurationManager.ConnectionStrings["BibliotecaDB"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        // Al cargar el formulario, listamos los libros
        private void Form1_Load(object sender, EventArgs e)
        {
            CargarLibros();
        }

        // ====== MÉTODO PARA LISTAR ======
        private void CargarLibros()
        {
            using (var cn = new SqlConnection(cnStr))
            using (var da = new SqlDataAdapter("SELECT Id, Titulo, Autor, Genero, AnioPublicacion FROM Libros", cn))
            {
                var dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        // ====== AGREGAR ======
        private void btnAgregar_Click(object sender, EventArgs e)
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
                "INSERT INTO Libros (Titulo, Autor, Genero, AnioPublicacion) VALUES (@Titulo, @Autor, @Genero, @Anio)", cn))
            {
                cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text.Trim());
                cmd.Parameters.AddWithValue("@Autor", txtAutor.Text.Trim());
                cmd.Parameters.AddWithValue("@Genero", txtGenero.Text.Trim());
                cmd.Parameters.AddWithValue("@Anio", anio);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Libro agregado correctamente.");
            LimpiarCampos();
            CargarLibros();
        }

        // ====== EDITAR ======
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un libro para editar.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            if (!int.TryParse(txtAnio.Text, out int anio))
            {
                MessageBox.Show("Año debe ser un número válido.");
                return;
            }

            using (var cn = new SqlConnection(cnStr))
            using (var cmd = new SqlCommand(
                "UPDATE Libros SET Titulo=@Titulo, Autor=@Autor, Genero=@Genero, AnioPublicacion=@Anio WHERE Id=@Id", cn))
            {
                cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text.Trim());
                cmd.Parameters.AddWithValue("@Autor", txtAutor.Text.Trim());
                cmd.Parameters.AddWithValue("@Genero", txtGenero.Text.Trim());
                cmd.Parameters.AddWithValue("@Anio", anio);
                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Libro actualizado correctamente.");
            LimpiarCampos();
            CargarLibros();
        }

        // ====== ELIMINAR ======
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un libro para eliminar.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            var confirm = MessageBox.Show("¿Está seguro de eliminar este libro?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var cn = new SqlConnection(cnStr))
            using (var cmd = new SqlCommand("DELETE FROM Libros WHERE Id=@Id", cn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Libro eliminado correctamente.");
            LimpiarCampos();
            CargarLibros();
        }

        // ====== MÉTODO DE APOYO ======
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
