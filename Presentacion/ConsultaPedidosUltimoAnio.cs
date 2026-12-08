using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRUPO_5_TUP_PI
{
    public partial class ConsultaPedidosUltimoAnio : Form
    {
        AccesoDatos oBD;
        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        public ConsultaPedidosUltimoAnio()
        {
            InitializeComponent();
            oBD = new AccesoDatos();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
        }

        private void ConsultaPedidosUltimoAnio_Load(object sender, EventArgs e)
        {
            DataTable tabla = oBD.CargarGrillaGeneral(@"  SELECT c.nombre, c.apellido, p.fecha_pedido, p.precio_total 
                                FROM Clientes c 
                                JOIN Pedidos p ON c.id_cliente = p.cliente 
                               WHERE c.baja IS NULL 
                                 AND p.fecha_pedido BETWEEN DATEADD(YEAR, -1, GETDATE()) AND GETDATE() 
                                AND c.apellido LIKE '%z%' ;");
            foreach (DataRow fila in tabla.Rows)
            {
                dgvConsulta.Rows.Add(new object[] { fila[0], fila[1], fila[2] });
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Quiere Volver?", "Voler", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}

