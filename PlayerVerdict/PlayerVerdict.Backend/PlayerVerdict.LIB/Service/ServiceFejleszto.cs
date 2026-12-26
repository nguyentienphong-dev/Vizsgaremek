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
    public class ServiceFejleszto : IServiceFejleszto
    {
        private PlayerVerdictDbContext _context;
        public ServiceFejleszto(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? FejlesztoHozzaadas(Fejleszto fejleszto)
        {
            Fejleszto? _fejleszto = _context.fejlesztok.Add(fejleszto).Entity;
            if (_fejleszto != null)
            {
                return _fejleszto.fejlesztoId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<Fejleszto>? FejlesztokOsszesLekerdezes()
        {
            List<Fejleszto>? _fejlesztok = _context.fejlesztok.ToList();
            if (_fejlesztok != null)
            {
                _context.SaveChanges();
                return _fejlesztok;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public Fejleszto? FejlesztoLekerdezesIdAlapjan(int id)
        {
            Fejleszto? _fejleszto = _context.fejlesztok.Find(id);
            if (_fejleszto != null)
            {
                return _fejleszto;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public Fejleszto? FejlesztoModositas(Fejleszto fejleszto)
        {
            var _fejleszto = _context.fejlesztok.Update(fejleszto);
            if (_fejleszto != null)
            {
                _context.SaveChanges();
                return _fejleszto.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? FejlesztoTorlesIdAlapjan(int id)
        {
            Fejleszto? _fejleszto = _context.fejlesztok.Find(id);
            if (_fejleszto != null)
            {
                var result = _context.fejlesztok.Remove(_fejleszto);
                _context.SaveChanges();
                return _fejleszto.fejlesztoId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
