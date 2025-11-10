using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimulationBank
{
    using System;
    using System.Windows.Forms;

    
        public partial class FormNombreCliente : Form
        {
            public string NombreCliente { get; private set; }

            public FormNombreCliente()
            {
                InitializeComponent();
            }

            private void btnAceptar_Click(object sender, EventArgs e)
            {
                if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    NombreCliente = txtNombre.Text.Trim();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un nombre válido.");
                }
            }

            private void btnCancelar_Click(object sender, EventArgs e)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
    }
