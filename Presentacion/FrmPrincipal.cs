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
    public partial class FrmPrincipal: Form
    {

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnVeterinario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmVeterinario());
        }

        private void AbrirFormulario(Form form)
        {
            form.ShowDialog();
        }

        private void btnPropietario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPropieatario());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
