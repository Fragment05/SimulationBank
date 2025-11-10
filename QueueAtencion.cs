using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulationBank
{
    public class QueueAtencion
    {
        private Queue<string> clientes = new Queue<string>();

        public void Agregar(string nombre)
        {
            clientes.Enqueue(nombre);
        }

        public string Atender()
        {
            if (clientes.Count > 0)
                return clientes.Dequeue();
            else
                return null;
        }

        public string[] ObtenerLista()
        {
            return clientes.ToArray();
        }

        public int Contar()
        {
            return clientes.Count;
        }
    }
}
