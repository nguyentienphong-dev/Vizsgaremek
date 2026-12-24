using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceFelhasznalo
    {
        // GET kérés
        public List<Felhasznalo>? FelhasznalokOsszesLekerdezes();
        // GET kérés
        public Felhasznalo? FelhasznaloLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? FelhasznaloHozzaadas(Felhasznalo felhasznalo);
        // PUT kérés
        public Felhasznalo? FelhasznaloModositas(Felhasznalo felhasznalo);
        // DELETE kérés
        public int? FelhasznaloTorlesIdAlapjan(int id);
    }
}
