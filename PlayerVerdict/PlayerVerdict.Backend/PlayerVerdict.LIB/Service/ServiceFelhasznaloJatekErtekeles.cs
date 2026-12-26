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
            FelhasznaloJatekErtekeles? _felhasznaloJatekErtekeles = _context.felhasznaloJatekErtekelesek.Add(felhasznaloJatekErtekeles).Entity;
            if (_felhasznaloJatekErtekeles != null)
            {
                _context.SaveChanges();
                return _felhasznaloJatekErtekeles.felhasznaloId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<FelhasznaloJatekErtekeles>? FelhasznaloJatekErtekelesekOsszesLekerdezes()
        {
            List<FelhasznaloJatekErtekeles>? _felhasznaloJatekErtekeles = _context.felhasznaloJatekErtekelesek.ToList();
            if (_felhasznaloJatekErtekeles != null)
            {
                return _felhasznaloJatekErtekeles;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public FelhasznaloJatekErtekeles? FelhasznaloJatekErtekelesLekerdezesIdAlapjan(int id)
        {
            FelhasznaloJatekErtekeles? _felhasznaloJatekErtekeles = _context.felhasznaloJatekErtekelesek.Find(id);
            if (_felhasznaloJatekErtekeles != null)
            {
                return _felhasznaloJatekErtekeles;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public FelhasznaloJatekErtekeles? FelhasznaloJatekErtekelesModositas(FelhasznaloJatekErtekeles felhasznaloJatekErtekeles)
        {
            var _felhasznaloJatekErtekeles = _context.felhasznaloJatekErtekelesek.Update(felhasznaloJatekErtekeles);
            if (_felhasznaloJatekErtekeles != null)
            {
                _context.SaveChanges();
                return _felhasznaloJatekErtekeles.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? FelhasznaloJatekErtekelesTorlesIdAlapjan(int id)
        {
            FelhasznaloJatekErtekeles? _felhasznaloJatekErtekeles = _context.felhasznaloJatekErtekelesek.Find(id);
            if (_felhasznaloJatekErtekeles != null)
            {
                var result = _context.felhasznaloJatekErtekelesek.Remove(_felhasznaloJatekErtekeles);
                _context.SaveChanges();
                return _felhasznaloJatekErtekeles.felhasznaloId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
