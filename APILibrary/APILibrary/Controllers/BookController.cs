using APILibrary.Data.DTO;
using APILibrary.Domain.Entities;
using APILibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace APILibrary.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private IBookService _bookService;
        private readonly ILogger<BookController> _logger;

        public BookController(IBookService bookService, ILogger<BookController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Create([FromBody] BookDTO book)
        {
            _logger.LogInformation($"Criando um novo livro {book.Id} {book.Title}");

            var result = _bookService.Create(book);

            if (result is null)
            {
                _logger.LogWarning($"Falha ao tentar cadastrar o livro {book.Title}");

                return BadRequest("Não foi possível cadastrar!");
            }

            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation($"Buscando todos os livros");

            var result = _bookService.FindAll();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            _logger.LogInformation($"Buscando o livro pelo ID {id}");

            var result = _bookService.FindById(id);

            if (result is null)
            {
                _logger.LogWarning($"Livro com ID {id} não foi encontrada");

                return NotFound("Não foi possível encontrar esse usuário!");
            }
            return Ok(result);
        }



        [HttpPut]
        public IActionResult Update([FromBody] BookDTO book)
        {
            _logger.LogInformation($"Atualizando o livro {book.Id} {book.Title}");

            var result = _bookService.Update(book);

            if (result is null)
            {
                _logger.LogError($"Falha ao atualizar o usuário com ID  {book.Id} {book.Title}");

                return BadRequest("Não foi possível atualizar esse usuário!");
            }

            _logger.LogDebug($"Livro com ID {book.Id} {book.Title} foi atualizado com sucesso!");

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _logger.LogInformation($"Excluindo o livro ID {id}");

            var result = _bookService.Delete(id);
            if (!result) return BadRequest();

            _logger.LogDebug($"Livro com ID  {id} foi excluido com sucesso!");

            return NoContent();
        }
    }
}