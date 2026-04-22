using Microsoft.AspNetCore.Mvc;
using ProjetoPUCRSAPI.Interfaces;
using ProjetoPUCRSAPI.Models;

namespace ProjetoPUCRSAPI.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/ImpactoAmbiental/v{version:apiVersion}")]
    public class ImpactoAmbientalV2Controller : ControllerBase
    {
        private readonly IImpactoAmbientalRepository _impactoAmbientalRepository;

        public ImpactoAmbientalV2Controller(IImpactoAmbientalRepository impactoAmbientalRepository)
        {
            _impactoAmbientalRepository = impactoAmbientalRepository;
        }

        [HttpGet]
        public IActionResult List()
        {
            return Ok(_impactoAmbientalRepository.All);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var item = _impactoAmbientalRepository.Find(id);
            if (item == null)
            {
                return NotFound(ErrorCode.RegistroNaoEncontrado.ToString());
            }
            return Ok(item);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ImpactoAmbiental item)
        {
            try
            {
                if (item == null || !ModelState.IsValid)
                {
                    return BadRequest(ErrorCode.ImpactoAmbientalNomeeNotasObrigatorio.ToString());
                }
                bool itemExists = _impactoAmbientalRepository.DoesItemExist(item.ID);
                if (itemExists)
                {
                    return StatusCode(StatusCodes.Status409Conflict, ErrorCode.ImpactoAmbientalIDemuso.ToString());
                }
                _impactoAmbientalRepository.Insert(item);
            }
            catch (Exception)
            {
                return BadRequest(ErrorCode.NaoPodeCriarImpacto.ToString());
            }
            return Ok(item);
        }

        [HttpPut]
        public IActionResult Edit([FromBody] ImpactoAmbiental item)
        {
            try
            {
                if (item == null || !ModelState.IsValid)
                {
                    return BadRequest(ErrorCode.ImpactoAmbientalNomeeNotasObrigatorio.ToString());
                }
                var existingItem = _impactoAmbientalRepository.Find(item.ID);
                if (existingItem == null)
                {
                    return NotFound(ErrorCode.RegistroNaoEncontrado.ToString());
                }
                _impactoAmbientalRepository.Update(item);
            }
            catch (Exception)
            {
                return BadRequest(ErrorCode.NaoPodeAtualizarImpacto.ToString());
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            try
            {
                var item = _impactoAmbientalRepository.Find(id);
                if (item == null)
                {
                    return NotFound(ErrorCode.RegistroNaoEncontrado.ToString());
                }
                _impactoAmbientalRepository.Delete(id);
            }
            catch (Exception)
            {
                return BadRequest(ErrorCode.NaoPodeExcluirImpacto.ToString());
            }
            return NoContent();
        }

        [HttpGet("stats")]
        public IActionResult Stats()
        {
            var all = _impactoAmbientalRepository.All;
            var stats = new
            {
                Total = all.Count(),
                Done = all.Count(x => x.Done),
                Pending = all.Count(x => !x.Done)
            };
            return Ok(stats);
        }
    }
}
