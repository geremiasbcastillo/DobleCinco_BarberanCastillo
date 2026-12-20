using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DobleCinco_BarberanCastillo
{
    internal static class Paleta
    {
        public static readonly Color Fondo   = Color.FromArgb(216, 236, 223);
        public static readonly Color Activo  = Color.FromArgb(200, 228, 208);
        public static readonly Color Hover   = Color.FromArgb(208, 232, 216);
        public static readonly Color Acento  = Color.FromArgb(34, 139, 87);
        public static readonly Color Texto   = Color.FromArgb(20, 70, 40);
        public static readonly Color Tarjeta = Color.FromArgb(238, 248, 241);
        public static readonly Color Borde   = Color.FromArgb(190, 218, 200);

        // Fuente de iconos: Windows 11 trae Segoe Fluent Icons, Windows 10 trae Segoe MDL2 Assets
        public static readonly string FuenteIconos =
            FontFamily.Families.Any(f => f.Name == "Segoe Fluent Icons")
                ? "Segoe Fluent Icons"
                : "Segoe MDL2 Assets";

        public static GraphicsPath Redondo(Rectangle r, int radio)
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
    }

    /// <summary>Boton de navegacion: icono + texto, hover y estado activo con barra lateral.</summary>
    internal class NavButton : Control
    {
        private bool _hover;
        private bool _activo;
        private readonly Font _fuenteIcono = new Font(Paleta.FuenteIconos, 15f);
        private readonly Font _fuenteTexto = new Font("Segoe UI", 11.5f);

        [DefaultValue("")]
        public string Glyph { get; set; } = "";

        [DefaultValue(false)]
        public bool Activo
        {
            get => _activo;
            set { _activo = value; Invalidate(); }
        }

        public NavButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            BackColor = Paleta.Fondo;
            Size = new Size(216, 48);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) OnClick(EventArgs.Empty);
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            if (_activo || _hover)
            {
                using var path = Paleta.Redondo(rect, 10);
                using var br = new SolidBrush(_activo ? Paleta.Activo : Paleta.Hover);
                g.FillPath(br, path);
            }

            if (_activo)
            {
                using var barra = Paleta.Redondo(new Rectangle(0, 10, 5, Height - 21), 2);
                using var br = new SolidBrush(Paleta.Acento);
                g.FillPath(br, barra);
            }

            var flagsIcono = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, Glyph, _fuenteIcono, new Rectangle(14, 0, 36, Height), Paleta.Texto, flagsIcono);

            var flagsTexto = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, Text, _fuenteTexto, new Rectangle(60, 0, Width - 64, Height), Paleta.Texto, flagsTexto);

            if (Focused && ShowFocusCues)
            {
                var f = rect; f.Inflate(-2, -2);
                ControlPaint.DrawFocusRectangle(g, f);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _fuenteIcono.Dispose(); _fuenteTexto.Dispose(); }
            base.Dispose(disposing);
        }
    }

    /// <summary>Tarjeta con avatar (iniciales), nombre y rol en una "pill".</summary>
    internal class TarjetaPerfil : Control
    {
        private readonly Font _fuenteIniciales = new Font("Segoe UI Semibold", 24f);
        private readonly Font _fuenteNombre = new Font("Segoe UI Semibold", 12.5f);
        private readonly Font _fuenteRol = new Font("Segoe UI", 10.5f);
        private readonly Font _fuenteIcono = new Font(Paleta.FuenteIconos, 12f);

        private string _nombre = "";
        private string _apellido = "";
        private string _rol = "";

        public string Nombre   { get => _nombre;   set { _nombre = value ?? "";   Invalidate(); } }
        public string Apellido { get => _apellido; set { _apellido = value ?? ""; Invalidate(); } }
        public string Rol      { get => _rol;      set { _rol = value ?? "";      Invalidate(); } }

        public TarjetaPerfil()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Paleta.Fondo;
            Size = new Size(216, 160);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            // Sombra suave + tarjeta
            var card = new Rectangle(1, 1, Width - 3, Height - 6);
            using (var sombra = Paleta.Redondo(new Rectangle(card.X, card.Y + 2, card.Width, card.Height), 10))
            using (var brS = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
                g.FillPath(brS, sombra);
            using (var path = Paleta.Redondo(card, 10))
            using (var br = new SolidBrush(Paleta.Tarjeta))
            using (var pen = new Pen(Paleta.Borde))
            {
                g.FillPath(br, path);
                g.DrawPath(pen, path);
            }

            // Avatar
            const int d = 64;
            var avatar = new Rectangle((Width - d) / 2, 16, d, d);
            using (var br = new SolidBrush(Paleta.Activo))
                g.FillEllipse(br, avatar);

            string iniciales = Iniciales();
            TextRenderer.DrawText(g, iniciales, _fuenteIniciales, avatar, Paleta.Texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            // Nombre
            string nombreCompleto = $"{_nombre} {_apellido}".Trim();
            TextRenderer.DrawText(g, nombreCompleto, _fuenteNombre, new Rectangle(8, 86, Width - 16, 28),
                Paleta.Texto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // Pill de rol
            if (_rol.Length > 0)
            {
                int anchoTexto = TextRenderer.MeasureText(_rol, _fuenteRol).Width;
                int w = anchoTexto + 52, h = 28;
                var pill = new Rectangle((Width - w) / 2, 118, w, h);
                using (var path = Paleta.Redondo(pill, h / 2))
                using (var br = new SolidBrush(Paleta.Activo))
                    g.FillPath(br, path);

                // Escudo (E-A18 = Shield en Segoe MDL2 / Fluent)
                TextRenderer.DrawText(g, "\uEA18", _fuenteIcono, new Rectangle(pill.X + 8, pill.Y, 26, h),
                    Paleta.Acento, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, _rol, _fuenteRol, new Rectangle(pill.X + 36, pill.Y, w - 40, h),
                    Paleta.Acento, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private string Iniciales()
        {
            string a = _nombre.Trim().Length > 0 ? _nombre.Trim()[..1] : "";
            string b = _apellido.Trim().Length > 0 ? _apellido.Trim()[..1] : "";
            string r = (a + b).ToUpper();
            return r.Length > 0 ? r : "?";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fuenteIniciales.Dispose(); _fuenteNombre.Dispose();
                _fuenteRol.Dispose(); _fuenteIcono.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}