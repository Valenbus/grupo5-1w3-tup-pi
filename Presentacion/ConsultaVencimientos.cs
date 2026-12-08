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
    public partial class ConsultaVencimientos : Form
    {
        AccesoDatos oBD;
        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        public ConsultaVencimientos()
        {
            InitializeComponent();
            oBD = new AccesoDatos();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
        }

        private void ConsultaVencimientos_Load(object sender, EventArgs e)
        {
            DataTable tabla = oBD.CargarGrillaGeneral(@" SELECT DISTINCT pr.producto AS Producto, i.descripcion AS Ingrediente, 
                                   LEN (pr.producto) AS LargoNombreProducto, 
                                  CAST (s.fecha_venciento AS DATE) AS ProximaFechaVencimiento, 
                              DATEDIFF (DAY, GETDATE(), CAST(s.fecha_venciento AS DATE)) AS DiasParaVencimiento 
                                  fROM Productos pr 
                           INNER JOIN ProductosXIngredientes pi ON pr.id_producto = pi.producto 
                           INNER JOIN Ingredientes i ON pi.ingrediente = i.id_ingrediente 
                           INNER JOIN STOCK s ON i.id_ingrediente = s.ingrediente 
                                 WHERE ISDATE(s.fecha_venciento) = 1 
                                 AND LEN(pr.producto) > 5 
                                 aND i.descripcion NOT IN ('sal', 'azúcar', 'aceite') 
                              AND CAST (s.fecha_venciento AS DATE) BETWEEN '2024-01-01' AND '2026-12-31' ");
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
