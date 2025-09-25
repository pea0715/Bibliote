using System.Windows.Forms;

namespace Bibliote
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtGenero = new System.Windows.Forms.TextBox();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();
            this.lblAnio = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(850, 500);
            this.Name = "Form1";
            this.Text = "📚 Gestión de Biblioteca";
            // 
            // Labels
            // 
            var fontLabel = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 25);
            this.lblTitulo.Font = fontLabel;
            this.lblTitulo.Text = "Título";

            this.lblAutor.AutoSize = true;
            this.lblAutor.Location = new System.Drawing.Point(20, 65);
            this.lblAutor.Font = fontLabel;
            this.lblAutor.Text = "Autor";

            this.lblGenero.AutoSize = true;
            this.lblGenero.Location = new System.Drawing.Point(20, 105);
            this.lblGenero.Font = fontLabel;
            this.lblGenero.Text = "Género";

            this.lblAnio.AutoSize = true;
            this.lblAnio.Location = new System.Drawing.Point(20, 145);
            this.lblAnio.Font = fontLabel;
            this.lblAnio.Text = "Año";
            // 
            // TextBoxes
            // 
            var fontBox = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTitulo.Location = new System.Drawing.Point(100, 20);
            this.txtTitulo.Size = new System.Drawing.Size(250, 25);
            this.txtTitulo.Font = fontBox;

            this.txtAutor.Location = new System.Drawing.Point(100, 60);
            this.txtAutor.Size = new System.Drawing.Size(250, 25);
            this.txtAutor.Font = fontBox;

            this.txtGenero.Location = new System.Drawing.Point(100, 100);
            this.txtGenero.Size = new System.Drawing.Size(250, 25);
            this.txtGenero.Font = fontBox;

            this.txtAnio.Location = new System.Drawing.Point(100, 140);
            this.txtAnio.Size = new System.Drawing.Size(250, 25);
            this.txtAnio.Font = fontBox;
            // 
            // Botones
            // 
            var fontBtn = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            var btnColor = System.Drawing.Color.LightSteelBlue;

            this.btnAgregar.Text = "➕ Agregar";
            this.btnAgregar.Location = new System.Drawing.Point(400, 20);
            this.btnAgregar.Size = new System.Drawing.Size(120, 35);
            this.btnAgregar.Font = fontBtn;
            this.btnAgregar.BackColor = btnColor;
            this.btnAgregar.FlatStyle = FlatStyle.Flat;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            this.btnEditar.Text = "✏️ Editar";
            this.btnEditar.Location = new System.Drawing.Point(400, 65);
            this.btnEditar.Size = new System.Drawing.Size(120, 35);
            this.btnEditar.Font = fontBtn;
            this.btnEditar.BackColor = btnColor;
            this.btnEditar.FlatStyle = FlatStyle.Flat;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            this.btnEliminar.Text = "❌ Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(400, 110);
            this.btnEliminar.Size = new System.Drawing.Size(120, 35);
            this.btnEliminar.Font = fontBtn;
            this.btnEliminar.BackColor = btnColor;
            this.btnEliminar.FlatStyle = FlatStyle.Flat;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // DataGridView
            // 
            this.dataGridView1.Location = new System.Drawing.Point(20, 200);
            this.dataGridView1.Size = new System.Drawing.Size(800, 250);
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.AliceBlue;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.ReadOnly = true;
            // 
            // Add Controls
            // 
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.txtGenero);
            this.Controls.Add(this.lblAnio);
            this.Controls.Add(this.txtAnio);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dataGridView1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }


        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtGenero;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
    }
}
