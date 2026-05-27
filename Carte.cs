using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    [Serializable]
    public class Carte
    {
        public int Id { get; set; }
        public string Titlu { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int NrExemplare { get; set; }
        public int NrDisponibile { get; set; }
         public override string ToString() => $"{Titlu} - {Autor}";


    }
}
