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

namespace BibliotecaApp
{
    public partial class FormImprumuturi : Form
    {
        List<Imprumut> listaImprumuturi = new List<Imprumut>();
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=BibliotecaDB;
              Integrated Security=True";
        public FormImprumuturi()
        {
            InitializeComponent();
            IncarcaImprumuturiDinBD();
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (txtIdImprumut.Text == "" ||
               txtIdCarte.Text == "" ||
               txtIdCititor.Text == "")
            {
                MessageBox.Show("Completează toate câmpurile!");
                return;
            }

            if (!int.TryParse(txtIdImprumut.Text, out int idImprumut))
            {
                MessageBox.Show("ID împrumut invalid!");
                return;
            }

            if (!int.TryParse(txtIdCarte.Text, out int idCarte))
            {
                MessageBox.Show("ID carte invalid!");
                return;
            }

            if (!int.TryParse(txtIdCititor.Text, out int idCititor))
            {
                MessageBox.Show("ID cititor invalid!");
                return;
            }

            Imprumut i = new Imprumut
            {
                Id = idImprumut,
                IdCarte = idCarte,
                IdCititor = idCititor,
                DataImprumut = dateTimePickerImprumut.Value,
                DataScadenta = dateTimePickerScadenta.Value
            };

            SalveazaImprumutInBD(i);

            IncarcaImprumuturiDinBD();

            CurataCampuri();

            MessageBox.Show("Împrumut adăugat!");
        }
        private void SalveazaImprumutInBD(Imprumut i)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        @"INSERT INTO Imprumuturi
                        VALUES (@Id,
                                @IdCarte,
                                @IdCititor,
                                @DataImprumut,
                                @DataScadenta,
                                NULL)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Id", i.Id);
                    cmd.Parameters.AddWithValue("@IdCarte", i.IdCarte);
                    cmd.Parameters.AddWithValue("@IdCititor", i.IdCititor);
                    cmd.Parameters.AddWithValue("@DataImprumut", i.DataImprumut);
                    cmd.Parameters.AddWithValue("@DataScadenta", i.DataScadenta);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message);
            }
        }

        private void IncarcaImprumuturiDinBD()
        {
            listaImprumuturi.Clear();
            listBoxImprumuturi.Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Imprumuturi";

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Imprumut i = new Imprumut
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        IdCarte = Convert.ToInt32(dr["IdCarte"]),
                        IdCititor = Convert.ToInt32(dr["IdCititor"]),
                        DataImprumut = Convert.ToDateTime(dr["DataImprumut"]),
                        DataScadenta = Convert.ToDateTime(dr["DataScadenta"]),
                        DataReturnare = dr["DataReturnare"] == DBNull.Value
                             ? (DateTime?)null
                              : Convert.ToDateTime(dr["DataReturnare"])

                    };

                    listaImprumuturi.Add(i);

                    string status =
                        i.DataReturnare == null
                        ? "NERETURNAT"
                        : "RETURNAT";

                    listBoxImprumuturi.Items.Add(
                        $"Împrumut #{i.Id} | Carte {i.IdCarte} | Cititor {i.IdCititor} | {status}");
                }
            }
        }

        private void btnReturnare_Click(object sender, EventArgs e)
        {

            if (listBoxImprumuturi.SelectedIndex == -1)
            {
                MessageBox.Show("Selectează un împrumut!");
                return;
            }

            int id =
                listaImprumuturi[listBoxImprumuturi.SelectedIndex].Id;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query =
                    @"UPDATE Imprumuturi
                      SET DataReturnare = @DataReturnare
                      WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@DataReturnare", DateTime.Now);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }

            IncarcaImprumuturiDinBD();

            MessageBox.Show("Cartea a fost returnată!");
        }

        private void CurataCampuri()
        {
            txtIdImprumut.Clear();
            txtIdCarte.Clear();
            txtIdCititor.Clear();

            txtIdImprumut.Focus();
        }
    }
}
