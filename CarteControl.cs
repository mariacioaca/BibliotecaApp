using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaApp
{
    public partial class CarteControl : UserControl
    {
        public CarteControl()
        {
            InitializeComponent();
        }

       
        public void SetCarte(Carte c)
        {
            lblTitlu.Text = "Titlu: " + c.Titlu;
            lblAutor.Text = "Autor: " + c.Autor;
            lblDisponibile.Text = "Disponibile: " + c.NrDisponibile;
        }
    
        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
