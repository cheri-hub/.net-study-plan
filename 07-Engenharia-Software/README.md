# 📐 Engenharia de Software

## 📋 Documentação de Requisitos

### Tipos de Requisitos

**Funcionais**
- O que o sistema deve fazer
- Exemplo: "O sistema deve permitir login com email e senha"

**Não-Funcionais**
- Como o sistema deve ser
- Performance, segurança, usabilidade
- Exemplo: "O tempo de resposta deve ser < 2 segundos"

### Formato de User Story

```
Como [usuário]
Quero [funcionalidade]
Para [benefício]

Critérios de Aceitação:
- [ ] Critério 1
- [ ] Critério 2

Exemplo:

Como administrador
Quero exportar relatório de vendas
Para analisar performance mensal

Critérios:
- [ ] Exportar em Excel e PDF
- [ ] Filtrar por período
- [ ] Incluir gráficos
```

## 📊 Estimativas

### Técnicas

**Planning Poker**
- Time vota simultaneamente
- Discute divergências
- Converge em consenso

**Story Points** (Fibonacci)
- 1, 2, 3, 5, 8, 13, 21
- Relativo, não absoluto
- Considera complexidade e esforço

**T-Shirt Sizes**
- XS, S, M, L, XL
- Estimativa rápida e inicial

## 🧪 Testes

### Pirâmide de Testes

```
       /\
      /E2E\          ← Poucos, lentos, caros
     /──────\
    / Integr.\      ← Médio
   /──────────\
  /  Unitários \    ← Muitos, rápidos, baratos
 /──────────────\
```

### Tipos de Testes

**Unitários**
```csharp
[Fact]
public void CalcularDesconto_ClienteVIP_Retorna10Porcento()
{
    var calculadora = new CalculadoraDesconto();
    var resultado = calculadora.Calcular("VIP", 1000);
    Assert.Equal(900, resultado);
}
```

**Integração**
```csharp
[Fact]
public async Task BuscarProduto_ProdutoExiste_RetornaOK()
{
    var client = _factory.CreateClient();
    var response = await client.GetAsync("/api/produtos/1");
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
}
```

**E2E (End-to-End)**
- Simula usuário real
- Testa fluxo completo
- Ferramentas: Selenium, Playwright

### Cobertura de Código
- Mínimo recomendado: 80%
- Não garante qualidade, mas ajuda
- Focar em código crítico

## 📝 Documentação

### Tipos
- README.md
- API Documentation (Swagger)
- Diagramas (UML, Fluxogramas)
- Wiki interna

### Boas Práticas
- Mantenha atualizada
- Seja claro e conciso
- Use exemplos
- Diagramas quando aplicável

Este é um resumo dos principais conceitos de Engenharia de Software!
