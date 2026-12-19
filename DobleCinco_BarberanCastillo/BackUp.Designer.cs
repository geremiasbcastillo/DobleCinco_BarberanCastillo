namespace DobleCinco_BarberanCastillo
{
    partial class BackUp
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
            LTitulo = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            panelCard = new Panel();
            panel2 = new Panel();
            LBackupTitulo = new Label();
            LBackupDescripcion = new Label();
            BRealizar = new Button();
            panel1.SuspendLayout();
            panelCard.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(20, 83, 45);
            panel1.Controls.Add(LTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(1200, 66);
            panel1.TabIndex = 1;
            // 
            // LTitulo
            // 
            LTitulo.AutoSize = true;
            LTitulo.Font = new Font("Segoe UI Semibold", 18F);
            LTitulo.ForeColor = Color.White;
            LTitulo.Location = new Point(22, 14);
            LTitulo.Name = "LTitulo";
            LTitulo.Size = new Size(132, 46);
            LTitulo.TabIndex = 3;
            LTitulo.Text = "BackUp";
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(panel2);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 86);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1200, 704);
            panelCard.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BackColor = Color.FromArgb(249, 250, 251);
            panel2.Controls.Add(LBackupTitulo);
            panel2.Controls.Add(LBackupDescripcion);
            panel2.Controls.Add(BRealizar);
            panel2.Location = new Point(260, 190);
            panel2.Name = "panel2";
            panel2.Size = new Size(680, 260);
            panel2.TabIndex = 2;
            // 
            // LBackupTitulo
            // 
            LBackupTitulo.Font = new Font("Segoe UI Semibold", 16F);
            LBackupTitulo.ForeColor = Color.FromArgb(20, 83, 45);
            LBackupTitulo.Location = new Point(0, 52);
            LBackupTitulo.Name = "LBackupTitulo";
            LBackupTitulo.Size = new Size(680, 40);
            LBackupTitulo.TabIndex = 0;
            LBackupTitulo.Text = "Copia de seguridad";
            LBackupTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LBackupDescripcion
            // 
            LBackupDescripcion.Font = new Font("Segoe UI", 10.5F);
            LBackupDescripcion.ForeColor = Color.FromArgb(107, 114, 128);
            LBackupDescripcion.Location = new Point(0, 96);
            LBackupDescripcion.Name = "LBackupDescripcion";
            LBackupDescripcion.Size = new Size(680, 30);
            LBackupDescripcion.TabIndex = 1;
            LBackupDescripcion.Text = "Elegí una carpeta y generá una copia de seguridad del sistema.";
            LBackupDescripcion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BRealizar
            // 
            BRealizar.BackColor = Color.FromArgb(22, 163, 74);
            BRealizar.Cursor = Cursors.Hand;
            BRealizar.FlatAppearance.BorderSize = 0;
            BRealizar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BRealizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BRealizar.FlatStyle = FlatStyle.Flat;
            BRealizar.Font = new Font("Segoe UI Semibold", 11F);
            BRealizar.ForeColor = Color.White;
            BRealizar.Location = new Point(230, 156);
            BRealizar.Name = "BRealizar";
            BRealizar.Size = new Size(220, 48);
            BRealizar.TabIndex = 2;
            BRealizar.Text = "Realizar back up";
            BRealizar.UseVisualStyleBackColor = false;
            BRealizar.Click += BRealizar_Click;
            // 
            // BackUp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1240, 810);
            Controls.Add(panelCard);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 640);
            Name = "BackUp";
            Padding = new Padding(20);
            Text = "BackUp";
            Load += BackUp_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelCard.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label LTitulo;
        private FolderBrowserDialog folderBrowserDialog1;
        private Panel panelCard;
        private Panel panel2;
        private Label LBackupTitulo;
        private Label LBackupDescripcion;
        private Button BRealizar;
    }
}