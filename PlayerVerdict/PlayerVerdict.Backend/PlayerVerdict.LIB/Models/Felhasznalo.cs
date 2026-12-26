using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class Felhasznalo
    {
        [Key] public int felhasznaloId { get; set; }
        public string felhasznaloNev { get; set; }
        public string felhasznaloJelszo { get; set; }
        public string? felhasznaloProfilKepUrl { get; set; }
        public string felhasznaloEmail { get; set; }
        public DateTime felhasznaloLetrehozasDatum { get; set; }
    }
}
