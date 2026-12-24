using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class FelhasznaloJatekErtekeles
    {
        public int felhasznaloJatekErtekelesId { get; set; }
        public int felhasznaloId { get; set; }
        public int jatekId { get; set; }
        public string? ertekeles { get; set; }
        public int? ertekelesSzam { get; set; }
        public DateTime ertekelesDatum { get; set; }
    }
}
