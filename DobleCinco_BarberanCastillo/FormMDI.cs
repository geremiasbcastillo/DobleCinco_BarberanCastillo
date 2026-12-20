namespace DobleCinco_BarberanCastillo
{
    public partial class FormMDI : Form
    {
        private readonly int perfilUsuario;

        // Barra lateral
        private Panel pnlSidebar, pnlTop, pnlBottom;
        private FlowLayoutPanel pnlNav;
        private TarjetaPerfil tarjeta;
        private NavButton btnInicio, btnUsuarios, btnProductos, btnClientes, btnVentas,
                          btnReportes, btnRepProductos, btnRepVentas, btnBackUp, btnCerrar;

        public FormMDI(int perfil)
        {
            InitializeComponent();
            perfilUsuario = perfil;
            Tema.Aplicar(this);      // primero el tema general...
            ConstruirSidebar();      // ...y luego la barra lateral con su propia paleta
        }

        // ------------------------------------------------------------------
        //  Construccion de la barra lateral
        // ------------------------------------------------------------------
        private NavButton Crear(string texto, string glyph, EventHandler click)
        {
            var b = new NavButton
            {
                Text = texto,
                Glyph = glyph,
                Size = new Size(216, 48),
                Margin = new Padding(0, 0, 0, 6)
            };
            b.Click += click;
            return b;
        }

        private void ConstruirSidebar()
        {
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Paleta.Fondo };

            // Zona central (items de navegacion)
            pnlNav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                BackColor = Paleta.Fondo,
                Padding = new Padding(12, 6, 12, 0)
            };

            btnUsuarios     = Crear("Usuarios",          "\uE716", (s, e) => Abrir(btnUsuarios,     () => new Usuarios()));
            btnProductos    = Crear("Productos",         "\uE7B8", (s, e) => Abrir(btnProductos,    () => new Producto()));
            btnClientes     = Crear("Clientes",          "\uE77B", (s, e) => Abrir(btnClientes,     () => new Clientes()));
            btnVentas       = Crear("Ventas",            "\uE719", (s, e) => Abrir(btnVentas,       () => new Ventas()));
            btnReportes     = Crear("Reportes",          "\uE9D2", (s, e) => Abrir(btnReportes,     () => new Reportes()));
            btnRepProductos = Crear("Reporte Productos", "\uE9D2", (s, e) => Abrir(btnRepProductos, () => new ReporteProducto()));
            btnRepVentas    = Crear("Reporte Ventas",    "\uE9D2", (s, e) => Abrir(btnRepVentas,    () => new ReporteVenta()));
            btnBackUp       = Crear("Back Up",           "\uE753", (s, e) => Abrir(btnBackUp,       () => new BackUp()));

            // Visibilidad segun perfil: 1 = Gerente, 2 = Administrador, 3 = Vendedor
            btnUsuarios.Visible     = perfilUsuario == 1 || perfilUsuario == 2;
            btnProductos.Visible    = perfilUsuario == 1 || perfilUsuario == 2;
            btnClientes.Visible     = perfilUsuario == 2 || perfilUsuario == 3;
            btnVentas.Visible       = perfilUsuario == 3;
            btnReportes.Visible     = perfilUsuario == 1;
            btnRepProductos.Visible = perfilUsuario == 2;
            btnRepVentas.Visible    = perfilUsuario == 3;
            btnBackUp.Visible       = perfilUsuario == 1;

            pnlNav.Controls.AddRange(new Control[]
            {
                btnUsuarios, btnProductos, btnClientes, btnVentas,
                btnReportes, btnRepProductos, btnRepVentas, btnBackUp
            });

            // Zona inferior (separador + cerrar sesion)
            pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 76, BackColor = Paleta.Fondo };
            pnlBottom.Paint += (s, e) =>
            {
                using var pen = new Pen(Paleta.Borde);
                e.Graphics.DrawLine(pen, 12, 0, pnlBottom.Width - 12, 0);
            };
            btnCerrar = Crear("Cerrar Sesión", "\uE7E8", cerrarSesionToolStripMenuItem_Click);
            btnCerrar.Location = new Point(12, 16);
            pnlBottom.Controls.Add(btnCerrar);

            // Zona superior (inicio + tarjeta de perfil)
            pnlTop = new Panel { Dock = DockStyle.Top, Height = 246, BackColor = Paleta.Fondo };
            btnInicio = Crear("Inicio", "\uE80F", (s, e) => AbrirHome());
            btnInicio.Location = new Point(12, 14);
            tarjeta = new TarjetaPerfil { Location = new Point(12, 76) };
            pnlTop.Controls.Add(btnInicio);
            pnlTop.Controls.Add(tarjeta);

            // El orden importa para el docking: el Fill se agrega primero
            pnlSidebar.Controls.Add(pnlNav);
            pnlSidebar.Controls.Add(pnlBottom);
            pnlSidebar.Controls.Add(pnlTop);
            Controls.Add(pnlSidebar);
        }

        // ------------------------------------------------------------------
        //  Navegacion
        // ------------------------------------------------------------------
        private void MarcarActivo(NavButton activo)
        {
            foreach (var b in pnlNav.Controls.OfType<NavButton>()) b.Activo = (b == activo);
            btnInicio.Activo = (btnInicio == activo);
        }

        /// <summary>Abre el formulario T dentro del MDI (cierra los demas) y resalta el boton.</summary>
        private void Abrir<T>(NavButton origen, Func<T> crear) where T : Form
        {
            T existente = MdiChildren.OfType<T>().FirstOrDefault();

            foreach (Form frm in MdiChildren)
                if (frm != existente) frm.Close();

            if (existente != null)
            {
                existente.BringToFront();
                existente.Focus();
            }
            else
            {
                T f = crear();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.Manual;
                f.Location = new Point(0, 0);
                f.Show();
            }
            MarcarActivo(origen);
        }

        private void AbrirHome()
        {
            Home existente = MdiChildren.OfType<Home>().FirstOrDefault();

            foreach (Form frm in MdiChildren)
                if (frm != existente) frm.Close();

            if (existente != null)
            {
                existente.BringToFront();
                existente.Focus();
            }
            else
            {
                var u = Models.Sesion.UsuarioActual;
                string nombre = u != null ? $"{u.Nombre} {u.Apellido}" : "";
                Home home = new Home(nombre, NombreRol(perfilUsuario));
                home.MdiParent = this;
                home.FormBorderStyle = FormBorderStyle.None;
                home.Dock = DockStyle.Fill;
                home.Show();
            }
            MarcarActivo(btnInicio);
        }

        private static string NombreRol(int rol) => rol switch
        {
            1 => "Gerente",
            2 => "Administrador",
            3 => "Vendedor",
            _ => "Desconocido"
        };

        // ------------------------------------------------------------------
        //  Eventos
        // ------------------------------------------------------------------
        private void FormMDI_Load(object sender, EventArgs e)
        {
            var u = Models.Sesion.UsuarioActual;
            if (u != null)
            {
                tarjeta.Nombre = u.Nombre;
                tarjeta.Apellido = u.Apellido;
                tarjeta.Rol = NombreRol(u.rol);
            }
            else
            {
                tarjeta.Rol = NombreRol(perfilUsuario);
            }

            AbrirHome();
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Login lgn = new Login();
            lgn.Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit(); // Fuerza el cierre de toda la aplicación
        }
    }
}