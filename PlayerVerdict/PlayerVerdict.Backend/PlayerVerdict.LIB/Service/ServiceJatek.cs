using Microsoft.EntityFrameworkCore;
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
    public class ServiceJatek : IServiceJatek
    {
        private PlayerVerdictDbContext _context;
        public ServiceJatek(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? JatekHozzaadas(Jatek jatek)
        {
            Jatek? _jatek = _context.jatekok.Add(jatek).Entity;
            if (_jatek != null)
            {
                _context.SaveChanges();
                return _jatek.jatekId;
            }
            return null;
        }

        // GET
        public List<Jatek>? JatekokOsszesLekerdezes()
        {
            List<Jatek>? _jatekok = _context.jatekok.ToList();
            if (_jatekok != null)
            {
                return _jatekok;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public Jatek? JatekLekerdezesIdAlapjan(int id)
        {
            Jatek? _jatek = _context.jatekok.Find(id);
            if (_jatek != null)
            {
                return _jatek;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public Jatek? JatekModositas(Jatek jatek)
        {
            var _jatek = _context.jatekok.Update(jatek);
            if (_jatek != null)
            {
                _context.SaveChanges();
                return _jatek.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? JatekTorlesIdAlapjan(int id)
        {
            Jatek? _jatek = _context.jatekok.Find(id);
            if (_jatek != null)
            {
                var result = _context.jatekok.Remove(_jatek);
                _context.SaveChanges();
                return _jatek.jatekId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
