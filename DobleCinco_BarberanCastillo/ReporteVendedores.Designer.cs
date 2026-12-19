namespace DobleCinco_BarberanCastillo
{
    partial class ReporteVendedores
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
            panel1 = new Panel();
            LVentas = new Label();
            panel3 = new Panel();
            label1 = new Label();
            panelCard = new Panel();
            CHVendedores = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel2 = new Panel();
            BLimpiar = new Button();
            BBuscar = new Button();
            label2 = new Label();
            label3 = new Label();
            DTPHasta = new DateTimePicker();
            DTPDesde = new DateTimePicker();
            LFiltro = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CHVendedores).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1 (panel antiguo fuera de pantalla, oculto)
            // 
            panel1.BackColor = Color.FromArgb(20, 83, 45);
            panel1.Controls.Add(LVentas);
            panel1.Location = new Point(-301, -143);
            panel1.Name = "panel1";
            panel1.Size = new Size(1602, 85);
            panel1.TabIndex = 2;
            panel1.Visible = false;
            // 
            // LVentas
            // 
            LVentas.AutoSize = true;
            LVentas.Font = new Font("Segoe UI Semibold", 18F);
            LVentas.ForeColor = Color.White;
            LVentas.Location = new Point(32, 19);
            LVentas.Name = "LVentas";
            LVentas.Size = new Size(153, 46);
            LVentas.TabIndex = 3;
            LVentas.Text = "Reportes";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(20, 83, 45);
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(20, 20);
            panel3.Name = "panel3";
            panel3.Size = new Size(1200, 66);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(22, 14);
            label1.Name = "label1";
            label1.Size = new Size(398, 46);
            label1.TabIndex = 4;
            label1.Text = "Reportes por vendedores";
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(CHVendedores);
            panelCard.Controls.Add(panel2);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 86);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1200, 704);
            panelCard.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(249, 250, 251);
            panel2.Controls.Add(BLimpiar);
            panel2.Controls.Add(BBuscar);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(DTPHasta);
            panel2.Controls.Add(DTPDesde);
            panel2.Controls.Add(LFiltro);
            panel2.Location = new Point(24, 20);
            panel2.Name = "panel2";
            panel2.Size = new Size(720, 112);
            panel2.TabIndex = 0;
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
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(16, 50);
            label3.Name = "label3";
            label3.Size = new Size(51, 20);
            label3.TabIndex = 3;
            label3.Text = "Desde";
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
            // CHVendedores
            // 
            CHVendedores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CHVendedores.BackColor = Color.White;
            CHVendedores.BorderlineColor = Color.Transparent;
            chartArea1.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisX.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea1.AxisX.LineColor = Color.FromArgb(209, 213, 219);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisY.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
            chartArea1.AxisY.LineColor = Color.FromArgb(209, 213, 219);
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
            chartArea1.Name = "ChartArea1";
            CHVendedores.ChartAreas.Add(chartArea1);
            legend1.Font = new Font("Segoe UI", 9F);
            legend1.ForeColor = Color.FromArgb(75, 85, 99);
            legend1.Name = "Legend1";
            CHVendedores.Legends.Add(legend1);
            CHVendedores.Location = new Point(24, 152);
            CHVendedores.Name = "CHVendedores";
            CHVendedores.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.ChartArea = "ChartArea1";
            series1.Color = Color.FromArgb(22, 163, 74);
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            CHVendedores.Series.Add(series1);
            CHVendedores.Size = new Size(1152, 528);
            CHVendedores.TabIndex = 3;
            CHVendedores.Text = "chart1";
            // 
            // ReporteVendedores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1240, 810);
            Controls.Add(panelCard);
            Controls.Add(panel3);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 640);
            Name = "ReporteVendedores";
            Padding = new Padding(20);
            Text = "Reporte por vendedores";
            Load += ReporteVendedores_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panelCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CHVendedores).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label LVentas;
        private Panel panel3;
        private Label label1;
        private Panel panelCard;
        private System.Windows.Forms.DataVisualization.Charting.Chart CHVendedores;
        private Panel panel2;
        private Button BLimpiar;
        private Button BBuscar;
        private Label label2;
        private Label label3;
        private DateTimePicker DTPHasta;
        private DateTimePicker DTPDesde;
        private Label LFiltro;
    }
}