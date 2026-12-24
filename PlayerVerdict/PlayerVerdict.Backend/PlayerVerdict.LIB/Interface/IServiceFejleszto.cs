using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Interface
{
    public interface IServiceFejleszto
    { 
        // GET kérés
        public List<Fejleszto>? FejlesztokOsszesLekerdezes();
        // GET kérés
        public Fejleszto? FejlesztoLekerdezesIdAlapjan(int id);
        // POST kérés
        public int? FejlesztoHozzaadas(Fejleszto fejleszto);
        // PUT kérés
        public Fejleszto? FejlesztoModositas(Fejleszto fejleszto);
        // DELETE kérés
        public int? FejlesztoTorlesIdAlapjan(int id);
    }
}
