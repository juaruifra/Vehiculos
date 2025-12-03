namespace Vehiculos
{
    partial class frm_tiposVehiculo_agregar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_tiposVehiculo_agregar));
            this.gb_Datos = new System.Windows.Forms.GroupBox();
            this.txt_tarifaHora = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_nombre = new System.Windows.Forms.TextBox();
            this.lbl_nombreTipoVehiculo = new System.Windows.Forms.Label();
            this.il_botones = new System.Windows.Forms.ImageList(this.components);
            this.btn_agregar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.gb_Datos.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Datos
            // 
            this.gb_Datos.Controls.Add(this.btnCancelar);
            this.gb_Datos.Controls.Add(this.btn_agregar);
            this.gb_Datos.Controls.Add(this.txt_tarifaHora);
            this.gb_Datos.Controls.Add(this.label1);
            this.gb_Datos.Controls.Add(this.txt_nombre);
            this.gb_Datos.Controls.Add(this.lbl_nombreTipoVehiculo);
            this.gb_Datos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Datos.ForeColor = System.Drawing.SystemColors.Highlight;
            this.gb_Datos.Location = new System.Drawing.Point(12, 12);
            this.gb_Datos.Name = "gb_Datos";
            this.gb_Datos.Size = new System.Drawing.Size(353, 435);
            this.gb_Datos.TabIndex = 10;
            this.gb_Datos.TabStop = false;
            this.gb_Datos.Text = "Datos Tipo Vehiculo";
            // 
            // txt_tarifaHora
            // 
            this.txt_tarifaHora.Location = new System.Drawing.Point(17, 188);
            this.txt_tarifaHora.Name = "txt_tarifaHora";
            this.txt_tarifaHora.Size = new System.Drawing.Size(317, 27);
            this.txt_tarifaHora.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tarifa / hora";
            // 
            // txt_nombre
            // 
            this.txt_nombre.Location = new System.Drawing.Point(17, 94);
            this.txt_nombre.Name = "txt_nombre";
            this.txt_nombre.Size = new System.Drawing.Size(317, 27);
            this.txt_nombre.TabIndex = 1;
            // 
            // lbl_nombreTipoVehiculo
            // 
            this.lbl_nombreTipoVehiculo.AutoSize = true;
            this.lbl_nombreTipoVehiculo.Location = new System.Drawing.Point(13, 58);
            this.lbl_nombreTipoVehiculo.Name = "lbl_nombreTipoVehiculo";
            this.lbl_nombreTipoVehiculo.Size = new System.Drawing.Size(74, 20);
            this.lbl_nombreTipoVehiculo.TabIndex = 0;
            this.lbl_nombreTipoVehiculo.Text = "Nombre";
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
            // btn_agregar
            // 
            this.btn_agregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btn_agregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_agregar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_agregar.ImageIndex = 5;
            this.btn_agregar.ImageList = this.il_botones;
            this.btn_agregar.Location = new System.Drawing.Point(217, 334);
            this.btn_agregar.Name = "btn_agregar";
            this.btn_agregar.Size = new System.Drawing.Size(117, 78);
            this.btn_agregar.TabIndex = 5;
            this.btn_agregar.Text = "Guardar";
            this.btn_agregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_agregar.UseVisualStyleBackColor = false;
            this.btn_agregar.Click += new System.EventHandler(this.btn_agregar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCancelar.ImageIndex = 6;
            this.btnCancelar.ImageList = this.il_botones;
            this.btnCancelar.Location = new System.Drawing.Point(94, 334);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(117, 78);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // frm_tiposVehiculo_agregar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(379, 466);
            this.ControlBox = false;
            this.Controls.Add(this.gb_Datos);
            this.Name = "frm_tiposVehiculo_agregar";
            this.Text = "Agregar Tipo Vehiculo";
            this.Load += new System.EventHandler(this.frm_tiposVehiculo_agregar_Load);
            this.gb_Datos.ResumeLayout(false);
            this.gb_Datos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Datos;
        private System.Windows.Forms.TextBox txt_tarifaHora;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_nombre;
        private System.Windows.Forms.Label lbl_nombreTipoVehiculo;
        private System.Windows.Forms.ImageList il_botones;
        private System.Windows.Forms.Button btn_agregar;
        private System.Windows.Forms.Button btnCancelar;
    }
}