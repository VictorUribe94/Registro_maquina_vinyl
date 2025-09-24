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
    public partial class FormUsuario : Form
    {
        Clases.CUsuarios objUsuario = new Clases.CUsuarios();
        Form1 objForm1;
        int tipoParo, resultado;
        String numUsuario, password;
        bool correctUser = false;

        public FormUsuario()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            correctUser = false;
            objForm1.resultadoCerrar = 0;
            objForm1.Enabled = true;
            this.Close();
        }

        public FormUsuario(Form1 objForm1, int tipoParo)
        {
            InitializeComponent();
            resultado = 0;
            this.tipoParo = tipoParo;
            this.objForm1 = objForm1;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != "" && txtUsuario.Text != "")
            {
                numUsuario = txtUsuario.Text;
                password = txtPassword.Text;
                resultado = objUsuario.buscarUsuarios(numUsuario, password, tipoParo);
                if (resultado != 0)
                {
                    objForm1.resultadoCerrar = resultado;
                    objForm1.Enabled = true;
                    correctUser = true;
                    this.Close();
                }
                else
                {
                    txtPassword.Text = "";
                    txtUsuario.Text = "";
                }
            }
        }
    }
}
