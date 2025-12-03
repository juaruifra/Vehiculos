namespace Vehiculos
{
    partial class frm_tiposVehiculo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_tiposVehiculo));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbl_tituloParking = new System.Windows.Forms.Label();
            this.il_botones = new System.Windows.Forms.ImageList(this.components);
            this.btn_listar = new System.Windows.Forms.Button();
            this.btn_agregar = new System.Windows.Forms.Button();
            this.btn_borrar = new System.Windows.Forms.Button();
            this.btn_salir = new System.Windows.Forms.Button();
            this.btn_editar = new System.Windows.Forms.Button();
            this.dgv_tiposVehiculo = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tiposVehiculo)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_tituloParking
            // 
            this.lbl_tituloParking.AutoSize = true;
            this.lbl_tituloParking.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tituloParking.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lbl_tituloParking.Location = new System.Drawing.Point(284, 9);
            this.lbl_tituloParking.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tituloParking.Name = "lbl_tituloParking";
            this.lbl_tituloParking.Size = new System.Drawing.Size(382, 51);
            this.lbl_tituloParking.TabIndex = 1;
            this.lbl_tituloParking.Text = "Tipos de Vehículo";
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
            // 
            // btn_listar
            // 
            this.btn_listar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_listar.ImageIndex = 0;
            this.btn_listar.ImageList = this.il_botones;
            this.btn_listar.Location = new System.Drawing.Point(12, 87);
            this.btn_listar.Name = "btn_listar";
            this.btn_listar.Size = new System.Drawing.Size(127, 67);
            this.btn_listar.TabIndex = 3;
            this.btn_listar.Text = "Listar";
            this.btn_listar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_listar.UseVisualStyleBackColor = true;
            this.btn_listar.Click += new System.EventHandler(this.btn_listar_Click);
            // 
            // btn_agregar
            // 
            this.btn_agregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_agregar.ImageIndex = 1;
            this.btn_agregar.ImageList = this.il_botones;
            this.btn_agregar.Location = new System.Drawing.Point(12, 181);
            this.btn_agregar.Name = "btn_agregar";
            this.btn_agregar.Size = new System.Drawing.Size(127, 67);
            this.btn_agregar.TabIndex = 4;
            this.btn_agregar.Text = "Agregar";
            this.btn_agregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_agregar.UseVisualStyleBackColor = true;
            this.btn_agregar.Click += new System.EventHandler(this.btn_agregar_Click);
            // 
            // btn_borrar
            // 
            this.btn_borrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_borrar.ImageIndex = 2;
            this.btn_borrar.ImageList = this.il_botones;
            this.btn_borrar.Location = new System.Drawing.Point(12, 365);
            this.btn_borrar.Name = "btn_borrar";
            this.btn_borrar.Size = new System.Drawing.Size(127, 67);
            this.btn_borrar.TabIndex = 5;
            this.btn_borrar.Text = "Borrar";
            this.btn_borrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_borrar.UseVisualStyleBackColor = true;
            this.btn_borrar.Click += new System.EventHandler(this.btn_borrar_Click);
            // 
            // btn_salir
            // 
            this.btn_salir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_salir.ImageIndex = 3;
            this.btn_salir.ImageList = this.il_botones;
            this.btn_salir.Location = new System.Drawing.Point(12, 455);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(127, 67);
            this.btn_salir.TabIndex = 6;
            this.btn_salir.Text = "Salir";
            this.btn_salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_salir.UseVisualStyleBackColor = true;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // btn_editar
            // 
            this.btn_editar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_editar.ImageIndex = 4;
            this.btn_editar.ImageList = this.il_botones;
            this.btn_editar.Location = new System.Drawing.Point(12, 272);
            this.btn_editar.Name = "btn_editar";
            this.btn_editar.Size = new System.Drawing.Size(127, 67);
            this.btn_editar.TabIndex = 7;
            this.btn_editar.Text = "Editar";
            this.btn_editar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_editar.UseVisualStyleBackColor = true;
            this.btn_editar.Click += new System.EventHandler(this.btn_editar_Click);
            // 
            // dgv_tiposVehiculo
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.dgv_tiposVehiculo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_tiposVehiculo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_tiposVehiculo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_tiposVehiculo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(169)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_tiposVehiculo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_tiposVehiculo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tiposVehiculo.EnableHeadersVisualStyles = false;
            this.dgv_tiposVehiculo.Location = new System.Drawing.Point(161, 87);
            this.dgv_tiposVehiculo.MultiSelect = false;
            this.dgv_tiposVehiculo.Name = "dgv_tiposVehiculo";
            this.dgv_tiposVehiculo.ReadOnly = true;
            this.dgv_tiposVehiculo.RowHeadersWidth = 51;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.dgv_tiposVehiculo.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_tiposVehiculo.RowTemplate.Height = 24;
            this.dgv_tiposVehiculo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_tiposVehiculo.Size = new System.Drawing.Size(812, 435);
            this.dgv_tiposVehiculo.TabIndex = 9;
            // 
            // frm_tiposVehiculo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(984, 534);
            this.ControlBox = false;
            this.Controls.Add(this.dgv_tiposVehiculo);
            this.Controls.Add(this.btn_editar);
            this.Controls.Add(this.btn_salir);
            this.Controls.Add(this.btn_borrar);
            this.Controls.Add(this.btn_agregar);
            this.Controls.Add(this.btn_listar);
            this.Controls.Add(this.lbl_tituloParking);
            this.Name = "frm_tiposVehiculo";
            this.Text = "Tipos vehículo";
            this.Load += new System.EventHandler(this.frm_tiposVehiculo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tiposVehiculo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_tituloParking;
        private System.Windows.Forms.ImageList il_botones;
        private System.Windows.Forms.Button btn_listar;
        private System.Windows.Forms.Button btn_agregar;
        private System.Windows.Forms.Button btn_borrar;
        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.Button btn_editar;
        private System.Windows.Forms.DataGridView dgv_tiposVehiculo;
    }
}