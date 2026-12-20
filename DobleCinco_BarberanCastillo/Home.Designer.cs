namespace DobleCinco_BarberanCastillo
{
    partial class Home
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            LBienvenida = new Label();
            panelCard = new Panel();
            tlpRoot = new TableLayoutPanel();
            pKpi1 = new Panel();
            LKpi1Titulo = new Label();
            LKpi1Valor = new Label();
            LKpi1Detalle = new Label();
            pKpi2 = new Panel();
            LKpi2Titulo = new Label();
            LKpi2Valor = new Label();
            LKpi2Detalle = new Label();
            pKpi3 = new Panel();
            LKpi3Titulo = new Label();
            LKpi3Valor = new Label();
            LKpi3Detalle = new Label();
            pKpi4 = new Panel();
            LKpi4Titulo = new Label();
            LKpi4Valor = new Label();
            LKpi4Detalle = new Label();
            pKpi5 = new Panel();
            LKpi5Titulo = new Label();
            LKpi5Valor = new Label();
            LKpi5Detalle = new Label();
            LAccesos = new Label();
            BNuevaVenta = new Button();
            BAgregarProducto = new Button();
            BVerReportes = new Button();
            BUsuarios = new Button();
            LUltimasVentas = new Label();
            LStockBajo = new Label();
            dgvUltimasVentas = new DataGridView();
            dgvStockBajo = new DataGridView();
            LGrafico = new Label();
            CHVentas7Dias = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            panelCard.SuspendLayout();
            tlpRoot.SuspendLayout();
            pKpi1.SuspendLayout();
            pKpi2.SuspendLayout();
            pKpi3.SuspendLayout();
            pKpi4.SuspendLayout();
            pKpi5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUltimasVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStockBajo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CHVentas7Dias).BeginInit();
            SuspendLayout();
            // 
            // panel1 (header)
            // 
            panel1.BackColor = Color.FromArgb(20, 83, 45);
            panel1.Controls.Add(LBienvenida);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(1200, 66);
            panel1.TabIndex = 0;
            // 
            // LBienvenida
            // 
            LBienvenida.AutoSize = true;
            LBienvenida.Font = new Font("Segoe UI Semibold", 18F);
            LBienvenida.ForeColor = Color.White;
            LBienvenida.Location = new Point(22, 14);
            LBienvenida.Name = "LBienvenida";
            LBienvenida.Size = new Size(120, 32);
            LBienvenida.TabIndex = 0;
            LBienvenida.Text = "Hola, Usuario";
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(tlpRoot);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 86);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1200, 704);
            panelCard.TabIndex = 1;
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 5;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpRoot.Controls.Add(pKpi1, 0, 0);
            tlpRoot.Controls.Add(pKpi2, 1, 0);
            tlpRoot.Controls.Add(pKpi3, 2, 0);
            tlpRoot.Controls.Add(pKpi4, 3, 0);
            tlpRoot.Controls.Add(pKpi5, 4, 0);
            tlpRoot.Controls.Add(LAccesos, 0, 1);
            tlpRoot.Controls.Add(BNuevaVenta, 0, 2);
            tlpRoot.Controls.Add(BAgregarProducto, 1, 2);
            tlpRoot.Controls.Add(BVerReportes, 2, 2);
            tlpRoot.Controls.Add(BUsuarios, 3, 2);
            tlpRoot.Controls.Add(LUltimasVentas, 0, 3);
            tlpRoot.Controls.Add(LStockBajo, 3, 3);
            tlpRoot.Controls.Add(dgvUltimasVentas, 0, 4);
            tlpRoot.Controls.Add(dgvStockBajo, 3, 4);
            tlpRoot.Controls.Add(LGrafico, 0, 5);
            tlpRoot.Controls.Add(CHVentas7Dias, 0, 6);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(24, 20, 24, 24);
            tlpRoot.RowCount = 7;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRoot.Size = new Size(1200, 704);
            tlpRoot.TabIndex = 0;
            tlpRoot.SetColumnSpan(LAccesos, 5);
            tlpRoot.SetColumnSpan(LUltimasVentas, 3);
            tlpRoot.SetColumnSpan(dgvUltimasVentas, 3);
            tlpRoot.SetColumnSpan(LStockBajo, 2);
            tlpRoot.SetColumnSpan(dgvStockBajo, 2);
            tlpRoot.SetColumnSpan(LGrafico, 5);
            tlpRoot.SetColumnSpan(CHVentas7Dias, 5);
            // 
            // pKpi1
            // 
            pKpi1.BackColor = Color.FromArgb(249, 250, 251);
            pKpi1.Controls.Add(LKpi1Detalle);
            pKpi1.Controls.Add(LKpi1Valor);
            pKpi1.Controls.Add(LKpi1Titulo);
            pKpi1.Dock = DockStyle.Fill;
            pKpi1.Margin = new Padding(0, 0, 16, 0);
            pKpi1.Name = "pKpi1";
            pKpi1.TabIndex = 0;
            // 
            // LKpi1Titulo
            // 
            LKpi1Titulo.Font = new Font("Segoe UI", 9.5F);
            LKpi1Titulo.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi1Titulo.Location = new Point(16, 12);
            LKpi1Titulo.Name = "LKpi1Titulo";
            LKpi1Titulo.Size = new Size(240, 20);
            LKpi1Titulo.TabIndex = 0;
            LKpi1Titulo.Text = "Ventas de hoy";
            // 
            // LKpi1Valor
            // 
            LKpi1Valor.AutoEllipsis = true;
            LKpi1Valor.Font = new Font("Segoe UI Semibold", 20F);
            LKpi1Valor.ForeColor = Color.FromArgb(20, 83, 45);
            LKpi1Valor.Location = new Point(14, 32);
            LKpi1Valor.Name = "LKpi1Valor";
            LKpi1Valor.Size = new Size(240, 38);
            LKpi1Valor.TabIndex = 1;
            LKpi1Valor.Text = "0";
            // 
            // LKpi1Detalle
            // 
            LKpi1Detalle.Font = new Font("Segoe UI", 9F);
            LKpi1Detalle.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi1Detalle.Location = new Point(16, 72);
            LKpi1Detalle.Name = "LKpi1Detalle";
            LKpi1Detalle.Size = new Size(240, 18);
            LKpi1Detalle.TabIndex = 2;
            LKpi1Detalle.Text = "$ 0";
            // 
            // pKpi2
            // 
            pKpi2.BackColor = Color.FromArgb(249, 250, 251);
            pKpi2.Controls.Add(LKpi2Detalle);
            pKpi2.Controls.Add(LKpi2Valor);
            pKpi2.Controls.Add(LKpi2Titulo);
            pKpi2.Dock = DockStyle.Fill;
            pKpi2.Margin = new Padding(0, 0, 16, 0);
            pKpi2.Name = "pKpi2";
            pKpi2.TabIndex = 1;
            // 
            // LKpi2Titulo
            // 
            LKpi2Titulo.Font = new Font("Segoe UI", 9.5F);
            LKpi2Titulo.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi2Titulo.Location = new Point(16, 12);
            LKpi2Titulo.Name = "LKpi2Titulo";
            LKpi2Titulo.Size = new Size(240, 20);
            LKpi2Titulo.TabIndex = 0;
            LKpi2Titulo.Text = "Ventas del mes";
            // 
            // LKpi2Valor
            // 
            LKpi2Valor.AutoEllipsis = true;
            LKpi2Valor.Font = new Font("Segoe UI Semibold", 20F);
            LKpi2Valor.ForeColor = Color.FromArgb(20, 83, 45);
            LKpi2Valor.Location = new Point(14, 32);
            LKpi2Valor.Name = "LKpi2Valor";
            LKpi2Valor.Size = new Size(240, 38);
            LKpi2Valor.TabIndex = 1;
            LKpi2Valor.Text = "0";
            // 
            // LKpi2Detalle
            // 
            LKpi2Detalle.Font = new Font("Segoe UI", 9F);
            LKpi2Detalle.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi2Detalle.Location = new Point(16, 72);
            LKpi2Detalle.Name = "LKpi2Detalle";
            LKpi2Detalle.Size = new Size(240, 18);
            LKpi2Detalle.TabIndex = 2;
            LKpi2Detalle.Text = "$ 0";
            // 
            // pKpi3
            // 
            pKpi3.BackColor = Color.FromArgb(249, 250, 251);
            pKpi3.Controls.Add(LKpi3Detalle);
            pKpi3.Controls.Add(LKpi3Valor);
            pKpi3.Controls.Add(LKpi3Titulo);
            pKpi3.Dock = DockStyle.Fill;
            pKpi3.Margin = new Padding(0, 0, 16, 0);
            pKpi3.Name = "pKpi3";
            pKpi3.TabIndex = 2;
            // 
            // LKpi3Titulo
            // 
            LKpi3Titulo.Font = new Font("Segoe UI", 9.5F);
            LKpi3Titulo.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi3Titulo.Location = new Point(16, 12);
            LKpi3Titulo.Name = "LKpi3Titulo";
            LKpi3Titulo.Size = new Size(240, 20);
            LKpi3Titulo.TabIndex = 0;
            LKpi3Titulo.Text = "Productos con stock bajo";
            // 
            // LKpi3Valor
            // 
            LKpi3Valor.AutoEllipsis = true;
            LKpi3Valor.Font = new Font("Segoe UI Semibold", 20F);
            LKpi3Valor.ForeColor = Color.FromArgb(220, 38, 38);
            LKpi3Valor.Location = new Point(14, 32);
            LKpi3Valor.Name = "LKpi3Valor";
            LKpi3Valor.Size = new Size(240, 38);
            LKpi3Valor.TabIndex = 1;
            LKpi3Valor.Text = "0";
            // 
            // LKpi3Detalle
            // 
            LKpi3Detalle.Font = new Font("Segoe UI", 9F);
            LKpi3Detalle.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi3Detalle.Location = new Point(16, 72);
            LKpi3Detalle.Name = "LKpi3Detalle";
            LKpi3Detalle.Size = new Size(240, 18);
            LKpi3Detalle.TabIndex = 2;
            LKpi3Detalle.Text = "Por agotarse";
            // 
            // pKpi4
            // 
            pKpi4.BackColor = Color.FromArgb(249, 250, 251);
            pKpi4.Controls.Add(LKpi4Detalle);
            pKpi4.Controls.Add(LKpi4Valor);
            pKpi4.Controls.Add(LKpi4Titulo);
            pKpi4.Dock = DockStyle.Fill;
            pKpi4.Margin = new Padding(0, 0, 16, 0);
            pKpi4.Name = "pKpi4";
            pKpi4.TabIndex = 3;
            // 
            // LKpi4Titulo
            // 
            LKpi4Titulo.Font = new Font("Segoe UI", 9.5F);
            LKpi4Titulo.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi4Titulo.Location = new Point(16, 12);
            LKpi4Titulo.Name = "LKpi4Titulo";
            LKpi4Titulo.Size = new Size(240, 20);
            LKpi4Titulo.TabIndex = 0;
            LKpi4Titulo.Text = "Vendedor del mes";
            // 
            // LKpi4Valor
            // 
            LKpi4Valor.AutoEllipsis = true;
            LKpi4Valor.Font = new Font("Segoe UI Semibold", 20F);
            LKpi4Valor.ForeColor = Color.FromArgb(20, 83, 45);
            LKpi4Valor.Location = new Point(14, 32);
            LKpi4Valor.Name = "LKpi4Valor";
            LKpi4Valor.Size = new Size(240, 38);
            LKpi4Valor.TabIndex = 1;
            LKpi4Valor.Text = "-";
            // 
            // LKpi4Detalle
            // 
            LKpi4Detalle.Font = new Font("Segoe UI", 9F);
            LKpi4Detalle.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi4Detalle.Location = new Point(16, 72);
            LKpi4Detalle.Name = "LKpi4Detalle";
            LKpi4Detalle.Size = new Size(240, 18);
            LKpi4Detalle.TabIndex = 2;
            LKpi4Detalle.Text = "Sin datos";
            // 
            // pKpi5 (productos agotados)
            // 
            pKpi5.BackColor = Color.FromArgb(249, 250, 251);
            pKpi5.Controls.Add(LKpi5Detalle);
            pKpi5.Controls.Add(LKpi5Valor);
            pKpi5.Controls.Add(LKpi5Titulo);
            pKpi5.Dock = DockStyle.Fill;
            pKpi5.Margin = new Padding(0);
            pKpi5.Name = "pKpi5";
            pKpi5.TabIndex = 12;
            // 
            // LKpi5Titulo
            // 
            LKpi5Titulo.Font = new Font("Segoe UI", 9.5F);
            LKpi5Titulo.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi5Titulo.Location = new Point(16, 12);
            LKpi5Titulo.Name = "LKpi5Titulo";
            LKpi5Titulo.Size = new Size(240, 20);
            LKpi5Titulo.TabIndex = 0;
            LKpi5Titulo.Text = "Productos agotados";
            // 
            // LKpi5Valor
            // 
            LKpi5Valor.AutoEllipsis = true;
            LKpi5Valor.Font = new Font("Segoe UI Semibold", 20F);
            LKpi5Valor.ForeColor = Color.FromArgb(220, 38, 38);
            LKpi5Valor.Location = new Point(14, 32);
            LKpi5Valor.Name = "LKpi5Valor";
            LKpi5Valor.Size = new Size(240, 38);
            LKpi5Valor.TabIndex = 1;
            LKpi5Valor.Text = "0";
            // 
            // LKpi5Detalle
            // 
            LKpi5Detalle.Font = new Font("Segoe UI", 9F);
            LKpi5Detalle.ForeColor = Color.FromArgb(107, 114, 128);
            LKpi5Detalle.Location = new Point(16, 72);
            LKpi5Detalle.Name = "LKpi5Detalle";
            LKpi5Detalle.Size = new Size(240, 18);
            LKpi5Detalle.TabIndex = 2;
            LKpi5Detalle.Text = "Sin stock";
            // 
            // LAccesos
            // 
            LAccesos.Dock = DockStyle.Fill;
            LAccesos.Font = new Font("Segoe UI Semibold", 12F);
            LAccesos.ForeColor = Color.FromArgb(20, 83, 45);
            LAccesos.Margin = new Padding(0, 0, 0, 6);
            LAccesos.Name = "LAccesos";
            LAccesos.TabIndex = 1;
            LAccesos.Text = "Accesos rápidos";
            LAccesos.TextAlign = ContentAlignment.BottomLeft;
            // 
            // BNuevaVenta
            // 
            BNuevaVenta.BackColor = Color.FromArgb(22, 163, 74);
            BNuevaVenta.Cursor = Cursors.Hand;
            BNuevaVenta.Dock = DockStyle.Fill;
            BNuevaVenta.FlatAppearance.BorderSize = 0;
            BNuevaVenta.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BNuevaVenta.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BNuevaVenta.FlatStyle = FlatStyle.Flat;
            BNuevaVenta.Font = new Font("Segoe UI Semibold", 10.5F);
            BNuevaVenta.ForeColor = Color.White;
            BNuevaVenta.Margin = new Padding(0, 4, 16, 4);
            BNuevaVenta.Name = "BNuevaVenta";
            BNuevaVenta.TabIndex = 2;
            BNuevaVenta.Text = "Nueva venta";
            BNuevaVenta.UseVisualStyleBackColor = false;
            // 
            // BAgregarProducto
            // 
            BAgregarProducto.BackColor = Color.FromArgb(229, 231, 235);
            BAgregarProducto.Cursor = Cursors.Hand;
            BAgregarProducto.Dock = DockStyle.Fill;
            BAgregarProducto.FlatAppearance.BorderSize = 0;
            BAgregarProducto.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BAgregarProducto.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BAgregarProducto.FlatStyle = FlatStyle.Flat;
            BAgregarProducto.Font = new Font("Segoe UI Semibold", 10.5F);
            BAgregarProducto.ForeColor = Color.FromArgb(31, 41, 55);
            BAgregarProducto.Margin = new Padding(0, 4, 16, 4);
            BAgregarProducto.Name = "BAgregarProducto";
            BAgregarProducto.TabIndex = 3;
            BAgregarProducto.Text = "Agregar producto";
            BAgregarProducto.UseVisualStyleBackColor = false;
            // 
            // BVerReportes
            // 
            BVerReportes.BackColor = Color.FromArgb(229, 231, 235);
            BVerReportes.Cursor = Cursors.Hand;
            BVerReportes.Dock = DockStyle.Fill;
            BVerReportes.FlatAppearance.BorderSize = 0;
            BVerReportes.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BVerReportes.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BVerReportes.FlatStyle = FlatStyle.Flat;
            BVerReportes.Font = new Font("Segoe UI Semibold", 10.5F);
            BVerReportes.ForeColor = Color.FromArgb(31, 41, 55);
            BVerReportes.Margin = new Padding(0, 4, 16, 4);
            BVerReportes.Name = "BVerReportes";
            BVerReportes.TabIndex = 4;
            BVerReportes.Text = "Ver reportes";
            BVerReportes.UseVisualStyleBackColor = false;
            // 
            // BUsuarios
            // 
            BUsuarios.BackColor = Color.FromArgb(229, 231, 235);
            BUsuarios.Cursor = Cursors.Hand;
            BUsuarios.Dock = DockStyle.Fill;
            BUsuarios.FlatAppearance.BorderSize = 0;
            BUsuarios.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BUsuarios.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BUsuarios.FlatStyle = FlatStyle.Flat;
            BUsuarios.Font = new Font("Segoe UI Semibold", 10.5F);
            BUsuarios.ForeColor = Color.FromArgb(31, 41, 55);
            BUsuarios.Margin = new Padding(0, 4, 16, 4);
            BUsuarios.Name = "BUsuarios";
            BUsuarios.TabIndex = 5;
            BUsuarios.Text = "Gestionar usuarios";
            BUsuarios.UseVisualStyleBackColor = false;
            // 
            // LUltimasVentas
            // 
            LUltimasVentas.Dock = DockStyle.Fill;
            LUltimasVentas.Font = new Font("Segoe UI Semibold", 12F);
            LUltimasVentas.ForeColor = Color.FromArgb(20, 83, 45);
            LUltimasVentas.Margin = new Padding(0, 0, 0, 6);
            LUltimasVentas.Name = "LUltimasVentas";
            LUltimasVentas.TabIndex = 6;
            LUltimasVentas.Text = "Últimas ventas";
            LUltimasVentas.TextAlign = ContentAlignment.BottomLeft;
            // 
            // LStockBajo
            // 
            LStockBajo.Dock = DockStyle.Fill;
            LStockBajo.Font = new Font("Segoe UI Semibold", 12F);
            LStockBajo.ForeColor = Color.FromArgb(20, 83, 45);
            LStockBajo.Margin = new Padding(0, 0, 0, 6);
            LStockBajo.Name = "LStockBajo";
            LStockBajo.TabIndex = 7;
            LStockBajo.Text = "Stock bajo y agotados";
            LStockBajo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dgvUltimasVentas
            // 
            dgvUltimasVentas.AllowUserToAddRows = false;
            dgvUltimasVentas.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvUltimasVentas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvUltimasVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUltimasVentas.BackgroundColor = Color.White;
            dgvUltimasVentas.BorderStyle = BorderStyle.None;
            dgvUltimasVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUltimasVentas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvUltimasVentas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvUltimasVentas.ColumnHeadersHeight = 36;
            dgvUltimasVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvUltimasVentas.DefaultCellStyle = dataGridViewCellStyle3;
            dgvUltimasVentas.Dock = DockStyle.Fill;
            dgvUltimasVentas.EnableHeadersVisualStyles = false;
            dgvUltimasVentas.GridColor = Color.FromArgb(229, 231, 235);
            dgvUltimasVentas.Margin = new Padding(0, 0, 16, 0);
            dgvUltimasVentas.Name = "dgvUltimasVentas";
            dgvUltimasVentas.ReadOnly = true;
            dgvUltimasVentas.RowHeadersVisible = false;
            dgvUltimasVentas.RowTemplate.Height = 32;
            dgvUltimasVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUltimasVentas.TabIndex = 8;
            // 
            // dgvStockBajo
            // 
            dgvStockBajo.AllowUserToAddRows = false;
            dgvStockBajo.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvStockBajo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvStockBajo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockBajo.BackgroundColor = Color.White;
            dgvStockBajo.BorderStyle = BorderStyle.None;
            dgvStockBajo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStockBajo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle5.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvStockBajo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvStockBajo.ColumnHeadersHeight = 36;
            dgvStockBajo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle6.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvStockBajo.DefaultCellStyle = dataGridViewCellStyle6;
            dgvStockBajo.Dock = DockStyle.Fill;
            dgvStockBajo.EnableHeadersVisualStyles = false;
            dgvStockBajo.GridColor = Color.FromArgb(229, 231, 235);
            dgvStockBajo.Margin = new Padding(0);
            dgvStockBajo.Name = "dgvStockBajo";
            dgvStockBajo.ReadOnly = true;
            dgvStockBajo.RowHeadersVisible = false;
            dgvStockBajo.RowTemplate.Height = 32;
            dgvStockBajo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockBajo.TabIndex = 9;
            // 
            // LGrafico
            // 
            LGrafico.Dock = DockStyle.Fill;
            LGrafico.Font = new Font("Segoe UI Semibold", 12F);
            LGrafico.ForeColor = Color.FromArgb(20, 83, 45);
            LGrafico.Margin = new Padding(0, 0, 0, 6);
            LGrafico.Name = "LGrafico";
            LGrafico.TabIndex = 10;
            LGrafico.Text = "Ventas de los últimos 7 días";
            LGrafico.TextAlign = ContentAlignment.BottomLeft;
            // 
            // CHVentas7Dias
            // 
            CHVentas7Dias.BackColor = Color.White;
            CHVentas7Dias.BorderlineColor = Color.Transparent;
            chartArea1.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisX.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea1.AxisX.LineColor = Color.FromArgb(209, 213, 219);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisY.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea1.AxisY.LineColor = Color.FromArgb(209, 213, 219);
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
            chartArea1.Name = "ChartArea1";
            CHVentas7Dias.ChartAreas.Add(chartArea1);
            CHVentas7Dias.Dock = DockStyle.Fill;
            CHVentas7Dias.Margin = new Padding(0);
            CHVentas7Dias.Name = "CHVentas7Dias";
            CHVentas7Dias.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.ChartArea = "ChartArea1";
            series1.Color = Color.FromArgb(22, 163, 74);
            series1.Name = "Series1";
            CHVentas7Dias.Series.Add(series1);
            CHVentas7Dias.TabIndex = 11;
            CHVentas7Dias.Text = "chart1";
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1240, 810);
            Controls.Add(panelCard);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 700);
            Name = "Home";
            Padding = new Padding(20);
            Text = "Inicio";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelCard.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            pKpi1.ResumeLayout(false);
            pKpi2.ResumeLayout(false);
            pKpi3.ResumeLayout(false);
            pKpi4.ResumeLayout(false);
            pKpi5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUltimasVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStockBajo).EndInit();
            ((System.ComponentModel.ISupportInitialize)CHVentas7Dias).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label LBienvenida;
        private Panel panelCard;
        private TableLayoutPanel tlpRoot;
        private Panel pKpi1;
        private Label LKpi1Titulo;
        private Label LKpi1Valor;
        private Label LKpi1Detalle;
        private Panel pKpi2;
        private Label LKpi2Titulo;
        private Label LKpi2Valor;
        private Label LKpi2Detalle;
        private Panel pKpi3;
        private Label LKpi3Titulo;
        private Label LKpi3Valor;
        private Label LKpi3Detalle;
        private Panel pKpi4;
        private Label LKpi4Titulo;
        private Label LKpi4Valor;
        private Label LKpi4Detalle;
        private Panel pKpi5;
        private Label LKpi5Titulo;
        private Label LKpi5Valor;
        private Label LKpi5Detalle;
        private Label LAccesos;
        private Button BNuevaVenta;
        private Button BAgregarProducto;
        private Button BVerReportes;
        private Button BUsuarios;
        private Label LUltimasVentas;
        private Label LStockBajo;
        private DataGridView dgvUltimasVentas;
        private DataGridView dgvStockBajo;
        private Label LGrafico;
        private System.Windows.Forms.DataVisualization.Charting.Chart CHVentas7Dias;
    }
}