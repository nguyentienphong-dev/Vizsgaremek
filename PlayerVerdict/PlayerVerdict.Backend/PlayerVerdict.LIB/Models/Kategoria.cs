using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class Kategoria
    {
        [Key] public int kategoriaId { get; set; }
        public string kategoriaNev { get; set; }
    }
}
