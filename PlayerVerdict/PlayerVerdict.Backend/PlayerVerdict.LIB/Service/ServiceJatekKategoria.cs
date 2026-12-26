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
    public class ServiceJatekKategoria : IServiceJatekKategoria
    {
        private PlayerVerdictDbContext _context;
        public ServiceJatekKategoria(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? JatekKategoriaHozzaadas(JatekKategoria jatekKategoria)
        {
            JatekKategoria? _jatekKategoria = _context.jatekKategoriak.Add(jatekKategoria).Entity;
            if (_jatekKategoria != null)
            {
                _context.SaveChanges();
                return _jatekKategoria.jatekId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<JatekKategoria>? JatekKategoriakOsszesLekerdezes()
        {
            List<JatekKategoria>? _jatekKategoriak = _context.jatekKategoriak.ToList();
            if (_jatekKategoriak != null)
            {
                return _jatekKategoriak;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public JatekKategoria? JatekKategoriaLekerdezesIdAlapjan(int id)
        {
            JatekKategoria? _jatekKategoria = _context.jatekKategoriak.Find(id);
            if (_jatekKategoria != null)
            {
                return _jatekKategoria;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public JatekKategoria? JatekKategoriaModositas(JatekKategoria jatekKategoria)
        {
            var _jatekKategoria = _context.jatekKategoriak.Update(jatekKategoria);
            if (_jatekKategoria != null)
            {
                _context.SaveChanges();
                return _jatekKategoria.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? JatekKategoriaTorlesIdAlapjan(int id)
        {
            JatekKategoria? _jatekKategoria = _context.jatekKategoriak.Find(id);
            if (_jatekKategoria != null)
            {
                var result = _context.jatekKategoriak.Remove(_jatekKategoria);
                _context.SaveChanges();
                return _jatekKategoria.jatekId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
