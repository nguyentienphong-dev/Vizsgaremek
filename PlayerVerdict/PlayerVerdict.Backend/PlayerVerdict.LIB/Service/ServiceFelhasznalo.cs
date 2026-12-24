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
    public class ServiceFelhasznalo : IServiceFelhasznalo
    {
        private PlayerVerdictDbContext _context;
        public ServiceFelhasznalo(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? FelhasznaloHozzaadas(Felhasznalo felhasznalo)
        {
            throw new NotImplementedException();
        }

        // GET
        public List<Felhasznalo>? FelhasznalokOsszesLekerdezes()
        {
            throw new NotImplementedException();
        }

        // GET 1
        public Felhasznalo? FelhasznaloLekerdezesIdAlapjan(int id)
        {
            throw new NotImplementedException();
        }

        // PUT
        public Felhasznalo? FelhasznaloModositas(Felhasznalo felhasznalo)
        {
            throw new NotImplementedException();
        }

        // DELETE
        public int? FelhasznaloTorlesIdAlapjan(int id)
        {
            throw new NotImplementedException();
        }
    }
}
