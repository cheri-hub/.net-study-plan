# 📊 Metodologias Ágeis - SCRUM e Kanban

## 🎯 SCRUM

### Papéis

**Product Owner (PO)**
- Define prioridades do backlog
- Representa stakeholders
- Aceita ou rejeita entregas

**Scrum Master (SM)**
- Facilita cerimônias
- Remove impedimentos
- Garante processo ágil

**Development Team**
- Auto-organizado
- Multifuncional
- 3-9 pessoas

### Artefatos

**Product Backlog**
- Lista priorizada de funcionalidades
- User stories
- Refinado continuamente

**Sprint Backlog**
- Itens selecionados para a sprint
- Plano de trabalho do time

**Incremento**
- Versão funcional do produto
- Potencialmente entregável

### Cerimônias

**Sprint Planning** (Início da sprint)
- Definir objetivo da sprint
- Selecionar itens do backlog
- Criar plano de trabalho

**Daily Standup** (Diária, 15min)
- O que fiz ontem?
- O que farei hoje?
- Há impedimentos?

**Sprint Review** (Fim da sprint)
- Demonstrar incremento
- Coletar feedback
- Atualizar backlog

**Sprint Retrospective**
- O que foi bem?
- O que pode melhorar?
- Plano de ação

### User Stories

```
Como [tipo de usuário]
Quero [ação]
Para [benefício]

Exemplo:
Como cliente
Quero adicionar produtos ao carrinho
Para comprar múltiplos itens de uma vez
```

## 📋 Kanban

### Princípios

1. **Visualizar fluxo de trabalho**
2. **Limitar trabalho em progresso (WIP)**
3. **Gerenciar fluxo**
4. **Tornar políticas explícitas**
5. **Melhorar colaborativamente**

### Quadro Kanban Típico

```
┌──────────┬──────────┬──────────┬──────────┐
│  To Do   │  Doing   │  Review  │  Done    │
│          │ (WIP:3)  │ (WIP:2)  │          │
├──────────┼──────────┼──────────┼──────────┤
│ Task 1   │ Task 4   │ Task 7   │ Task 10  │
│ Task 2   │ Task 5   │ Task 8   │ Task 11  │
│ Task 3   │ Task 6   │          │          │
└──────────┴──────────┴──────────┴──────────┘
```

### Métricas

**Lead Time**: Tempo total do pedido à entrega
**Cycle Time**: Tempo de trabalho ativo
**Throughput**: Itens completados por período

## 🔗 Diferenças SCRUM vs Kanban

| Aspecto | SCRUM | Kanban |
|---------|-------|--------|
| Iterações | Sprints fixas (1-4 semanas) | Fluxo contínuo |
| Papéis | PO, SM, Dev Team | Flexível |
| Mudanças | Apenas entre sprints | A qualquer momento |
| Métricas | Velocity, Burndown | Lead Time, Cycle Time |
| Cerimônias | Obrigatórias | Opcionais |
| WIP Limits | Implícito (sprint backlog) | Explícito (por coluna) |

## 📝 Perguntas Comuns

**1. O que é Definition of Done?**
- Critérios para considerar item completo
- Código testado, revisado, documentado, deployado

**2. O que é Sprint Zero?**
- Sprint inicial para setup
- Configurar ambiente, ferramentas
- Não entrega funcionalidade

**3. Como estimar user stories?**
- Planning Poker
- Story Points (Fibonacci: 1, 2, 3, 5, 8, 13)
- T-shirt sizes (XS, S, M, L, XL)

Este é um guia resumido das metodologias ágeis!
