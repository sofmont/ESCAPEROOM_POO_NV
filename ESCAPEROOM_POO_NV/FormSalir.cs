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

namespace ESCAPEROOM_POO_NV
{
    public partial class FormSalir : Form
    {
        private string IdiomaActual;

        public FormSalir(string idioma)
        {
            this.IdiomaActual = idioma;

            this.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left || e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
                {
                    if (btnSiSalir.Focused) btnNoSalir.Focus();
                    else btnSiSalir.Focus();
                }

                if (e.KeyCode == Keys.Enter)
                {
                }
            };
            InitializeComponent();
        }
   
        

        private void btnSiSalir_Enter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BringToFront();
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.White;
        }

        private void btnSiSalir_Leave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.FlatAppearance.BorderSize = 0;
        }

        private void btnNoSalir_Enter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BringToFront();
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.White;
        }

        private void btnNoSalir_Leave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.FlatAppearance.BorderSize = 0;
        }

        //

        private void btnSiSalir_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.Focus();
        }
        private void btnNoSalir_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.Focus();
        }

        private void btnSiSalir_Click(object sender, EventArgs e)
        {

        }

        private void FormSalir_Load(object sender, EventArgs e)
        {
            ConfigurarIdioma();
        }

        private void ConfigurarIdioma()
        {
            if (IdiomaActual == "es")
            {
                label1.Text = "Deseas salir del juego?";
                btnSiSalir.Text = "Si";
            }
            else if (IdiomaActual == "en")
            {
                label1.Text = "Do you want to get out of the game?";
                btnSiSalir.Text = "Yes";
            }
        }
    }
    
}
