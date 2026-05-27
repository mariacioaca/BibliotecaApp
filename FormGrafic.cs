using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BibliotecaApp
{
    public partial class FormGrafic : Form
    {

        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=BibliotecaDB;
              Integrated Security=True";
        public FormGrafic()
        {
            InitializeComponent();
        }

        private void FormGrafic_Load(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            chart1.Titles.Clear();

            chart1.Titles.Add("Statistici Bibliotecă");

            Series s = new Series("Date");
            s.ChartType = SeriesChartType.Column;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // numar cărți
                SqlCommand cmdCarti =
                    new SqlCommand("SELECT COUNT(*) FROM Carti", con);

                int nrCarti = (int)cmdCarti.ExecuteScalar();

                // numar cititori
                SqlCommand cmdCititori =
                    new SqlCommand("SELECT COUNT(*) FROM Cititori", con);

                int nrCititori = (int)cmdCititori.ExecuteScalar();

                // numar împrumuturi
                SqlCommand cmdImprumuturi =
                    new SqlCommand("SELECT COUNT(*) FROM Imprumuturi", con);

                int nrImprumuturi =
                    (int)cmdImprumuturi.ExecuteScalar();

                // imprumuturi nereturnate
                SqlCommand cmdNereturnate =
                    new SqlCommand(
                        "SELECT COUNT(*) FROM Imprumuturi WHERE DataReturnare IS NULL",
                        con);

                int nrNereturnate =
                    (int)cmdNereturnate.ExecuteScalar();

                s.Points.AddXY("Cărți", nrCarti);
                s.Points.AddXY("Cititori", nrCititori);
                s.Points.AddXY("Împrumuturi", nrImprumuturi);
                s.Points.AddXY("Nereturnate", nrNereturnate);
            }

            chart1.Series.Add(s);
        }
    }
}
