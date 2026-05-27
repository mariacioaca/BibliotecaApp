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
    public partial class FormPrintare : Form
    {
        public FormPrintare()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) //btnPrintView
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font titlu = new Font("Arial", 18, FontStyle.Bold);
            Font text = new Font("Arial", 12);

            e.Graphics.DrawString("Fișă împrumut bibliotecă", titlu, Brushes.Black, 100, 100);
            e.Graphics.DrawString("Cititor: Popescu Ion", text, Brushes.Black, 100, 160);
            e.Graphics.DrawString("Carte: Drept civil. Partea generală", text, Brushes.Black, 100, 190);
            e.Graphics.DrawString("Data împrumutului: " + DateTime.Now.ToShortDateString(), text, Brushes.Black, 100, 220);
            e.Graphics.DrawString("Data scadentă: " + DateTime.Now.AddDays(14).ToShortDateString(), text, Brushes.Black, 100, 250);
        }
    }
}
