using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceJatekKategoria
    {
        // GET kérés
        public List<JatekKategoria>? JatekKategoriakOsszesLekerdezes();
        // GET kérés
        public JatekKategoria? JatekKategoriaLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? JatekKategoriaHozzaadas(JatekKategoria jatekKategoria);
        // PUT kérés
        public JatekKategoria? JatekKategoriaModositas(JatekKategoria jatekKategoria);
        // DELETE kérés
        public int? JatekKategoriaTorlesIdAlapjan(int id);
    }
}
