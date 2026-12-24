using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceVideojatekAruhazJatek
    {
        // GET kérés
        public List<VideojatekAruhazJatek>? VideojatekAruhazJatekokOsszesLekerdezes();
        // GET kérés
        public VideojatekAruhazJatek? VideojatekAruhazJatekLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? VideojatekAruhazJatekHozzaadas(VideojatekAruhazJatek videojatekAruhazJatek);
        // PUT kérés
        public VideojatekAruhazJatek? VideojatekAruhazJatekModositas(VideojatekAruhazJatek videojatekAruhazJatek);
        // DELETE kérés
        public int? VideojatekAruhazJatekTorlesIdAlapjan(int id);
    }
}
