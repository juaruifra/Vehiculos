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
    public partial class frm_vehiculos_agregar : Form
    {

        public int id = -1;
        public frm_vehiculos_agregar()
        {
            InitializeComponent();
        }

        private void cargarComboTiposVehiculo()
        {
            try
            {
                using (var db = new VehiculosEntities4())
                {

                    var tipos = db.TiposVehiculo // De la tabla de tipos de vehiculo
                        .OrderBy(t => t.Nombre) // ordenamos por nombre
                        .Select(t => new
                        {
                            t.Id,
                            t.Nombre
                        }).ToList(); // convertimos a lista

                    cmb_tipo.DataSource = tipos; // Asignamos al dataSource
                    cmb_tipo.DisplayMember = "Nombre"; // La descripción del tipo de vehiculo
                    cmb_tipo.ValueMember = "Id"; // El id del tipo de vehiculo que es lo que necesitamos para guardarlo

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar desplegable tipos de vehiculo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frm_vehiculos_agregar_Load(object sender, EventArgs e)
        {
            try
            {
                // Cargamos desplegable tipos de vehiculo
                cargarComboTiposVehiculo();

                // Usamos el objeto de BBDD
                using (var db = new VehiculosEntities4())
                {

                    // Si estamos editando: Cargamos los datos 
                    if (id > 0)
                    { 

                        // Recuperamos el objeto de la BBDD
                        var vehi = db.Vehiculos.Find(id);

                        txt_matricula.Text = vehi.Matricula;
                        txt_marca.Text = vehi.Marca;
                        txt_modelo.Text = vehi.Modelo;
                        cmb_tipo.SelectedValue = vehi.TipoVehiculoId;    
                            
                    }

                }

                
            }
            catch (Exception ex)
            {

                
            }
        }

        private void guardarVehiculo()
        {

            try
            {
                // Variable de control
                bool ok = true;

                //Obtenener valores del formulario
                string matricula = txt_matricula.Text.Trim();
                string marca = txt_marca.Text.Trim();
                string modelo = txt_modelo.Text.Trim();
                int tipo = int.Parse(cmb_tipo.SelectedValue.ToString());

                // Validar existencia de la matricula
                if (matricula.Equals(""))
                {
                    ok = false;
                    MessageBox.Show("La matricula es obligatoria", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            Vehiculos nuevo = new Vehiculos
                            {
                                Matricula = matricula,
                                Marca = marca,
                                Modelo = modelo,
                                TipoVehiculoId = tipo
                            };

                            // lo añadimos
                            db.Vehiculos.Add(nuevo);

                            // Guardamos
                            db.SaveChanges();

                        }
                        else
                        { // Si estamos editando

                            // Recuperamos el objeto de la BBDD
                            var vehi = db.Vehiculos.Find(id);

                            // Modificamos los datos
                            vehi.Matricula = matricula;
                            vehi.Marca = marca;
                            vehi.Modelo = modelo;
                            vehi.TipoVehiculoId = tipo;

                            // lo guardamos
                            db.SaveChanges();

                        }

                        // Mostramos mensaje de guardado correcto
                        MessageBox.Show("El vehiculo ha sido guardado con exito", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        salir();

                    }

                }
            }
            catch (Exception ex)
            {

                // Mensaje con la excepción
                MessageBox.Show(ex.Message, "Error guardado vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            salir();
        }


        private void salir()
        {
            this.Close();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            guardarVehiculo();
        }
    }
}
