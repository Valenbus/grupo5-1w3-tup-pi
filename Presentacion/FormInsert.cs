using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRUPO_5_TUP_PI.Presentacion
{
    public partial class FormInsert : Form
    {

        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        AccesoDatos oBD;
        List<Clientes> listaClientes;

        public FormInsert()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
            oBD = new AccesoDatos();
            listaClientes = new List<Clientes>();
            CargarCombo();
            txtNro.Enabled = false;
            txtNombre.Enabled = true;
            txtApellido.Enabled = true;
            txtDocumento.Enabled = true;
            cboDoc.Enabled = true;
            dtpFechaAlta.Enabled = true;
            CargarGrilla();
            txtDocumento.KeyPress += txtDocumento_KeyPress;

        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen borderPen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawRectangle(borderPen, new Rectangle(0, 0, this.Width - 1, this.Height - 1));
            }
        }

        private void FormInsert_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnVolverInsert_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Seguro que desea volver", "Voler", MessageBoxButtons.YesNo, MessageBoxIcon.Question ) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        public void CargarCombo()
        {
            cboDoc.DataSource = oBD.ConsultarTabla("Tipos_documentos");
            cboDoc.ValueMember = "id_tipo_doc";
            cboDoc.DisplayMember = "descripción";
        }
        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        public bool Validar()
        {           
            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Campo nombre vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(txtApellido.Text))
            {
                MessageBox.Show("Campo Apellido vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtDocumento.Text, @"^\d+$"))
            {
                MessageBox.Show("El campo Documento debe contener solo números.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(txtDocumento.Text))
            {
                MessageBox.Show("Campo Apellido vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (dtpFechaAlta.Value < DateTime.Today)
            {
                MessageBox.Show("La fecha no debe ser posterior a hoy.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cboDoc.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDoc.Focus();
                return false;
            }
            return true;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            {
                Clientes cliente = new Clientes();
                if (Validar() == true)
                {
                    cliente.Nombre = txtNombre.Text;
                    cliente.Apellido = txtApellido.Text;
                    cliente.TipoDoc = (int)cboDoc.SelectedValue;
                    cliente.NumeroDoc = Convert.ToInt32(txtDocumento.Text);
                    cliente.Alta = dtpFechaAlta.Value;

                    if (oBD.InsertCliente(cliente) < 0)
                    {
                        MessageBox.Show("No se ingresaron datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Datos ingresados con éxito!", "Guardado!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                 
                        this.Close();
                    }
                }
            }

        }
        public void CargarGrilla()
        {
            DataTable tabla = oBD.ConsultarTabla("Clientes");
            dgvInsert.Rows.Clear();

            listaClientes.Clear();
            foreach (DataRow fila in tabla.Rows)
            {
                dgvInsert.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4], fila[5], fila[6]);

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
