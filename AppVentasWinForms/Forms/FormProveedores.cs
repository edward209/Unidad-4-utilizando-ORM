using AppVentasWinForms.Data.EF;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AppVentasWinForms.Forms
{
    public partial class FormProveedores : Form
    {
    
        private readonly AppVentasContext _db = new AppVentasContext();
        private readonly BindingSource _bsProveedores = new BindingSource();

        public FormProveedores()
        {
            InitializeComponent();

            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.MultiSelect = false;
            dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Load += FormProveedores_Load;
            this.FormClosed += FormProveedores_FormClosed;
            dgvProveedores.SelectionChanged += dgvProveedores_SelectionChanged;
        }

        private void FormProveedores_Load(object? sender, EventArgs e)
        {
            CargarProveedores();
        }

        private void FormProveedores_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _db.Dispose();
        }

        private void CargarProveedores()
        {
            try
            {
             
                var data = _db.Proveedores
                              .OrderByDescending(p => p.ProveedorId)
                              .Select(p => new
                              {
                                  ProveedorID = p.ProveedorId,
                                  NombreProveedor = p.NombreProveedor,
                                  p.Telefono,
                                  p.Correo,
                                  p.Direccion
                              })
                              .ToList();

                dgvProveedores.AutoGenerateColumns = true;
                dgvProveedores.DataSource = null;
                dgvProveedores.Columns.Clear();

                _bsProveedores.DataSource = data;
                dgvProveedores.DataSource = _bsProveedores;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            txtNombreProv.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtNombreProv.Focus();
        }

        private void btnMostrar_Click(object sender, EventArgs e) => CargarProveedores();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreProv.Text))
            {
                MessageBox.Show("El nombre del proveedor es requerido.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevo = new Proveedore
            {
                NombreProveedor = txtNombreProv.Text.Trim(),
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim()
            };

            _db.Proveedores.Add(nuevo);
            _db.SaveChanges();

            MessageBox.Show("Proveedor agregado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarProveedores();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un proveedor.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["ProveedorID"].Value);

            var prov = _db.Proveedores.Find(id);
            if (prov == null)
            {
                MessageBox.Show("El proveedor ya no existe.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarProveedores();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreProv.Text))
            {
                MessageBox.Show("El nombre del proveedor es requerido.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            prov.NombreProveedor = txtNombreProv.Text.Trim();
            prov.Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();
            prov.Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim();
            prov.Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();

            _db.SaveChanges();

            MessageBox.Show("Proveedor actualizado.", "Actualizado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            CargarProveedores();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un proveedor.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["ProveedorID"].Value);

            if (MessageBox.Show("¿Eliminar proveedor seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            var prov = _db.Proveedores.Find(id);
            if (prov == null)
            {
                MessageBox.Show("El proveedor ya no existe.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarProveedores();
                return;
            }

            _db.Proveedores.Remove(prov);
            _db.SaveChanges();

            MessageBox.Show("Proveedor eliminado.", "Eliminado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            CargarProveedores();
            Limpiar();
        }

     
        private void dgvProveedores_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null) return;

            txtNombreProv.Text = dgvProveedores.CurrentRow.Cells["NombreProveedor"]?.Value?.ToString();
            txtTelefono.Text = dgvProveedores.CurrentRow.Cells["Telefono"]?.Value?.ToString();
            txtCorreo.Text = dgvProveedores.CurrentRow.Cells["Correo"]?.Value?.ToString();
            txtDireccion.Text = dgvProveedores.CurrentRow.Cells["Direccion"]?.Value?.ToString();
        }
    }
}

