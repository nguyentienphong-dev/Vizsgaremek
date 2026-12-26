using PlayerVerdict.LIB.DTO.Models;
using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.DTO.Interface
{
    public interface IServiceDTOJatekOldalInformacio
    {
        public List<DTOJatekOldalInformacio>? DTOJatekOldalInformaciokOsszesLekerdezes();
        public DTOJatekOldalInformacio? DTOJatekOldalInformacioLekerdezesIdAlapjan(int id);
        public int? DTOJatekOldalInformacioHozzaadas(DTOJatekOldalInformacio jatekOldalInformacio);
        public DTOJatekOldalInformacio? DTOJatekOldalInformacioModositas(DTOJatekOldalInformacio jatekOldalInformacio);
        public int? DTOJatekOldalInformacioTorlesIdAlapjan(int id);
    }
}
