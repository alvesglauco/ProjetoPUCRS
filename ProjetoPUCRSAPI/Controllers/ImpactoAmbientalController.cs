using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using ProjetoPUCRSAPI.Interfaces;
using ProjetoPUCRSAPI.Models;

namespace ProjetoPUCRSAPI.Controllers
{

    public enum ErrorCode
    {
        ImpactoAmbientalNomeeNotasObrigatorio,
        ImpactoAmbientalIDemuso,
        RegistroNaoEncontrado,
        NaoPodeCriarImpacto,
        NaoPodeAtualizarImpacto,
        NaoPodeExcluirImpacto
    }


    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]/v{version:apiVersion}")]
    public class ImpactoAmbientalController : ControllerBase
    {
        private readonly IImpactoAmbientalRepository _impactoAmbientalRepository;

        public ImpactoAmbientalController(IImpactoAmbientalRepository impactoambientalRepository)
        {
            _impactoAmbientalRepository = impactoambientalRepository;
        }


        
        [HttpGet]
        public IActionResult List()
        {
            return Ok(_impactoAmbientalRepository.All);
        }

        [HttpPost]
        public IActionResult Create([FromBody]ImpactoAmbiental item)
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

    }
}
