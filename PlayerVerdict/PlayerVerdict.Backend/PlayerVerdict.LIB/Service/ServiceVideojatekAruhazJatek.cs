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
    public class ServiceVideojatekAruhazJatek : IServiceVideojatekAruhazJatek
    {
        private PlayerVerdictDbContext _context;
        public ServiceVideojatekAruhazJatek(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? VideojatekAruhazJatekHozzaadas(VideojatekAruhazJatek videojatekAruhazJatek)
        {
            VideojatekAruhazJatek? _videojatekAruhazJatek = _context.videojatekAruhazJatekok.Add(videojatekAruhazJatek).Entity;
            if (_videojatekAruhazJatek != null)
            {
                _context.SaveChanges();
                return _videojatekAruhazJatek.jatekId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<VideojatekAruhazJatek>? VideojatekAruhazJatekokOsszesLekerdezes()
        {
            List<VideojatekAruhazJatek>? _videojatekAruhazJatek = _context.videojatekAruhazJatekok.ToList();
            if (_videojatekAruhazJatek != null)
            {
                return _videojatekAruhazJatek;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public VideojatekAruhazJatek? VideojatekAruhazJatekLekerdezesIdAlapjan(int id)
        {
            VideojatekAruhazJatek? _videojatekAruhazJatek = _context.videojatekAruhazJatekok.Find(id);
            if (_videojatekAruhazJatek != null)
            {
                return _videojatekAruhazJatek;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public VideojatekAruhazJatek? VideojatekAruhazJatekModositas(VideojatekAruhazJatek videojatekAruhazJatek)
        {
            var _videojatekAruhazJatek = _context.videojatekAruhazJatekok.Update(videojatekAruhazJatek);
            if (_videojatekAruhazJatek != null)
            {
                _context.SaveChanges();
                return _videojatekAruhazJatek.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? VideojatekAruhazJatekTorlesIdAlapjan(int id)
        {
            VideojatekAruhazJatek? _videojatekAruhazJatek = _context.videojatekAruhazJatekok.Find(id);
            if (_videojatekAruhazJatek != null)
            {
                var result = _context.videojatekAruhazJatekok.Remove(_videojatekAruhazJatek);
                _context.SaveChanges();
                return _videojatekAruhazJatek.jatekId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
