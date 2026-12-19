using Microsoft.VisualBasic.ApplicationServices;

namespace DobleCinco_BarberanCastillo
{
    public partial class FormMDI : Form
    {
        private int perfilUsuario;

        public FormMDI(int perfil)
        {
            InitializeComponent();            menuStrip1.BackColor = Tema.Suave;
            Tema.Aplicar(this);
            perfilUsuario = perfil;
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is Usuarios)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            Usuarios user = new Usuarios();
            user.MdiParent = this;
            user.StartPosition = FormStartPosition.Manual;
            user.Location = new Point(0, 0);
            user.Show();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is Producto)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            Producto prd = new Producto();
            prd.MdiParent = this;
            prd.StartPosition = FormStartPosition.Manual;
            prd.Location = new Point(0, 0);
            prd.Show();
        }

        private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is Ventas)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            Ventas vts = new Ventas();
            vts.MdiParent = this;
            vts.StartPosition = FormStartPosition.Manual;
            vts.Location = new Point(0, 0);
            vts.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is Clientes)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            Clientes cli = new Clientes();
            cli.MdiParent = this;
            cli.StartPosition = FormStartPosition.Manual;
            cli.Location = new Point(0, 0);
            cli.Show();
        }

        private void FormMDI_Load(object sender, EventArgs e)
        {
            var u = Models.Sesion.UsuarioActual;
            if (u != null)
            {
                TSTB_Nombre.Text = $"{u.Nombre} {u.Apellido}";
                TSTB_Rol.Text = u.rol switch
                {
                    1 => "Gerente",
                    2 => "Administrador",
                    3 => "Vendedor",
                    _ => "Desconocido"
                };
            }

            usuarioToolStripMenuItem.Visible = perfilUsuario == 1 || perfilUsuario == 2;
            clientesToolStripMenuItem.Visible = perfilUsuario == 2 || perfilUsuario == 3; // Solo visible para Administrador (2) y Vendedor (3)
            productosToolStripMenuItem.Visible = perfilUsuario == 2 || perfilUsuario == 1; // Solo habilita el men� si el perfil es 1 (gerente) o 2 (administrador)
            ventasToolStripMenuItem.Visible = perfilUsuario == 3; // Habilita el men� si el perfil es 3 (vendedor)
            ReportesToolStripMenuItem.Visible = perfilUsuario == 1; // Solo habilita el men� si el perfil es 1 (gerente)
            RProductoToolStripMenuItem.Visible = perfilUsuario == 2; // Solo habilita el men� si el perfil es 2 (administrador)
            RVentasToolStripMenuItem.Visible = perfilUsuario == 3; // Habilita el men� si el perfil es 3 (vendedor)
            backUpToolStripMenuItem.Visible = perfilUsuario == 1; // Solo habilita el men� si el perfil es 1 (gerente)
        
        var inicio = new ToolStripMenuItem("Inicio");
        inicio.Click += (s, ev) => AbrirHome();
        menuStrip1.Items.Insert(0, inicio);

        AbrirHome();
        }

        private void ReportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is Reportes)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            Reportes rtes = new Reportes();
            rtes.MdiParent = this;
            rtes.StartPosition = FormStartPosition.Manual;
            rtes.Location = new Point(0, 0);
            rtes.Show();
        }

        private void RProductoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is ReporteProducto)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            ReporteProducto rusr = new ReporteProducto();
            rusr.MdiParent = this;
            rusr.StartPosition = FormStartPosition.Manual;
            rusr.Location = new Point(0, 0);
            rusr.Show();
        }

        private void RVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is ReporteVenta)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            ReporteVenta rvtas = new ReporteVenta();
            rvtas.MdiParent = this;
            rvtas.StartPosition = FormStartPosition.Manual;
            rvtas.Location = new Point(0, 0);
            rvtas.Show();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit(); // Esto fuerza el cierre de toda la aplicaci�n
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Login lgn = new Login();
            lgn.Show();
            this.Hide();

        }

        private void AbrirHome()
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is Home)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }

            var u = Models.Sesion.UsuarioActual;
            string nombre = u != null ? $"{u.Nombre} {u.Apellido}" : "";
            string rol = perfilUsuario switch
            {
                1 => "Gerente",
                2 => "Administrador",
                3 => "Vendedor",
                _ => "Desconocido"
            };

            Home home = new Home(nombre, rol);
            home.MdiParent = this;
            home.FormBorderStyle = FormBorderStyle.None;
            home.Dock = DockStyle.Fill;
            home.Show();
        }
        private void backUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is BackUp)
                {
                    frm.BringToFront();
                    frm.Focus();
                    return;
                }
                else
                {
                    frm.Close();
                }
            }
            BackUp bup = new BackUp();
            bup.MdiParent = this;
            bup.StartPosition = FormStartPosition.Manual;
            bup.Location = new Point(0, 0);
            bup.Show();
        }
    }
}
