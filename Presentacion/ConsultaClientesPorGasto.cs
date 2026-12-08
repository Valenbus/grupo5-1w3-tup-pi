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
    public partial class ConsultaClientesPorGasto : Form
    {
        AccesoDatos oBD;
        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        public ConsultaClientesPorGasto()
        {
            InitializeComponent();
            oBD = new AccesoDatos();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
        }

        private void ConsultaClientesPorGasto_Load(object sender, EventArgs e)
        {
            DataTable tabla = oBD.CargarGrillaGeneral(@" SELECT c.nombre + ' ' + c.apellido AS nombre_completo, 
                             COUNT (p.id_pedido) AS cantidad_pedidos, 
                             YEAR (c.alta) AS año_alta, SUM(p.precio_total) AS total_gastado 
                             FROM Clientes c LEFT JOIN Pedidos p ON c.id_cliente = p.cliente 
                             WHERE c.baja IS NULL 
                             GROUP BY c.id_cliente, c.nombre, c.apellido, c.alta 
                             HAVING COUNT(p.id_pedido) > 0
                             ORDER BY total_gastado DESC;  ");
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
