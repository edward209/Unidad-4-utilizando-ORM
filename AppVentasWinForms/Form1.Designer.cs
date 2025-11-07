namespace AppVentasWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCategorias = new Button();
            btnProveedores = new Button();
            btnProductos = new Button();
            btnClientes = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnCategorias
            // 
            btnCategorias.Location = new Point(88, 49);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(75, 23);
            btnCategorias.TabIndex = 0;
            btnCategorias.Text = "Categoría";
            btnCategorias.UseVisualStyleBackColor = true;
            btnCategorias.Click += btnCategorias_Click;
            // 
            // btnProveedores
            // 
            btnProveedores.Location = new Point(250, 49);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(75, 23);
            btnProveedores.TabIndex = 1;
            btnProveedores.Text = "Proveedores";
            btnProveedores.UseVisualStyleBackColor = true;
            btnProveedores.Click += btnProveedores_Click;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(331, 49);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(75, 23);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(169, 49);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(75, 23);
            btnClientes.TabIndex = 3;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(74, 9);
            label1.Name = "label1";
            label1.Size = new Size(352, 20);
            label1.TabIndex = 4;
            label1.Text = "selecciona una de las 4 operaciones";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 100);
            Controls.Add(label1);
            Controls.Add(btnClientes);
            Controls.Add(btnProductos);
            Controls.Add(btnProveedores);
            Controls.Add(btnCategorias);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCategorias;
        private Button btnProveedores;
        private Button btnProductos;
        private Button btnClientes;
        private Label label1;
    }
}
