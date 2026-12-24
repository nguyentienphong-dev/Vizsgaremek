using PlayerVerdict.LIB.Data;
using PlayerVerdict.LIB.Interface;
using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Service
{
    public class ServiceFelhasznaloJatekErtekeles : IServiceFelhasznaloJatekErtekeles
    {
        private PlayerVerdictDbContext _context;
        public ServiceFelhasznaloJatekErtekeles(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? FelhasznaloJatekErtekelesHozzaadas(FelhasznaloJatekErtekeles felhasznaloJatekErtekeles)
        {
            throw new NotImplementedException();
        }

        // GET
        public List<FelhasznaloJatekErtekeles>? FelhasznaloJatekErtekelesekOsszesLekerdezes()
        {
            throw new NotImplementedException();
        }

        // GET 1
        public FelhasznaloJatekErtekeles? FelhasznaloJatekErtekelesLekerdezesIdAlapjan(int id)
        {
            throw new NotImplementedException();
        }

        // PUT
        public FelhasznaloJatekErtekeles? FelhasznaloJatekErtekelesModositas(FelhasznaloJatekErtekeles felhasznaloJatekErtekeles)
        {
            throw new NotImplementedException();
        }

        // DELETE
        public int? FelhasznaloJatekErtekelesTorlesIdAlapjan(int id)
        {
            throw new NotImplementedException();
        }
    }
}
