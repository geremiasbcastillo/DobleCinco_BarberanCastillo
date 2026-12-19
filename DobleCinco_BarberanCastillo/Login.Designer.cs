namespace DobleCinco_BarberanCastillo
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel3 = new Panel();
            label3 = new Label();
            panel2 = new Panel();
            BInicio = new Button();
            TBContraseña = new TextBox();
            label2 = new Label();
            TBDni = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1 (contenedor, ocupa toda la ventana)
            // 
            panel1.BackColor = Color.FromArgb(237, 247, 240);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(560, 520);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // panel3 (encabezado)
            // 
            panel3.BackColor = Color.FromArgb(22, 101, 52);
            panel3.Controls.Add(label3);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(560, 70);
            panel3.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(24, 12);
            label3.Name = "label3";
            label3.Size = new Size(190, 37);
            label3.TabIndex = 0;
            label3.Text = "Iniciar Sesión";
            // 
            // panel2 (tarjeta centrada)
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(BInicio);
            panel2.Controls.Add(TBContraseña);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(TBDni);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(40, 110);
            panel2.Name = "panel2";
            panel2.Size = new Size(480, 360);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(22, 101, 52);
            label1.Location = new Point(40, 36);
            label1.Name = "label1";
            label1.Size = new Size(34, 20);
            label1.TabIndex = 0;
            label1.Text = "DNI";
            // 
            // TBDni
            // 
            TBDni.BackColor = Color.White;
            TBDni.BorderStyle = BorderStyle.FixedSingle;
            TBDni.Font = new Font("Segoe UI", 13F);
            TBDni.ForeColor = Color.FromArgb(31, 41, 55);
            TBDni.Location = new Point(40, 64);
            TBDni.Name = "TBDni";
            TBDni.Size = new Size(398, 31);
            TBDni.TabIndex = 0;
            TBDni.KeyPress += TBDni_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(22, 101, 52);
            label2.Location = new Point(40, 126);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 2;
            label2.Text = "Contraseña";
            // 
            // TBContraseña
            // 
            TBContraseña.BackColor = Color.White;
            TBContraseña.BorderStyle = BorderStyle.FixedSingle;
            TBContraseña.Font = new Font("Segoe UI", 13F);
            TBContraseña.ForeColor = Color.FromArgb(31, 41, 55);
            TBContraseña.Location = new Point(40, 154);
            TBContraseña.Name = "TBContraseña";
            TBContraseña.Size = new Size(398, 31);
            TBContraseña.TabIndex = 1;
            TBContraseña.UseSystemPasswordChar = true;
            // 
            // BInicio
            // 
            BInicio.BackColor = Color.FromArgb(22, 101, 52);
            BInicio.Cursor = Cursors.Hand;
            BInicio.FlatAppearance.BorderSize = 0;
            BInicio.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 83, 45);
            BInicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BInicio.FlatStyle = FlatStyle.Flat;
            BInicio.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BInicio.ForeColor = Color.White;
            BInicio.Location = new Point(40, 240);
            BInicio.Name = "BInicio";
            BInicio.Size = new Size(398, 52);
            BInicio.TabIndex = 2;
            BInicio.Text = "Iniciar";
            BInicio.UseVisualStyleBackColor = false;
            BInicio.Click += BInicio_Click;
            // 
            // Login
            // 
            AcceptButton = BInicio;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 247, 240);
            ClientSize = new Size(560, 520);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(480, 480);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Panel panel3;
        private Label label3;
        private Button BInicio;
        private TextBox TBContraseña;
        private Label label2;
        private TextBox TBDni;
    }
}