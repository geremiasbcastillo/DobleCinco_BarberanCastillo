namespace DobleCinco_BarberanCastillo
{
    partial class Login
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
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(520, 480);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(20, 83, 45);
            panel3.Controls.Add(label3);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(520, 66);
            panel3.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 18F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(22, 14);
            label3.Name = "label3";
            label3.Size = new Size(126, 28);
            label3.TabIndex = 0;
            label3.Text = "Iniciar Sesión";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BackColor = Color.FromArgb(249, 250, 251);
            panel2.Controls.Add(BInicio);
            panel2.Controls.Add(TBContraseña);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(TBDni);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(80, 138);
            panel2.Name = "panel2";
            panel2.Size = new Size(360, 270);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(107, 114, 128);
            label1.Location = new Point(30, 28);
            label1.Name = "label1";
            label1.Size = new Size(33, 19);
            label1.TabIndex = 0;
            label1.Text = "DNI";
            // 
            // TBDni
            // 
            TBDni.BackColor = Color.White;
            TBDni.BorderStyle = BorderStyle.FixedSingle;
            TBDni.Font = new Font("Segoe UI", 11F);
            TBDni.ForeColor = Color.FromArgb(31, 41, 55);
            TBDni.Location = new Point(32, 50);
            TBDni.Name = "TBDni";
            TBDni.Size = new Size(296, 27);
            TBDni.TabIndex = 0;
            TBDni.KeyPress += TBDni_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(30, 100);
            label2.Name = "label2";
            label2.Size = new Size(78, 19);
            label2.TabIndex = 2;
            label2.Text = "Contraseña";
            // 
            // TBContraseña
            // 
            TBContraseña.BackColor = Color.White;
            TBContraseña.BorderStyle = BorderStyle.FixedSingle;
            TBContraseña.Font = new Font("Segoe UI", 11F);
            TBContraseña.ForeColor = Color.FromArgb(31, 41, 55);
            TBContraseña.Location = new Point(32, 122);
            TBContraseña.Name = "TBContraseña";
            TBContraseña.Size = new Size(296, 27);
            TBContraseña.TabIndex = 1;
            TBContraseña.UseSystemPasswordChar = true;
            // 
            // BInicio
            // 
            BInicio.BackColor = Color.FromArgb(22, 163, 74);
            BInicio.Cursor = Cursors.Hand;
            BInicio.FlatAppearance.BorderSize = 0;
            BInicio.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BInicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BInicio.FlatStyle = FlatStyle.Flat;
            BInicio.Font = new Font("Segoe UI Semibold", 11F);
            BInicio.ForeColor = Color.White;
            BInicio.Location = new Point(32, 186);
            BInicio.Name = "BInicio";
            BInicio.Size = new Size(296, 44);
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
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(560, 520);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            Name = "Login";
            Padding = new Padding(20);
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