using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceJatek
    {
        // GET kérés
        public List<Jatek>? JatekokOsszesLekerdezes();
        // GET kérés
        public Jatek? JatekLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? JatekHozzaadas(Jatek jatek);
        // PUT kérés
        public Jatek? JatekModositas(Jatek jatek);
        // DELETE kérés
        public int? JatekTorlesIdAlapjan(int id);
    }
}
