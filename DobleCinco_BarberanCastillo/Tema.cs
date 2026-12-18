using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DobleCinco_BarberanCastillo
{
    /// <summary>Tema visual uniforme (solo estilo, sin logica).</summary>
    public static class Tema
    {
        public static readonly Color Oscuro = Color.FromArgb(20, 70, 40);
        public static readonly Color Principal = Color.FromArgb(34, 139, 70);
        public static readonly Color Hover = Color.FromArgb(27, 112, 56);
        public static readonly Color Fondo = Color.FromArgb(238, 246, 240);
        public static readonly Color Suave = Color.FromArgb(214, 236, 220);
        public static readonly Color Texto = Color.FromArgb(33, 43, 37);

        public static void Aplicar(Control raiz)
        {
            if (raiz is Form f)
            {
                if (f.BackColor != SystemColors.Control) f.BackColor = Fondo;
                f.Font = new Font("Segoe UI", f.Font.Size, f.Font.Style);
                if (f.IsMdiContainer)
                    foreach (Control c in f.Controls)
                        if (c is MdiClient mdi) mdi.BackColor = Fondo;
            }
            foreach (Control c in raiz.Controls) Estilizar(c);
        }

        static bool Verde(Color c) => c.A > 0 && c.G > c.R + 20 && c.G >= c.B;

        static void Estilizar(Control c)
        {
            switch (c)
            {
                case Button b:
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                    b.FlatAppearance.MouseOverBackColor = Hover;
                    b.FlatAppearance.MouseDownBackColor = Oscuro;
                    b.BackColor = Principal;
                    b.ForeColor = Color.White;
                    b.Cursor = Cursors.Hand;
                    b.Font = new Font("Segoe UI Semibold", b.Font.Size, FontStyle.Regular);
                    b.UseVisualStyleBackColor = false;
                    if (EsSecundario(b))
                    {
                        // Botones secundarios (Cancelar / Limpiar): blanco con borde verde
                        b.BackColor = Color.White;
                        b.ForeColor = Oscuro;
                        b.FlatAppearance.BorderSize = 1;
                        b.FlatAppearance.BorderColor = Oscuro;
                        b.FlatAppearance.MouseOverBackColor = Suave;
                        b.FlatAppearance.MouseDownBackColor = Suave;
                    }
                    else if (b.Parent != null && b.Parent.BackColor == Principal)
                    {
                        // Sobre un panel verde, el boton usa el verde oscuro para destacar
                        b.BackColor = Oscuro;
                        b.FlatAppearance.MouseOverBackColor = Hover;
                        b.FlatAppearance.MouseDownBackColor = Texto;
                    }
                    break;
                case TextBox t:
                    t.BorderStyle = BorderStyle.FixedSingle;
                    t.Font = new Font("Segoe UI", t.Font.Size, t.Font.Style);
                    break;
                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.Font = new Font("Segoe UI", cb.Font.Size, cb.Font.Style);
                    break;
                case CheckBox or RadioButton:
                    c.Font = new Font("Segoe UI", c.Font.Size, c.Font.Style);
                    c.Cursor = Cursors.Hand;
                    break;
                case MenuStrip ms:
                    ms.RenderMode = ToolStripRenderMode.Professional;
                    ms.Renderer = new RendererMenu();
                    break;
                case DataGridView g:
                    EstilizarGrid(g);
                    break;
                case Panel or GroupBox or TableLayoutPanel or FlowLayoutPanel:
                    if (Verde(c.BackColor))
                        c.BackColor = c.BackColor.G < 100 ? Oscuro : Principal;
                    else if (c.BackColor == Color.FromArgb(192, 255, 192))
                        c.BackColor = Fondo;
                    break;
            }
            if (c is Label lf) lf.Font = new Font("Segoe UI", lf.Font.Size, lf.Font.Style);
            if (c is Label l && l.BackColor != Color.Transparent && Verde(l.BackColor))
                l.BackColor = l.BackColor.G < 100 ? Oscuro : Principal;
            foreach (Control h in c.Controls) Estilizar(h);
        }

        static bool EsSecundario(Button b) =>
            b.Name.Contains("Cancelar") || b.Name.Contains("Limpiar");

        static GraphicsPath Redondeado(Rectangle r, int radio)
        {
            int d = radio * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Dibuja el menu con items redondeados y texto blanco al pasar el mouse.</summary>
        class RendererMenu : ToolStripProfessionalRenderer
        {
            public RendererMenu() : base(new ColoresMenu()) { RoundedEdges = false; }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using var b = new SolidBrush(e.ToolStrip is ToolStripDropDown ? Fondo : e.ToolStrip.BackColor);
                e.Graphics.FillRectangle(b, e.AffectedBounds);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is ToolStripDropDown) base.OnRenderToolStripBorder(e);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var it = e.Item;
                if (!it.Enabled || !(it.Selected || it.Pressed)) return;
                var r = new Rectangle(2, 1, it.Width - 4, it.Height - 2);
                using var path = Redondeado(r, 6);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var br = new SolidBrush(it.Pressed ? Oscuro : Principal);
                e.Graphics.FillPath(br, path);
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.Item is ToolStripMenuItem)
                    e.TextColor = !e.Item.Enabled ? Color.FromArgb(150, 170, 155)
                        : (e.Item.Selected || e.Item.Pressed) ? Color.White : Texto;
                base.OnRenderItemText(e);
            }
        }

        class ColoresMenu : ProfessionalColorTable
        {
            public override Color MenuItemSelected => Principal;
            public override Color MenuItemSelectedGradientBegin => Principal;
            public override Color MenuItemSelectedGradientEnd => Principal;
            public override Color MenuItemBorder => Principal;
            public override Color MenuBorder => Suave;
            public override Color ToolStripDropDownBackground => Fondo;
            public override Color ImageMarginGradientBegin => Fondo;
            public override Color ImageMarginGradientMiddle => Fondo;
            public override Color ImageMarginGradientEnd => Fondo;
            public override Color MenuItemPressedGradientBegin => Hover;
            public override Color MenuItemPressedGradientEnd => Hover;
        }

        static void EstilizarGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = Suave;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.RowHeadersVisible = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Oscuro;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Oscuro;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersHeight = 36;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Texto;
            g.DefaultCellStyle.SelectionBackColor = Principal;
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Fondo;
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Principal;
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            g.RowsDefaultCellStyle.SelectionBackColor = Principal;
            g.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            g.RowTemplate.Height = 30;
        }
    }
}
