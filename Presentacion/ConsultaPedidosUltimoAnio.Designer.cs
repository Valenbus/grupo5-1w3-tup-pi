namespace GRUPO_5_TUP_PI
{
    partial class ConsultaPedidosUltimoAnio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultaPedidosUltimoAnio));
            this.dgvConsulta = new System.Windows.Forms.DataGridView();
            this.ColNomMaxi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColApeMaxi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFechMaxi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rTxtBMaxi = new System.Windows.Forms.RichTextBox();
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
            this.ColNomMaxi,
            this.ColApeMaxi,
            this.ColFechMaxi});
            this.dgvConsulta.Location = new System.Drawing.Point(123, 151);
            this.dgvConsulta.Margin = new System.Windows.Forms.Padding(2);
            this.dgvConsulta.Name = "dgvConsulta";
            this.dgvConsulta.ReadOnly = true;
            this.dgvConsulta.RowHeadersWidth = 51;
            this.dgvConsulta.Size = new System.Drawing.Size(430, 210);
            this.dgvConsulta.TabIndex = 0;
            // 
            // ColNomMaxi
            // 
            this.ColNomMaxi.HeaderText = "Nombre";
            this.ColNomMaxi.MinimumWidth = 6;
            this.ColNomMaxi.Name = "ColNomMaxi";
            this.ColNomMaxi.ReadOnly = true;
            this.ColNomMaxi.Width = 125;
            // 
            // ColApeMaxi
            // 
            this.ColApeMaxi.HeaderText = "Apellido";
            this.ColApeMaxi.MinimumWidth = 6;
            this.ColApeMaxi.Name = "ColApeMaxi";
            this.ColApeMaxi.ReadOnly = true;
            this.ColApeMaxi.Width = 125;
            // 
            // ColFechMaxi
            // 
            this.ColFechMaxi.HeaderText = "Fecha de pedido";
            this.ColFechMaxi.MinimumWidth = 6;
            this.ColFechMaxi.Name = "ColFechMaxi";
            this.ColFechMaxi.ReadOnly = true;
            this.ColFechMaxi.Width = 125;
            // 
            // rTxtBMaxi
            // 
            this.rTxtBMaxi.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rTxtBMaxi.Location = new System.Drawing.Point(84, 11);
            this.rTxtBMaxi.Margin = new System.Windows.Forms.Padding(2);
            this.rTxtBMaxi.Name = "rTxtBMaxi";
            this.rTxtBMaxi.Size = new System.Drawing.Size(524, 119);
            this.rTxtBMaxi.TabIndex = 1;
            this.rTxtBMaxi.Text = resources.GetString("rTxtBMaxi.Text");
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
            this.btnVolver.Location = new System.Drawing.Point(71, 382);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(88, 42);
            this.btnVolver.TabIndex = 6;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::GRUPO_5_TUP_PI.Properties.Resources.flecha_pequena_izquierda;
            this.pictureBox2.Location = new System.Drawing.Point(25, 388);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(40, 36);
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            // 
            // ConsultaPedidosUltimoAnio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(706, 436);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.rTxtBMaxi);
            this.Controls.Add(this.dgvConsulta);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ConsultaPedidosUltimoAnio";
            this.Text = "ConsultaPedidosUltimoAnio";
            this.Load += new System.EventHandler(this.ConsultaPedidosUltimoAnio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsulta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvConsulta;
        private System.Windows.Forms.RichTextBox rTxtBMaxi;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNomMaxi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColApeMaxi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFechMaxi;
    }
}