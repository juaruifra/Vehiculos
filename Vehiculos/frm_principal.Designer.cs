namespace Vehiculos
{
    partial class frm_principal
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_principal));
            this.lbl_tituloParking = new System.Windows.Forms.Label();
            this.btn_vehiculos = new System.Windows.Forms.Button();
            this.btn_tiposVehiculo = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_salir = new System.Windows.Forms.Button();
            this.il_botones = new System.Windows.Forms.ImageList(this.components);
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_tituloParking
            // 
            this.lbl_tituloParking.AutoSize = true;
            this.lbl_tituloParking.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tituloParking.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lbl_tituloParking.Location = new System.Drawing.Point(64, 14);
            this.lbl_tituloParking.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tituloParking.Name = "lbl_tituloParking";
            this.lbl_tituloParking.Size = new System.Drawing.Size(176, 51);
            this.lbl_tituloParking.TabIndex = 0;
            this.lbl_tituloParking.Text = "Parking";
            // 
            // btn_vehiculos
            // 
            this.btn_vehiculos.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btn_vehiculos.Location = new System.Drawing.Point(40, 205);
            this.btn_vehiculos.Margin = new System.Windows.Forms.Padding(4);
            this.btn_vehiculos.Name = "btn_vehiculos";
            this.btn_vehiculos.Size = new System.Drawing.Size(231, 54);
            this.btn_vehiculos.TabIndex = 1;
            this.btn_vehiculos.Text = "Vehiculos";
            this.btn_vehiculos.UseVisualStyleBackColor = false;
            this.btn_vehiculos.Click += new System.EventHandler(this.btn_vehiculos_Click);
            // 
            // btn_tiposVehiculo
            // 
            this.btn_tiposVehiculo.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btn_tiposVehiculo.Location = new System.Drawing.Point(40, 108);
            this.btn_tiposVehiculo.Margin = new System.Windows.Forms.Padding(4);
            this.btn_tiposVehiculo.Name = "btn_tiposVehiculo";
            this.btn_tiposVehiculo.Size = new System.Drawing.Size(231, 54);
            this.btn_tiposVehiculo.TabIndex = 2;
            this.btn_tiposVehiculo.Text = "Tipos Vehiculo";
            this.btn_tiposVehiculo.UseVisualStyleBackColor = false;
            this.btn_tiposVehiculo.Click += new System.EventHandler(this.btn_tiposVehiculo_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btn_salir);
            this.panel1.Controls.Add(this.btn_tiposVehiculo);
            this.panel1.Controls.Add(this.lbl_tituloParking);
            this.panel1.Controls.Add(this.btn_vehiculos);
            this.panel1.Location = new System.Drawing.Point(121, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(316, 493);
            this.panel1.TabIndex = 3;
            // 
            // btn_salir
            // 
            this.btn_salir.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btn_salir.ImageList = this.il_botones;
            this.btn_salir.Location = new System.Drawing.Point(40, 390);
            this.btn_salir.Margin = new System.Windows.Forms.Padding(4);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(231, 54);
            this.btn_salir.TabIndex = 3;
            this.btn_salir.Text = "Salir";
            this.btn_salir.UseVisualStyleBackColor = false;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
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
            // frm_principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(526, 619);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_principal";
            this.Text = "Principal";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_tituloParking;
        private System.Windows.Forms.Button btn_vehiculos;
        private System.Windows.Forms.Button btn_tiposVehiculo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.ImageList il_botones;
    }
}

