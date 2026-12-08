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
    public partial class ConsultaRepartidores : Form
    {
        AccesoDatos oBD;
        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        public ConsultaRepartidores()
        {
            InitializeComponent();
            oBD = new AccesoDatos();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
        }

        private void ConsultaRepartidores_Load(object sender, EventArgs e)
        {
            DataTable tabla = oBD.CargarGrillaGeneral(@" SELECT e.nombre + SPACE(1) + e.apellido AS [Nombre completo], 
                                MIN (c.contacto) AS Telefono, e.legajo, COUNT(r.id_reparto) AS total_repartos_2024
                               FROM Tipos_Empleados te 
                               JOIN Empleados e ON e.tipo_empleado = te.id_tipo_empleado
                               JOIN Repartos r ON r.empleado = e.legajo
                               jOIN Contactos c ON e.legajo = c.empleado
                               JOIN Tipos_Contactos tc ON c.tipo_contacto = tc.id_tipo_contacto
                              WHERE YEAR(r.fecha) = 2024
                                AND tc.tipo_contacto != 'E-Mail'
                           AND LEFT (e.apellido, 1) BETWEEN 'A' AND 'M'
                            GROUP BY e.nombre, e.apellido, e.legajo
                            ORDER BY total_repartos_2024 DESC;");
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
