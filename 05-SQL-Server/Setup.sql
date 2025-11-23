-- ============================================
-- Scripts de Criação do Banco de Dados
-- ============================================

-- Criar banco de dados
CREATE DATABASE LojaExemplo;
GO

USE LojaExemplo;
GO

-- ============================================
-- Tabela: Clientes
-- ============================================
CREATE TABLE Clientes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Telefone NVARCHAR(20),
    Cidade NVARCHAR(50),
    Estado CHAR(2),
    DataCadastro DATETIME DEFAULT GETDATE(),
    Ativo BIT DEFAULT 1
);

-- ============================================
-- Tabela: Categorias
-- ============================================
CREATE TABLE Categorias (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(50) NOT NULL UNIQUE,
    Descricao NVARCHAR(200)
);

-- ============================================
-- Tabela: Produtos
-- ============================================
CREATE TABLE Produtos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    Descricao NVARCHAR(500),
    Preco DECIMAL(18,2) NOT NULL,
    Estoque INT NOT NULL DEFAULT 0,
    CategoriaId INT NOT NULL,
    DataCadastro DATETIME DEFAULT GETDATE(),
    Ativo BIT DEFAULT 1,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id)
);

-- ============================================
-- Tabela: Pedidos
-- ============================================
CREATE TABLE Pedidos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId INT NOT NULL,
    DataPedido DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pendente',
    Total DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
);

-- ============================================
-- Tabela: ItensPedido
-- ============================================
CREATE TABLE ItensPedido (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PedidoId INT NOT NULL,
    ProdutoId INT NOT NULL,
    Quantidade INT NOT NULL,
    PrecoUnitario DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (PedidoId) REFERENCES Pedidos(Id),
    FOREIGN KEY (ProdutoId) REFERENCES Produtos(Id)
);

-- ============================================
-- Índices para Performance
-- ============================================
CREATE INDEX IX_Produtos_CategoriaId ON Produtos(CategoriaId);
CREATE INDEX IX_Pedidos_ClienteId ON Pedidos(ClienteId);
CREATE INDEX IX_Pedidos_DataPedido ON Pedidos(DataPedido);
CREATE INDEX IX_ItensPedido_PedidoId ON ItensPedido(PedidoId);
CREATE INDEX IX_ItensPedido_ProdutoId ON ItensPedido(ProdutoId);

-- ============================================
-- Dados de Exemplo
-- ============================================

-- Inserir Categorias
INSERT INTO Categorias (Nome, Descricao) VALUES
('Eletrônicos', 'Produtos eletrônicos e gadgets'),
('Informática', 'Computadores, notebooks e acessórios'),
('Periféricos', 'Mouses, teclados, webcams'),
('Móveis', 'Mesas, cadeiras e estantes'),
('Livros', 'Livros técnicos e literatura');

-- Inserir Clientes
INSERT INTO Clientes (Nome, Email, Telefone, Cidade, Estado) VALUES
('João Silva', 'joao.silva@email.com', '11-98765-4321', 'São Paulo', 'SP'),
('Maria Santos', 'maria.santos@email.com', '21-98765-4321', 'Rio de Janeiro', 'RJ'),
('Pedro Oliveira', 'pedro.oliveira@email.com', '31-98765-4321', 'Belo Horizonte', 'MG'),
('Ana Costa', 'ana.costa@email.com', '41-98765-4321', 'Curitiba', 'PR'),
('Carlos Souza', 'carlos.souza@email.com', '51-98765-4321', 'Porto Alegre', 'RS'),
('Juliana Lima', 'juliana.lima@email.com', '61-98765-4321', 'Brasília', 'DF'),
('Roberto Alves', 'roberto.alves@email.com', '71-98765-4321', 'Salvador', 'BA'),
('Fernanda Rocha', 'fernanda.rocha@email.com', '81-98765-4321', 'Recife', 'PE'),
('Lucas Martins', 'lucas.martins@email.com', '85-98765-4321', 'Fortaleza', 'CE'),
('Patricia Dias', 'patricia.dias@email.com', '11-98765-9999', 'São Paulo', 'SP');

-- Inserir Produtos
INSERT INTO Produtos (Nome, Descricao, Preco, Estoque, CategoriaId) VALUES
-- Eletrônicos
('Smartphone Samsung Galaxy', 'Smartphone com 128GB', 2500.00, 50, 1),
('Fone de Ouvido Bluetooth', 'Fone sem fio com cancelamento de ruído', 350.00, 100, 1),
('Smart TV 55"', 'TV LED 4K Smart', 3200.00, 25, 1),
-- Informática
('Notebook Dell Inspiron', 'Notebook i5, 8GB RAM, 256GB SSD', 3500.00, 30, 2),
('Desktop Completo', 'PC i7, 16GB RAM, 512GB SSD', 4500.00, 15, 2),
('MacBook Pro 13"', 'Apple M1, 8GB, 256GB', 8500.00, 10, 2),
-- Periféricos
('Mouse Logitech MX Master', 'Mouse ergonômico sem fio', 450.00, 80, 3),
('Teclado Mecânico RGB', 'Teclado gamer com iluminação', 550.00, 60, 3),
('Webcam Full HD', 'Webcam 1080p com microfone', 250.00, 40, 3),
('Headset Gamer', 'Headset 7.1 com LED', 380.00, 50, 3),
-- Móveis
('Cadeira Gamer', 'Cadeira ergonômica reclinável', 1200.00, 20, 4),
('Mesa para Computador', 'Mesa com suporte para monitor', 650.00, 30, 4),
('Estante para Livros', 'Estante 5 prateleiras', 450.00, 15, 4),
-- Livros
('Clean Code', 'Robert C. Martin', 85.00, 100, 5),
('Design Patterns', 'Gang of Four', 120.00, 80, 5);

-- Inserir Pedidos e Itens
DECLARE @PedidoId INT;

-- Pedido 1 - João Silva
INSERT INTO Pedidos (ClienteId, Total, Status) VALUES (1, 0, 'Concluído');
SET @PedidoId = SCOPE_IDENTITY();

INSERT INTO ItensPedido (PedidoId, ProdutoId, Quantidade, PrecoUnitario) VALUES
(@PedidoId, 4, 1, 3500.00),
(@PedidoId, 7, 1, 450.00),
(@PedidoId, 8, 1, 550.00);

UPDATE Pedidos SET Total = 4500.00 WHERE Id = @PedidoId;

-- Pedido 2 - Maria Santos
INSERT INTO Pedidos (ClienteId, Total, Status) VALUES (2, 0, 'Em Processamento');
SET @PedidoId = SCOPE_IDENTITY();

INSERT INTO ItensPedido (PedidoId, ProdutoId, Quantidade, PrecoUnitario) VALUES
(@PedidoId, 1, 2, 2500.00),
(@PedidoId, 2, 2, 350.00);

UPDATE Pedidos SET Total = 5700.00 WHERE Id = @PedidoId;

-- Pedido 3 - Pedro Oliveira
INSERT INTO Pedidos (ClienteId, Total, Status) VALUES (3, 0, 'Enviado');
SET @PedidoId = SCOPE_IDENTITY();

INSERT INTO ItensPedido (PedidoId, ProdutoId, Quantidade, PrecoUnitario) VALUES
(@PedidoId, 11, 1, 1200.00),
(@PedidoId, 12, 1, 650.00);

UPDATE Pedidos SET Total = 1850.00 WHERE Id = @PedidoId;

-- Pedido 4 - Ana Costa
INSERT INTO Pedidos (ClienteId, Total, Status) VALUES (4, 0, 'Concluído');
SET @PedidoId = SCOPE_IDENTITY();

INSERT INTO ItensPedido (PedidoId, ProdutoId, Quantidade, PrecoUnitario) VALUES
(@PedidoId, 14, 3, 85.00),
(@PedidoId, 15, 2, 120.00);

UPDATE Pedidos SET Total = 495.00 WHERE Id = @PedidoId;

-- Pedido 5 - Carlos Souza
INSERT INTO Pedidos (ClienteId, Total, Status) VALUES (5, 0, 'Pendente');
SET @PedidoId = SCOPE_IDENTITY();

INSERT INTO ItensPedido (PedidoId, ProdutoId, Quantidade, PrecoUnitario) VALUES
(@PedidoId, 3, 1, 3200.00),
(@PedidoId, 10, 1, 380.00);

UPDATE Pedidos SET Total = 3580.00 WHERE Id = @PedidoId;

PRINT 'Banco de dados criado e populado com sucesso!';
GO
