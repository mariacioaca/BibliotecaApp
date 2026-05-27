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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cartiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCarti f = new FormCarti();
            f.ShowDialog();
        }

        private void cititoriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCititori f = new FormCititori();
            f.ShowDialog();
        }

        private void imprumuturiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormImprumuturi f = new FormImprumuturi();
            f.ShowDialog();
        }

        private void iesireToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

       
            private void graficToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGrafic f = new FormGrafic();
            f.ShowDialog();
        }

        private void imprimareToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormPrintare f = new FormPrintare();
            f.ShowDialog();
        }
    }
    }
