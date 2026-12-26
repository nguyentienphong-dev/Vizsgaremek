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
    public class ServiceKategoria : IServiceKategoria
    {
        private PlayerVerdictDbContext _context;
        public ServiceKategoria(PlayerVerdictDbContext context)
        {
            _context = context;
        }

        // POST
        public int? KategoriaHozzaadas(Kategoria kategoria)
        {
            Kategoria? _kategoria = _context.kategoriak.Add(kategoria).Entity;
            if (_kategoria != null)
            {
                _context.SaveChanges();
                return _kategoria.kategoriaId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET
        public List<Kategoria>? KategoriakOsszesLekerdezes()
        {
            List<Kategoria>? _kategoriak = _context.kategoriak.ToList();
            if (_kategoriak != null)
            {
                return _kategoriak;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public Kategoria? KategoriaLekerdezesIdAlapjan(int id)
        {
            Kategoria? _kategoria = _context.kategoriak.Find(id);
            if (_kategoria != null)
            {
                return _kategoria;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public Kategoria? KategoriaModositas(Kategoria kategoria)
        {
            var _kategoria = _context.kategoriak.Update(kategoria);
            if (_kategoria != null)
            {
                _context.SaveChanges();
                return _kategoria.Entity;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // DELETE
        public int? KategoriaTorlesIdAlapjan(int id)
        {
            Kategoria? _kategoria = _context.kategoriak.Find(id);
            if (_kategoria != null)
            {
                var result = _context.kategoriak.Remove(_kategoria);
                _context.SaveChanges();
                return _kategoria.kategoriaId;
            }
            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }
    }
}
