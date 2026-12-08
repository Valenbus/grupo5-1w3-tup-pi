using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRUPO_5_TUP_PI.Presentacion
{
    public partial class FormEditar : Form
    {
        private Color borderColor = Color.FromArgb(53, 52, 84);
        private int borderWidth = 5;
        AccesoDatos oBD;
        List<Clientes> listaClientes;


        public FormEditar()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(borderWidth);
            oBD = new AccesoDatos();
            listaClientes = new List<Clientes>();
            CargarGrilla();
            txtNro.Enabled = false;
            txtNombre.Enabled = true;
            txtApellido.Enabled = true;
            txtDocumento.Enabled = true;
            cboDoc.Enabled = true;
            dtpBaja.Enabled = true;
            dtpFechaAlta.Enabled = true;
            CargarCombo();
            txtDocumento.KeyPress += txtDocumento_KeyPress;
            dgvEditar.CellDoubleClick += dgvEditar_CellDoubleClick;
            rdoSi.CheckedChanged += EstadoCliente_CheckedChanged;
            rdoNo.CheckedChanged += EstadoCliente_CheckedChanged;
        }
        public void CargarCombo()
        {
            cboDoc.DataSource = oBD.ConsultarTabla("Tipos_documentos");
            cboDoc.ValueMember = "id_tipo_doc";
            cboDoc.DisplayMember = "descripción";
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen borderPen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawRectangle(borderPen, new Rectangle(0, 0, this.Width - 1, this.Height - 1));
            }
        }

        private void Editar_Load(object sender, EventArgs e)
        {

        }

        private void btnVolverEditar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Seguro que desea volver?", "Volver?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dgvEditar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        public void CargarGrilla()
        {
            DataTable tabla = oBD.ConsultarTabla("Clientes");
            dgvEditar.Rows.Clear();

            listaClientes.Clear();
            foreach (DataRow fila in tabla.Rows)
            {
                dgvEditar.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4], fila[5], fila[6]);

                listaClientes.Add(new Clientes()
                {
                    IdCliente = Convert.ToInt32(fila[0]),
                    Alta = Convert.ToDateTime(fila[1]),
                    Baja = fila[2] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(fila[2]),
                    Nombre = fila[3].ToString(),
                    Apellido = fila[4].ToString(),
                    NumeroDoc = Convert.ToInt32(fila[5]),
                    TipoDoc = Convert.ToInt32(fila[6]),

                });
            }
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
            //if (dtpFechaAlta.Value < DateTime.Today)
            //{
            //    MessageBox.Show("La fecha no debe ser posterior a hoy.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return false;
            //}
            if (cboDoc.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDoc.Focus();
                return false;
            }
            if (rdoNo.Checked && dtpBaja.Value == DateTime.Today)
            {
                MessageBox.Show("Debe seleccionar una fecha de baja válida.");
                return false;
            }

            return true;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;
            if (!int.TryParse(txtNro.Text, out int idCliente))
            {
                MessageBox.Show("El ID del cliente no es válido.");
                return;
            }

            if (!int.TryParse(txtDocumento.Text, out int numeroDoc))
            {
                MessageBox.Show("El número de documento no es válido.");
                return;
            }

            if (!int.TryParse(cboDoc.SelectedValue?.ToString(), out int tipoDoc))
            {
                MessageBox.Show("Debe seleccionar un tipo de documento válido.");
                return;
            }

            Clientes cliente = new Clientes
            {
                IdCliente = idCliente,
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                NumeroDoc = numeroDoc,
                TipoDoc = tipoDoc,
                Alta = dtpFechaAlta.Value,
                Baja = rdoSi.Checked ? (DateTime?)null : dtpBaja.Value
            };

            if (oBD.EditarCliente(cliente) < 0)
            {
                MessageBox.Show("No se editaron datos");
            }
            else
            {
                MessageBox.Show("Datos editados con éxito!");
                ((FormPresentacion)this.Owner)?.CargarGrilla();
                this.Close();
            }
        }

        private void txtNro_TextChanged(object sender, EventArgs e)
        {

        }
        private void dgvEditar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Clientes clienteSeleccionado = listaClientes[e.RowIndex];
                CargarCampos(clienteSeleccionado);
            }
        }


        public void CargarCampos(Clientes cliente)
        {
            txtNro.Text = cliente.IdCliente.ToString();
            txtNombre.Text = cliente.Nombre.ToString();
            txtApellido.Text = cliente.Apellido.ToString();
            txtDocumento.Text = cliente.NumeroDoc.ToString();
            cboDoc.SelectedValue = cliente.TipoDoc;
            dtpFechaAlta.Value = cliente.Alta;
            if (cliente.Baja.HasValue)
            {
                dtpBaja.Value = cliente.Baja.Value;
                rdoNo.Checked = true;
            }
            else
            {
          
                dtpBaja.Value = DateTime.Today;
                rdoSi.Checked = true;
            }
        }
        //metodo para que si esta activo elñ cliente no funcione el dtp baja.
        private void EstadoCliente_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSi.Checked)
            {
                dtpBaja.Enabled = false;
                dtpBaja.Value = DateTime.Today;
            }
            else
            {
                dtpBaja.Enabled = true;
            }
        }

    }
}
