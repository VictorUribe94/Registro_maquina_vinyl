using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Registro_maquina_vinyl
{
    public partial class Form1 : Form
    {
        Clases.CAsignacion objAsignacion = new Clases.CAsignacion();
        FormUsuario objVisualUsuario;
        List<String> maquinas = new List<string> ();
        String maquina;
        String ip;
        public int resultadoCerrar = 0;
        public Form1()
        {
            InitializeComponent();
            rellenarMaquinas();
            rellenarCmb();
            seleccionarIndex();
        }

        public void rellenarMaquinas()
        {
            maquinas.Clear();
            objAsignacion.obtenerNombre(maquinas);
        }

        public void rellenarCmb()
        {
            foreach(string str in maquinas)
            {
                cmbMaquina.Items.Add(str);
            }
        }

        public void seleccionarIndex()
        {
            cmbMaquina.SelectedIndex = 0;
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            txtIPActual.Text = objAsignacion.seleccionarMaquina(cmbMaquina.SelectedItem.ToString(), txtCOMActual);
            txtCOMNuevo.Text = txtCOMActual.Text;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtIPNueva.Text != "")
            {
                objVisualUsuario = new FormUsuario(this, 4);
                objVisualUsuario.Show();
                this.Enabled = false;
                objVisualUsuario.Owner = this;
                objVisualUsuario.FormClosed += ObjVisualUsuario_FormClosed;
            }
            
        }

        private void ObjVisualUsuario_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(resultadoCerrar != 0)
            {
                if(txtIPNueva.Text != "")
                {
                    string caption = "Confirmación de datos!";
                    DialogResult result;
                    string message = "Esta seguro que desea actualizar la direccion ip: "+ txtIPNueva.Text + " y el puerto:" + txtCOMNuevo.Text + " en la maquina: " + maquina + "?";
                    MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                    result = MessageBox.Show(message, caption, buttons);

                    if (result == DialogResult.Yes)
                    {
                        objAsignacion.actualizarIp(maquina, txtIPNueva.Text, txtCOMNuevo.Text);
                        txtIPActual.Text = "";
                        txtIPNueva.Text = "";
                        txtCOMActual.Text = "";
                        txtCOMNuevo.Text = "";
                    }
                }
                
            }
        }

        private void cmbMaquina_SelectedIndexChanged(object sender, EventArgs e)
        {
            maquina = maquinas[cmbMaquina.SelectedIndex];
        }
    }
}
