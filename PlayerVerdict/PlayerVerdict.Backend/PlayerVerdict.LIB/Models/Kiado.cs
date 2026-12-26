
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class Kiado
    {
        [Key] public int kiadoId { get; set; }
        public string kiadoNev { get; set; }
    }
}
