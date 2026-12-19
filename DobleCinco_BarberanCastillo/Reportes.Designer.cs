namespace DobleCinco_BarberanCastillo
{
    partial class Reportes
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
            panel1 = new Panel();
            LVentas = new Label();
            panel2 = new Panel();
            panel4 = new Panel();
            BProductos = new Button();
            button2 = new Button();
            BVendedores = new Button();
            label4 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(20, 83, 45);
            panel1.Controls.Add(LVentas);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(1559, 66);
            panel1.TabIndex = 0;
            // 
            // LVentas
            // 
            LVentas.AutoSize = true;
            LVentas.Font = new Font("Segoe UI Semibold", 18F);
            LVentas.ForeColor = Color.White;
            LVentas.Location = new Point(22, 14);
            LVentas.Name = "LVentas";
            LVentas.Size = new Size(153, 46);
            LVentas.TabIndex = 3;
            LVentas.Text = "Reportes";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel4);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(20, 86);
            panel2.Name = "panel2";
            panel2.Size = new Size(1559, 777);
            panel2.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.None;
            panel4.BackColor = Color.FromArgb(249, 250, 251);
            panel4.Controls.Add(BProductos);
            panel4.Controls.Add(button2);
            panel4.Controls.Add(BVendedores);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(349, 220);
            panel4.Name = "panel4";
            panel4.Size = new Size(860, 210);
            panel4.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = false;
            label4.Font = new Font("Segoe UI Semibold", 16F);
            label4.ForeColor = Color.FromArgb(20, 83, 45);
            label4.Location = new Point(0, 28);
            label4.Name = "label4";
            label4.Size = new Size(860, 40);
            label4.TabIndex = 2;
            label4.Text = "Generar reporte por:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(22, 163, 74);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(30, 105);
            button2.Name = "button2";
            button2.Size = new Size(240, 56);
            button2.TabIndex = 0;
            button2.Text = "Ventas";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // BVendedores
            // 
            BVendedores.BackColor = Color.FromArgb(22, 163, 74);
            BVendedores.Cursor = Cursors.Hand;
            BVendedores.FlatAppearance.BorderSize = 0;
            BVendedores.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BVendedores.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BVendedores.FlatStyle = FlatStyle.Flat;
            BVendedores.Font = new Font("Segoe UI Semibold", 11F);
            BVendedores.ForeColor = Color.White;
            BVendedores.Location = new Point(310, 105);
            BVendedores.Name = "BVendedores";
            BVendedores.Size = new Size(240, 56);
            BVendedores.TabIndex = 1;
            BVendedores.Text = "Vendedores con más ventas";
            BVendedores.UseVisualStyleBackColor = false;
            BVendedores.Click += BVendedores_Click;
            // 
            // BProductos
            // 
            BProductos.BackColor = Color.FromArgb(22, 163, 74);
            BProductos.Cursor = Cursors.Hand;
            BProductos.FlatAppearance.BorderSize = 0;
            BProductos.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BProductos.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BProductos.FlatStyle = FlatStyle.Flat;
            BProductos.Font = new Font("Segoe UI Semibold", 11F);
            BProductos.ForeColor = Color.White;
            BProductos.Location = new Point(590, 105);
            BProductos.Name = "BProductos";
            BProductos.Size = new Size(240, 56);
            BProductos.TabIndex = 2;
            BProductos.Text = "Productos más vendidos";
            BProductos.UseVisualStyleBackColor = false;
            BProductos.Click += BProductos_Click;
            // 
            // Reportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1599, 883);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            Name = "Reportes";
            Padding = new Padding(20);
            Text = "Reportes";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label LVentas;
        private Panel panel4;
        private Button button2;
        private Button BVendedores;
        private Label label4;
        private Button BProductos;
    }
}
