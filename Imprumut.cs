using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    [Serializable]
    public class Imprumut
    {
        public int Id { get; set; }
        public int IdCarte { get; set; }
        public int IdCititor { get; set; }
        public DateTime DataImprumut { get; set; }
        public DateTime DataScadenta { get; set; }
        public DateTime? DataReturnare { get; set; }
        public bool EsteReturnat => DataReturnare.HasValue;
        public bool EsteIntarziat => !EsteReturnat && DateTime.Now > DataScadenta;

        // Referințe pentru afișare
        public Carte Carte { get; set; }
        public Cititor Cititor { get; set; }
    }
}
    
