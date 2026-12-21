namespace DobleCinco_BarberanCastillo
{
    partial class FormMDI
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
            SuspendLayout();
            // 
            // FormMDI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            IsMdiContainer = true;
            Name = "FormMDI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Doble Cinco";
            WindowState = FormWindowState.Maximized;
            Load += FormMDI_Load;
            ResumeLayout(false);
        }

        #endregion
    }
}