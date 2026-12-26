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
    public class ServiceKiado : IServiceKiado
    {
        private PlayerVerdictDbContext _context;
        public ServiceKiado(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? KiadoHozzaadas(Kiado kiado)
        {
            Kiado? _kiado = _context.kiadok.Add(kiado).Entity;
            if (_kiado != null)
            {
                _context.SaveChanges();
                return _kiado.kiadoId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<Kiado>? KiadokOsszesLekerdezes()
        {
            List<Kiado>? _kiadok = _context.kiadok.ToList();
            if (_kiadok != null)
            {
                return _kiadok;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public Kiado? KiadoLekerdezesIdAlapjan(int id)
        {
            Kiado? _kiado = _context.kiadok.Find(id);
            if (_kiado != null)
            {
                return _kiado;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public Kiado? KiadoModositas(Kiado kiado)
        {
            var _kiado = _context.kiadok.Update(kiado);
            if (_kiado != null)
            {
                _context.SaveChanges();
                return _kiado.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? KiadoTorlesIdAlapjan(int id)
        {
            Kiado? _kiado = _context.kiadok.Find(id);
            if (_kiado != null)
            {
                var result = _context.kiadok.Remove(_kiado);
                _context.SaveChanges();
                return _kiado.kiadoId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
