# 🌐 WebAPI RESTful com ASP.NET Core

## 🎯 Objetivos

- Criar APIs REST seguindo boas práticas
- Implementar CRUD completo
- Trabalhar com Entity Framework Core
- Validação e tratamento de erros
- Autenticação JWT
- Documentação com Swagger

## 📚 Conceitos REST

### Verbos HTTP
- **GET** - Buscar recursos
- **POST** - Criar novo recurso
- **PUT** - Atualizar recurso completo
- **PATCH** - Atualizar recurso parcial
- **DELETE** - Remover recurso

### Códigos de Status HTTP
- **200 OK** - Sucesso
- **201 Created** - Recurso criado
- **204 No Content** - Sucesso sem conteúdo
- **400 Bad Request** - Erro na requisição
- **401 Unauthorized** - Não autenticado
- **403 Forbidden** - Sem permissão
- **404 Not Found** - Recurso não encontrado
- **500 Internal Server Error** - Erro no servidor

## 🏗️ Estrutura do Projeto

```
04-WebAPI-RESTful/
├── Controllers/
│   ├── ProdutosController.cs
│   ├── ClientesController.cs
│   └── AuthController.cs
├── Models/
│   ├── Produto.cs
│   ├── Cliente.cs
│   └── Usuario.cs
├── DTOs/
│   ├── ProdutoDTO.cs
│   └── LoginDTO.cs
├── Services/
│   ├── IProdutoService.cs
│   └── ProdutoService.cs
├── Repositories/
│   ├── IRepository.cs
│   └── Repository.cs
├── Data/
│   └── AppDbContext.cs
├── Middleware/
│   └── ExceptionMiddleware.cs
└── Program.cs
```

## 🚀 Criando a WebAPI

### 1. Controller Básico

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    // GET: api/produtos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetTodos()
    {
        var produtos = await _service.ObterTodosAsync();
        return Ok(produtos);
    }

    // GET: api/produtos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ProdutoDTO>> GetPorId(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        
        if (produto == null)
            return NotFound();
            
        return Ok(produto);
    }

    // POST: api/produtos
    [HttpPost]
    public async Task<ActionResult<ProdutoDTO>> Criar(ProdutoDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var produto = await _service.CriarAsync(dto);
        
        return CreatedAtAction(
            nameof(GetPorId), 
            new { id = produto.Id }, 
            produto
        );
    }

    // PUT: api/produtos/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, ProdutoDTO dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var atualizado = await _service.AtualizarAsync(dto);
        
        if (!atualizado)
            return NotFound();
            
        return NoContent();
    }

    // DELETE: api/produtos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var deletado = await _service.DeletarAsync(id);
        
        if (!deletado)
            return NotFound();
            
        return NoContent();
    }
}
```

### 2. Models e DTOs

```csharp
// Model (Entidade do banco)
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }
}

// DTO (Data Transfer Object)
public class ProdutoDTO
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(100, MinimumLength = 3)]
    public string Nome { get; set; }
    
    [MaxLength(500)]
    public string Descricao { get; set; }
    
    [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
    public decimal Preco { get; set; }
    
    [Range(0, int.MaxValue)]
    public int Estoque { get; set; }
}
```

### 3. Service Layer

```csharp
public interface IProdutoService
{
    Task<IEnumerable<ProdutoDTO>> ObterTodosAsync();
    Task<ProdutoDTO> ObterPorIdAsync(int id);
    Task<ProdutoDTO> CriarAsync(ProdutoDTO dto);
    Task<bool> AtualizarAsync(ProdutoDTO dto);
    Task<bool> DeletarAsync(int id);
}

public class ProdutoService : IProdutoService
{
    private readonly IRepository<Produto> _repository;

    public ProdutoService(IRepository<Produto> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProdutoDTO>> ObterTodosAsync()
    {
        var produtos = await _repository.ObterTodosAsync();
        return produtos.Select(p => ConverterParaDTO(p));
    }

    public async Task<ProdutoDTO> ObterPorIdAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id);
        return produto != null ? ConverterParaDTO(produto) : null;
    }

    public async Task<ProdutoDTO> CriarAsync(ProdutoDTO dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            DataCadastro = DateTime.Now,
            Ativo = true
        };

        await _repository.AdicionarAsync(produto);
        await _repository.SalvarAsync();

        dto.Id = produto.Id;
        return dto;
    }

    private ProdutoDTO ConverterParaDTO(Produto produto)
    {
        return new ProdutoDTO
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque
        };
    }
}
```

### 4. Repository Pattern

```csharp
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> ObterTodosAsync();
    Task<T> ObterPorIdAsync(int id);
    Task AdicionarAsync(T entidade);
    Task AtualizarAsync(T entidade);
    Task RemoverAsync(int id);
    Task<int> SalvarAsync();
}

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> ObterTodosAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T> ObterPorIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task AdicionarAsync(T entidade)
    {
        await _dbSet.AddAsync(entidade);
    }

    public async Task AtualizarAsync(T entidade)
    {
        _dbSet.Update(entidade);
    }

    public async Task RemoverAsync(int id)
    {
        var entidade = await ObterPorIdAsync(id);
        if (entidade != null)
            _dbSet.Remove(entidade);
    }

    public async Task<int> SalvarAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
```

### 5. DbContext (Entity Framework Core)

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>()
            .Property(p => p.Preco)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Produto>()
            .HasIndex(p => p.Nome);
    }
}
```

### 6. Configuração no Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProdutoService, ProdutoService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

## 🔐 Autenticação JWT

```csharp
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDTO login)
    {
        // Validar credenciais (simplificado)
        if (login.Username == "admin" && login.Password == "123456")
        {
            var token = GerarToken(login.Username);
            return Ok(new { token });
        }

        return Unauthorized();
    }

    private string GerarToken(string username)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

## 📝 Perguntas Comuns em Entrevistas

1. **O que é REST?**
2. **Diferença entre PUT e PATCH?**
3. **O que são DTOs e por que usá-los?**
4. **Como funciona autenticação JWT?**
5. **O que é CORS?**
6. **Diferença entre AddScoped, AddTransient e AddSingleton?**
7. **Como tratar exceções globalmente?**

## 🔗 Arquivos do Projeto

Veja os arquivos completos na pasta para um projeto funcional completo!
