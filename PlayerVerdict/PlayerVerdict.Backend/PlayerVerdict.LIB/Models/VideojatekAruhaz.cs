using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Models
{
    public class VideojatekAruhaz
    {
        [Key] public int videojatekAruhazId { get; set; }
        public string videojatekAruhazNev { get; set; }
    }
}
