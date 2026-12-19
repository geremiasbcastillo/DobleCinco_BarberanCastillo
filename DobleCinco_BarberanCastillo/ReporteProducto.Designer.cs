namespace DobleCinco_BarberanCastillo
{
    partial class ReporteProducto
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            LVentas = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            BLimpiar = new Button();
            BBuscar = new Button();
            label2 = new Label();
            label1 = new Label();
            DTPHasta = new DateTimePicker();
            DTPDesde = new DateTimePicker();
            LFiltro = new Label();
            groupBox1 = new GroupBox();
            RBMonto = new RadioButton();
            RBCantidad = new RadioButton();
            CHProductosPorMonto = new System.Windows.Forms.DataVisualization.Charting.Chart();
            CHProductosPorCantidad = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CHProductosPorMonto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CHProductosPorCantidad).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(20, 83, 45);
            panel1.Controls.Add(LVentas);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(1200, 66);
            panel1.TabIndex = 1;
            // 
            // LVentas
            // 
            LVentas.AutoSize = true;
            LVentas.Font = new Font("Segoe UI Semibold", 18F);
            LVentas.ForeColor = Color.White;
            LVentas.Location = new Point(22, 14);
            LVentas.Name = "LVentas";
            LVentas.Size = new Size(385, 46);
            LVentas.TabIndex = 2;
            LVentas.Text = "Productos más vendidos";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(groupBox1);
            panel2.Controls.Add(CHProductosPorMonto);
            panel2.Controls.Add(CHProductosPorCantidad);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(20, 86);
            panel2.Name = "panel2";
            panel2.Size = new Size(1200, 704);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(249, 250, 251);
            panel3.Controls.Add(BLimpiar);
            panel3.Controls.Add(BBuscar);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(DTPHasta);
            panel3.Controls.Add(DTPDesde);
            panel3.Controls.Add(LFiltro);
            panel3.Location = new Point(24, 20);
            panel3.Name = "panel3";
            panel3.Size = new Size(720, 112);
            panel3.TabIndex = 0;
            // 
            // LFiltro
            // 
            LFiltro.AutoSize = true;
            LFiltro.Font = new Font("Segoe UI Semibold", 12F);
            LFiltro.ForeColor = Color.FromArgb(20, 83, 45);
            LFiltro.Location = new Point(16, 12);
            LFiltro.Name = "LFiltro";
            LFiltro.Size = new Size(123, 21);
            LFiltro.TabIndex = 0;
            LFiltro.Text = "Filtrar por fecha";
            LFiltro.Click += LFiltro_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(107, 114, 128);
            label1.Location = new Point(16, 50);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 3;
            label1.Text = "Desde";
            // 
            // DTPDesde
            // 
            DTPDesde.CalendarMonthBackground = Color.White;
            DTPDesde.Font = new Font("Segoe UI", 11F);
            DTPDesde.Format = DateTimePickerFormat.Short;
            DTPDesde.Location = new Point(18, 72);
            DTPDesde.Name = "DTPDesde";
            DTPDesde.Size = new Size(180, 27);
            DTPDesde.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(226, 50);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 4;
            label2.Text = "Hasta";
            // 
            // DTPHasta
            // 
            DTPHasta.CalendarMonthBackground = Color.White;
            DTPHasta.Font = new Font("Segoe UI", 11F);
            DTPHasta.Format = DateTimePickerFormat.Short;
            DTPHasta.Location = new Point(228, 72);
            DTPHasta.Name = "DTPHasta";
            DTPHasta.Size = new Size(180, 27);
            DTPHasta.TabIndex = 1;
            // 
            // BBuscar
            // 
            BBuscar.BackColor = Color.FromArgb(22, 163, 74);
            BBuscar.Cursor = Cursors.Hand;
            BBuscar.FlatAppearance.BorderSize = 0;
            BBuscar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BBuscar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BBuscar.FlatStyle = FlatStyle.Flat;
            BBuscar.Font = new Font("Segoe UI Semibold", 10F);
            BBuscar.ForeColor = Color.White;
            BBuscar.Location = new Point(430, 70);
            BBuscar.Name = "BBuscar";
            BBuscar.Size = new Size(120, 32);
            BBuscar.TabIndex = 2;
            BBuscar.Text = "Buscar";
            BBuscar.UseVisualStyleBackColor = false;
            BBuscar.Click += BBuscar_Click;
            // 
            // BLimpiar
            // 
            BLimpiar.BackColor = Color.FromArgb(229, 231, 235);
            BLimpiar.Cursor = Cursors.Hand;
            BLimpiar.FlatAppearance.BorderSize = 0;
            BLimpiar.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BLimpiar.FlatStyle = FlatStyle.Flat;
            BLimpiar.Font = new Font("Segoe UI Semibold", 10F);
            BLimpiar.ForeColor = Color.FromArgb(31, 41, 55);
            BLimpiar.Location = new Point(560, 70);
            BLimpiar.Name = "BLimpiar";
            BLimpiar.Size = new Size(140, 32);
            BLimpiar.TabIndex = 3;
            BLimpiar.Text = "Limpiar filtros";
            BLimpiar.UseVisualStyleBackColor = false;
            BLimpiar.Click += BLimpiar_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(249, 250, 251);
            groupBox1.Controls.Add(RBMonto);
            groupBox1.Controls.Add(RBCantidad);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.5F);
            groupBox1.ForeColor = Color.FromArgb(20, 83, 45);
            groupBox1.Location = new Point(764, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(260, 112);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ver gráfico por";
            // 
            // RBCantidad
            // 
            RBCantidad.AutoSize = true;
            RBCantidad.Cursor = Cursors.Hand;
            RBCantidad.Font = new Font("Segoe UI", 10.5F);
            RBCantidad.ForeColor = Color.FromArgb(31, 41, 55);
            RBCantidad.Location = new Point(16, 40);
            RBCantidad.Name = "RBCantidad";
            RBCantidad.Size = new Size(133, 25);
            RBCantidad.TabIndex = 0;
            RBCantidad.TabStop = true;
            RBCantidad.Text = "Por cantidad";
            RBCantidad.UseVisualStyleBackColor = true;
            RBCantidad.CheckedChanged += RBCantidad_CheckedChanged;
            // 
            // RBMonto
            // 
            RBMonto.AutoSize = true;
            RBMonto.Cursor = Cursors.Hand;
            RBMonto.Font = new Font("Segoe UI", 10.5F);
            RBMonto.ForeColor = Color.FromArgb(31, 41, 55);
            RBMonto.Location = new Point(16, 72);
            RBMonto.Name = "RBMonto";
            RBMonto.Size = new Size(119, 25);
            RBMonto.TabIndex = 1;
            RBMonto.TabStop = true;
            RBMonto.Text = "Por monto";
            RBMonto.UseVisualStyleBackColor = true;
            RBMonto.CheckedChanged += RBMonto_CheckedChanged;
            // 
            // CHProductosPorMonto
            // 
            CHProductosPorMonto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CHProductosPorMonto.BackColor = Color.White;
            CHProductosPorMonto.BorderlineColor = Color.Transparent;
            chartArea1.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisX.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea1.AxisX.LineColor = Color.FromArgb(209, 213, 219);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisY.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea1.AxisY.LineColor = Color.FromArgb(209, 213, 219);
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
            chartArea1.Name = "ChartArea1";
            CHProductosPorMonto.ChartAreas.Add(chartArea1);
            legend1.Font = new Font("Segoe UI", 9F);
            legend1.ForeColor = Color.FromArgb(75, 85, 99);
            legend1.Name = "Legend1";
            CHProductosPorMonto.Legends.Add(legend1);
            CHProductosPorMonto.Location = new Point(24, 152);
            CHProductosPorMonto.Name = "CHProductosPorMonto";
            CHProductosPorMonto.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.ChartArea = "ChartArea1";
            series1.Color = Color.FromArgb(22, 163, 74);
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            CHProductosPorMonto.Series.Add(series1);
            CHProductosPorMonto.Size = new Size(1152, 528);
            CHProductosPorMonto.TabIndex = 3;
            CHProductosPorMonto.Text = "chart1";
            CHProductosPorMonto.Click += CHProductosPorMonto_Click;
            // 
            // CHProductosPorCantidad
            // 
            CHProductosPorCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CHProductosPorCantidad.BackColor = Color.White;
            CHProductosPorCantidad.BorderlineColor = Color.Transparent;
            chartArea2.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea2.AxisX.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea2.AxisX.LineColor = Color.FromArgb(209, 213, 219);
            chartArea2.AxisX.MajorGrid.Enabled = false;
            chartArea2.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea2.AxisY.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea2.AxisY.LineColor = Color.FromArgb(209, 213, 219);
            chartArea2.AxisY.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
            chartArea2.Name = "ChartArea1";
            CHProductosPorCantidad.ChartAreas.Add(chartArea2);
            legend2.Font = new Font("Segoe UI", 9F);
            legend2.ForeColor = Color.FromArgb(75, 85, 99);
            legend2.Name = "Legend1";
            CHProductosPorCantidad.Legends.Add(legend2);
            CHProductosPorCantidad.Location = new Point(24, 152);
            CHProductosPorCantidad.Name = "CHProductosPorCantidad";
            CHProductosPorCantidad.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series2.ChartArea = "ChartArea1";
            series2.Color = Color.FromArgb(22, 163, 74);
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            CHProductosPorCantidad.Series.Add(series2);
            CHProductosPorCantidad.Size = new Size(1152, 528);
            CHProductosPorCantidad.TabIndex = 2;
            CHProductosPorCantidad.Text = "chart1";
            // 
            // ReporteProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1240, 810);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 640);
            Name = "ReporteProducto";
            Padding = new Padding(20);
            Text = "Productos más vendidos";
            Load += ReporteProducto_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CHProductosPorMonto).EndInit();
            ((System.ComponentModel.ISupportInitialize)CHProductosPorCantidad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label LVentas;
        private Panel panel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart CHProductosPorCantidad;
        private System.Windows.Forms.DataVisualization.Charting.Chart CHProductosPorMonto;
        private GroupBox groupBox1;
        private RadioButton RBMonto;
        private RadioButton RBCantidad;
        private Panel panel3;
        private DateTimePicker DTPDesde;
        private Label LFiltro;
        private Label label1;
        private DateTimePicker DTPHasta;
        private Button BBuscar;
        private Label label2;
        private Button BLimpiar;
    }
}