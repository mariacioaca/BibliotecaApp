using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaApp
{
    public partial class FormCarti : Form
    {
        private List<Carte> listaCarti = new List<Carte>();
        string connectionString =
    @"Data Source=(localdb)\MSSQLLocalDB;
      Initial Catalog=BibliotecaDB;
      Integrated Security=True";

        public FormCarti()
        {
            InitializeComponent();
            this.KeyPreview = true;
            listBoxFavorite.AllowDrop = true;

            IncarcaCartiDinBD();

        }
        private void FormCarti_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e) //btnSalveaza
        {
            using (StreamWriter sw = new StreamWriter("carti.txt"))
            {
                foreach (Carte c in listaCarti)
                {
                    sw.WriteLine($"{c.Id};{c.Titlu};{c.Autor};{c.ISBN};{c.NrExemplare};{c.NrDisponibile}");
                }
            }

            MessageBox.Show("Cărțile au fost salvate în fișier!");
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtTitlu.Text == "" || txtAutor.Text == "" ||
       txtISBN.Text == "" || txtNrExemplare.Text == "" || txtNrDisponibile.Text == "")
            {
                MessageBox.Show("Completează toate câmpurile!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("ID-ul trebuie să fie număr!");
                return;
            }

            if (!int.TryParse(txtNrExemplare.Text, out int nrExemplare))
            {
                MessageBox.Show("Numărul de exemplare trebuie să fie număr!");
                return;
            }

            if (!int.TryParse(txtNrDisponibile.Text, out int nrDisponibile))
            {
                MessageBox.Show("Numărul de exemplare disponibile trebuie să fie număr!");
                return;
            }

            if (nrDisponibile > nrExemplare)
            {
                MessageBox.Show("Numărul de exemplare disponibile nu poate fi mai mare decât numărul total!");
                return;
            }

            Carte carte = new Carte
            {
                Id = id,
                Titlu = txtTitlu.Text,
                Autor = txtAutor.Text,
                ISBN = txtISBN.Text,
                NrExemplare = nrExemplare,
                NrDisponibile = nrDisponibile
            };

            SalveazaCarteInBD(carte);
            IncarcaCartiDinBD();
            CurataCampuri();

            MessageBox.Show("Cartea a fost adăugată!");

            txtId.Clear();
            txtTitlu.Clear();
            txtAutor.Clear();
            txtISBN.Clear();
            txtNrExemplare.Clear();
            txtNrDisponibile.Clear();
        }
        private void CurataCampuri()
        {
            txtId.Clear();
            txtTitlu.Clear();
            txtAutor.Clear();
            txtISBN.Clear();
            txtNrExemplare.Clear();
            txtNrDisponibile.Clear();

            txtId.Focus();
        }

        private void btnIncarca_Click(object sender, EventArgs e)
        {

            listaCarti.Clear();
            listBoxCarti.Items.Clear();

            if (!File.Exists("carti.txt"))
            {
                MessageBox.Show("Fișierul carti.txt nu există!");
                return;
            }

            string[] linii = File.ReadAllLines("carti.txt");

            foreach (string linie in linii)
            {
                string[] p = linie.Split(';');

                Carte c = new Carte
                {
                    Id = int.Parse(p[0]),
                    Titlu = p[1],
                    Autor = p[2],
                    ISBN = p[3],
                    NrExemplare = int.Parse(p[4]),
                    NrDisponibile = int.Parse(p[5])
                };

                listaCarti.Add(c);
                listBoxCarti.Items.Add(c);
            }

            MessageBox.Show("Cărțile au fost încărcate!");
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {

            if (listBoxCarti.SelectedIndex == -1)
            {
                MessageBox.Show("Selectează o carte!");
                return;
            }

            listaCarti.RemoveAt(listBoxCarti.SelectedIndex);
            listBoxCarti.Items.RemoveAt(listBoxCarti.SelectedIndex);
        }

        private void FormCarti_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.T)
                txtTitlu.Focus();

            if (e.Alt && e.KeyCode == Keys.A)
                txtAutor.Focus();

            if (e.Alt && e.KeyCode == Keys.I)
                txtISBN.Focus();

            if (e.Control && e.KeyCode == Keys.S)
                btnSalveaza.PerformClick();

            if (e.KeyCode == Keys.Delete)
                btnSterge.PerformClick();

            if (e.KeyCode == Keys.Enter)
                btnAdauga.PerformClick();


        }

        private void stergeCarteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSterge.PerformClick();
        }

        private void salveazaListaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSalveaza.PerformClick();
        }

        private void curataCampuriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtTitlu.Clear();
            txtAutor.Clear();
            txtISBN.Clear();
            txtNrExemplare.Clear();
            txtNrDisponibile.Clear();
        }

        private void listBoxFavorite_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void listBoxCarti_MouseDown(object sender, MouseEventArgs e)
        {

            if (listBoxCarti.SelectedItem != null)
            {
                listBoxCarti.DoDragDrop(listBoxCarti.SelectedItem.ToString(), DragDropEffects.Copy);
            }
        }

        private void listBoxFavorite_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void listBoxFavorite_DragDrop(object sender, DragEventArgs e)
        {

            string text = e.Data.GetData(DataFormats.Text).ToString();
            listBoxFavorite.Items.Add(text);
        }

        private void SalveazaCarteInBD(Carte c)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Carti
                        VALUES (@Id, @Titlu, @Autor,
                                @ISBN, @NrExemplare,
                                @NrDisponibile)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", c.Id);
                cmd.Parameters.AddWithValue("@Titlu", c.Titlu);
                cmd.Parameters.AddWithValue("@Autor", c.Autor);
                cmd.Parameters.AddWithValue("@ISBN", c.ISBN);
                cmd.Parameters.AddWithValue("@NrExemplare", c.NrExemplare);
                cmd.Parameters.AddWithValue("@NrDisponibile", c.NrDisponibile);

                cmd.ExecuteNonQuery();
            }
        }

        private void IncarcaCartiDinBD()
        {
            listaCarti.Clear();
            listBoxCarti.Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT Id, Titlu, Autor, ISBN, NrExemplare, NrDisponibile FROM Carti";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Carte c = new Carte
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Titlu = dr["Titlu"].ToString(),
                        Autor = dr["Autor"].ToString(),
                        ISBN = dr["ISBN"].ToString(),
                        NrExemplare = Convert.ToInt32(dr["NrExemplare"]),
                        NrDisponibile = Convert.ToInt32(dr["NrDisponibile"])
                    };

                    listaCarti.Add(c);
                    listBoxCarti.Items.Add(c);
                }
            }
        }
    }
}