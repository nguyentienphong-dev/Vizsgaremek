using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class VideojatekAruhazJatek
    {
        [Key] public int videojatekAruhazJatekId { get; set; }
        public int videojatekAruhazId { get; set; }
        public int jatekId { get; set; }
        public string videojatekAruhazJatekCim { get; set; }
    }
}
