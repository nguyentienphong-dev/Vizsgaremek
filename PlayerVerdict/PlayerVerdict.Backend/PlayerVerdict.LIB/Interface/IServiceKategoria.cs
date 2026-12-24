using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceKategoria
    {
        // GET kérés
        public List<Kategoria>? KategoriakOsszesLekerdezes();
        // GET kérés
        public Kategoria? KategoriaLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? KategoriaHozzaadas(Kategoria kategoria);
        // PUT kérés
        public Kategoria? KategoriaModositas(Kategoria kategoria);
        // DELETE kérés
        public int? KategoriaTorlesIdAlapjan(int id);
    }
}
