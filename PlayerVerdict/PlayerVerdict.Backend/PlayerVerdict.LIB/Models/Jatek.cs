using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class Jatek
    {
        [Key] public int jatekId { get; set; }
        public string jatekNev { get; set; }
        public string? jatekKepUrl { get; set; }
        public int jatekMegjelenesiEv { get; set; }
        public int fejlesztoId { get; set; }
        public int kiadoId { get; set; }
        public int? jatekAr { get; set; }
        public string? jatekLeiras { get; set; }
        public DateTime jatekAdatUtolsoFrissiteseDatum { get; set; }
    }
}
