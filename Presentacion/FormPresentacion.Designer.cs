namespace GRUPO_5_TUP_PI
{
    partial class FormPresentacion
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPresentacion));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAcerca = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.soporteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.itemBorrar = new System.Windows.Forms.ToolStripMenuItem();
            this.añadirClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pedidosPorMesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.preferenciasClientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pedidosUltimoAnioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.repartidoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesPorGastoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vencimientosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.dgvPresentacion = new System.Windows.Forms.DataGridView();
            this.idcliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.baja = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.apellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.documento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipoDoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFiltroNom = new System.Windows.Forms.TextBox();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPresentacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.panel1.Controls.Add(this.pictureBox4);
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.btnAcerca);
            this.panel1.Controls.Add(this.btnSalir);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Controls.Add(this.menuStrip2);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(237, 451);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(39, 48);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(49, 49);
            this.pictureBox4.TabIndex = 6;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::GRUPO_5_TUP_PI.Properties.Resources.usuarios;
            this.pictureBox3.Location = new System.Drawing.Point(25, 296);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(37, 36);
            this.pictureBox3.TabIndex = 5;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GRUPO_5_TUP_PI.Properties.Resources.salida;
            this.pictureBox1.Location = new System.Drawing.Point(24, 365);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(38, 34);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // btnAcerca
            // 
            this.btnAcerca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.btnAcerca.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.btnAcerca.FlatAppearance.BorderSize = 0;
            this.btnAcerca.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnAcerca.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnAcerca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcerca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcerca.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAcerca.Location = new System.Drawing.Point(3, 282);
            this.btnAcerca.Name = "btnAcerca";
            this.btnAcerca.Size = new System.Drawing.Size(237, 65);
            this.btnAcerca.TabIndex = 3;
            this.btnAcerca.Text = "Acerca de";
            this.btnAcerca.UseVisualStyleBackColor = false;
            this.btnAcerca.Click += new System.EventHandler(this.btnAcerca_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.btnSalir.FlatAppearance.BorderSize = 0;
            this.btnSalir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(0, 353);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(237, 58);
            this.btnSalir.TabIndex = 0;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.soporteToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(80, 20, 0, 20);
            this.menuStrip1.Size = new System.Drawing.Size(237, 85);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            this.menuStrip1.MouseEnter += new System.EventHandler(this.menuStrip1_MouseEnter);
            this.menuStrip1.MouseLeave += new System.EventHandler(this.menuStrip1_MouseLeave);
            // 
            // soporteToolStripMenuItem
            // 
            this.soporteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemBorrar,
            this.añadirClienteToolStripMenuItem,
            this.consultasToolStripMenuItem,
            this.editarClienteToolStripMenuItem});
            this.soporteToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.soporteToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.soporteToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.soporteToolStripMenuItem.Name = "soporteToolStripMenuItem";
            this.soporteToolStripMenuItem.Padding = new System.Windows.Forms.Padding(4, 0, 4, 20);
            this.soporteToolStripMenuItem.Size = new System.Drawing.Size(82, 45);
            this.soporteToolStripMenuItem.Text = "Soporte";
            this.soporteToolStripMenuItem.Click += new System.EventHandler(this.soporteToolStripMenuItem_Click);
            // 
            // itemBorrar
            // 
            this.itemBorrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.itemBorrar.ForeColor = System.Drawing.Color.White;
            this.itemBorrar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.itemBorrar.Name = "itemBorrar";
            this.itemBorrar.Size = new System.Drawing.Size(189, 26);
            this.itemBorrar.Text = "Borrar Cliente";
            this.itemBorrar.Click += new System.EventHandler(this.itemBorrar_Click);
            this.itemBorrar.MouseEnter += new System.EventHandler(this.borrarClienteToolStripMenuItem_MouseEnter);
            this.itemBorrar.MouseLeave += new System.EventHandler(this.borrarClienteToolStripMenuItem_MouseLeave);
            // 
            // añadirClienteToolStripMenuItem
            // 
            this.añadirClienteToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.añadirClienteToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.añadirClienteToolStripMenuItem.Name = "añadirClienteToolStripMenuItem";
            this.añadirClienteToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.añadirClienteToolStripMenuItem.Text = "Añadir Cliente";
            this.añadirClienteToolStripMenuItem.Click += new System.EventHandler(this.añadirClienteToolStripMenuItem_Click);
            // 
            // consultasToolStripMenuItem
            // 
            this.consultasToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.consultasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pedidosPorMesToolStripMenuItem,
            this.preferenciasClientesToolStripMenuItem,
            this.pedidosUltimoAnioToolStripMenuItem,
            this.repartidoresToolStripMenuItem,
            this.clientesPorGastoToolStripMenuItem,
            this.vencimientosToolStripMenuItem});
            this.consultasToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.consultasToolStripMenuItem.Name = "consultasToolStripMenuItem";
            this.consultasToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.consultasToolStripMenuItem.Text = "Consultas ";
            this.consultasToolStripMenuItem.Click += new System.EventHandler(this.consultasToolStripMenuItem_Click);
            // 
            // pedidosPorMesToolStripMenuItem
            // 
            this.pedidosPorMesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.pedidosPorMesToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pedidosPorMesToolStripMenuItem.Name = "pedidosPorMesToolStripMenuItem";
            this.pedidosPorMesToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.pedidosPorMesToolStripMenuItem.Text = "Pedidos por mes";
            this.pedidosPorMesToolStripMenuItem.Click += new System.EventHandler(this.pedidosPorMesToolStripMenuItem_Click);
            // 
            // preferenciasClientesToolStripMenuItem
            // 
            this.preferenciasClientesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.preferenciasClientesToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.preferenciasClientesToolStripMenuItem.Name = "preferenciasClientesToolStripMenuItem";
            this.preferenciasClientesToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.preferenciasClientesToolStripMenuItem.Text = "Contactos y preferencias";
            this.preferenciasClientesToolStripMenuItem.Click += new System.EventHandler(this.preferenciasClientesToolStripMenuItem_Click);
            // 
            // pedidosUltimoAnioToolStripMenuItem
            // 
            this.pedidosUltimoAnioToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.pedidosUltimoAnioToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pedidosUltimoAnioToolStripMenuItem.Name = "pedidosUltimoAnioToolStripMenuItem";
            this.pedidosUltimoAnioToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.pedidosUltimoAnioToolStripMenuItem.Text = "Pedidos del último año";
            this.pedidosUltimoAnioToolStripMenuItem.Click += new System.EventHandler(this.pedidosUltimoAnioToolStripMenuItem_Click);
            // 
            // repartidoresToolStripMenuItem
            // 
            this.repartidoresToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.repartidoresToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.repartidoresToolStripMenuItem.Name = "repartidoresToolStripMenuItem";
            this.repartidoresToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.repartidoresToolStripMenuItem.Text = "Movimiento de repartidores";
            this.repartidoresToolStripMenuItem.Click += new System.EventHandler(this.repartidoresToolStripMenuItem_Click);
            // 
            // clientesPorGastoToolStripMenuItem
            // 
            this.clientesPorGastoToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.clientesPorGastoToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.clientesPorGastoToolStripMenuItem.Name = "clientesPorGastoToolStripMenuItem";
            this.clientesPorGastoToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.clientesPorGastoToolStripMenuItem.Text = "Clientes por gasto total";
            this.clientesPorGastoToolStripMenuItem.Click += new System.EventHandler(this.clientesPorGastoToolStripMenuItem_Click);
            // 
            // vencimientosToolStripMenuItem
            // 
            this.vencimientosToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.vencimientosToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.vencimientosToolStripMenuItem.Name = "vencimientosToolStripMenuItem";
            this.vencimientosToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.vencimientosToolStripMenuItem.Text = "Vencimiento de ingredientes";
            this.vencimientosToolStripMenuItem.Click += new System.EventHandler(this.vencimientosToolStripMenuItem_Click);
            // 
            // editarClienteToolStripMenuItem
            // 
            this.editarClienteToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(168)))), ((int)(((byte)(215)))));
            this.editarClienteToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.editarClienteToolStripMenuItem.Name = "editarClienteToolStripMenuItem";
            this.editarClienteToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.editarClienteToolStripMenuItem.Text = "Editar Cliente ";
            this.editarClienteToolStripMenuItem.Click += new System.EventHandler(this.editarClienteToolStripMenuItem_Click);
            // 
            // menuStrip2
            // 
            this.menuStrip2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(237, 24);
            this.menuStrip2.TabIndex = 2;
            this.menuStrip2.Text = "menuStrip2";
            this.menuStrip2.MouseEnter += new System.EventHandler(this.menuStrip2_MouseEnter);
            this.menuStrip2.MouseLeave += new System.EventHandler(this.menuStrip2_MouseLeave);
            // 
            // dgvPresentacion
            // 
            this.dgvPresentacion.AllowUserToAddRows = false;
            this.dgvPresentacion.AllowUserToDeleteRows = false;
            this.dgvPresentacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPresentacion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idcliente,
            this.alta,
            this.baja,
            this.nombre,
            this.apellido,
            this.documento,
            this.descripcion,
            this.tipoDoc});
            this.dgvPresentacion.Location = new System.Drawing.Point(246, 109);
            this.dgvPresentacion.Name = "dgvPresentacion";
            this.dgvPresentacion.ReadOnly = true;
            this.dgvPresentacion.Size = new System.Drawing.Size(757, 346);
            this.dgvPresentacion.TabIndex = 1;
            // 
            // idcliente
            // 
            this.idcliente.HeaderText = "Número Cliente";
            this.idcliente.Name = "idcliente";
            this.idcliente.ReadOnly = true;
            // 
            // alta
            // 
            this.alta.HeaderText = "Fecha Alta";
            this.alta.Name = "alta";
            this.alta.ReadOnly = true;
            // 
            // baja
            // 
            this.baja.HeaderText = "Fecha Baja";
            this.baja.Name = "baja";
            this.baja.ReadOnly = true;
            // 
            // nombre
            // 
            this.nombre.HeaderText = "Nombre";
            this.nombre.Name = "nombre";
            this.nombre.ReadOnly = true;
            // 
            // apellido
            // 
            this.apellido.HeaderText = "Apellido";
            this.apellido.Name = "apellido";
            this.apellido.ReadOnly = true;
            // 
            // documento
            // 
            this.documento.HeaderText = "Documento";
            this.documento.Name = "documento";
            this.documento.ReadOnly = true;
            // 
            // descripcion
            // 
            this.descripcion.HeaderText = "Tipo Documento";
            this.descripcion.Name = "descripcion";
            this.descripcion.ReadOnly = true;
            // 
            // tipoDoc
            // 
            this.tipoDoc.HeaderText = "Tipo de Documento";
            this.tipoDoc.Name = "tipoDoc";
            this.tipoDoc.ReadOnly = true;
            this.tipoDoc.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(259, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Apellido";
            // 
            // txtFiltroNom
            // 
            this.txtFiltroNom.Location = new System.Drawing.Point(330, 48);
            this.txtFiltroNom.Name = "txtFiltroNom";
            this.txtFiltroNom.Size = new System.Drawing.Size(174, 20);
            this.txtFiltroNom.TabIndex = 3;
            // 
            // btnConsultar
            // 
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.btnConsultar.FlatAppearance.BorderSize = 0;
            this.btnConsultar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnConsultar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(77)))), ((int)(((byte)(179)))));
            this.btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnConsultar.Location = new System.Drawing.Point(845, 34);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(146, 46);
            this.btnConsultar.TabIndex = 4;
            this.btnConsultar.Text = "Buscar/Actualizar";
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::GRUPO_5_TUP_PI.Properties.Resources.busqueda;
            this.pictureBox5.Location = new System.Drawing.Point(800, 45);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(39, 35);
            this.pictureBox5.TabIndex = 7;
            this.pictureBox5.TabStop = false;
            // 
            // FormPresentacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1015, 467);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.txtFiltroNom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvPresentacion);
            this.Controls.Add(this.panel1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormPresentacion";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPresentacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem soporteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem itemBorrar;
        private System.Windows.Forms.ToolStripMenuItem añadirClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultasToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.Button btnAcerca;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.ToolStripMenuItem editarClienteToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvPresentacion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFiltroNom;
        private System.Windows.Forms.DataGridViewTextBoxColumn idcliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn alta;
        private System.Windows.Forms.DataGridViewTextBoxColumn baja;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn apellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn documento;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipoDoc;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem pedidosPorMesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem preferenciasClientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pedidosUltimoAnioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem repartidoresToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientesPorGastoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vencimientosToolStripMenuItem;
    }
}

