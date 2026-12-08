using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRUPO_5_TUP_PI
{
    public partial class FormBorrar : Form
    {

        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        AccesoDatos oBD;
        List<Clientes> listaClientes;

        public FormBorrar()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
            oBD = new AccesoDatos();
            listaClientes = new List<Clientes>();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen borderPen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawRectangle(borderPen, new Rectangle(0, 0, this.Width - 1, this.Height - 1));
            }
        }

        private void FormBorrar_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {

            if (dgvBorrar.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Seguro que quiere borrar?", "Borrar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (oBD.BorrarCliente(listaClientes[dgvBorrar.CurrentRow.Index].IdCliente) > 0)
                    {
                        MessageBox.Show("Cliente Borrado con éxito!");
                        CargarGrilla();
                    }
                }
            }
        }
        private void btnVolverBorrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Seguro que desea volver?", "Volver?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        public void CargarGrilla()
        {
            DataTable tabla = oBD.ConsultarTabla("Clientes");
            dgvBorrar.Rows.Clear();

            listaClientes.Clear();
            foreach (DataRow fila in tabla.Rows)
            {
                dgvBorrar.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4], fila[5], fila[6]);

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
    }
}
