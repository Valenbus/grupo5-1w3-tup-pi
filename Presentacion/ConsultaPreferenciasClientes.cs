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
   
    public partial class ConsultaPreferenciasClientes : Form
    {
        AccesoDatos oBD;
        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        public ConsultaPreferenciasClientes()
        {
            InitializeComponent();
            oBD = new AccesoDatos();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
        }

        private void ConsultaPreferenciasClientes_Load(object sender, EventArgs e)
        {
            DataTable tabla = oBD.CargarGrillaGeneral(@" SELECT c.nombre + ' ' + c.apellido AS [Cliente], ct.contacto AS [Contacto del Cliente], g.descripcion AS [Preferencia], b.barrio AS [Barrio del Cliente],
            YEAR (c.alta) AS [Año de Alta]
            FROM Clientes c 
            JOIN Contactos ct ON c.id_cliente = ct.cliente
            JOIN Preferencias p ON c.id_cliente = p.cliente 
            JOIN Gustos g ON p.gusto = g.id_gusto 
            JOIN Tipos_Contactos tc ON ct.tipo_contacto = tc.id_tipo_contacto 
            JOIN Direcciones_X_Cliente dxc ON c.id_cliente = dxc.cliente AND dxc.activo = 1 
            JOIN Direcciones d ON d.id_direccion = dxc.direccion 
            JOIN Barrios b ON b.id_barrio = d.barrio
            WHERE YEAR(c.alta) BETWEEN 2020 AND 2023
            AND c.apellido LIKE '%ez'
            AND ct.contacto IS NOT NULL 
            ORDER BY c.apellido; ");
            foreach (DataRow fila in tabla.Rows)
            {
                dgvConsulta.Rows.Add(new object[] { fila[0], fila[1], fila[2], fila[3], fila[4] });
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
