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
    public partial class FormCititori : Form
    {
        private List<Cititor> listaCititori = new List<Cititor>();

        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=BibliotecaDB;
              Integrated Security=True";

        public FormCititori()
        {
            InitializeComponent();
            IncarcaCititoriDinBD();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormCititori_Load(object sender, EventArgs e)
        {

        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtNume.Text == "" || txtPrenume.Text == "" ||
                txtCNP.Text == "" || txtTelefon.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Completează toate câmpurile!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("ID-ul trebuie să fie număr!");
                return;
            }

            if (txtCNP.Text.Length != 13)
            {
                MessageBox.Show("CNP-ul trebuie să aibă 13 cifre!");
                return;
            }

            Cititor c = new Cititor(txtNume.Text, txtPrenume.Text, txtCNP.Text);

            c.Id = id;
            c.Telefon = txtTelefon.Text;
            c.Email = txtEmail.Text;
            c.AbonamentActiv = chkAbonamentActiv.Checked;

            SalveazaCititorInBD(c);
            IncarcaCititoriDinBD();
            CurataCampuri();

            MessageBox.Show("Cititorul a fost adăugat!");
        }

        private void SalveazaCititorInBD(Cititor c)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"INSERT INTO Cititori
                                    VALUES (@Id, @Nume, @Prenume, @CNP,
                                            @Telefon, @Email, @NumarLegitimatie,
                                            @AbonamentActiv)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.Parameters.AddWithValue("@Nume", c.Nume);
                    cmd.Parameters.AddWithValue("@Prenume", c.Prenume);
                    cmd.Parameters.AddWithValue("@CNP", c.CNP);
                    cmd.Parameters.AddWithValue("@Telefon", c.Telefon);
                    cmd.Parameters.AddWithValue("@Email", c.Email);
                    cmd.Parameters.AddWithValue("@NumarLegitimatie", c.NumarLegitimatie);
                    cmd.Parameters.AddWithValue("@AbonamentActiv", c.AbonamentActiv);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Există deja un cititor cu acest ID în baza de date!");
            }
        }

        private void IncarcaCititoriDinBD()
        {
            listaCititori.Clear();
            listBoxCititori.Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Cititori";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Cititor c = new Cititor
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Nume = dr["Nume"].ToString(),
                        Prenume = dr["Prenume"].ToString(),
                        CNP = dr["CNP"].ToString(),
                        Telefon = dr["Telefon"].ToString(),
                        Email = dr["Email"].ToString(),
                        NumarLegitimatie = dr["NumarLegitimatie"].ToString(),
                        AbonamentActiv = Convert.ToBoolean(dr["AbonamentActiv"])
                    };

                    listaCititori.Add(c);
                    listBoxCititori.Items.Add(c.GetInfo());
                }
            }
        }


        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (listBoxCititori.SelectedIndex == -1)
            {
                MessageBox.Show("Selectează un cititor!");
                return;
            }

            int id = listaCititori[listBoxCititori.SelectedIndex].Id;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM Cititori WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            IncarcaCititoriDinBD();

            MessageBox.Show("Cititorul a fost șters!");
        }

        private void CurataCampuri()
        {
            txtId.Clear();
            txtNume.Clear();
            txtPrenume.Clear();
            txtCNP.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            chkAbonamentActiv.Checked = false;

            txtId.Focus();
        }
    }
}
