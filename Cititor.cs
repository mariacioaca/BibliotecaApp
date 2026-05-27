using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    [Serializable]
    public class Cititor : Persoana
    {
        public DateTime DataInregistrare { get; set; }
        public string NumarLegitimatie { get; set; }
        public bool AbonamentActiv { get; set; }
        public Cititor()
        {
            DataInregistrare = DateTime.Now;
            AbonamentActiv = true;
        }

        public Cititor(string nume, string prenume, string cnp)
            : base(nume, prenume, cnp)  // constructorul din Persoana
        {
            DataInregistrare = DateTime.Now;
            AbonamentActiv = true;
            NumarLegitimatie = GenereazaLegitimatie();
        }

        private string GenereazaLegitimatie()
        {
            // ex LIB-2024-00123
            return $"LIB-{DateTime.Now.Year}-{new Random().Next(10000, 99999)}";
        }

        // suprascrie met din Persoana
        public override string GetInfo()
        {
            string status = AbonamentActiv ? "Activ" : "Inactiv";
            return $"{base.GetInfo()} | Legitimatie: {NumarLegitimatie} | Abonament: {status}";
        }

    }
}
