using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRUPO_5_TUP_PI.Resources
{
    public partial class FormAcerca : Form
    {
       
            private Color borderColor = Color.FromArgb(53, 52, 84);
            private int borderWidth = 5; 

            public FormAcerca()
            {
                InitializeComponent();
                this.FormBorderStyle = FormBorderStyle.None;
                this.Padding = new Padding(borderWidth);
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                using (Pen borderPen = new Pen(borderColor, borderWidth))
                {
                    e.Graphics.DrawRectangle(borderPen, new Rectangle(0, 0, this.Width - 1, this.Height - 1));
                }
            }

            private void FormAcerca_Load(object sender, EventArgs e)
            {

            }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Seguro que desea volver?", "Voler", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
