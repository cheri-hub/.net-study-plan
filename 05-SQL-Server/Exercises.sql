-- ============================================
-- EXERCÍCIOS SQL SERVER - DML e TCL
-- ============================================
-- Resolva os exercícios abaixo usando o banco LojaExemplo
-- As soluções estão em Solutions.sql

USE LojaExemplo;
GO

-- ============================================
-- NÍVEL BÁSICO
-- ============================================

-- EXERCÍCIO 1: SELECT Básico
-- Liste todos os produtos com nome, preço e estoque

-- EXERCÍCIO 2: WHERE
-- Liste todos os produtos da categoria 'Eletrônicos' (CategoriaId = 1)

-- EXERCÍCIO 3: ORDER BY
-- Liste os 5 produtos mais caros em ordem decrescente

-- EXERCÍCIO 4: LIKE
-- Busque todos os clientes cujo nome começa com 'M'

-- EXERCÍCIO 5: BETWEEN
-- Liste produtos com preço entre R$ 100 e R$ 1000

-- EXERCÍCIO 6: COUNT
-- Conte quantos clientes existem no banco

-- EXERCÍCIO 7: SUM
-- Calcule o valor total em estoque (preço * estoque) de todos os produtos

-- EXERCÍCIO 8: AVG
-- Calcule o preço médio dos produtos

-- EXERCÍCIO 9: GROUP BY
-- Conte quantos produtos existem por categoria

-- EXERCÍCIO 10: INSERT
-- Insira um novo cliente com seus dados

-- ============================================
-- NÍVEL INTERMEDIÁRIO
-- ============================================

-- EXERCÍCIO 11: INNER JOIN
-- Liste todos os produtos com o nome de sua categoria

-- EXERCÍCIO 12: LEFT JOIN
-- Liste todos os clientes e a quantidade de pedidos que fizeram
-- (incluindo clientes sem pedidos)

-- EXERCÍCIO 13: Múltiplos JOINs
-- Liste todos os itens de pedido mostrando:
-- Nome do cliente, nome do produto, quantidade e preço unitário

-- EXERCÍCIO 14: Subconsulta
-- Liste produtos cujo preço é maior que a média

-- EXERCÍCIO 15: EXISTS
-- Liste clientes que já fizeram pelo menos um pedido

-- EXERCÍCIO 16: IN com Subconsulta
-- Liste produtos que nunca foram vendidos

-- EXERCÍCIO 17: GROUP BY com HAVING
-- Liste categorias que têm mais de 3 produtos

-- EXERCÍCIO 18: UPDATE
-- Aumente em 10% o preço de todos os produtos da categoria 'Periféricos'

-- EXERCÍCIO 19: DELETE
-- Delete todos os clientes que nunca fizeram pedidos

-- EXERCÍCIO 20: CASE WHEN
-- Classifique produtos como 'Barato' (<500), 'Médio' (500-2000) ou 'Caro' (>2000)

-- ============================================
-- NÍVEL AVANÇADO
-- ============================================

-- EXERCÍCIO 21: CTE (Common Table Expression)
-- Crie uma CTE que calcula o total gasto por cada cliente
-- e depois liste apenas clientes que gastaram mais de R$ 3000

-- EXERCÍCIO 22: Window Function
-- Liste produtos com um ranking por categoria baseado no preço

-- EXERCÍCIO 23: Transação Simples
-- Crie uma transação que:
-- 1. Insere um novo pedido
-- 2. Insere itens do pedido
-- 3. Atualiza o total do pedido
-- 4. Faz COMMIT se tudo estiver ok

-- EXERCÍCIO 24: Transação com ROLLBACK
-- Crie uma transação que tenta deletar produtos com estoque > 0
-- Faça ROLLBACK se tentar deletar mais de 5 produtos

-- EXERCÍCIO 25: Transação com TRY-CATCH
-- Crie uma transação que transfere estoque de um produto para outro
-- Use TRY-CATCH para tratar erros

-- EXERCÍCIO 26: Query Complexa
-- Crie um relatório que mostre:
-- - Nome da categoria
-- - Quantidade de produtos na categoria
-- - Valor total em estoque
-- - Produto mais caro da categoria
-- - Quantidade total vendida da categoria

-- EXERCÍCIO 27: TOP N por Grupo
-- Liste os 3 produtos mais vendidos de cada categoria

-- EXERCÍCIO 28: Pivot
-- Crie uma tabela pivô mostrando total de vendas por mês e por categoria

-- EXERCÍCIO 29: Stored Procedure
-- Crie uma procedure que recebe ClienteId e retorna um resumo de suas compras

-- EXERCÍCIO 30: View
-- Crie uma view que mostre um dashboard de vendas com:
-- Total de pedidos, total de vendas, ticket médio, etc.

-- ============================================
-- DESAFIOS
-- ============================================

-- DESAFIO 1: Query de Performance
-- Identifique os 10 clientes que mais compraram no último ano
-- Mostre: Nome, Total gasto, Quantidade de pedidos, Ticket médio

-- DESAFIO 2: Análise de Estoque
-- Crie uma query que identifica produtos com estoque baixo (< 20)
-- e calcula quanto tempo levará para acabar baseado na média de vendas

-- DESAFIO 3: Relatório Executivo
-- Crie um relatório completo de vendas mostrando:
-- - Vendas por categoria
-- - Top 5 produtos mais vendidos
-- - Top 5 clientes
-- - Evolução de vendas (comparar mês atual com anterior)

PRINT 'Exercícios carregados! Boa sorte!';
GO
