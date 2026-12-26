using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class Fejleszto
    {
        [Key] public int fejlesztoId { get; set; }
        public string fejlesztoNev { get; set; }
    }
}
