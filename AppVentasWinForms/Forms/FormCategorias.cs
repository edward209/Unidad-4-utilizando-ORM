using AppVentasWinForms.Data.EF;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AppVentasWinForms.Forms
{
    public partial class FormCategorias : Form
    {
        private readonly AppVentasContext _db = new AppVentasContext();
        private readonly BindingSource _bsCategorias = new BindingSource();

        public FormCategorias()
        {
            InitializeComponent();

            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Load += FormCategorias_Load;
            this.FormClosed += FormCategorias_FormClosed;
            dgvCategorias.SelectionChanged += dgvCategorias_SelectionChanged;
        }

        private void FormCategorias_Load(object? sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void FormCategorias_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _db.Dispose();
        }

        private void CargarCategorias()
        {
            var data = _db.Categorias
                          .OrderByDescending(c => c.CategoriaId)
                          .Select(c => new
                          {
                              CategoriaID = c.CategoriaId,     // alias para mantener nombre de columna del grid
                              c.NombreCategoria
                          })
                          .ToList();

            dgvCategorias.AutoGenerateColumns = true;
            dgvCategorias.DataSource = null;
            dgvCategorias.Columns.Clear();

            _bsCategorias.DataSource = data;
            dgvCategorias.DataSource = _bsCategorias;
        }

        private void Limpiar()
        {
            txtNombreCat.Clear();
            txtNombreCat.Focus();
        }

        private void btnMostrar_Click(object sender, EventArgs e) => CargarCategorias();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCat.Text))
            {
                MessageBox.Show("Ingrese un nombre de categoría.");
                return;
            }

            var nueva = new Categoria
            {
                NombreCategoria = txtNombreCat.Text.Trim()
            };

            _db.Categorias.Add(nueva);
            _db.SaveChanges();

            MessageBox.Show("Categoría agregada correctamente.");
            CargarCategorias();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una fila para actualizar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCat.Text))
            {
                MessageBox.Show("Ingrese un nombre de categoría.");
                return;
            }

            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["CategoriaID"].Value);

            var cat = _db.Categorias.Find(id);
            if (cat == null)
            {
                MessageBox.Show("La categoría ya no existe.");
                CargarCategorias();
                return;
            }

            cat.NombreCategoria = txtNombreCat.Text.Trim();
            _db.SaveChanges();

            MessageBox.Show("Categoría actualizada correctamente.");
            CargarCategorias();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["CategoriaID"].Value);

            if (MessageBox.Show("¿Eliminar categoría seleccionada?", "Confirmar",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            var cat = _db.Categorias.Find(id);
            if (cat == null)
            {
                MessageBox.Show("La categoría ya no existe.");
                CargarCategorias();
                return;
            }

            _db.Categorias.Remove(cat);
            _db.SaveChanges();

            MessageBox.Show("Categoría eliminada correctamente.");
            CargarCategorias();
            Limpiar();
        }

        private void dgvCategorias_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;

            txtNombreCat.Text = dgvCategorias.CurrentRow.Cells["NombreCategoria"]?.Value?.ToString();
        }
    }
}

