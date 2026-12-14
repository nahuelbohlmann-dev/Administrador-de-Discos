namespace Administrador_de_Discos
{
    partial class FrmDiscos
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
            this.dgvDiscos = new System.Windows.Forms.DataGridView();
            this.pbDisco = new System.Windows.Forms.PictureBox();
            this.btnAltaDisco = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnDesactivar = new System.Windows.Forms.Button();
            this.lblFiltroRapido = new System.Windows.Forms.Label();
            this.txtFiltroRapido = new System.Windows.Forms.TextBox();
            this.lblCampo = new System.Windows.Forms.Label();
            this.cboCampo = new System.Windows.Forms.ComboBox();
            this.lblCriterio = new System.Windows.Forms.Label();
            this.cboCriterio = new System.Windows.Forms.ComboBox();
            this.lblFiltroAvanzado = new System.Windows.Forms.Label();
            this.txtFiltroAvanzado = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dtpFiltroFecha = new System.Windows.Forms.DateTimePicker();
            this.nudFiltroAnio = new System.Windows.Forms.NumericUpDown();
            this.nudFiltroMes = new System.Windows.Forms.NumericUpDown();
            this.btnNuevoFormato = new System.Windows.Forms.Button();
            this.gbGenero = new System.Windows.Forms.GroupBox();
            this.btnModificarGenero = new System.Windows.Forms.Button();
            this.btnNuevoGenero = new System.Windows.Forms.Button();
            this.gbFormato = new System.Windows.Forms.GroupBox();
            this.btnModificarFormato = new System.Windows.Forms.Button();
            this.lblVista = new System.Windows.Forms.Label();
            this.cbxVista = new System.Windows.Forms.ComboBox();
            this.dgvGenero = new System.Windows.Forms.DataGridView();
            this.dgvFormato = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDisco)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiltroAnio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiltroMes)).BeginInit();
            this.gbGenero.SuspendLayout();
            this.gbFormato.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGenero)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFormato)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDiscos
            // 
            this.dgvDiscos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiscos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvDiscos.Location = new System.Drawing.Point(24, 91);
            this.dgvDiscos.MultiSelect = false;
            this.dgvDiscos.Name = "dgvDiscos";
            this.dgvDiscos.RowHeadersWidth = 51;
            this.dgvDiscos.RowTemplate.Height = 24;
            this.dgvDiscos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiscos.Size = new System.Drawing.Size(779, 326);
            this.dgvDiscos.TabIndex = 0;
            this.dgvDiscos.SelectionChanged += new System.EventHandler(this.dgvDiscos_SelectionChanged);
            // 
            // pbDisco
            // 
            this.pbDisco.Location = new System.Drawing.Point(809, 91);
            this.pbDisco.Name = "pbDisco";
            this.pbDisco.Size = new System.Drawing.Size(293, 251);
            this.pbDisco.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbDisco.TabIndex = 1;
            this.pbDisco.TabStop = false;
            // 
            // btnAltaDisco
            // 
            this.btnAltaDisco.Location = new System.Drawing.Point(24, 433);
            this.btnAltaDisco.Name = "btnAltaDisco";
            this.btnAltaDisco.Size = new System.Drawing.Size(97, 36);
            this.btnAltaDisco.TabIndex = 2;
            this.btnAltaDisco.Text = "Agregar";
            this.btnAltaDisco.UseVisualStyleBackColor = true;
            this.btnAltaDisco.Click += new System.EventHandler(this.btnAltaDisco_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(143, 433);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(97, 36);
            this.btnModificar.TabIndex = 3;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(263, 433);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(97, 36);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnDesactivar
            // 
            this.btnDesactivar.Location = new System.Drawing.Point(386, 433);
            this.btnDesactivar.Name = "btnDesactivar";
            this.btnDesactivar.Size = new System.Drawing.Size(97, 36);
            this.btnDesactivar.TabIndex = 5;
            this.btnDesactivar.Text = "Dar de baja";
            this.btnDesactivar.UseVisualStyleBackColor = true;
            this.btnDesactivar.Click += new System.EventHandler(this.btnDesactivar_Click);
            // 
            // lblFiltroRapido
            // 
            this.lblFiltroRapido.AutoSize = true;
            this.lblFiltroRapido.Location = new System.Drawing.Point(260, 56);
            this.lblFiltroRapido.Name = "lblFiltroRapido";
            this.lblFiltroRapido.Size = new System.Drawing.Size(69, 32);
            this.lblFiltroRapido.TabIndex = 6;
            this.lblFiltroRapido.Text = "Busqueda\r\n  rapida";
            // 
            // txtFiltroRapido
            // 
            this.txtFiltroRapido.Location = new System.Drawing.Point(334, 63);
            this.txtFiltroRapido.Name = "txtFiltroRapido";
            this.txtFiltroRapido.Size = new System.Drawing.Size(269, 22);
            this.txtFiltroRapido.TabIndex = 7;
            this.txtFiltroRapido.TextChanged += new System.EventHandler(this.txtFiltroRapido_TextChanged);
            // 
            // lblCampo
            // 
            this.lblCampo.AutoSize = true;
            this.lblCampo.Location = new System.Drawing.Point(24, 532);
            this.lblCampo.Name = "lblCampo";
            this.lblCampo.Size = new System.Drawing.Size(51, 16);
            this.lblCampo.TabIndex = 8;
            this.lblCampo.Text = "Campo";
            // 
            // cboCampo
            // 
            this.cboCampo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCampo.FormattingEnabled = true;
            this.cboCampo.Location = new System.Drawing.Point(74, 529);
            this.cboCampo.Name = "cboCampo";
            this.cboCampo.Size = new System.Drawing.Size(155, 24);
            this.cboCampo.TabIndex = 9;
            this.cboCampo.SelectedIndexChanged += new System.EventHandler(this.cboCampo_SelectedIndexChanged);
            // 
            // lblCriterio
            // 
            this.lblCriterio.AutoSize = true;
            this.lblCriterio.Location = new System.Drawing.Point(260, 532);
            this.lblCriterio.Name = "lblCriterio";
            this.lblCriterio.Size = new System.Drawing.Size(49, 16);
            this.lblCriterio.TabIndex = 10;
            this.lblCriterio.Text = "Criterio";
            // 
            // cboCriterio
            // 
            this.cboCriterio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCriterio.FormattingEnabled = true;
            this.cboCriterio.Location = new System.Drawing.Point(315, 529);
            this.cboCriterio.Name = "cboCriterio";
            this.cboCriterio.Size = new System.Drawing.Size(212, 24);
            this.cboCriterio.TabIndex = 11;
            this.cboCriterio.SelectedIndexChanged += new System.EventHandler(this.cboCriterio_SelectedIndexChanged);
            // 
            // lblFiltroAvanzado
            // 
            this.lblFiltroAvanzado.AutoSize = true;
            this.lblFiltroAvanzado.Location = new System.Drawing.Point(566, 532);
            this.lblFiltroAvanzado.Name = "lblFiltroAvanzado";
            this.lblFiltroAvanzado.Size = new System.Drawing.Size(36, 16);
            this.lblFiltroAvanzado.TabIndex = 12;
            this.lblFiltroAvanzado.Text = "Filtro";
            // 
            // txtFiltroAvanzado
            // 
            this.txtFiltroAvanzado.Location = new System.Drawing.Point(608, 529);
            this.txtFiltroAvanzado.Name = "txtFiltroAvanzado";
            this.txtFiltroAvanzado.Size = new System.Drawing.Size(195, 22);
            this.txtFiltroAvanzado.TabIndex = 13;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(827, 532);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(91, 23);
            this.btnBuscar.TabIndex = 14;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // dtpFiltroFecha
            // 
            this.dtpFiltroFecha.Location = new System.Drawing.Point(608, 531);
            this.dtpFiltroFecha.Name = "dtpFiltroFecha";
            this.dtpFiltroFecha.Size = new System.Drawing.Size(213, 22);
            this.dtpFiltroFecha.TabIndex = 15;
            // 
            // nudFiltroAnio
            // 
            this.nudFiltroAnio.Location = new System.Drawing.Point(609, 532);
            this.nudFiltroAnio.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudFiltroAnio.Minimum = new decimal(new int[] {
            1950,
            0,
            0,
            0});
            this.nudFiltroAnio.Name = "nudFiltroAnio";
            this.nudFiltroAnio.Size = new System.Drawing.Size(212, 22);
            this.nudFiltroAnio.TabIndex = 16;
            this.nudFiltroAnio.Value = new decimal(new int[] {
            1950,
            0,
            0,
            0});
            // 
            // nudFiltroMes
            // 
            this.nudFiltroMes.Location = new System.Drawing.Point(609, 532);
            this.nudFiltroMes.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudFiltroMes.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudFiltroMes.Name = "nudFiltroMes";
            this.nudFiltroMes.Size = new System.Drawing.Size(212, 22);
            this.nudFiltroMes.TabIndex = 17;
            this.nudFiltroMes.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnNuevoFormato
            // 
            this.btnNuevoFormato.Location = new System.Drawing.Point(6, 21);
            this.btnNuevoFormato.Name = "btnNuevoFormato";
            this.btnNuevoFormato.Size = new System.Drawing.Size(88, 33);
            this.btnNuevoFormato.TabIndex = 19;
            this.btnNuevoFormato.Text = "Nuevo";
            this.btnNuevoFormato.UseVisualStyleBackColor = true;
            this.btnNuevoFormato.Click += new System.EventHandler(this.btnNuevoFormato_Click);
            // 
            // gbGenero
            // 
            this.gbGenero.BackColor = System.Drawing.SystemColors.Control;
            this.gbGenero.Controls.Add(this.btnModificarGenero);
            this.gbGenero.Controls.Add(this.btnNuevoGenero);
            this.gbGenero.Location = new System.Drawing.Point(609, 12);
            this.gbGenero.Name = "gbGenero";
            this.gbGenero.Size = new System.Drawing.Size(212, 71);
            this.gbGenero.TabIndex = 20;
            this.gbGenero.TabStop = false;
            this.gbGenero.Text = "Genero";
            // 
            // btnModificarGenero
            // 
            this.btnModificarGenero.Location = new System.Drawing.Point(106, 21);
            this.btnModificarGenero.Name = "btnModificarGenero";
            this.btnModificarGenero.Size = new System.Drawing.Size(88, 33);
            this.btnModificarGenero.TabIndex = 19;
            this.btnModificarGenero.Text = "Modificar";
            this.btnModificarGenero.UseVisualStyleBackColor = true;
            this.btnModificarGenero.Click += new System.EventHandler(this.btnModificarGenero_Click);
            // 
            // btnNuevoGenero
            // 
            this.btnNuevoGenero.Location = new System.Drawing.Point(6, 21);
            this.btnNuevoGenero.Name = "btnNuevoGenero";
            this.btnNuevoGenero.Size = new System.Drawing.Size(88, 33);
            this.btnNuevoGenero.TabIndex = 18;
            this.btnNuevoGenero.Text = "Nuevo";
            this.btnNuevoGenero.UseVisualStyleBackColor = true;
            this.btnNuevoGenero.Click += new System.EventHandler(this.btnNuevoGenero_Click);
            // 
            // gbFormato
            // 
            this.gbFormato.Controls.Add(this.btnModificarFormato);
            this.gbFormato.Controls.Add(this.btnNuevoFormato);
            this.gbFormato.Location = new System.Drawing.Point(827, 14);
            this.gbFormato.Name = "gbFormato";
            this.gbFormato.Size = new System.Drawing.Size(212, 71);
            this.gbFormato.TabIndex = 21;
            this.gbFormato.TabStop = false;
            this.gbFormato.Text = "Formato";
            // 
            // btnModificarFormato
            // 
            this.btnModificarFormato.Location = new System.Drawing.Point(109, 21);
            this.btnModificarFormato.Name = "btnModificarFormato";
            this.btnModificarFormato.Size = new System.Drawing.Size(88, 33);
            this.btnModificarFormato.TabIndex = 20;
            this.btnModificarFormato.Text = "Modificar";
            this.btnModificarFormato.UseVisualStyleBackColor = true;
            this.btnModificarFormato.Click += new System.EventHandler(this.btnModificarFormato_Click);
            // 
            // lblVista
            // 
            this.lblVista.AutoSize = true;
            this.lblVista.Location = new System.Drawing.Point(13, 66);
            this.lblVista.Name = "lblVista";
            this.lblVista.Size = new System.Drawing.Size(37, 16);
            this.lblVista.TabIndex = 22;
            this.lblVista.Text = "Vista";
            // 
            // cbxVista
            // 
            this.cbxVista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxVista.FormattingEnabled = true;
            this.cbxVista.Location = new System.Drawing.Point(57, 63);
            this.cbxVista.Name = "cbxVista";
            this.cbxVista.Size = new System.Drawing.Size(197, 24);
            this.cbxVista.TabIndex = 23;
            this.cbxVista.SelectedIndexChanged += new System.EventHandler(this.cbxVista_SelectedIndexChanged);
            // 
            // dgvGenero
            // 
            this.dgvGenero.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGenero.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvGenero.Location = new System.Drawing.Point(24, 93);
            this.dgvGenero.MultiSelect = false;
            this.dgvGenero.Name = "dgvGenero";
            this.dgvGenero.RowHeadersWidth = 51;
            this.dgvGenero.RowTemplate.Height = 24;
            this.dgvGenero.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGenero.Size = new System.Drawing.Size(779, 326);
            this.dgvGenero.TabIndex = 24;
            this.dgvGenero.SelectionChanged += new System.EventHandler(this.dgvGenero_SelectionChanged);
            // 
            // dgvFormato
            // 
            this.dgvFormato.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFormato.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvFormato.Location = new System.Drawing.Point(24, 93);
            this.dgvFormato.MultiSelect = false;
            this.dgvFormato.Name = "dgvFormato";
            this.dgvFormato.RowHeadersWidth = 51;
            this.dgvFormato.RowTemplate.Height = 24;
            this.dgvFormato.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFormato.Size = new System.Drawing.Size(779, 326);
            this.dgvFormato.TabIndex = 25;
            this.dgvFormato.SelectionChanged += new System.EventHandler(this.dgvFormato_SelectionChanged);
            // 
            // FrmDiscos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 616);
            this.Controls.Add(this.dgvFormato);
            this.Controls.Add(this.dgvGenero);
            this.Controls.Add(this.cbxVista);
            this.Controls.Add(this.lblVista);
            this.Controls.Add(this.gbFormato);
            this.Controls.Add(this.gbGenero);
            this.Controls.Add(this.nudFiltroMes);
            this.Controls.Add(this.nudFiltroAnio);
            this.Controls.Add(this.dtpFiltroFecha);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtFiltroAvanzado);
            this.Controls.Add(this.lblFiltroAvanzado);
            this.Controls.Add(this.cboCriterio);
            this.Controls.Add(this.lblCriterio);
            this.Controls.Add(this.cboCampo);
            this.Controls.Add(this.lblCampo);
            this.Controls.Add(this.txtFiltroRapido);
            this.Controls.Add(this.lblFiltroRapido);
            this.Controls.Add(this.btnDesactivar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnAltaDisco);
            this.Controls.Add(this.pbDisco);
            this.Controls.Add(this.dgvDiscos);
            this.Name = "FrmDiscos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DISCOS";
            this.Load += new System.EventHandler(this.FrmDiscos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDisco)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiltroAnio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiltroMes)).EndInit();
            this.gbGenero.ResumeLayout(false);
            this.gbFormato.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGenero)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFormato)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDiscos;
        private System.Windows.Forms.PictureBox pbDisco;
        private System.Windows.Forms.Button btnAltaDisco;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnDesactivar;
        private System.Windows.Forms.Label lblFiltroRapido;
        private System.Windows.Forms.TextBox txtFiltroRapido;
        private System.Windows.Forms.Label lblCampo;
        private System.Windows.Forms.ComboBox cboCampo;
        private System.Windows.Forms.Label lblCriterio;
        private System.Windows.Forms.ComboBox cboCriterio;
        private System.Windows.Forms.Label lblFiltroAvanzado;
        private System.Windows.Forms.TextBox txtFiltroAvanzado;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DateTimePicker dtpFiltroFecha;
        private System.Windows.Forms.NumericUpDown nudFiltroAnio;
        private System.Windows.Forms.NumericUpDown nudFiltroMes;
        private System.Windows.Forms.Button btnNuevoFormato;
        private System.Windows.Forms.GroupBox gbGenero;
        private System.Windows.Forms.Button btnModificarGenero;
        private System.Windows.Forms.Button btnNuevoGenero;
        private System.Windows.Forms.GroupBox gbFormato;
        private System.Windows.Forms.Button btnModificarFormato;
        private System.Windows.Forms.Label lblVista;
        private System.Windows.Forms.ComboBox cbxVista;
        private System.Windows.Forms.DataGridView dgvGenero;
        private System.Windows.Forms.DataGridView dgvFormato;
    }
}

