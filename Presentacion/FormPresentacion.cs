using GRUPO_5_TUP_PI.Presentacion;
using GRUPO_5_TUP_PI.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GRUPO_5_TUP_PI
{
    public partial class FormPresentacion : Form
    {

        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        AccesoDatos oBD;
        List<Clientes> listaClientes;

        public FormPresentacion()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
            menuStrip1.Renderer = new CustomRenderer();
            menuStrip2.Renderer = new CustomRenderer();
            menuStrip1.MouseEnter += menuStrip1_MouseEnter;
            menuStrip1.MouseLeave += menuStrip1_MouseLeave;
            menuStrip1.Renderer = new ToolStripProfessionalRenderer();
            menuStrip1.BackColor = Color.FromArgb(53, 52, 84);
            menuStrip2.BackColor = Color.FromArgb(53, 52, 84);
            menuStrip2.MouseEnter += menuStrip2_MouseEnter;
            menuStrip2.MouseLeave += menuStrip2_MouseLeave;
            menuStrip2.Renderer = new ToolStripProfessionalRenderer();
            oBD = new AccesoDatos();
            listaClientes = new List<Clientes>();
            CargarGrilla();

        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen borderPen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawRectangle(borderPen, new Rectangle(0, 0, this.Width - 1, this.Height - 1));
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip1_MouseEnter(object sender, EventArgs e)
        {
            menuStrip1.BackColor = Color.FromArgb(115, 77, 179);

        }

        private void menuStrip1_MouseLeave(object sender, EventArgs e)
        {
            menuStrip1.BackColor = Color.FromArgb(53, 52, 84);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Salir de la aplciación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void soporteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void borrarClienteToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {

        }

        private void borrarClienteToolStripMenuItem_MouseLeave(object sender, EventArgs e)
        {

        }

  

        private void menuStrip2_MouseEnter(object sender, EventArgs e)
        {

            menuStrip2.BackColor = Color.FromArgb(115, 77, 179);
        }

        private void menuStrip2_MouseLeave(object sender, EventArgs e)
        {
            menuStrip2.BackColor = Color.FromArgb(53, 52, 84);
        }

        private void btnAcerca_Click(object sender, EventArgs e)
        {
            FormAcerca acerca = new FormAcerca();
            acerca.ShowDialog();
        }

        private void itemBorrar_Click(object sender, EventArgs e)
        {
            FormBorrar borrar = new FormBorrar();
            borrar.ShowDialog();
        }

        private void añadirClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInsert insert = new FormInsert();
            insert.ShowDialog();
        }

        private void editarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEditar editar = new FormEditar();
            editar.ShowDialog();
        }

        public void CargarGrilla()
        {
            DataTable tabla = oBD.TraerCliente(txtFiltroNom.Text);
            dgvPresentacion.Rows.Clear();
            foreach (DataRow fila in tabla.Rows)
            {
                dgvPresentacion.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4], fila[5], fila[6]);
            }
            tabla = oBD.ConsultarTabla("Clientes");
            foreach (DataRow fila in tabla.Rows)
            {
                listaClientes.Add(new Clientes()
                {
                    IdCliente = Convert.ToInt32(fila[0]),
                    Alta = Convert.ToDateTime(fila[1]),
                    Baja = fila[2] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(fila[2]),
                    Nombre = fila[3].ToString(),
                    Apellido = fila[4].ToString(),
                    NumeroDoc = Convert.ToInt32(fila[5]),
                    TipoDoc = Convert.ToInt32(fila[6]),
                });
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void consultasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pedidosPorMesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaPedidosPorMes ConsultaPedidosPorMes = new ConsultaPedidosPorMes();
            ConsultaPedidosPorMes.ShowDialog();

        }

        private void repartidoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaRepartidores consultaRepartidores = new ConsultaRepartidores();
            consultaRepartidores.ShowDialog();
        }

        private void vencimientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaVencimientos consultaVencimientos = new ConsultaVencimientos();
            consultaVencimientos.ShowDialog();

        }

        private void clientesPorGastoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ConsultaClientesPorGasto consultaClientesPorGasto = new ConsultaClientesPorGasto();
            consultaClientesPorGasto.ShowDialog();
        }

        private void pedidosUltimoAnioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaPedidosUltimoAnio consultaPedidosUltimoAnio = new ConsultaPedidosUltimoAnio();
            consultaPedidosUltimoAnio.ShowDialog();
        }

        private void preferenciasClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaPreferenciasClientes consultaPreferenciasClientes = new ConsultaPreferenciasClientes();
            consultaPreferenciasClientes.ShowDialog();
        }
    }
}
