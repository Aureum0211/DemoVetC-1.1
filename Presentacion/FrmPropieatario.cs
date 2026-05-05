using BLL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FrmPropieatario: Form
    {
        ICrudGenerico<Propietario> servicio;
        public FrmPropieatario()
        {
            InitializeComponent();
            servicio = new ServicioPropietario();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Salir();
        }
        private void Salir()
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void Guardar()
        {
            Propietario propietario = new Propietario();
            propietario.Id = Convert.ToInt16( txtIdentificacion.Text);
            propietario.Nombres = txtNombre.Text;
            propietario.Telefono = txtTelefono.Text;

            var mensaje = servicio.Guardar(propietario);
            CargarLista();
            MessageBox.Show(mensaje);

        }
        void CargarLista()
        {
            //lstNombres.Items.Clear();
            //foreach (var item in servicio.Consultar())
            //{
            //    lstNombres.Items.Add(item.Nombres);
            //}
            lstNombres.DataSource = servicio.Consultar();
            lstNombres.DisplayMember = "Nombres";
            lstNombres.ValueMember = "Id";
        }

        private void FrmPropieatario_Load(object sender, EventArgs e)
        {
            CargarLista();
        }
        void VerPropietario(Propietario propietario)
        {
            if (propietario!=null)
            {
                txtIdentificacion.Text = propietario.Id.ToString();
                txtNombre.Text = propietario.Nombres;
                txtTelefono.Text = propietario.Telefono;
            }
        }

        private void lstNombres_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            try
            {
                var id = (int)lstNombres.SelectedValue;
                var propietario = servicio.ObtenerPorId(id);
                VerPropietario(propietario);
            }
            catch (Exception)
            {

            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Nuevo();
        }

        private void Nuevo()
        {
            txtIdentificacion.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtIdentificacion.Focus();
        }
    }
}
