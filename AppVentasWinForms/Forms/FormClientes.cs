using AppVentasWinForms.Data.EF;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AppVentasWinForms.Forms
{
    public partial class FormClientes : Form
    {
        private readonly AppVentasContext _db = new AppVentasContext();
        private readonly BindingSource _bsClientes = new BindingSource();

        public FormClientes()
        {
            InitializeComponent();

            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.MultiSelect = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Load += FormClientes_Load;
            this.FormClosed += FormClientes_FormClosed;
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;
        }

        private void FormClientes_Load(object? sender, EventArgs e)
        {
            CargarClientes();
        }

        private void FormClientes_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _db.Dispose();
        }

        private void CargarClientes()
        {
            var data = _db.Clientes
                .OrderByDescending(c => c.ClienteId)
                .Select(c => new
                {
                    ClienteID = c.ClienteId,
                    c.NombreCompleto,
                    c.Correo,
                    c.Telefono,
                    c.Direccion
                })
                .ToList();

            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.DataSource = null;
            dgvClientes.Columns.Clear();

            _bsClientes.DataSource = data;
            dgvClientes.DataSource = _bsClientes;
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtNombre.Focus();
        }

        private void btnMostrar_Click(object sender, EventArgs e) => CargarClientes();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevo = new Cliente
            {
                NombreCompleto = txtNombre.Text.Trim(),
                Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim()
            };

            _db.Clientes.Add(nuevo);
            _db.SaveChanges();

            MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarClientes();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["ClienteID"].Value);
            var cli = _db.Clientes.Find(id);

            if (cli == null)
            {
                MessageBox.Show("El cliente ya no existe en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarClientes();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cli.NombreCompleto = txtNombre.Text.Trim();
            cli.Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim();
            cli.Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();
            cli.Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();

            _db.SaveChanges();

            MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarClientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["ClienteID"].Value);

            if (MessageBox.Show("¿Desea eliminar este cliente?", "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            var cli = _db.Clientes.Find(id);
            if (cli == null)
            {
                MessageBox.Show("El cliente ya no existe en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarClientes();
                return;
            }

            _db.Clientes.Remove(cli);
            _db.SaveChanges();

            MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarClientes();
            Limpiar();
        }

        private void dgvClientes_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            txtNombre.Text = dgvClientes.CurrentRow.Cells["NombreCompleto"]?.Value?.ToString();
            txtCorreo.Text = dgvClientes.CurrentRow.Cells["Correo"]?.Value?.ToString();
            txtTelefono.Text = dgvClientes.CurrentRow.Cells["Telefono"]?.Value?.ToString();
            txtDireccion.Text = dgvClientes.CurrentRow.Cells["Direccion"]?.Value?.ToString();
        }
    }
}

