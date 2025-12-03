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
    public partial class frm_tiposVehiculo_agregar : Form
    {
        public int id = -1;

        public frm_tiposVehiculo_agregar()
        {
            InitializeComponent();
        }

        private void salir()
        {
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            salir();
        }

        private void frm_tiposVehiculo_agregar_Load(object sender, EventArgs e)
        {
            try
            {
                if (id > 0)
                {

                    using (var db = new VehiculosEntities4())
                    {
                        // Obtener el objeto de la BBDD
                        var tp = db.TiposVehiculo.Find(id);

                        // Si lo encontramos cargamos los inputs
                        if (tp != null)
                        {
                            txt_nombre.Text = tp.Nombre;
                            txt_tarifaHora.Text = tp.TarifaHora.ToString();
                        }
                    }

                }

            }
            catch (Exception ex)
            {


            }

        }


        private void guardar()
        {

            try
            {
                bool ok = true;
                string nombre = txt_nombre.Text.Trim();
                string tarifa = txt_tarifaHora.Text.Trim();

                // Validar existencia de nombre
                if (nombre.Equals(""))
                {
                    ok = false;
                    MessageBox.Show("El nombre no puede estar vacío", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Validar tarifa no vacia
                if (ok && tarifa.Equals(""))
                {
                    ok = false;
                    MessageBox.Show("La tarifa/hora no puede estar vacía", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                // Validar formato tarifa
                decimal tarifaVal = 0;
                if (ok && (!decimal.TryParse(tarifa, out tarifaVal) || tarifaVal < 0))
                {
                    ok = false;
                    MessageBox.Show("La tarifa/hora debe ser un precio valido", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Si todo está correcto
                if (ok)
                {
                    // Usamos el objeto de BBDD
                    using (var db = new VehiculosEntities4())
                    {

                        // Si no estamos editando: Creamos uno nuevo
                        if (id < 1)
                        {

                            // Creamos el nuevo objeto: Rellenamos los datos
                            TiposVehiculo nuevo = new TiposVehiculo
                            {
                                Nombre = nombre,
                                TarifaHora = tarifaVal
                            };

                            // lo añadimos
                            db.TiposVehiculo.Add(nuevo);

                            // Guardamos
                            db.SaveChanges();

                        }
                        else
                        { // Si estamos editando

                            // Recuperamos el objeto de la BBDD
                            var tipo = db.TiposVehiculo.Find(id);

                            // Modificamos los datos
                            tipo.Nombre = nombre;
                            tipo.TarifaHora = tarifaVal;

                            // lo guardamos
                            db.SaveChanges();

                        }

                        // Mostramos mensaje de guardado correcto
                        MessageBox.Show("El tipo de vehiculo ha sido guardado con exito", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        salir();

                    }

                }
            }
            catch (Exception ex)
            {

                // Mensaje con la excepción
                MessageBox.Show(ex.Message, "Error guardado tipo vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                salir();
            }

        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            guardar();
        }
    }

}
