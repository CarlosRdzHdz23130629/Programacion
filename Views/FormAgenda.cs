using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Octubre.Views
{
    public partial class FormAgenda : Form
    {
        public FormAgenda()
        {
            InitializeComponent();
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            Datos data = new Datos();
            bool coenxion = data.TestConnection;
            if (coenxion)
            {
                MessageBox.Show("Conectado");
            }
            else
            {
                MessageBox.Show("No conectado");
            }
        }
    }
}
