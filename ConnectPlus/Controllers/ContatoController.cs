using ConnectPlus.DTO;
using ConnectPlus.Interfaces;
using ConnectPlus.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConnectPlus.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContatoController : ControllerBase
{
    private readonly IContatoRepository _contatoRepository;
    public ContatoController(IContatoRepository contatoRepository)
    {
        _contatoRepository = contatoRepository;
    }
    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_contatoRepository.Listar());
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("{id}")]
    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            return Ok(_contatoRepository.BuscarPorId(id));
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Cadastrar([FromForm] ContatoDTO contato)
    {
        if (String.IsNullOrWhiteSpace(contato.Nome) || contato.FormaContato == null)
            return BadRequest("O nome e a forma de contato são obrigatórios");

        Contato novoContato = new Contato
        {
            IdContato = Guid.NewGuid(),
            Nome = contato.Nome,
            FormaContato = contato.FormaContato
        };
        if (contato.Imagem != null && contato.Imagem.Length != 0)
        {
            var extensao = Path.GetExtension(contato.Imagem.FileName);
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";

            var pastaRelativa = "wwwroot/imagens";
            var caminhoPasta = Path.Combine(Directory.GetCurrentDirectory(), pastaRelativa);

            //Garante que a pasta exista
            if (!Directory.Exists(caminhoPasta))
                Directory.CreateDirectory(caminhoPasta);

            var caminhoCompleto = Path.Combine(caminhoPasta, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await contato.Imagem.CopyToAsync(stream);
            }

            novoContato.Imagem = nomeArquivo;
        }
        novoContato.Nome = contato.Nome;
        novoContato.FormaContato = contato.FormaContato;
        novoContato.IdTipoContato = contato.IdTipoContato;

        try
        {
            _contatoRepository.Cadastrar(novoContato);
            return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, ContatoDTO contato)
    {
        var contatoBuscado = _contatoRepository.BuscarPorId(id);
        if (contatoBuscado == null)
        {
            return NotFound("Contato não encontrado");
        }
        if (contato.Imagem != null && contato.Imagem.Length > 0)
        {
            var pastaRelativa = "wwwroot/imagens";
            var caminhoPasta = Path.Combine(Directory.GetCurrentDirectory(), pastaRelativa);
            if (!String.IsNullOrEmpty(contatoBuscado.Imagem))
            {
                var caminhoAntigo = Path.Combine(caminhoPasta, contatoBuscado.Imagem);
                if (System.IO.File.Exists(caminhoAntigo))
                {
                    System.IO.File.Delete(caminhoAntigo);
                }
            }

            var extensao = Path.GetExtension(contato.Imagem.FileName);
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";

            if (!Directory.Exists(caminhoPasta))
            {
                Directory.CreateDirectory(caminhoPasta);
            }
            var caminhoCompleto = Path.Combine(caminhoPasta, nomeArquivo);
            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                contato.Imagem.CopyToAsync(stream);
            }
            contatoBuscado.Imagem = nomeArquivo;
        }
        try
        {
            _contatoRepository.Atualizar(id, contatoBuscado);
            return Ok(contatoBuscado);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
    [HttpDelete("{id}")]
    public IActionResult Deletar(Guid id)
    {
        var contatoBuscado = _contatoRepository.BuscarPorId(id);
        if (contatoBuscado == null)
        {
            return NotFound("Contato não encontrado");
        }
        var PastaRelativa = "wwwroot/imagens";
        var caminhoPasta = Path.Combine(Directory.GetCurrentDirectory(), PastaRelativa);

        if (!string.IsNullOrEmpty(contatoBuscado.Imagem))
        {
            var caminho = Path.Combine(caminhoPasta, contatoBuscado.Imagem);
            if (System.IO.File.Exists(caminho))
            {
                System.IO.File.Delete(caminho);
            }
        }
        try
        {
            _contatoRepository.Deletar(id);
            return NoContent();
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }

    }
}
