using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceKiado
    {
        // GET kérés
        public List<Kiado>? KiadokOsszesLekerdezes();
        // GET kérés
        public Kiado? KiadoLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? KiadoHozzaadas(Kiado kiado);
        // PUT kérés
        public Kiado? KiadoModositas(Kiado kiado);
        // DELETE kérés
        public int? KiadoTorlesIdAlapjan(int id);
    }
}
