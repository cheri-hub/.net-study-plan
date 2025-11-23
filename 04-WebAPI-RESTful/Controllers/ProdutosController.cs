using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPIRESTful.Controllers
{
    /// <summary>
    /// Controller de Produtos demonstrando operações CRUD REST
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        // Simulando um repositório em memória
        private static List<Produto> _produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Estoque = 10 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 50, Estoque = 50 },
            new Produto { Id = 3, Nome = "Teclado", Preco = 150, Estoque = 30 }
        };

        /// <summary>
        /// GET: api/produtos
        /// Retorna todos os produtos
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Produto>), 200)]
        public ActionResult<IEnumerable<Produto>> GetTodos()
        {
            return Ok(_produtos);
        }

        /// <summary>
        /// GET: api/produtos/1
        /// Retorna um produto específico por ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Produto), 200)]
        [ProducesResponseType(404)]
        public ActionResult<Produto> GetPorId(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound(new { mensagem = $"Produto {id} não encontrado" });

            return Ok(produto);
        }

        /// <summary>
        /// GET: api/produtos/buscar?nome=notebook
        /// Busca produtos por nome
        /// </summary>
        [HttpGet("buscar")]
        [ProducesResponseType(typeof(IEnumerable<Produto>), 200)]
        public ActionResult<IEnumerable<Produto>> Buscar([FromQuery] string nome)
        {
            var produtos = _produtos
                .Where(p => p.Nome.Contains(nome, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(produtos);
        }

        /// <summary>
        /// POST: api/produtos
        /// Cria um novo produto
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Produto), 201)]
        [ProducesResponseType(400)]
        public ActionResult<Produto> Criar([FromBody] ProdutoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var produto = new Produto
            {
                Id = _produtos.Max(p => p.Id) + 1,
                Nome = dto.Nome,
                Preco = dto.Preco,
                Estoque = dto.Estoque
            };

            _produtos.Add(produto);

            // CreatedAtAction retorna 201 com header Location
            return CreatedAtAction(
                nameof(GetPorId),
                new { id = produto.Id },
                produto
            );
        }

        /// <summary>
        /// PUT: api/produtos/1
        /// Atualiza um produto existente completamente
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult Atualizar(int id, [FromBody] ProdutoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var produto = _produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound(new { mensagem = $"Produto {id} não encontrado" });

            produto.Nome = dto.Nome;
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;

            return NoContent(); // 204 - sucesso sem conteúdo
        }

        /// <summary>
        /// PATCH: api/produtos/1/estoque
        /// Atualiza apenas o estoque (atualização parcial)
        /// </summary>
        [HttpPatch("{id}/estoque")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public ActionResult<Produto> AtualizarEstoque(int id, [FromBody] int novoEstoque)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound(new { mensagem = $"Produto {id} não encontrado" });

            produto.Estoque = novoEstoque;

            return Ok(produto);
        }

        /// <summary>
        /// DELETE: api/produtos/1
        /// Remove um produto
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult Deletar(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound(new { mensagem = $"Produto {id} não encontrado" });

            _produtos.Remove(produto);

            return NoContent(); // 204
        }

        /// <summary>
        /// GET: api/produtos/estatisticas
        /// Retorna estatísticas dos produtos
        /// </summary>
        [HttpGet("estatisticas")]
        [ProducesResponseType(typeof(object), 200)]
        public ActionResult GetEstatisticas()
        {
            var stats = new
            {
                TotalProdutos = _produtos.Count,
                ValorTotalEstoque = _produtos.Sum(p => p.Preco * p.Estoque),
                PrecoMedio = _produtos.Average(p => p.Preco),
                ProdutoMaisCaro = _produtos.OrderByDescending(p => p.Preco).FirstOrDefault()?.Nome,
                ProdutoMaisBarato = _produtos.OrderBy(p => p.Preco).FirstOrDefault()?.Nome
            };

            return Ok(stats);
        }
    }

    #region Models e DTOs

    /// <summary>
    /// Modelo de Produto (entidade)
    /// </summary>
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
    }

    /// <summary>
    /// DTO para criação/atualização de produto (sem Id)
    /// </summary>
    public class ProdutoDTO
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Nome é obrigatório")]
        [System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 3)]
        public string Nome { get; set; }

        [System.ComponentModel.DataAnnotations.Range(0.01, double.MaxValue, 
            ErrorMessage = "Preço deve ser maior que zero")]
        public decimal Preco { get; set; }

        [System.ComponentModel.DataAnnotations.Range(0, int.MaxValue)]
        public int Estoque { get; set; }
    }

    #endregion
}
