using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PlayerVerdict.LIB.Data;
using PlayerVerdict.LIB.DTO.Models;
using PlayerVerdict.LIB.DTO.Service;

namespace PlayerVerdict.API.Controllers
{
    [ApiController]
    public class JatekOldalController : ControllerBase
    {
        private ServiceDTOJatekOldalInformacio _service;
        public JatekOldalController(PlayerVerdictDbContext context)
        {
            _service = new ServiceDTOJatekOldalInformacio(context);
        }

        [HttpGet("api/jatekOldal")]
        public ActionResult GetAll()
        {
            var result = _service.DTOJatekOldalInformaciokOsszesLekerdezes();
            if (result != null)
            {
                return Ok(result);
            }
            return NotFound();
        }

        [EnableCors("CorsPolicy")]
        [HttpGet("api/jatekOldal/{id:int}")]
        public ActionResult GetById(int id)
        {
            var result = _service.DTOJatekOldalInformacioLekerdezesIdAlapjan(id);
            if (result != null)
            {
                return Ok(result);
            }
            return NotFound();
        }
    }
}
