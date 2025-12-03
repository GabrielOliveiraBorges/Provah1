using Microsoft.AspNetCore.Mvc;
using Prova2Bim.Dominio.Entidades;
using Prova2Bim.Dominio.Interfaces;

namespace Prova2Bim.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CriancaController : ControllerBase
    {
        private readonly ICriancaService _service;

        public CriancaController(ICriancaService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Criar(Crianca crianca)
        {
            _service.Criar(crianca);
            return Ok("Criança foi cadastrada com sucesso!");
        }

        [HttpPut]
        public IActionResult Atualizar(Crianca crianca)
        {
            _service.Atualizar(crianca);
            return Ok("Criança atualizada!");
        }

        [HttpGet("{cpf}")]
        public IActionResult BuscarPorCpf(string cpf)
        {
            var crianca = _service.BuscarPorCpf(cpf);
            if (crianca == null)
                return NotFound("Criança não foi encontrada");

            return Ok(crianca);
        }

        [HttpGet]
        public IActionResult BuscarTodos()
        {
            return Ok(_service.BuscarTodos());
        }
    }
}

namespace Prova2Bim.Dominio.Entidades
{
    public class Crianca
    {
        public string? Cpf { get; set; }
        public string? Nome { get; set; }
    }
}

namespace Prova2Bim.Dominio.Interfaces
{
    using System.Collections.Generic;
    using Prova2Bim.Dominio.Entidades;

    public interface ICriancaService
    {
        void Criar(Crianca crianca);
        void Atualizar(Crianca crianca);
        Crianca? BuscarPorCpf(string cpf);
        IEnumerable<Crianca> BuscarTodos();
    }
}