namespace DobleCinco_BarberanCastillo
{
    partial class ReporteVenta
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            LVentas = new Label();
            panel2 = new Panel();
            dgvVentas = new DataGridView();
            label4 = new Label();
            panel3 = new Panel();
            BGenerar = new Button();
            button1 = new Button();
            DTFechaHasta = new DateTimePicker();
            DTFechaDesde = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            bindingSource1 = new BindingSource(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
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
            panel1.TabIndex = 0;
            // 
            // LVentas
            // 
            LVentas.AutoSize = true;
            LVentas.Font = new Font("Segoe UI Semibold", 18F);
            LVentas.ForeColor = Color.White;
            LVentas.Location = new Point(22, 14);
            LVentas.Name = "LVentas";
            LVentas.Size = new Size(294, 46);
            LVentas.TabIndex = 2;
            LVentas.Text = "Reporte de Ventas";
            LVentas.Click += LVentas_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dgvVentas);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(20, 86);
            panel2.Name = "panel2";
            panel2.Size = new Size(1200, 704);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(249, 250, 251);
            panel3.Controls.Add(BGenerar);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(DTFechaHasta);
            panel3.Controls.Add(DTFechaDesde);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(24, 20);
            panel3.Name = "panel3";
            panel3.Size = new Size(640, 112);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 12F);
            label1.ForeColor = Color.FromArgb(20, 83, 45);
            label1.Location = new Point(16, 12);
            label1.Name = "label1";
            label1.Size = new Size(119, 25);
            label1.TabIndex = 0;
            label1.Text = "Filtrar por fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(16, 50);
            label2.Name = "label2";
            label2.Size = new Size(144, 25);
            label2.TabIndex = 1;
            label2.Text = "Desde";
            // 
            // DTFechaDesde
            // 
            DTFechaDesde.CalendarMonthBackground = Color.White;
            DTFechaDesde.Font = new Font("Segoe UI", 11F);
            DTFechaDesde.Format = DateTimePickerFormat.Short;
            DTFechaDesde.Location = new Point(18, 72);
            DTFechaDesde.Name = "DTFechaDesde";
            DTFechaDesde.Size = new Size(180, 27);
            DTFechaDesde.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(226, 50);
            label3.Name = "label3";
            label3.Size = new Size(68, 25);
            label3.TabIndex = 2;
            label3.Text = "Hasta";
            // 
            // DTFechaHasta
            // 
            DTFechaHasta.CalendarMonthBackground = Color.White;
            DTFechaHasta.Font = new Font("Segoe UI", 11F);
            DTFechaHasta.Format = DateTimePickerFormat.Short;
            DTFechaHasta.Location = new Point(228, 72);
            DTFechaHasta.Name = "DTFechaHasta";
            DTFechaHasta.Size = new Size(180, 27);
            DTFechaHasta.TabIndex = 1;
            // 
            // BGenerar
            // 
            BGenerar.BackColor = Color.FromArgb(22, 163, 74);
            BGenerar.Cursor = Cursors.Hand;
            BGenerar.FlatAppearance.BorderSize = 0;
            BGenerar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BGenerar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BGenerar.FlatStyle = FlatStyle.Flat;
            BGenerar.Font = new Font("Segoe UI Semibold", 10F);
            BGenerar.ForeColor = Color.White;
            BGenerar.Location = new Point(440, 70);
            BGenerar.Name = "BGenerar";
            BGenerar.Size = new Size(140, 32);
            BGenerar.TabIndex = 2;
            BGenerar.Text = "Generar";
            BGenerar.UseVisualStyleBackColor = false;
            BGenerar.Click += BGenerar_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(22, 163, 74);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(564, 9);
            button1.Name = "button1";
            button1.Size = new Size(98, 34);
            button1.TabIndex = 3;
            button1.Text = "Generar";
            button1.UseVisualStyleBackColor = false;
            button1.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F);
            label4.ForeColor = Color.FromArgb(20, 83, 45);
            label4.Location = new Point(22, 152);
            label4.Name = "label4";
            label4.Size = new Size(163, 28);
            label4.TabIndex = 1;
            label4.Text = "Listado de ventas";
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvVentas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVentas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvVentas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvVentas.ColumnHeadersHeight = 38;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvVentas.DefaultCellStyle = dataGridViewCellStyle3;
            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.GridColor = Color.FromArgb(229, 231, 235);
            dgvVentas.Location = new Point(24, 188);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.RowTemplate.Height = 34;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(1152, 492);
            dgvVentas.TabIndex = 3;
            // 
            // bindingSource1
            // 
            bindingSource1.CurrentChanged += bindingSource1_CurrentChanged;
            // 
            // ReporteVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1240, 810);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 640);
            Name = "ReporteVenta";
            Padding = new Padding(20);
            Text = "Reporte de Ventas";
            Load += ReporteVenta_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label LVentas;
        private Panel panel2;
        private Panel panel3;
        private Label label2;
        private Label label1;
        private Button button1;
        private DateTimePicker DTFechaHasta;
        private DateTimePicker DTFechaDesde;
        private Label label3;
        private BindingSource bindingSource1;
        private Label label4;
        private DataGridView dgvVentas;
        private Button BGenerar;
    }
}