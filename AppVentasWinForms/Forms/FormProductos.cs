using AppVentasWinForms.Data.EF;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AppVentasWinForms.Forms
{
    public partial class FormProductos : Form
    {
        private readonly AppVentasContext _db = new AppVentasContext();
        private readonly BindingSource _bsProductos = new BindingSource();

        public FormProductos()
        {
            InitializeComponent();

            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.MultiSelect = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

         
            this.Load += FormProductos_Load;
            this.FormClosed += FormProductos_FormClosed;
        }

        private void FormProductos_Load(object? sender, EventArgs e)
        {
            CargarCategorias();
            CargarProductos();
        }

        private void FormProductos_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _db.Dispose();
        }


        private void CargarCategorias()
        {
            var categorias = _db.Categorias
                                .OrderBy(c => c.NombreCategoria)
                                .ToList();

            cmbCategoria.DataSource = categorias;
            cmbCategoria.DisplayMember = "NombreCategoria";
            cmbCategoria.ValueMember = "CategoriaId"; 
        }

        private void CargarProductos()
        {
            try
            {
           
                var data = _db.Productos
                              .Include(p => p.Categoria)
                              .OrderByDescending(p => p.ProductoId)
                              .Select(p => new
                              {
                                  ProductoID = p.ProductoId,
                                  p.NombreProducto,
                                  p.Precio,
                                  p.Stock,
                                  CategoriaID = p.CategoriaId,
                                  NombreCategoria = p.Categoria.NombreCategoria
                              })
                              .ToList();

                dgvProductos.AutoGenerateColumns = true;
                dgvProductos.DataSource = null;
                dgvProductos.Columns.Clear();

                _bsProductos.DataSource = data;
                dgvProductos.DataSource = _bsProductos;

                if (dgvProductos.Columns.Contains("CategoriaID"))
                    dgvProductos.Columns["CategoriaID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos:\n" + ex.Message);
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            txtNombre.Focus();
        }


        private void btnMostrar_Click(object sender, EventArgs e) => CargarProductos();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("Nombre requerido."); return; }

            if (!decimal.TryParse(txtPrecio.Text, out var precio))
            { MessageBox.Show("Precio inválido."); return; }

            if (!int.TryParse(txtStock.Text, out var stock))
            { MessageBox.Show("Stock inválido."); return; }

            var categoriaId = (int)cmbCategoria.SelectedValue;

            var p = new Producto
            {
                NombreProducto = txtNombre.Text.Trim(),
                Precio = precio,
                Stock = stock,
                CategoriaId = categoriaId
            };

            _db.Productos.Add(p);
            _db.SaveChanges();

            MessageBox.Show("Producto agregado.");
            CargarProductos();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            { MessageBox.Show("Seleccione un producto."); return; }

            var id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);

            if (!decimal.TryParse(txtPrecio.Text, out var precio))
            { MessageBox.Show("Precio inválido."); return; }

            if (!int.TryParse(txtStock.Text, out var stock))
            { MessageBox.Show("Stock inválido."); return; }

            var categoriaId = (int)cmbCategoria.SelectedValue;

            var p = _db.Productos.Find(id);
            if (p == null)
            {
                MessageBox.Show("El producto ya no existe.");
                CargarProductos();
                return;
            }

            p.NombreProducto = txtNombre.Text.Trim();
            p.Precio = precio;
            p.Stock = stock;
            p.CategoriaId = categoriaId;

            _db.SaveChanges();

            MessageBox.Show("Producto actualizado.");
            CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            { MessageBox.Show("Seleccione un producto."); return; }

            var id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);

            if (MessageBox.Show("¿Eliminar producto?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            var p = _db.Productos.Find(id);
            if (p == null)
            {
                MessageBox.Show("El producto ya no existe.");
                CargarProductos();
                return;
            }

            _db.Productos.Remove(p);
            _db.SaveChanges();

            MessageBox.Show("Producto eliminado.");
            CargarProductos();
            Limpiar();
        }

    

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            txtNombre.Text = dgvProductos.CurrentRow.Cells["NombreProducto"]?.Value?.ToString();
            txtPrecio.Text = dgvProductos.CurrentRow.Cells["Precio"]?.Value?.ToString();
            txtStock.Text = dgvProductos.CurrentRow.Cells["Stock"]?.Value?.ToString();

            if (dgvProductos.CurrentRow.Cells["CategoriaID"].Value != null)
                cmbCategoria.SelectedValue = Convert.ToInt32(dgvProductos.CurrentRow.Cells["CategoriaID"].Value);
        }
    }
}

