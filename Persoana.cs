using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Persoana
    {

        public int Id { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string CNP { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        public string NumeComplet => $"{Nume} {Prenume}";

        public Persoana() { }

        public Persoana(string nume, string prenume, string cnp)
        {
            Nume = nume;
            Prenume = prenume;
            CNP = cnp;
        }

        // metoda virtuala
        public virtual string GetInfo()
        {
            return $"{NumeComplet} | CNP: {CNP} | Tel: {Telefon}";
        }

        public override string ToString() => NumeComplet;
    }
}
