using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.DTO.Models
{
    public class DTOJatekOldalInformacio
    {
        public DTOJatekOldalInformacio(int jatekId, string jatekNev, string? jatekKepUrl, int jatekMegjelenesiEv, Fejleszto fejleszto, Kiado kiado, int? jatekAr, string? jatekLeiras, DateTime jatekAdatUtolsoFrissitesaDatum, List<Kategoria> kategoriak)
        {
            this.jatekId = jatekId;
            this.jatekNev = jatekNev;
            this.jatekKepUrl = jatekKepUrl;
            this.jatekMegjelenesiEv = jatekMegjelenesiEv;
            this.fejleszto = fejleszto;
            this.kiado = kiado;
            this.jatekAr = jatekAr;
            this.jatekLeiras = jatekLeiras;
            this.jatekAdatUtolsoFrissitesaDatum = jatekAdatUtolsoFrissitesaDatum;
            this.kategoriak = kategoriak;
        }
        public DTOJatekOldalInformacio() { }

        public int jatekId { get; set; }
        public string jatekNev { get; set; }
        public string? jatekKepUrl { get; set; }
        public int jatekMegjelenesiEv { get; set; }
        public Fejleszto fejleszto { get; set; }
        public Kiado kiado { get; set; }
        public int? jatekAr { get; set; }
        public string? jatekLeiras { get; set; }
        public DateTime jatekAdatUtolsoFrissitesaDatum { get; set; }
        public List<Kategoria> kategoriak { get; set; }
    }
}
