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
    public partial class ConsultaPedidosPorMes : Form
    {
        AccesoDatos oBD;
        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        public ConsultaPedidosPorMes()
        {
            InitializeComponent();
            oBD = new AccesoDatos();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
        }


        private void ConsultaPedidosPorMes_Load(object sender, EventArgs e)
        {
            DataTable tabla = oBD.CargarGrillaGeneral(@"  SELECT DATENAME(MONTH, P.fecha_pedido) AS Mes, 
                              COUNT(*) AS Cantidad_Pedidos 
                              FROM Pedidos P 
                              JOIN Clientes C ON P.cliente = C.id_cliente 
                              JOIN Direcciones_X_Cliente DXC ON C.id_cliente = DXC.cliente AND DXC.activo = 1 
                              JOIN Direcciones D ON DXC.direccion = D.id_direccion 
                              JOIN Barrios B ON D.barrio = B.id_barrio 
                              JOIN Ciudades CI ON B.ciudad = CI.id_ciudad
                              WHERE C.baja IS NULL 
                              AND CI.ciudad = 'MENDIOLAZA' 
                              AND YEAR(P.fecha_pedido) = 2024 
                              GROUP BY MONTH(P.fecha_pedido), DATENAME(MONTH, P.fecha_pedido) 
                              ORDER BY MONTH(P.fecha_pedido);");
            foreach (DataRow fila in tabla.Rows)
            {
                dgvConsulta.Rows.Add(new object[] { fila[0], fila[1] });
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

