namespace Vehiculos
{
    partial class frm_vehiculos_agregar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_vehiculos_agregar));
            this.il_botones = new System.Windows.Forms.ImageList(this.components);
            this.gb_Datos = new System.Windows.Forms.GroupBox();
            this.lbl_tipo = new System.Windows.Forms.Label();
            this.cmb_tipo = new System.Windows.Forms.ComboBox();
            this.txt_modelo = new System.Windows.Forms.TextBox();
            this.lbl_modelo = new System.Windows.Forms.Label();
            this.txt_marca = new System.Windows.Forms.TextBox();
            this.lbl_marca = new System.Windows.Forms.Label();
            this.txt_matricula = new System.Windows.Forms.TextBox();
            this.lbl_matricula = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btn_agregar = new System.Windows.Forms.Button();
            this.gb_Datos.SuspendLayout();
            this.SuspendLayout();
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
            this.il_botones.Images.SetKeyName(6, "close_17663893.png");
            // 
            // gb_Datos
            // 
            this.gb_Datos.Controls.Add(this.btnCancelar);
            this.gb_Datos.Controls.Add(this.btn_agregar);
            this.gb_Datos.Controls.Add(this.lbl_tipo);
            this.gb_Datos.Controls.Add(this.cmb_tipo);
            this.gb_Datos.Controls.Add(this.txt_modelo);
            this.gb_Datos.Controls.Add(this.lbl_modelo);
            this.gb_Datos.Controls.Add(this.txt_marca);
            this.gb_Datos.Controls.Add(this.lbl_marca);
            this.gb_Datos.Controls.Add(this.txt_matricula);
            this.gb_Datos.Controls.Add(this.lbl_matricula);
            this.gb_Datos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Datos.ForeColor = System.Drawing.SystemColors.Highlight;
            this.gb_Datos.Location = new System.Drawing.Point(21, 24);
            this.gb_Datos.Name = "gb_Datos";
            this.gb_Datos.Size = new System.Drawing.Size(488, 414);
            this.gb_Datos.TabIndex = 10;
            this.gb_Datos.TabStop = false;
            this.gb_Datos.Text = "Datos Vehiculo";
            // 
            // lbl_tipo
            // 
            this.lbl_tipo.AutoSize = true;
            this.lbl_tipo.Location = new System.Drawing.Point(246, 102);
            this.lbl_tipo.Name = "lbl_tipo";
            this.lbl_tipo.Size = new System.Drawing.Size(45, 20);
            this.lbl_tipo.TabIndex = 7;
            this.lbl_tipo.Text = "Tipo";
            // 
            // cmb_tipo
            // 
            this.cmb_tipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_tipo.FormattingEnabled = true;
            this.cmb_tipo.Location = new System.Drawing.Point(250, 125);
            this.cmb_tipo.Name = "cmb_tipo";
            this.cmb_tipo.Size = new System.Drawing.Size(212, 28);
            this.cmb_tipo.TabIndex = 6;
            // 
            // txt_modelo
            // 
            this.txt_modelo.Location = new System.Drawing.Point(17, 126);
            this.txt_modelo.Name = "txt_modelo";
            this.txt_modelo.Size = new System.Drawing.Size(212, 27);
            this.txt_modelo.TabIndex = 5;
            // 
            // lbl_modelo
            // 
            this.lbl_modelo.AutoSize = true;
            this.lbl_modelo.Location = new System.Drawing.Point(13, 103);
            this.lbl_modelo.Name = "lbl_modelo";
            this.lbl_modelo.Size = new System.Drawing.Size(69, 20);
            this.lbl_modelo.TabIndex = 4;
            this.lbl_modelo.Text = "Modelo";
            // 
            // txt_marca
            // 
            this.txt_marca.Location = new System.Drawing.Point(250, 59);
            this.txt_marca.Name = "txt_marca";
            this.txt_marca.Size = new System.Drawing.Size(212, 27);
            this.txt_marca.TabIndex = 3;
            // 
            // lbl_marca
            // 
            this.lbl_marca.AutoSize = true;
            this.lbl_marca.Location = new System.Drawing.Point(246, 36);
            this.lbl_marca.Name = "lbl_marca";
            this.lbl_marca.Size = new System.Drawing.Size(61, 20);
            this.lbl_marca.TabIndex = 2;
            this.lbl_marca.Text = "Marca";
            // 
            // txt_matricula
            // 
            this.txt_matricula.Location = new System.Drawing.Point(17, 59);
            this.txt_matricula.Name = "txt_matricula";
            this.txt_matricula.Size = new System.Drawing.Size(212, 27);
            this.txt_matricula.TabIndex = 1;
            // 
            // lbl_matricula
            // 
            this.lbl_matricula.AutoSize = true;
            this.lbl_matricula.Location = new System.Drawing.Point(13, 36);
            this.lbl_matricula.Name = "lbl_matricula";
            this.lbl_matricula.Size = new System.Drawing.Size(87, 20);
            this.lbl_matricula.TabIndex = 0;
            this.lbl_matricula.Text = "Matricula";
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCancelar.ImageIndex = 6;
            this.btnCancelar.ImageList = this.il_botones;
            this.btnCancelar.Location = new System.Drawing.Point(222, 306);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(117, 78);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btn_agregar
            // 
            this.btn_agregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btn_agregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_agregar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_agregar.ImageIndex = 5;
            this.btn_agregar.ImageList = this.il_botones;
            this.btn_agregar.Location = new System.Drawing.Point(345, 306);
            this.btn_agregar.Name = "btn_agregar";
            this.btn_agregar.Size = new System.Drawing.Size(117, 78);
            this.btn_agregar.TabIndex = 8;
            this.btn_agregar.Text = "Guardar";
            this.btn_agregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_agregar.UseVisualStyleBackColor = false;
            this.btn_agregar.Click += new System.EventHandler(this.btn_agregar_Click);
            // 
            // frm_vehiculos_agregar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(537, 450);
            this.ControlBox = false;
            this.Controls.Add(this.gb_Datos);
            this.Name = "frm_vehiculos_agregar";
            this.Text = "Agregar Vehiculo";
            this.Load += new System.EventHandler(this.frm_vehiculos_agregar_Load);
            this.gb_Datos.ResumeLayout(false);
            this.gb_Datos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList il_botones;
        private System.Windows.Forms.GroupBox gb_Datos;
        private System.Windows.Forms.Label lbl_tipo;
        private System.Windows.Forms.ComboBox cmb_tipo;
        private System.Windows.Forms.TextBox txt_modelo;
        private System.Windows.Forms.Label lbl_modelo;
        private System.Windows.Forms.TextBox txt_marca;
        private System.Windows.Forms.Label lbl_marca;
        private System.Windows.Forms.TextBox txt_matricula;
        private System.Windows.Forms.Label lbl_matricula;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btn_agregar;
    }
}