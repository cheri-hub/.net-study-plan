# 💾 SQL Server - DML e TCL

## 🎯 Objetivos

- Dominar comandos DML (Data Manipulation Language)
- Entender TCL (Transaction Control Language)
- Praticar consultas complexas com JOINs
- Trabalhar com subconsultas e agregações
- Otimizar queries

## 📚 Comandos DML

### SELECT - Consultar Dados

```sql
-- SELECT básico
SELECT * FROM Produtos;

SELECT Nome, Preco FROM Produtos;

-- WHERE - Filtros
SELECT * FROM Produtos 
WHERE Preco > 100;

SELECT * FROM Produtos 
WHERE Categoria = 'Eletrônicos' AND Estoque > 0;

-- LIKE - Busca por padrão
SELECT * FROM Clientes 
WHERE Nome LIKE 'João%';  -- Começa com João

SELECT * FROM Clientes 
WHERE Email LIKE '%@gmail.com';  -- Termina com @gmail.com

SELECT * FROM Produtos 
WHERE Nome LIKE '%note%';  -- Contém 'note'

-- IN - Valores múltiplos
SELECT * FROM Produtos 
WHERE Categoria IN ('Eletrônicos', 'Informática', 'Games');

-- BETWEEN - Intervalo
SELECT * FROM Produtos 
WHERE Preco BETWEEN 100 AND 500;

SELECT * FROM Pedidos 
WHERE DataPedido BETWEEN '2024-01-01' AND '2024-12-31';

-- ORDER BY - Ordenação
SELECT * FROM Produtos 
ORDER BY Preco DESC;

SELECT * FROM Clientes 
ORDER BY Nome ASC, Cidade DESC;

-- TOP / OFFSET FETCH - Limitação
SELECT TOP 10 * FROM Produtos 
ORDER BY Preco DESC;

-- Paginação
SELECT * FROM Produtos 
ORDER BY Id
OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY;  -- Página 1

SELECT * FROM Produtos 
ORDER BY Id
OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;  -- Página 2

-- DISTINCT - Valores únicos
SELECT DISTINCT Cidade FROM Clientes;

SELECT DISTINCT Categoria FROM Produtos;
```

### INSERT - Inserir Dados

```sql
-- INSERT simples
INSERT INTO Produtos (Nome, Preco, Estoque, Categoria)
VALUES ('Notebook Dell', 3500.00, 10, 'Eletrônicos');

-- INSERT múltiplo
INSERT INTO Produtos (Nome, Preco, Estoque, Categoria)
VALUES 
    ('Mouse Logitech', 50.00, 100, 'Periféricos'),
    ('Teclado Mecânico', 350.00, 50, 'Periféricos'),
    ('Monitor LG 24"', 800.00, 30, 'Monitores');

-- INSERT com SELECT
INSERT INTO ProdutosArquivados (Nome, Preco, Categoria)
SELECT Nome, Preco, Categoria 
FROM Produtos 
WHERE DataCadastro < '2020-01-01';

-- INSERT retornando o ID gerado
INSERT INTO Clientes (Nome, Email, Cidade)
VALUES ('Maria Silva', 'maria@email.com', 'São Paulo');

SELECT SCOPE_IDENTITY() AS NovoId;  -- Retorna o último ID inserido
```

### UPDATE - Atualizar Dados

```sql
-- UPDATE simples
UPDATE Produtos 
SET Preco = 3200.00 
WHERE Id = 1;

-- UPDATE múltiplos campos
UPDATE Produtos 
SET Preco = Preco * 1.1,  -- Aumenta 10%
    Estoque = Estoque - 1
WHERE Id = 5;

-- UPDATE com condição
UPDATE Produtos 
SET Categoria = 'Liquidação'
WHERE Preco < 100 AND Estoque > 50;

-- UPDATE com JOIN
UPDATE Pedidos
SET Status = 'Enviado'
FROM Pedidos p
INNER JOIN Clientes c ON p.ClienteId = c.Id
WHERE c.Cidade = 'São Paulo' AND p.Status = 'Processando';
```

### DELETE - Remover Dados

```sql
-- DELETE simples
DELETE FROM Produtos 
WHERE Id = 10;

-- DELETE com condição
DELETE FROM Produtos 
WHERE Estoque = 0 AND DataCadastro < '2020-01-01';

-- DELETE com JOIN
DELETE p
FROM Pedidos p
INNER JOIN Clientes c ON p.ClienteId = c.Id
WHERE c.Ativo = 0;

-- TRUNCATE - Remove todos os dados (mais rápido que DELETE)
TRUNCATE TABLE LogAcessos;
```

## 🔄 Comandos TCL (Transações)

### BEGIN TRANSACTION, COMMIT, ROLLBACK

```sql
-- Transação básica
BEGIN TRANSACTION;

    UPDATE Produtos 
    SET Estoque = Estoque - 1 
    WHERE Id = 5;
    
    INSERT INTO VendasHistorico (ProdutoId, Quantidade, Data)
    VALUES (5, 1, GETDATE());

COMMIT;  -- Confirma as alterações

-- Transação com ROLLBACK (desfazer)
BEGIN TRANSACTION;

    DELETE FROM Produtos WHERE Categoria = 'Teste';
    
    -- Se algo deu errado, desfaz tudo
    IF @@ROWCOUNT > 100
    BEGIN
        ROLLBACK;
        PRINT 'Operação cancelada: muitos registros seriam deletados';
    END
    ELSE
    BEGIN
        COMMIT;
        PRINT 'Operação concluída com sucesso';
    END

-- Transação com TRY-CATCH
BEGIN TRY
    BEGIN TRANSACTION;
    
        -- Operações críticas
        UPDATE ContaBancaria 
        SET Saldo = Saldo - 100 
        WHERE Id = 1;
        
        UPDATE ContaBancaria 
        SET Saldo = Saldo + 100 
        WHERE Id = 2;
    
    COMMIT;
    PRINT 'Transferência realizada com sucesso';
END TRY
BEGIN CATCH
    ROLLBACK;
    PRINT 'Erro na transferência: ' + ERROR_MESSAGE();
END CATCH;

-- SAVEPOINT - Pontos de salvamento
BEGIN TRANSACTION;

    INSERT INTO Clientes (Nome, Email) VALUES ('João', 'joao@email.com');
    SAVE TRANSACTION PontoSalvamento1;
    
    INSERT INTO Clientes (Nome, Email) VALUES ('Maria', 'maria@email.com');
    
    -- Se algo deu errado, volta apenas para o savepoint
    ROLLBACK TRANSACTION PontoSalvamento1;
    
COMMIT;
```

## 🔗 JOINs

```sql
-- INNER JOIN - Retorna apenas registros com correspondência
SELECT 
    p.Id,
    p.DataPedido,
    c.Nome AS Cliente,
    c.Cidade
FROM Pedidos p
INNER JOIN Clientes c ON p.ClienteId = c.Id;

-- LEFT JOIN - Retorna todos da esquerda, mesmo sem correspondência
SELECT 
    c.Nome,
    COUNT(p.Id) AS TotalPedidos
FROM Clientes c
LEFT JOIN Pedidos p ON c.Id = p.ClienteId
GROUP BY c.Id, c.Nome;

-- RIGHT JOIN
SELECT 
    p.Id,
    c.Nome
FROM Pedidos p
RIGHT JOIN Clientes c ON p.ClienteId = c.Id;

-- MÚLTIPLOS JOINs
SELECT 
    p.Id AS PedidoId,
    c.Nome AS Cliente,
    pr.Nome AS Produto,
    ip.Quantidade,
    ip.PrecoUnitario
FROM Pedidos p
INNER JOIN Clientes c ON p.ClienteId = c.Id
INNER JOIN ItensPedido ip ON p.Id = ip.PedidoId
INNER JOIN Produtos pr ON ip.ProdutoId = pr.Id
WHERE p.DataPedido >= '2024-01-01';
```

## 📊 Funções de Agregação

```sql
-- COUNT
SELECT COUNT(*) AS TotalProdutos FROM Produtos;
SELECT COUNT(DISTINCT Categoria) AS TotalCategorias FROM Produtos;

-- SUM
SELECT SUM(Preco * Estoque) AS ValorTotalEstoque FROM Produtos;

-- AVG
SELECT AVG(Preco) AS PrecoMedio FROM Produtos;

-- MAX e MIN
SELECT MAX(Preco) AS ProdutoMaisCaro FROM Produtos;
SELECT MIN(Preco) AS ProdutoMaisBarato FROM Produtos;

-- GROUP BY
SELECT 
    Categoria,
    COUNT(*) AS Quantidade,
    AVG(Preco) AS PrecoMedio,
    SUM(Estoque) AS TotalEstoque
FROM Produtos
GROUP BY Categoria;

-- HAVING - Filtro após agregação
SELECT 
    Categoria,
    COUNT(*) AS Quantidade
FROM Produtos
GROUP BY Categoria
HAVING COUNT(*) > 5;
```

## 🔍 Subconsultas

```sql
-- Subconsulta no WHERE
SELECT * FROM Produtos
WHERE Preco > (SELECT AVG(Preco) FROM Produtos);

-- Subconsulta com IN
SELECT * FROM Clientes
WHERE Id IN (
    SELECT DISTINCT ClienteId 
    FROM Pedidos 
    WHERE DataPedido >= '2024-01-01'
);

-- Subconsulta com EXISTS
SELECT c.Nome, c.Email
FROM Clientes c
WHERE EXISTS (
    SELECT 1 
    FROM Pedidos p 
    WHERE p.ClienteId = c.Id AND p.Total > 1000
);

-- Subconsulta no SELECT
SELECT 
    c.Nome,
    c.Email,
    (SELECT COUNT(*) FROM Pedidos WHERE ClienteId = c.Id) AS TotalPedidos,
    (SELECT SUM(Total) FROM Pedidos WHERE ClienteId = c.Id) AS TotalGasto
FROM Clientes c;
```

## 🎯 Queries Complexas

```sql
-- CTE (Common Table Expression)
WITH VendasPorCliente AS (
    SELECT 
        ClienteId,
        COUNT(*) AS TotalPedidos,
        SUM(Total) AS TotalGasto
    FROM Pedidos
    GROUP BY ClienteId
)
SELECT 
    c.Nome,
    c.Email,
    v.TotalPedidos,
    v.TotalGasto
FROM Clientes c
INNER JOIN VendasPorCliente v ON c.Id = v.ClienteId
WHERE v.TotalGasto > 5000;

-- Window Functions
SELECT 
    Nome,
    Categoria,
    Preco,
    ROW_NUMBER() OVER (PARTITION BY Categoria ORDER BY Preco DESC) AS Ranking
FROM Produtos;

-- CASE WHEN
SELECT 
    Nome,
    Preco,
    CASE 
        WHEN Preco < 100 THEN 'Barato'
        WHEN Preco BETWEEN 100 AND 500 THEN 'Médio'
        ELSE 'Caro'
    END AS ClassificacaoPreco
FROM Produtos;
```

## 📝 Exercícios Práticos

Veja o arquivo `Exercises.sql` para exercícios práticos!

## 🔗 Próximos Passos

Continue para: **06-Git-Exercises/**
