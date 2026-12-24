using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceFelhasznaloJatekErtekeles
    {
        // GET kérés
        public List<FelhasznaloJatekErtekeles>? FelhasznaloJatekErtekelesekOsszesLekerdezes();
        // GET kérés
        public FelhasznaloJatekErtekeles? FelhasznaloJatekErtekelesLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? FelhasznaloJatekErtekelesHozzaadas(FelhasznaloJatekErtekeles felhasznaloJatekErtekeles);
        // PUT kérés
        public FelhasznaloJatekErtekeles? FelhasznaloJatekErtekelesModositas(FelhasznaloJatekErtekeles felhasznaloJatekErtekeles);
        // DELETE kérés
        public int? FelhasznaloJatekErtekelesTorlesIdAlapjan(int id);
    }
}
