namespace GRUPO_5_TUP_PI
{
    partial class ConsultaVencimientos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultaVencimientos));
            this.dgvConsulta = new System.Windows.Forms.DataGridView();
            this.ColProdMart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIngMart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFechMart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDiasMart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rTxtBMart = new System.Windows.Forms.RichTextBox();
            this.btnVolver = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsulta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvConsulta
            // 
            this.dgvConsulta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsulta.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColProdMart,
            this.ColIngMart,
            this.ColFechMart,
            this.ColDiasMart});
            this.dgvConsulta.Location = new System.Drawing.Point(23, 178);
            this.dgvConsulta.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvConsulta.Name = "dgvConsulta";
            this.dgvConsulta.RowHeadersWidth = 51;
            this.dgvConsulta.Size = new System.Drawing.Size(582, 173);
            this.dgvConsulta.TabIndex = 0;
            // 
            // ColProdMart
            // 
            this.ColProdMart.HeaderText = "Producto";
            this.ColProdMart.MinimumWidth = 6;
            this.ColProdMart.Name = "ColProdMart";
            this.ColProdMart.ReadOnly = true;
            this.ColProdMart.Width = 125;
            // 
            // ColIngMart
            // 
            this.ColIngMart.HeaderText = "Ingrediente";
            this.ColIngMart.MinimumWidth = 6;
            this.ColIngMart.Name = "ColIngMart";
            this.ColIngMart.ReadOnly = true;
            this.ColIngMart.Width = 125;
            // 
            // ColFechMart
            // 
            this.ColFechMart.HeaderText = "Fecha de vto.";
            this.ColFechMart.MinimumWidth = 6;
            this.ColFechMart.Name = "ColFechMart";
            this.ColFechMart.ReadOnly = true;
            this.ColFechMart.Width = 125;
            // 
            // ColDiasMart
            // 
            this.ColDiasMart.HeaderText = "Dias para el vto. ";
            this.ColDiasMart.MinimumWidth = 6;
            this.ColDiasMart.Name = "ColDiasMart";
            this.ColDiasMart.ReadOnly = true;
            this.ColDiasMart.Width = 125;
            // 
            // rTxtBMart
            // 
            this.rTxtBMart.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rTxtBMart.Location = new System.Drawing.Point(47, 28);
            this.rTxtBMart.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rTxtBMart.Name = "rTxtBMart";
            this.rTxtBMart.Size = new System.Drawing.Size(535, 124);
            this.rTxtBMart.TabIndex = 1;
            this.rTxtBMart.Text = resources.GetString("rTxtBMart.Text");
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
            this.btnVolver.Location = new System.Drawing.Point(84, 381);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(88, 42);
            this.btnVolver.TabIndex = 9;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::GRUPO_5_TUP_PI.Properties.Resources.flecha_pequena_izquierda;
            this.pictureBox2.Location = new System.Drawing.Point(38, 387);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(40, 36);
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // ConsultaVencimientos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(631, 450);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.rTxtBMart);
            this.Controls.Add(this.dgvConsulta);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ConsultaVencimientos";
            this.Text = "ConsultaVencimientos";
            this.Load += new System.EventHandler(this.ConsultaVencimientos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsulta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvConsulta;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProdMart;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIngMart;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFechMart;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDiasMart;
        private System.Windows.Forms.RichTextBox rTxtBMart;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}