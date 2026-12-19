
namespace DobleCinco_BarberanCastillo
{
    partial class FormMDI
    {
        private const string V = "Usuario";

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
            menuStrip1 = new MenuStrip();
            TSTB_Nombre = new ToolStripTextBox();
            TSTB_Rol = new ToolStripTextBox();
            usuarioToolStripMenuItem = new ToolStripMenuItem();
            productosToolStripMenuItem = new ToolStripMenuItem();
            ventasToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            ReportesToolStripMenuItem = new ToolStripMenuItem();
            RProductoToolStripMenuItem = new ToolStripMenuItem();
            RVentasToolStripMenuItem = new ToolStripMenuItem();
            cerrarSesionToolStripMenuItem = new ToolStripMenuItem();
            backUpToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.LightGreen;
            menuStrip1.Dock = DockStyle.Left;
            menuStrip1.Font = new Font("Segoe UI", 10.5F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { TSTB_Nombre, TSTB_Rol, usuarioToolStripMenuItem, productosToolStripMenuItem, ventasToolStripMenuItem, clientesToolStripMenuItem, ReportesToolStripMenuItem, RProductoToolStripMenuItem, RVentasToolStripMenuItem, cerrarSesionToolStripMenuItem, backUpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 10, 8, 10);
            menuStrip1.Size = new Size(214, 760);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // TSTB_Nombre
            // 
            TSTB_Nombre.BackColor = Color.FromArgb(214, 236, 220);
            TSTB_Nombre.BorderStyle = BorderStyle.None;
            TSTB_Nombre.Font = new Font("Segoe UI Semibold", 11.5F);
            TSTB_Nombre.ForeColor = Color.FromArgb(20, 70, 40);
            TSTB_Nombre.Margin = new Padding(0, 12, 0, 2);
            TSTB_Nombre.Name = "TSTB_Nombre";
            TSTB_Nombre.ReadOnly = true;
            TSTB_Nombre.Size = new Size(196, 21);
            TSTB_Nombre.TextBoxTextAlign = HorizontalAlignment.Center;
            // 
            // TSTB_Rol
            // 
            TSTB_Rol.BackColor = Color.FromArgb(214, 236, 220);
            TSTB_Rol.BorderStyle = BorderStyle.None;
            TSTB_Rol.Font = new Font("Segoe UI", 9.5F);
            TSTB_Rol.ForeColor = Color.FromArgb(34, 139, 70);
            TSTB_Rol.Margin = new Padding(0, 0, 0, 32);
            TSTB_Rol.Name = "TSTB_Rol";
            TSTB_Rol.ReadOnly = true;
            TSTB_Rol.Size = new Size(196, 17);
            TSTB_Rol.TextBoxTextAlign = HorizontalAlignment.Center;
            // 
            // usuarioToolStripMenuItem
            // 
            usuarioToolStripMenuItem.AutoSize = false;
            usuarioToolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            usuarioToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            usuarioToolStripMenuItem.MergeIndex = 0;
            usuarioToolStripMenuItem.Name = "usuarioToolStripMenuItem";
            usuarioToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            usuarioToolStripMenuItem.Size = new Size(196, 40);
            usuarioToolStripMenuItem.Text = "Usuarios";
            usuarioToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            usuarioToolStripMenuItem.Click += usuarioToolStripMenuItem_Click;
            // 
            // productosToolStripMenuItem
            // 
            productosToolStripMenuItem.AutoSize = false;
            productosToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            productosToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            productosToolStripMenuItem.Size = new Size(196, 40);
            productosToolStripMenuItem.Text = "Productos";
            productosToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            productosToolStripMenuItem.Click += productosToolStripMenuItem_Click;
            // 
            // ventasToolStripMenuItem
            // 
            ventasToolStripMenuItem.AutoSize = false;
            ventasToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            ventasToolStripMenuItem.Name = "ventasToolStripMenuItem";
            ventasToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            ventasToolStripMenuItem.Size = new Size(196, 40);
            ventasToolStripMenuItem.Text = "Ventas";
            ventasToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            ventasToolStripMenuItem.Click += ventasToolStripMenuItem_Click;
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.AutoSize = false;
            clientesToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            clientesToolStripMenuItem.Size = new Size(196, 40);
            clientesToolStripMenuItem.Text = "Clientes";
            clientesToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            // 
            // ReportesToolStripMenuItem
            // 
            ReportesToolStripMenuItem.AutoSize = false;
            ReportesToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            ReportesToolStripMenuItem.MergeAction = MergeAction.Remove;
            ReportesToolStripMenuItem.Name = "ReportesToolStripMenuItem";
            ReportesToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            ReportesToolStripMenuItem.Size = new Size(196, 40);
            ReportesToolStripMenuItem.Text = "Reportes";
            ReportesToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            ReportesToolStripMenuItem.Click += ReportesToolStripMenuItem_Click;
            // 
            // RProductoToolStripMenuItem
            // 
            RProductoToolStripMenuItem.AutoSize = false;
            RProductoToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            RProductoToolStripMenuItem.Name = "RProductoToolStripMenuItem";
            RProductoToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            RProductoToolStripMenuItem.Size = new Size(196, 40);
            RProductoToolStripMenuItem.Text = "Reporte Productos";
            RProductoToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            RProductoToolStripMenuItem.Click += RProductoToolStripMenuItem_Click;
            // 
            // RVentasToolStripMenuItem
            // 
            RVentasToolStripMenuItem.AutoSize = false;
            RVentasToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            RVentasToolStripMenuItem.Name = "RVentasToolStripMenuItem";
            RVentasToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            RVentasToolStripMenuItem.Size = new Size(196, 40);
            RVentasToolStripMenuItem.Text = "Reporte Ventas";
            RVentasToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            RVentasToolStripMenuItem.Click += RVentasToolStripMenuItem_Click;
            // 
            // cerrarSesionToolStripMenuItem
            // 
            cerrarSesionToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            cerrarSesionToolStripMenuItem.AutoSize = false;
            cerrarSesionToolStripMenuItem.Image = Properties.Resources.salida;
            cerrarSesionToolStripMenuItem.ImageAlign = ContentAlignment.MiddleLeft;
            cerrarSesionToolStripMenuItem.Margin = new Padding(0, 0, 0, 6);
            cerrarSesionToolStripMenuItem.Name = "cerrarSesionToolStripMenuItem";
            cerrarSesionToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            cerrarSesionToolStripMenuItem.Size = new Size(196, 40);
            cerrarSesionToolStripMenuItem.Text = "Cerrar Sesión";
            cerrarSesionToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            cerrarSesionToolStripMenuItem.Click += cerrarSesionToolStripMenuItem_Click;
            // 
            // backUpToolStripMenuItem
            // 
            backUpToolStripMenuItem.AutoSize = false;
            backUpToolStripMenuItem.Margin = new Padding(0, 0, 0, 4);
            backUpToolStripMenuItem.Name = "backUpToolStripMenuItem";
            backUpToolStripMenuItem.Padding = new Padding(14, 0, 0, 0);
            backUpToolStripMenuItem.Size = new Size(196, 40);
            backUpToolStripMenuItem.Text = "Back Up";
            backUpToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            backUpToolStripMenuItem.Click += backUpToolStripMenuItem_Click;
            // 
            // FormMDI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormMDI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Doble Cinco";
            WindowState = FormWindowState.Maximized;
            Load += FormMDI_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem usuarioToolStripMenuItem;
        private ToolStripMenuItem productosToolStripMenuItem;
        private ToolStripMenuItem ventasToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem ReportesToolStripMenuItem;
        private ToolStripMenuItem RProductoToolStripMenuItem;
        private ToolStripMenuItem RVentasToolStripMenuItem;
        private ToolStripMenuItem cerrarSesionToolStripMenuItem;
        private ToolStripTextBox TSTB_Nombre;
        private ToolStripTextBox TSTB_Rol;
        private ToolStripMenuItem backUpToolStripMenuItem;
    }
}
