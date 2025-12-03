using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vehiculos
{
    public partial class frm_principal : Form
    {
        public frm_principal()
        {
            InitializeComponent();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_tiposVehiculo_Click(object sender, EventArgs e)
        {
            var frm_tiposVehiculo = new frm_tiposVehiculo();
            frm_tiposVehiculo.ShowDialog();
        }

        private void btn_vehiculos_Click(object sender, EventArgs e)
        {
            var frm_vehiculos = new frm_vehiculos();
            frm_vehiculos.ShowDialog();
        }
    }
}
