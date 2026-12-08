namespace GRUPO_5_TUP_PI
{
    partial class ConsultaPreferenciasClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultaPreferenciasClientes));
            this.dgvConsulta = new System.Windows.Forms.DataGridView();
            this.ColCteValen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColContValen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPrefeValen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColBarrValen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAltaValen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rTxtBValen = new System.Windows.Forms.RichTextBox();
            this.btnVolver = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsulta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvConsulta
            // 
            this.dgvConsulta.AllowUserToAddRows = false;
            this.dgvConsulta.AllowUserToDeleteRows = false;
            this.dgvConsulta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsulta.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColCteValen,
            this.ColContValen,
            this.ColPrefeValen,
            this.ColBarrValen,
            this.ColAltaValen});
            this.dgvConsulta.Location = new System.Drawing.Point(25, 154);
            this.dgvConsulta.Margin = new System.Windows.Forms.Padding(2);
            this.dgvConsulta.Name = "dgvConsulta";
            this.dgvConsulta.ReadOnly = true;
            this.dgvConsulta.RowHeadersWidth = 51;
            this.dgvConsulta.Size = new System.Drawing.Size(683, 184);
            this.dgvConsulta.TabIndex = 0;
            // 
            // ColCteValen
            // 
            this.ColCteValen.HeaderText = "Cliente";
            this.ColCteValen.MinimumWidth = 6;
            this.ColCteValen.Name = "ColCteValen";
            this.ColCteValen.ReadOnly = true;
            this.ColCteValen.Width = 125;
            // 
            // ColContValen
            // 
            this.ColContValen.HeaderText = "Contacto";
            this.ColContValen.MinimumWidth = 6;
            this.ColContValen.Name = "ColContValen";
            this.ColContValen.ReadOnly = true;
            this.ColContValen.Width = 125;
            // 
            // ColPrefeValen
            // 
            this.ColPrefeValen.HeaderText = "Preferencia";
            this.ColPrefeValen.MinimumWidth = 6;
            this.ColPrefeValen.Name = "ColPrefeValen";
            this.ColPrefeValen.ReadOnly = true;
            this.ColPrefeValen.Width = 125;
            // 
            // ColBarrValen
            // 
            this.ColBarrValen.HeaderText = "Barrio";
            this.ColBarrValen.MinimumWidth = 6;
            this.ColBarrValen.Name = "ColBarrValen";
            this.ColBarrValen.ReadOnly = true;
            this.ColBarrValen.Width = 125;
            // 
            // ColAltaValen
            // 
            this.ColAltaValen.HeaderText = "Año de alta";
            this.ColAltaValen.MinimumWidth = 6;
            this.ColAltaValen.Name = "ColAltaValen";
            this.ColAltaValen.ReadOnly = true;
            this.ColAltaValen.Width = 125;
            // 
            // rTxtBValen
            // 
            this.rTxtBValen.AutoWordSelection = true;
            this.rTxtBValen.BackColor = System.Drawing.SystemColors.Window;
            this.rTxtBValen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rTxtBValen.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rTxtBValen.Location = new System.Drawing.Point(98, 30);
            this.rTxtBValen.Margin = new System.Windows.Forms.Padding(2);
            this.rTxtBValen.Name = "rTxtBValen";
            this.rTxtBValen.Size = new System.Drawing.Size(526, 120);
            this.rTxtBValen.TabIndex = 1;
            this.rTxtBValen.Text = resources.GetString("rTxtBValen.Text");
            // 
            // btnVolver
            // 
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.btnVolver.FlatAppearance.BorderSize = 0;
            this.btnVolver.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnVolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolver.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnVolver.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnVolver.Location = new System.Drawing.Point(79, 360);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(88, 42);
            this.btnVolver.TabIndex = 4;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::GRUPO_5_TUP_PI.Properties.Resources.flecha_pequena_izquierda;
            this.pictureBox2.Location = new System.Drawing.Point(33, 366);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(40, 36);
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // ConsultaPreferenciasClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(728, 414);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.rTxtBValen);
            this.Controls.Add(this.dgvConsulta);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ConsultaPreferenciasClientes";
            this.Text = "ConsultaPreferenciasClientes";
            this.Load += new System.EventHandler(this.ConsultaPreferenciasClientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsulta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvConsulta;
        private System.Windows.Forms.RichTextBox rTxtBValen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCteValen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColContValen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPrefeValen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColBarrValen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAltaValen;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}