using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryAstudilloProgramacion
{
    public partial class frmVectores : Form
    {
        public frmVectores()
        {
            InitializeComponent();
        }

        string[] Usuarios = new string[10];
        Int32 indice = 0;

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (indice<10)
            {
                Usuarios[indice] = txtNombre.Text;
                indice++;
                //MessageBox.Show("El dato se cargo correctamente");
                txtNombre.Text = "";
                Listar();

            }
            else
            {
                MessageBox.Show("No se puede cargar mas datos");
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            lstPersonas.Items.Clear();
            for (Int32 i = 0; i < indice; i++)
            {
                lstPersonas.Items.Add(Usuarios[i]);
            }

        }

        private void btnListarWhile_Click(object sender, EventArgs e)
        {
            lstPersonas.Items.Clear();
            Int32 i = 0;
            while (i < indice)
            {
                lstPersonas.Items.Add(Usuarios[i]);
                i++;
            }
        }
        private void Listar() 
        {
            lstPersonas.Items.Clear();
            for (Int32 i = 0; i < indice; i++)
            {
                lstPersonas.Items.Add(Usuarios[i]);
            }
        }
        
    }
}
