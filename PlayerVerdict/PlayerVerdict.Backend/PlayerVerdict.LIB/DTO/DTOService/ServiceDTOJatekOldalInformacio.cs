using PlayerVerdict.LIB.Data;
using PlayerVerdict.LIB.DTO.Interface;
using PlayerVerdict.LIB.DTO.Models;
using PlayerVerdict.LIB.Models;
using PlayerVerdict.LIB.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.DTO.Service
{
    public class ServiceDTOJatekOldalInformacio : IServiceDTOJatekOldalInformacio
    {
        private ServiceJatek _jatek;
        private ServiceFejleszto _fejleszto;
        private ServiceKiado _kiado;
        private ServiceKategoria _kategoria;
        private ServiceJatekKategoria _jatekKategoria;

        public ServiceDTOJatekOldalInformacio(PlayerVerdictDbContext context)
        {
            _jatek = new ServiceJatek(context);
            _fejleszto = new ServiceFejleszto(context);
            _kiado = new ServiceKiado(context);
            _kategoria = new ServiceKategoria(context);
            _jatekKategoria = new ServiceJatekKategoria(context);
        }

        // POST
        public int? DTOJatekOldalInformacioHozzaadas(DTOJatekOldalInformacio jatekOldalInformacio)
        {
            throw new NotImplementedException();
        }

        // GET
        public List<DTOJatekOldalInformacio>? DTOJatekOldalInformaciokOsszesLekerdezes()
        {
            // lekérjük a szükséges táblákat
            List<Jatek>? jatekok = _jatek.JatekokOsszesLekerdezes();
            List<Fejleszto>? fejlesztok = _fejleszto.FejlesztokOsszesLekerdezes();
            List<Kiado>? kiadok = _kiado.KiadokOsszesLekerdezes();
            List<Kategoria>? kategoriak = _kategoria.KategoriakOsszesLekerdezes();
            var jatekKategoriak = _jatekKategoria.JatekKategoriakOsszesLekerdezes();

            // ha sikertelen az egyik lekérés
            if (jatekok != null && fejlesztok != null && kiadok != null && kategoriak != null && jatekKategoriak != null)
            {
                // lista a DTOJatekOldalInformacio-joz
                List<DTOJatekOldalInformacio> jatekOldalInformacio = new List<DTOJatekOldalInformacio>();

                foreach (var jatek in jatekok)
                {
                    // fejleszto válógatás a fejlesztoId alapján
                    Fejleszto _fejleszto = fejlesztok.DefaultIfEmpty().First(fejleszto => fejleszto.fejlesztoId == jatek.fejlesztoId);

                    // kiado válógatás a kiadoId alapján
                    Kiado _kiado = kiadok.DefaultIfEmpty().First(kiado => kiado.kiadoId == jatek.kiadoId);

                    // jatekId alapján kiválogatja a kategoriaId a jatekKategoriak-ból
                    var jatekKategoriai = jatekKategoriak.Where(jatekKategoria => jatekKategoria.jatekId == jatek.jatekId).Select(jatekKategoria => jatekKategoria.kategoriaId).ToList();

                    // kiválógatja azokat a Kategoria-kat amelyek szereplenek a jatekKategoriai-ban
                    List<Kategoria> _kategoriak = kategoriak.Where(kategoria =>
                                                    jatekKategoriai.Contains(kategoria.kategoriaId)).ToList();

                    // példányosítjuk az adatokból a DTOJatekOldalInformacio
                    jatekOldalInformacio.Add(new DTOJatekOldalInformacio(
                            jatek.jatekId,
                            jatek.jatekNev,
                            jatek.jatekKepUrl,
                            jatek.jatekMegjelenesiEv,
                            _fejleszto,
                       _kiado,
                            jatek.jatekAr,
                            jatek.jatekLeiras,
                            jatek.jatekAdatUtolsoFrissiteseDatum,
                   _kategoriak
                        ));
                }

                return jatekOldalInformacio;
            }

            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // GET 1
        public DTOJatekOldalInformacio? DTOJatekOldalInformacioLekerdezesIdAlapjan(int id)
        {
            // lekérjük a szükséges adatokat
            Jatek? jatek = _jatek.JatekLekerdezesIdAlapjan(id);
            Fejleszto? fejleszto = _fejleszto.FejlesztoLekerdezesIdAlapjan(jatek.fejlesztoId);
            Kiado? kiado = _kiado.KiadoLekerdezesIdAlapjan(jatek.kiadoId);
            List<Kategoria>? kategoriak = _kategoria.KategoriakOsszesLekerdezes();
            var jatekKategoriak = _jatekKategoria.JatekKategoriakOsszesLekerdezes();

            // ha sikertelen az egyik lekérés
            if (jatek != null && fejleszto != null && kiado != null && kategoriak != null && jatekKategoriak != null)
            {
                // id alapján kiválogatja a kategoriaId a jatekKategoriak-ból
                var jatekKategoriai = jatekKategoriak.Where(jatekKategoria => jatekKategoria.jatekId == id).Select(jatekKategoria => jatekKategoria.kategoriaId).ToList();

                // kiválógatja azokat a Kategoria-kat amelyek szereplenek a jatekKategoriai-ban
                List<Kategoria> _kategoriak = kategoriak.Where(kategoria =>
                                                jatekKategoriai.Contains(kategoria.kategoriaId)).ToList();

                // példányosítjuk az adatokból a DTOJatekOldalInformacio
                DTOJatekOldalInformacio jatekOldalInformacio = new DTOJatekOldalInformacio(
                        jatek.jatekId,
                        jatek.jatekNev,
                        jatek.jatekKepUrl,
                        jatek.jatekMegjelenesiEv,
                        fejleszto,
                        kiado,
                        jatek.jatekAr,
                        jatek.jatekLeiras,
                        jatek.jatekAdatUtolsoFrissiteseDatum,
               _kategoriak
                    );

                return jatekOldalInformacio;
            }

            // sikertelen kérés esetén null a vissza térési érték
            return null;
        }

        // PUT
        public DTOJatekOldalInformacio? DTOJatekOldalInformacioModositas(DTOJatekOldalInformacio jatekOldalInformacio)
        {
            throw new NotImplementedException();
        }

        // DELETE
        public int? DTOJatekOldalInformacioTorlesIdAlapjan(int id)
        {
            throw new NotImplementedException();
        }
    }
}
