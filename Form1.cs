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
   
        public partial class Form1 : Form
        {
            private QueueAtencion cola = new QueueAtencion();

            public Form1()
            {
                InitializeComponent();
            }

            private void btnAgregar_Click(object sender, EventArgs e)
            {
                using (FormNombreCliente form = new FormNombreCliente())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        cola.Agregar(form.NombreCliente);
                        ActualizarLista();
                    }
                }
            }

            private void btnAtender_Click(object sender, EventArgs e)
            {
                string atendido = cola.Atender();

                if (atendido != null)
                    MessageBox.Show($"Atendiendo a: {atendido}", "Atención al Cliente");
                else
                    MessageBox.Show("No hay clientes en la lista de espera.", "Atención");

                ActualizarLista();
            }

            private void ActualizarLista()
            {
                listBoxClientes.Items.Clear();
                listBoxClientes.Items.AddRange(cola.ObtenerLista());
            }
        }
    }
