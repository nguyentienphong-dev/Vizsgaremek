using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class JatekKategoria
    {
        [Key] public int jatekKategoriaId { get; set; }
        public int kategoriaId { get; set; }
        public int jatekId { get; set; }
    }
}
