namespace Vehiculos
{
    partial class frm_vehiculos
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_vehiculos));
            this.lbl_tituloParking = new System.Windows.Forms.Label();
            this.dgv_vehiculos = new System.Windows.Forms.DataGridView();
            this.il_botones = new System.Windows.Forms.ImageList(this.components);
            this.btn_salir = new System.Windows.Forms.Button();
            this.gb_op = new System.Windows.Forms.GroupBox();
            this.btn_quitarFiltro = new System.Windows.Forms.Button();
            this.btn_filtrar = new System.Windows.Forms.Button();
            this.txt_filtroMatricula = new System.Windows.Forms.TextBox();
            this.lbl_filtroMatricula = new System.Windows.Forms.Label();
            this.btn_listar = new System.Windows.Forms.Button();
            this.btn_agregar = new System.Windows.Forms.Button();
            this.btn_borrar = new System.Windows.Forms.Button();
            this.btn_editar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_vehiculos)).BeginInit();
            this.gb_op.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_tituloParking
            // 
            this.lbl_tituloParking.AutoSize = true;
            this.lbl_tituloParking.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tituloParking.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lbl_tituloParking.Location = new System.Drawing.Point(389, 9);
            this.lbl_tituloParking.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tituloParking.Name = "lbl_tituloParking";
            this.lbl_tituloParking.Size = new System.Drawing.Size(394, 51);
            this.lbl_tituloParking.TabIndex = 2;
            this.lbl_tituloParking.Text = "Registro vehículos";
            // 
            // dgv_vehiculos
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.dgv_vehiculos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_vehiculos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_vehiculos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_vehiculos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(169)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_vehiculos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_vehiculos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_vehiculos.EnableHeadersVisualStyles = false;
            this.dgv_vehiculos.Location = new System.Drawing.Point(12, 196);
            this.dgv_vehiculos.MultiSelect = false;
            this.dgv_vehiculos.Name = "dgv_vehiculos";
            this.dgv_vehiculos.ReadOnly = true;
            this.dgv_vehiculos.RowHeadersWidth = 51;
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            this.dgv_vehiculos.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_vehiculos.RowTemplate.Height = 24;
            this.dgv_vehiculos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_vehiculos.Size = new System.Drawing.Size(1139, 409);
            this.dgv_vehiculos.TabIndex = 3;
            // 
            // il_botones
            // 
            this.il_botones.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("il_botones.ImageStream")));
            this.il_botones.TransparentColor = System.Drawing.Color.Transparent;
            this.il_botones.Images.SetKeyName(0, "lista.png");
            this.il_botones.Images.SetKeyName(1, "boton-agregar.png");
            this.il_botones.Images.SetKeyName(2, "borrar.png");
            this.il_botones.Images.SetKeyName(3, "cerrar-sesion.png");
            this.il_botones.Images.SetKeyName(4, "editar-texto.png");
            this.il_botones.Images.SetKeyName(5, "disquete.png");
            this.il_botones.Images.SetKeyName(6, "filtrar.png");
            this.il_botones.Images.SetKeyName(7, "quitar-filtro.png");
            // 
            // btn_salir
            // 
            this.btn_salir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_salir.ImageIndex = 3;
            this.btn_salir.ImageList = this.il_botones;
            this.btn_salir.Location = new System.Drawing.Point(644, 101);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(127, 67);
            this.btn_salir.TabIndex = 11;
            this.btn_salir.Text = "Salir";
            this.btn_salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_salir.UseVisualStyleBackColor = true;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // gb_op
            // 
            this.gb_op.Controls.Add(this.btn_quitarFiltro);
            this.gb_op.Controls.Add(this.btn_filtrar);
            this.gb_op.Controls.Add(this.txt_filtroMatricula);
            this.gb_op.Controls.Add(this.lbl_filtroMatricula);
            this.gb_op.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_op.ForeColor = System.Drawing.SystemColors.Highlight;
            this.gb_op.Location = new System.Drawing.Point(920, 9);
            this.gb_op.Name = "gb_op";
            this.gb_op.Size = new System.Drawing.Size(218, 178);
            this.gb_op.TabIndex = 12;
            this.gb_op.TabStop = false;
            this.gb_op.Text = "Filtros";
            // 
            // btn_quitarFiltro
            // 
            this.btn_quitarFiltro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_quitarFiltro.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_quitarFiltro.ImageIndex = 7;
            this.btn_quitarFiltro.ImageList = this.il_botones;
            this.btn_quitarFiltro.Location = new System.Drawing.Point(10, 92);
            this.btn_quitarFiltro.Name = "btn_quitarFiltro";
            this.btn_quitarFiltro.Size = new System.Drawing.Size(191, 67);
            this.btn_quitarFiltro.TabIndex = 13;
            this.btn_quitarFiltro.Text = "Quitar filtro";
            this.btn_quitarFiltro.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_quitarFiltro.UseVisualStyleBackColor = true;
            this.btn_quitarFiltro.Click += new System.EventHandler(this.btn_quitarFiltro_Click);
            // 
            // btn_filtrar
            // 
            this.btn_filtrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_filtrar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_filtrar.ImageIndex = 6;
            this.btn_filtrar.ImageList = this.il_botones;
            this.btn_filtrar.Location = new System.Drawing.Point(10, 92);
            this.btn_filtrar.Name = "btn_filtrar";
            this.btn_filtrar.Size = new System.Drawing.Size(191, 67);
            this.btn_filtrar.TabIndex = 11;
            this.btn_filtrar.Text = "Filtrar";
            this.btn_filtrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_filtrar.UseVisualStyleBackColor = true;
            this.btn_filtrar.Click += new System.EventHandler(this.btn_filtrar_Click);
            // 
            // txt_filtroMatricula
            // 
            this.txt_filtroMatricula.Location = new System.Drawing.Point(10, 59);
            this.txt_filtroMatricula.Name = "txt_filtroMatricula";
            this.txt_filtroMatricula.Size = new System.Drawing.Size(191, 27);
            this.txt_filtroMatricula.TabIndex = 5;
            this.txt_filtroMatricula.TextChanged += new System.EventHandler(this.txt_filtroMatricula_TextChanged);
            // 
            // lbl_filtroMatricula
            // 
            this.lbl_filtroMatricula.AutoSize = true;
            this.lbl_filtroMatricula.Location = new System.Drawing.Point(6, 36);
            this.lbl_filtroMatricula.Name = "lbl_filtroMatricula";
            this.lbl_filtroMatricula.Size = new System.Drawing.Size(87, 20);
            this.lbl_filtroMatricula.TabIndex = 4;
            this.lbl_filtroMatricula.Text = "Matricula";
            // 
            // btn_listar
            // 
            this.btn_listar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_listar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_listar.ImageIndex = 0;
            this.btn_listar.ImageList = this.il_botones;
            this.btn_listar.Location = new System.Drawing.Point(12, 101);
            this.btn_listar.Name = "btn_listar";
            this.btn_listar.Size = new System.Drawing.Size(127, 67);
            this.btn_listar.TabIndex = 8;
            this.btn_listar.Text = "Listar";
            this.btn_listar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_listar.UseVisualStyleBackColor = true;
            this.btn_listar.Click += new System.EventHandler(this.btn_listar_Click);
            // 
            // btn_agregar
            // 
            this.btn_agregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_agregar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_agregar.ImageIndex = 1;
            this.btn_agregar.ImageList = this.il_botones;
            this.btn_agregar.Location = new System.Drawing.Point(167, 101);
            this.btn_agregar.Name = "btn_agregar";
            this.btn_agregar.Size = new System.Drawing.Size(127, 67);
            this.btn_agregar.TabIndex = 9;
            this.btn_agregar.Text = "Agregar";
            this.btn_agregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_agregar.UseVisualStyleBackColor = true;
            this.btn_agregar.Click += new System.EventHandler(this.btn_agregar_Click);
            // 
            // btn_borrar
            // 
            this.btn_borrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_borrar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_borrar.ImageIndex = 2;
            this.btn_borrar.ImageList = this.il_botones;
            this.btn_borrar.Location = new System.Drawing.Point(486, 101);
            this.btn_borrar.Name = "btn_borrar";
            this.btn_borrar.Size = new System.Drawing.Size(127, 67);
            this.btn_borrar.TabIndex = 10;
            this.btn_borrar.Text = "Borrar";
            this.btn_borrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_borrar.UseVisualStyleBackColor = true;
            this.btn_borrar.Click += new System.EventHandler(this.btn_borrar_Click);
            // 
            // btn_editar
            // 
            this.btn_editar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_editar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_editar.ImageIndex = 4;
            this.btn_editar.ImageList = this.il_botones;
            this.btn_editar.Location = new System.Drawing.Point(328, 101);
            this.btn_editar.Name = "btn_editar";
            this.btn_editar.Size = new System.Drawing.Size(127, 67);
            this.btn_editar.TabIndex = 12;
            this.btn_editar.Text = "Editar";
            this.btn_editar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_editar.UseVisualStyleBackColor = true;
            this.btn_editar.Click += new System.EventHandler(this.btn_editar_Click);
            // 
            // frm_vehiculos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1163, 630);
            this.ControlBox = false;
            this.Controls.Add(this.btn_editar);
            this.Controls.Add(this.gb_op);
            this.Controls.Add(this.btn_borrar);
            this.Controls.Add(this.btn_salir);
            this.Controls.Add(this.btn_agregar);
            this.Controls.Add(this.btn_listar);
            this.Controls.Add(this.dgv_vehiculos);
            this.Controls.Add(this.lbl_tituloParking);
            this.Name = "frm_vehiculos";
            this.Text = "Vehiculos";
            this.Load += new System.EventHandler(this.frm_vehiculos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_vehiculos)).EndInit();
            this.gb_op.ResumeLayout(false);
            this.gb_op.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_tituloParking;
        private System.Windows.Forms.DataGridView dgv_vehiculos;
        private System.Windows.Forms.ImageList il_botones;
        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.GroupBox gb_op;
        private System.Windows.Forms.TextBox txt_filtroMatricula;
        private System.Windows.Forms.Label lbl_filtroMatricula;
        private System.Windows.Forms.Button btn_filtrar;
        private System.Windows.Forms.Button btn_quitarFiltro;
        private System.Windows.Forms.Button btn_listar;
        private System.Windows.Forms.Button btn_agregar;
        private System.Windows.Forms.Button btn_borrar;
        private System.Windows.Forms.Button btn_editar;
    }
}