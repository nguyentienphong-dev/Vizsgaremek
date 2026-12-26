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
            Felhasznalo? _felhasznalo = _context.felhasznalok.Add(felhasznalo).Entity;
            if (_felhasznalo != null)
            {
                _context.SaveChanges();
                return _felhasznalo.felhasznaloId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<Felhasznalo>? FelhasznalokOsszesLekerdezes()
        {
            List<Felhasznalo>? _felhasznalo = _context.felhasznalok.ToList();
            if (_felhasznalo != null)
            {
                return _felhasznalo;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public Felhasznalo? FelhasznaloLekerdezesIdAlapjan(int id)
        {
            Felhasznalo? _felhasznalo = _context.felhasznalok.Find(id);
            if (_felhasznalo != null)
            {
                return _felhasznalo;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public Felhasznalo? FelhasznaloModositas(Felhasznalo felhasznalo)
        {
            var _felhasznalo = _context.felhasznalok.Update(felhasznalo);
            if (_felhasznalo != null)
            {
                _context.SaveChanges();
                return _felhasznalo.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? FelhasznaloTorlesIdAlapjan(int id)
        {
            Felhasznalo? _felhasznalo = _context.felhasznalok.Find(id);
            if (_felhasznalo != null)
            {
                var result = _context.felhasznalok.Remove(_felhasznalo);
                _context.SaveChanges();
                return _felhasznalo.felhasznaloId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
