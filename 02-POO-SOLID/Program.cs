using System;
using System.Collections.Generic;
using System.Linq;

namespace POO_SOLID.Examples
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exemplos POO e SOLID ===\n");

            // 1. Demonstração dos 4 Pilares
            DemonstrarPilaresOOP();

            // 2. Demonstração SOLID
            DemonstrarSOLID();

            // 3. Design Patterns
            DemonstrarDesignPatterns();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        static void DemonstrarPilaresOOP()
        {
            Console.WriteLine("--- 4 Pilares da POO ---\n");

            // Encapsulamento
            var conta = new ContaBancaria("12345");
            conta.Depositar(1000);
            Console.WriteLine($"Saldo após depósito: R$ {conta.Saldo}");
            conta.Sacar(300);
            Console.WriteLine($"Saldo após saque: R$ {conta.Saldo}");

            // Herança e Polimorfismo
            List<Funcionario> funcionarios = new List<Funcionario>
            {
                new Desenvolvedor { Nome = "João", Salario = 5000, Linguagem = "C#" },
                new Gerente { Nome = "Maria", Salario = 8000, Bonus = 2000 },
                new Desenvolvedor { Nome = "Pedro", Salario = 6000, Linguagem = "Java" }
            };

            Console.WriteLine("\nFuncionários:");
            foreach (var func in funcionarios)
            {
                // Polimorfismo: cada tipo calcula salário de forma diferente
                Console.WriteLine($"{func.Nome}: R$ {func.CalcularSalarioAnual():N2} ao ano");
            }

            // Abstração
            INotificador emailNotif = new NotificadorEmail();
            INotificador smsNotif = new NotificadorSMS();
            
            Console.WriteLine("\nNotificações:");
            emailNotif.Notificar("Bem-vindo!");
            smsNotif.Notificar("Código de verificação: 123456");

            Console.WriteLine();
        }

        static void DemonstrarSOLID()
        {
            Console.WriteLine("--- Princípios SOLID ---\n");

            // Single Responsibility
            var usuario = new Usuario { Nome = "Carlos", Email = "carlos@email.com" };
            var validator = new UsuarioValidator();
            var repository = new UsuarioRepository();

            if (validator.Validar(usuario))
            {
                repository.Salvar(usuario);
                Console.WriteLine("✓ SRP: Cada classe tem uma responsabilidade");
            }

            // Open/Closed
            var calculadoras = new List<ICalculadoraDesconto>
            {
                new DescontoRegular(),
                new DescontoVIP(),
                new DescontoPremium()
            };

            decimal valor = 1000m;
            Console.WriteLine($"\nOCP: Descontos para R$ {valor}:");
            foreach (var calc in calculadoras)
            {
                Console.WriteLine($"  {calc.GetType().Name}: R$ {calc.Calcular(valor):N2}");
            }

            // Liskov Substitution
            List<Forma> formas = new List<Forma>
            {
                new Retangulo { Largura = 5, Altura = 4 },
                new Quadrado { Lado = 5 }
            };

            Console.WriteLine("\nLSP: Todas as formas podem ser usadas da mesma maneira:");
            foreach (var forma in formas)
            {
                Console.WriteLine($"  {forma.GetType().Name}: Área = {forma.CalcularArea()}");
            }

            // Interface Segregation
            IWorkable humano = new Humano();
            IWorkable robo = new Robo();
            
            Console.WriteLine("\nISP: Cada tipo implementa apenas o necessário:");
            humano.Trabalhar();
            robo.Trabalhar();

            // Dependency Inversion
            IRepository<Pedido> repo = new InMemoryRepository<Pedido>();
            var pedidoService = new PedidoService(repo);
            
            var pedido = new Pedido { Id = 1, Cliente = "João", Total = 500 };
            pedidoService.ProcessarPedido(pedido);
            Console.WriteLine("✓ DIP: Service depende de abstração, não implementação");

            Console.WriteLine();
        }

        static void DemonstrarDesignPatterns()
        {
            Console.WriteLine("--- Design Patterns ---\n");

            // Singleton
            var config1 = Configuracao.Instancia;
            var config2 = Configuracao.Instancia;
            Console.WriteLine($"Singleton: Mesma instância? {ReferenceEquals(config1, config2)}");

            // Factory
            Console.WriteLine("\nFactory Pattern:");
            var notificacoes = new[]
            {
                NotificacaoFactory.Criar("email"),
                NotificacaoFactory.Criar("sms"),
                NotificacaoFactory.Criar("push")
            };

            foreach (var notif in notificacoes)
            {
                notif.Enviar("Teste de mensagem");
            }

            // Repository Pattern
            Console.WriteLine("\nRepository Pattern:");
            IRepository<Cliente> clienteRepo = new GenericRepository<Cliente>();
            
            var cliente = new Cliente { Id = 1, Nome = "Ana Silva" };
            clienteRepo.Adicionar(cliente);
            
            var todosClientes = clienteRepo.BuscarTodos();
            Console.WriteLine($"Clientes cadastrados: {todosClientes.Count()}");

            Console.WriteLine();
        }
    }

    #region Encapsulamento

    public class ContaBancaria
    {
        private decimal _saldo;
        private string _numeroConta;

        public ContaBancaria(string numeroConta)
        {
            _numeroConta = numeroConta;
            _saldo = 0;
        }

        public decimal Saldo => _saldo;

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("Valor deve ser positivo");
            _saldo += valor;
        }

        public void Sacar(decimal valor)
        {
            if (valor > _saldo)
                throw new InvalidOperationException("Saldo insuficiente");
            _saldo -= valor;
        }
    }

    #endregion

    #region Herança e Polimorfismo

    public abstract class Funcionario
    {
        public string Nome { get; set; }
        public decimal Salario { get; set; }

        public virtual decimal CalcularSalarioAnual()
        {
            return Salario * 12;
        }
    }

    public class Desenvolvedor : Funcionario
    {
        public string Linguagem { get; set; }
    }

    public class Gerente : Funcionario
    {
        public decimal Bonus { get; set; }

        public override decimal CalcularSalarioAnual()
        {
            return (Salario * 12) + Bonus;
        }
    }

    #endregion

    #region Abstração

    public interface INotificador
    {
        void Notificar(string mensagem);
    }

    public class NotificadorEmail : INotificador
    {
        public void Notificar(string mensagem)
        {
            Console.WriteLine($"📧 Email: {mensagem}");
        }
    }

    public class NotificadorSMS : INotificador
    {
        public void Notificar(string mensagem)
        {
            Console.WriteLine($"📱 SMS: {mensagem}");
        }
    }

    #endregion

    #region SRP - Single Responsibility

    public class Usuario
    {
        public string Nome { get; set; }
        public string Email { get; set; }
    }

    public class UsuarioValidator
    {
        public bool Validar(Usuario usuario)
        {
            return !string.IsNullOrEmpty(usuario.Nome) && 
                   !string.IsNullOrEmpty(usuario.Email);
        }
    }

    public class UsuarioRepository
    {
        public void Salvar(Usuario usuario)
        {
            // Simula salvamento
            Console.WriteLine($"Usuario {usuario.Nome} salvo no banco");
        }
    }

    #endregion

    #region OCP - Open/Closed

    public interface ICalculadoraDesconto
    {
        decimal Calcular(decimal valor);
    }

    public class DescontoRegular : ICalculadoraDesconto
    {
        public decimal Calcular(decimal valor) => valor * 0.95m;
    }

    public class DescontoVIP : ICalculadoraDesconto
    {
        public decimal Calcular(decimal valor) => valor * 0.90m;
    }

    public class DescontoPremium : ICalculadoraDesconto
    {
        public decimal Calcular(decimal valor) => valor * 0.85m;
    }

    #endregion

    #region LSP - Liskov Substitution

    public abstract class Forma
    {
        public abstract int CalcularArea();
    }

    public class Retangulo : Forma
    {
        public int Largura { get; set; }
        public int Altura { get; set; }

        public override int CalcularArea() => Largura * Altura;
    }

    public class Quadrado : Forma
    {
        public int Lado { get; set; }

        public override int CalcularArea() => Lado * Lado;
    }

    #endregion

    #region ISP - Interface Segregation

    public interface IWorkable
    {
        void Trabalhar();
    }

    public interface IFeedable
    {
        void Comer();
    }

    public class Humano : IWorkable, IFeedable
    {
        public void Trabalhar() => Console.WriteLine("  👨 Humano trabalhando");
        public void Comer() => Console.WriteLine("  🍽️ Humano comendo");
    }

    public class Robo : IWorkable
    {
        public void Trabalhar() => Console.WriteLine("  🤖 Robô trabalhando");
    }

    #endregion

    #region DIP - Dependency Inversion

    public interface IRepository<T>
    {
        void Salvar(T entidade);
        T BuscarPorId(int id);
    }

    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        private List<T> _dados = new List<T>();

        public void Salvar(T entidade)
        {
            _dados.Add(entidade);
        }

        public T BuscarPorId(int id)
        {
            return _dados.FirstOrDefault();
        }
    }

    public class Pedido
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public decimal Total { get; set; }
    }

    public class PedidoService
    {
        private readonly IRepository<Pedido> _repository;

        public PedidoService(IRepository<Pedido> repository)
        {
            _repository = repository;
        }

        public void ProcessarPedido(Pedido pedido)
        {
            _repository.Salvar(pedido);
            Console.WriteLine($"  Pedido #{pedido.Id} processado");
        }
    }

    #endregion

    #region Design Patterns

    // Singleton
    public sealed class Configuracao
    {
        private static Configuracao _instancia;
        private static readonly object _lock = new object();

        private Configuracao() { }

        public static Configuracao Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    lock (_lock)
                    {
                        if (_instancia == null)
                            _instancia = new Configuracao();
                    }
                }
                return _instancia;
            }
        }
    }

    // Factory
    public interface INotificacao
    {
        void Enviar(string mensagem);
    }

    public class NotificacaoEmail : INotificacao
    {
        public void Enviar(string mensagem) => 
            Console.WriteLine($"  Email enviado: {mensagem}");
    }

    public class NotificacaoSMS : INotificacao
    {
        public void Enviar(string mensagem) => 
            Console.WriteLine($"  SMS enviado: {mensagem}");
    }

    public class NotificacaoPush : INotificacao
    {
        public void Enviar(string mensagem) => 
            Console.WriteLine($"  Push enviado: {mensagem}");
    }

    public class NotificacaoFactory
    {
        public static INotificacao Criar(string tipo)
        {
            return tipo switch
            {
                "email" => new NotificacaoEmail(),
                "sms" => new NotificacaoSMS(),
                "push" => new NotificacaoPush(),
                _ => throw new ArgumentException("Tipo inválido")
            };
        }
    }

    // Repository Pattern
    public interface IRepository<T> where T : class
    {
        T BuscarPorId(int id);
        IEnumerable<T> BuscarTodos();
        void Adicionar(T entidade);
        void Atualizar(T entidade);
        void Remover(int id);
    }

    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private List<T> _dados = new List<T>();

        public T BuscarPorId(int id) => _dados.FirstOrDefault();
        public IEnumerable<T> BuscarTodos() => _dados;
        public void Adicionar(T entidade) => _dados.Add(entidade);
        public void Atualizar(T entidade) { }
        public void Remover(int id) { }
    }

    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }

    #endregion
}
