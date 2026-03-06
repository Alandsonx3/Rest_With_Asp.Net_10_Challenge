using APILibrary.Data.DTO;
using APILibrary.Domain.Entities;
using APILibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace APILibrary.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private IPersonService _personService;
        private readonly ILogger<PersonController> _logger;

        public PersonController(IPersonService personService, ILogger<PersonController> logger)
        {
            _personService = personService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Create([FromBody] PersonDTO person)
        {
            _logger.LogInformation($"Criando um novo usuário {person.Id} {person.FirstName}");

            var result = _personService.Create(person);

            if (result is null)
            {
                _logger.LogWarning($"Falha ao tentar cadastrar o usuário {person.FirstName}");

                return BadRequest("Não foi possível cadastrar!");
            }

            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation("Buscando todos os usuários");

            var result = _personService.FindAll();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            _logger.LogInformation($"Buscando o usuário pelo ID {id}");

            var result = _personService.FindById(id);

            if (result is null)
            {
                _logger.LogWarning($"Usuário com ID {id} não foi encontrada");

                return NotFound("Não foi possível encontrar esse usuário!");
            }
            return Ok(result);
        }

        [HttpPut]
        public IActionResult Update([FromBody] PersonDTO person)
        {
            _logger.LogInformation($"Atualizando o usuário {person.Id} {person.FirstName}");

            var result = _personService.Update(person);

            if (result is null)
            {
                _logger.LogError($"Falha ao atualizar o usuário com ID  {person.Id} {person.FirstName}");

                return BadRequest("Não foi possível atualizar esse usuário!");
            }

            _logger.LogDebug($"Usuário com ID  {person.Id} {person.FirstName} foi atualizado com sucesso!");

            return Ok(result);
        }

        [HttpDelete("{id}")] 
        public IActionResult Delete(int id)
        {
            _logger.LogInformation($"Excluindo o usuário ID {id}");

            var result = _personService.Delete(id);

            if (!result) return BadRequest();

            _logger.LogDebug($"Usuário com ID  {id} foi excluido com sucesso!");

            return NoContent();
        }
    }
}