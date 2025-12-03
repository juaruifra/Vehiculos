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
    public partial class frm_tiposVehiculo : Form
    {

        private int tipoId = -1;

        public frm_tiposVehiculo()
        {
            InitializeComponent();
        }

        private void frm_tiposVehiculo_Load(object sender, EventArgs e)
        {
            cargarGrid();
        }

        /// <summary>
        /// Rellenar el grid con los datos de tipos de vehiculos de la BBDD
        /// </summary>
        private void cargarGrid()
        {
            // Iniciamos el objeto de la BBDD
            using (var db = new VehiculosEntities4())
            {   
                // Recuperamos los tipos de vehilo existentes en la base de datos y los montamos con el formato nwcesaario
                var tiposVehiculo = db.TiposVehiculo
                 .Select(t => new
                 {
                     t.Id,
                     t.Nombre,
                     t.TarifaHora
                 })
                 .ToList();

                // Asignamos los datos al datagridView
                dgv_tiposVehiculo.DataSource = tiposVehiculo;
            }

        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void agregarTipoVehiculo()
        //{

        //    try
        //    {
        //        bool ok = true;
        //        string nombre = txt_nombre.Text.Trim();
        //        string tarifa = txt_tarifaHora.Text.Trim();

        //        // Validar existencia de nombre
        //        if (nombre.Equals(""))
        //        {
        //            ok = false;
        //            MessageBox.Show("El nombre no puede estar vacío", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }

        //        // Validar tarifa no vacia
        //        if (ok && tarifa.Equals(""))
        //        {
        //            ok = false;
        //            MessageBox.Show("La tarifa/hora no puede estar vacía", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //        }

        //        // Validar formato tarifa
        //        decimal tarifaVal = 0;
        //        if (ok && (!decimal.TryParse(tarifa, out tarifaVal) || tarifaVal < 0))
        //        {
        //            ok = false;
        //            MessageBox.Show("La tarifa/hora debe ser un precio valido", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }

        //        // Si todo está correcto
        //        if (ok)
        //        {
        //            // Usamos el objeto de BBDD
        //            using (var db = new VehiculosEntities4())
        //            {

        //                // Si no estamos editando: Creamos uno nuevo
        //                if (tipoId < 1) { 

        //                    // Creamos el nuevo objeto: Rellenamos los datos
        //                    TiposVehiculo nuevo = new TiposVehiculo
        //                    {
        //                        Nombre = nombre,
        //                        TarifaHora = tarifaVal
        //                    };

        //                    // lo añadimos
        //                    db.TiposVehiculo.Add(nuevo);

        //                    // Guardamos
        //                    db.SaveChanges();

        //                }else
        //                { // Si estamos editando

        //                    // Recuperamos el objeto de la BBDD
        //                    var tipo = db.TiposVehiculo.Find(tipoId);

        //                    // Modificamos los datos
        //                    tipo.Nombre = nombre;
        //                    tipo.TarifaHora = tarifaVal;

        //                    // lo guardamos
        //                    db.SaveChanges();

        //                    // Reseteamos el indicador de edición
        //                    tipoId = -1;

        //                }

        //                // Recargamos grid
        //                cargarGrid();

        //                // Vaciamos inputs
        //                vaciarForm();

        //                // Mostramos mensaje de guardado correcto
        //                MessageBox.Show("El tipo de vehiculo ha sido guardado con exito", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

        //            }

        //        }
        //    }
        //    catch (Exception ex) {

        //        // Mensaje con la excepción
        //        MessageBox.Show(ex.Message, "Error guardado tipo vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //    }

        //}

        //private void vaciarForm()
        //{
        //    txt_nombre.Text = string.Empty;
        //    txt_tarifaHora.Text = string.Empty;
        //}

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            //agregarTipoVehiculo();
            // Abrir formulario de agregar tipo vehiculo
            var frm_tiposVehiculo_agr = new frm_tiposVehiculo_agregar();
            frm_tiposVehiculo_agr.ShowDialog();
            cargarGrid();

        }

        private void btn_listar_Click(object sender, EventArgs e)
        {
            cargarGrid();
        }

        //private void editar()
        //{

        //    try
        //    {

        //        bool ok = true;

        //        if (dgv_tiposVehiculo.CurrentRow == null)
        //        {
        //            ok = false;
        //            MessageBox.Show("Debe seleccionar un registro a editar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }

        //        if (ok)
        //        {

        //            // Recuperar el id del grid y convertirlo en enterio
        //            int id = Convert.ToInt32(dgv_tiposVehiculo.CurrentRow.Cells["Id"].Value);

        //            // 2Cargar el registro real desde la base de datos
        //            using (var db = new VehiculosEntities4())
        //            {
        //                // Obtener el objeto de la BBDD
        //                var tp = db.TiposVehiculo.Find(id);

        //                // Si lo encontramos cargamos los inputs
        //                if (tp != null)
        //                {
        //                    tipoId = tp.Id;
        //                    txt_nombre.Text = tp.Nombre;
        //                    txt_tarifaHora.Text = tp.TarifaHora.ToString();
        //                }
        //            }

        //        }

        //    }
        //    catch(Exception ex)
        //    {
        //        // Mensaje con la excepción
        //        MessageBox.Show(ex.Message, "Error editar tipo vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

            

        //}

        private void btn_editar_Click(object sender, EventArgs e)
        {
            //editar();

            bool ok = true;

            if (dgv_tiposVehiculo.CurrentRow == null)
            {
                ok = false;
                MessageBox.Show("Debe seleccionar un registro a editar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (ok)
            {

                // Recuperar el id del grid y convertirlo en enterio
                int id = Convert.ToInt32(dgv_tiposVehiculo.CurrentRow.Cells["Id"].Value);

                // Abrir formulario de agregar tipo vehiculo
                var frm_tiposVehiculo_agr = new frm_tiposVehiculo_agregar();

                // Asignar el id del registro que se va a editar
                frm_tiposVehiculo_agr.id = id;
                frm_tiposVehiculo_agr.ShowDialog();
                cargarGrid();


            }
        }

        private void borrar()
        {

            try
            {
                using (var db = new VehiculosEntities4())
                {
                    bool ok = true;

                    if (dgv_tiposVehiculo.CurrentRow == null)
                    {
                        ok = false;
                        MessageBox.Show("Debe seleccionar un registro para borrar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Recuperar el id del grid y convertirlo en entero
                    int id = Convert.ToInt32(dgv_tiposVehiculo.CurrentRow.Cells["Id"].Value);

                    // Validación de utilización del tipo de vehiculos en la tabla vehículos
                    bool enUso = db.Vehiculos.Any(v => v.TipoVehiculoId == id);

                    // Si está en uso no s epuede borrar
                    // No continuamos con el flujo de la función
                    if (enUso) {

                        ok = false;
                        MessageBox.Show("No se puede borrar un tipo de vehiculo que esté en uso", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    //Validación borrado
                    if (ok)
                    {
                        var resp = MessageBox.Show("¿Desea borrar el registro", "Confirmación borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (resp == DialogResult.No) ok = false;
                    }

                    //Si todo esta correcto continuamos
                    if (ok)
                    {

                        // Obtener el objeto de la BBDD
                        var tp = db.TiposVehiculo.Find(id);

                        // Si lo encontramoss: borramos
                        if (tp != null)
                        {
                            db.TiposVehiculo.Remove(tp);
                            db.SaveChanges();

                            cargarGrid();
                            MessageBox.Show("Se ha borrado el registro con éxito", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                    }

                }

            }
            catch (Exception ex)
            {
                // Mensaje con la excepción
                MessageBox.Show(ex.Message, "Error borrado tipo vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_borrar_Click(object sender, EventArgs e)
        {
            borrar();
        }







    }
}
