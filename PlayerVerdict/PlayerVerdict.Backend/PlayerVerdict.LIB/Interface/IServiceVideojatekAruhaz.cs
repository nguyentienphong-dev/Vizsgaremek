using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceVideojatekAruhaz
    {
        // GET kérés
        public List<VideojatekAruhaz>? VideojatekAruhazakOsszesLekerdezes();
        // GET kérés
        public VideojatekAruhaz? VideojatekAruhazLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? VideojatekAruhazHozzaadas(VideojatekAruhaz videojatekAruhaz);
        // PUT kérés
        public VideojatekAruhaz? VideojatekAruhazModositas(VideojatekAruhaz videojatekAruhaz);
        // DELETE kérés
        public int? VideojatekAruhazTorlesIdAlapjan(int id);
    }
}
