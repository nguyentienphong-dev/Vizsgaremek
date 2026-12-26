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
    public class ServiceVideojatekAruhaz : IServiceVideojatekAruhaz
    {
        private PlayerVerdictDbContext _context;
        public ServiceVideojatekAruhaz(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? VideojatekAruhazHozzaadas(VideojatekAruhaz videojatekAruhaz)
        {
            VideojatekAruhaz? _videojatekAruhaz = _context.videojatekAruhazak.Add(videojatekAruhaz).Entity;
            if (_videojatekAruhaz != null)
            {
                _context.SaveChanges();
                return _videojatekAruhaz.videojatekAruhazId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<VideojatekAruhaz>? VideojatekAruhazakOsszesLekerdezes()
        {
            List<VideojatekAruhaz>? _videojatekAruhazak = _context.videojatekAruhazak.ToList();
            if (_videojatekAruhazak != null)
            {
                return _videojatekAruhazak;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public VideojatekAruhaz? VideojatekAruhazLekerdezesIdAlapjan(int id)
        {
            VideojatekAruhaz? _videojatekAruhaz = _context.videojatekAruhazak.Find(id);
            if (_videojatekAruhaz != null)
            {
                return _videojatekAruhaz;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public VideojatekAruhaz? VideojatekAruhazModositas(VideojatekAruhaz videojatekAruhaz)
        {
            var _videojatekAruhaz = _context.videojatekAruhazak.Update(videojatekAruhaz);
            if (_videojatekAruhaz != null)
            {
                _context.SaveChanges();
                return _videojatekAruhaz.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? VideojatekAruhazTorlesIdAlapjan(int id)
        {
            VideojatekAruhaz? _videojatekAruhaz = _context.videojatekAruhazak.Find(id);
            if (_videojatekAruhaz != null)
            {
                var result = _context.videojatekAruhazak.Remove(_videojatekAruhaz);
                _context.SaveChanges();
                return _videojatekAruhaz.videojatekAruhazId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
