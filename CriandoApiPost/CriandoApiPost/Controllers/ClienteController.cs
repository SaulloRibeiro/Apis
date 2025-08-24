using CriandoApiPost.Domain;
using CriandoApiPost.Services;
using Microsoft.AspNetCore.Mvc;

namespace CriandoApiPost.Controllers
{

    [ApiController]
    [Route("api/clientes")]
    public class ClienteController : ControllerBase
    {

        [HttpGet("{cpf}")]
        public IActionResult PegarCliente(string cpf)
        {
            Cliente cliente = ClienteServices.GetCliente(cpf);
            
            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpPost]
        public IActionResult CadastrarCliente([FromBody] Cliente cliente)
        {
            try
            {
                ClienteServices.CadasTrarCliente(cliente.Nome, cliente.Cpf, cliente.Idade);
                return Ok("Cliente cadastrado com sucesso!");
            }
            catch (Exception e)
            {
                return StatusCode(500, $"Erro ao cadastrar Cliente {e.Message}");
            }
        }

    }
}
