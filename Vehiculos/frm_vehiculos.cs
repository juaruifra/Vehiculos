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
    public partial class frm_vehiculos : Form
    {

        private int idVehiculo = -1;

        public frm_vehiculos()
        {
            InitializeComponent();
        }

        private void cargarGrid()
        {
            try
            {
                using (var db = new VehiculosEntities4())
                {
                    // Consulta base
                    var query = db.Vehiculos.AsQueryable();

                    string fm = txt_filtroMatricula.Text.Trim();

                    string filtroMatricula = (!fm.Equals("") && btn_quitarFiltro.Visible) ? fm : "";

                    // Si hay filtro, aplicarlo. Se le añade un where
                    // Utilizando una función flecha dentro del where
                    if (!filtroMatricula.Equals(""))
                    {
                        query = query.Where(v => v.Matricula.Contains(filtroMatricula));
                    }

                    // Obtenemos los vehiculos desde la BBDD
                    var vehiculos = query
                        .Select(v => new
                        {
                            v.Id,
                            v.Matricula,
                            v.Marca,
                            v.Modelo,
                            tipoVehiculo = v.TiposVehiculo.Nombre
                        })
                        .ToList();

                    // Los cargamos en el grid
                    dgv_vehiculos.DataSource = vehiculos;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Error al cargar vehículos",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void frm_vehiculos_Load(object sender, EventArgs e)
        {
            cargarGrid();
            //cargarCombo();
            btn_quitarFiltro.Visible = false;
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_listar_Click(object sender, EventArgs e)
        {
            cargarGrid();
        }

        private void btn_filtrar_Click(object sender, EventArgs e)
        {
            bool matFilt = txt_filtroMatricula.Text.Trim().Equals("") ? false : true;

            if (matFilt)
            {

                btn_filtrar.Visible = false;
                btn_quitarFiltro.Visible = true;
                cargarGrid();

            } else MessageBox.Show("Debe introducir la matricula a filtrar", "Error filtro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        
        }

        //private void cargarCombo()
        //{
        //    try
        //    {
        //        using (var db = new VehiculosEntities4())
        //        {
                    
        //            var tipos = db.TiposVehiculo
        //                .OrderBy(t => t.Nombre)
        //                .Select(t => new
        //                {
        //                    t.Id,
        //                    t.Nombre
        //                }).ToList();

        //            cmb_tipo.DataSource = tipos;
        //            cmb_tipo.DisplayMember = "Nombre"; // La descripción del tipo de vehiculo
        //            cmb_tipo.ValueMember = "Id"; // El id del tipo de vehiculo que es lo que necesitamos para guardarlo
                    
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Error al cargar desplegable tipos de vehiculo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

        //}

        private void btn_quitarFiltro_Click(object sender, EventArgs e)
        {

            btn_filtrar.Visible = true;
            btn_quitarFiltro.Visible = false;
            txt_filtroMatricula.Text = string.Empty;
            cargarGrid();

        }


        //private void guardarVehiculo()
        //{

        //    try
        //    {
        //        // Variable de control
        //        bool ok = true;

        //        //Obtenener valores del formulario
        //        string matricula = txt_matricula.Text.Trim();
        //        string marca = txt_marca.Text.Trim();
        //        string modelo = txt_modelo.Text.Trim();
        //        int tipo = int.Parse(cmb_tipo.SelectedValue.ToString());

        //        // Validar existencia de la matricula
        //        if (matricula.Equals(""))
        //        {
        //            ok = false;
        //            MessageBox.Show("La matricula es obligatoria", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }


        //        // Si todo está correcto
        //        if (ok)
        //        {
        //            // Usamos el objeto de BBDD
        //            using (var db = new VehiculosEntities4())
        //            {

        //                // Si no estamos editando: Creamos uno nuevo
        //                if (idVehiculo < 1)
        //                {

        //                    // Creamos el nuevo objeto: Rellenamos los datos
        //                    Vehiculos nuevo = new Vehiculos
        //                    {
        //                        Matricula = matricula,
        //                        Marca = marca,
        //                        Modelo = modelo,
        //                        TipoVehiculoId = tipo
        //                    };

        //                    // lo añadimos
        //                    db.Vehiculos.Add(nuevo);

        //                    // Guardamos
        //                    db.SaveChanges();

        //                }
        //                else
        //                { // Si estamos editando

        //                    // Recuperamos el objeto de la BBDD
        //                    var vehi = db.Vehiculos.Find(idVehiculo);

        //                    // Modificamos los datos
        //                    vehi.Matricula = matricula;
        //                    vehi.Marca = marca;
        //                    vehi.Modelo = modelo;
        //                    vehi.TipoVehiculoId = tipo;

        //                    // lo guardamos
        //                    db.SaveChanges();

        //                    // Reseteamos el indicador de edición
        //                    idVehiculo = -1;

        //                }

        //                // Recargamos grid
        //                cargarGrid();

        //                // Vaciamos inputs
        //                vaciarForm();

        //                // Mostramos mensaje de guardado correcto
        //                MessageBox.Show("El vehiculo ha sido guardado con exito", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        // Mensaje con la excepción
        //        MessageBox.Show(ex.Message, "Error guardado vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //    }

        //}


        //private void vaciarForm()
        //{
        //    txt_matricula.Text = string.Empty;
        //    txt_marca.Text = string.Empty;
        //    txt_modelo.Text = string.Empty;
        //    cargarCombo();

        //}

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            //guardarVehiculo();

            var frm_agregar_vehiculo = new frm_vehiculos_agregar();
            frm_agregar_vehiculo.ShowDialog();
            cargarGrid();
        }


        //private void editarVehiculo()
        //{

        //    try
        //    {

        //        bool ok = true;

        //        if (dgv_vehiculos.CurrentRow == null)
        //        {
        //            ok = false;
        //            MessageBox.Show("Debe seleccionar un registro a editar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }

        //        if (ok)
        //        {

        //            // Recuperar el id del grid y convertirlo en entero
        //            int id = Convert.ToInt32(dgv_vehiculos.CurrentRow.Cells["Id"].Value);

        //            // Cargar el registro real desde la base de datos
        //            using (var db = new VehiculosEntities4())
        //            {
        //                // Obtener el objeto de la BBDD
        //                var v = db.Vehiculos.Find(id);

        //                // Si lo encontramos cargamos los inputs
        //                if (v != null)
        //                {
        //                    txt_matricula.Text = v.Matricula;
        //                    txt_marca.Text = v.Marca;
        //                    txt_modelo.Text = v.Modelo;
        //                    cmb_tipo.SelectedValue = v.TipoVehiculoId;//.ToString();
        //                    idVehiculo = v.Id; // Para marcar que estamos editando este registro
        //                }
        //            }

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        // Mensaje con la excepción
        //        MessageBox.Show(ex.Message, "Error editar vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }



        //}

        private void btn_editar_Click(object sender, EventArgs e)
        {
            //editarVehiculo();
            var frm_vehiculos_agregar = new frm_vehiculos_agregar();

            try
            {

                bool ok = true;

                if (dgv_vehiculos.CurrentRow == null)
                {
                    ok = false;
                    MessageBox.Show("Debe seleccionar un registro a editar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                if (ok)
                {

                    // Recuperar el id del grid y convertirlo en entero
                    int id = Convert.ToInt32(dgv_vehiculos.CurrentRow.Cells["Id"].Value);
                    frm_vehiculos_agregar.id = id;
                    frm_vehiculos_agregar.ShowDialog();
                    cargarGrid();
                }

            }
            catch (Exception ex)
            {
                // Mensaje con la excepción
                MessageBox.Show(ex.Message, "Error editar vehículo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            
        }

        private void borrarVehiculo()
        {

            try
            {
                using (var db = new VehiculosEntities4())
                {
                    bool ok = true;

                    if (dgv_vehiculos.CurrentRow == null)
                    {
                        ok = false;
                        MessageBox.Show("Debe seleccionar un registro para borrar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Recuperar el id del grid y convertirlo en entero
                    int id = Convert.ToInt32(dgv_vehiculos.CurrentRow.Cells["Id"].Value);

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
                        var v = db.Vehiculos.Find(id);

                        // Si lo encontramoss: borramos
                        if (v != null)
                        {
                            db.Vehiculos.Remove(v);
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
            borrarVehiculo();
        }

        private void txt_filtroMatricula_TextChanged(object sender, EventArgs e)
        {
            string fm = txt_filtroMatricula.Text.Trim();
            if (fm.Equals(""))
            {
                btn_filtrar.Visible = true;
                btn_quitarFiltro.Visible = false;
            } else
            {
                btn_filtrar.Visible = false;
                btn_quitarFiltro.Visible = true;
            }

            cargarGrid();

        }





    }
}
