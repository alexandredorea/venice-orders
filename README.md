# Venice Orders - API de Gerenciamento de Pedidos

## 1. Visão Geral

**Venice Orders** é uma aplicação back-end desenvolvida como um microserviço para gerenciar pedidos de um sistema fictício. O serviço foi projetado para ser integrado a plataformas parceiras, recebendo pedidos via API REST, armazená-los em bancos apropriados e comunicando-se com outro sistema (sistema de faturamento) de forma assíncrona por meio de mensagem. 



## 2. Decisões Técnicas e Arquiteturais

A arquitetura e os padrões de design foram escolhidos para atender aos requisitos do desafio, com foco em separação de responsabilidades, testabilidade e escalabilidade.

### 2.1. Arquitetura: Clean Architecture

A **Clean Architecture** foi a escolha principal para a estruturação do projeto. A ideia deste padrão é organizar o software em camadas concêntricas, com a regra de que as dependências devem apontar sempre para dentro, do exterior para o interior.


**Justificativa da Escolha:**

*   **Independência de Frameworks e Tecnologias:** A lógica de negócio e as regras de domínio (camadas internas) não dependem de frameworks de UI, bancos de dados ou qualquer agente externo. Isso permiti, por exemplo, implementar o armazenamento em SQL Server e MongoDB sem que o domínio soubesse dos detalhes.
*   **Testabilidade:** A separação clara de responsabilidades facilita a criação de testes unitários para a lógica de negócio (camada de `Application`) e para as entidades (camada de `Domain`), usando mocks para as dependências externas.
*   **Manutenibilidade:** A estrutura organizada torna o sistema mais fácil de entender e manter. Novas funcionalidades podem ser adicionadas com menor risco de impactar outras partes do sistema.


### 2.2. Padrões de Design (Design Patterns)

*   **Repository Pattern:** Abstrai a lógica de acesso a dados. As interfaces (`IPedidoRepository`, `IItemPedidoRepository`) são definidas no `Domain`, enquanto as implementações concretas (`PedidoRepository` para SQL Server, `ItemPedidoRepository` para MongoDB) residem na `Infrastructure`. Isso desacopla o domínio da tecnologia de persistência.

*   **Dependency Injection (DI):** Utilizado extensivamente em toda a aplicação, com o container de injeção de dependência nativo do ASP.NET Core. Todos os serviços e repositórios são injetados em seus respectivos consumidores, promovendo o baixo acoplamento e facilitando a substituição de implementações e os testes.

*   **Result Pattern:** Para padronizar as respostas da API, foi criado o `ApiResult<T>`. Este padrão encapsula o resultado de uma operação, indicando sucesso ou falha e fornecendo dados, mensagens e detalhes de erro de forma consistente. Isso melhora a previsibilidade e a experiência de quem consome a API.



## 3. Como Executar o Projeto

### Pré-requisitos

* [Git](https://git-scm.com/install/) instalado para clonar o repositório.
* [Docker](https://www.docker.com/get-started/) instalado e em execução.
* [Docker Compose](https://docs.docker.com/compose/install/) instalado e configurado.


### Instruções

1. **Clone este repositório:**

    ```bash
    git clone <URL_DO_REPOSITORIO>
    cd venice-orders
    ```

2.  **Inicie todos os serviços com Docker Compose:**

    ```bash
    docker compose up --build
    ```
    No arquivo `docker-compose.yml` foram configurados todos os contêineres necessários para orquestração (API, SQL Server, MongoDB, Redis e RabbitMQ).
    
    Ou seja, este comando irá:
    - Construir a imagem Docker da API
    - Iniciar o SQL Server
    - Iniciar o MongoDB
    - Iniciar o Redis
    - Iniciar o RabbitMQ
    - Iniciar a API Venice Orders
    

## 4. Endpoints da API

A documentação completa da API está disponível via Swagger em `http://localhost:5000/swagger`.

### Autenticação

1.  **POST /api/auth/login**
    *   Obtenha um token JWT para autenticar nas rotas protegidas.
    *   **Corpo da Requisição:**
        ```json
        {
          "username": "admin",
          "password": "admin123"
        }
        ```
    *   **Resposta:**
        ```json
        {
          "token": "seu.jwt.token",
          "expiresAt": "..."
        }
        ```

### Pedidos

*Todas as rotas de pedido exigem um token JWT no cabeçalho `Authorization: Bearer {token}`.*

1.  **POST /api/pedidos**
    *   Cria um novo pedido.
    *   Armazena os dados principais no SQL Server e a lista de itens no MongoDB.
    *   Publica um evento `PedidoCriado` na fila do RabbitMQ.

2.  **GET /api/pedidos/{id}**
    *   Retorna um pedido específico, unindo os dados do SQL Server e do MongoDB.
    *   A resposta é cacheada no Redis por 2 minutos para otimizar consultas subsequentes.

## 5. Parar os Serviços

```bash
docker compose down
```

Para remover também os volumes (dados persistidos):
```bash
docker compose down -v
```


## 6. Executar testes unitários

O projeto `VeniceOrders.Tests` contém exemplos de testes unitários para a camada de `Application` e `Domain`.

*   **`PedidoServiceTests`**: Testa o caso de uso de criação de pedido, utilizando `Moq` para simular as dependências de repositórios e serviços externos.
*   **`PedidoEntityTests`**: Testa a lógica de negócio encapsulada na entidade `Pedido`.

Para executar os testes, utilize o comando:

```bash
dotnet test
```

## Credenciais de Acesso

### API
- **Host**: http://localhost:5000
- **Swagger (Documentação)**: http://localhost:5000/swagger
- **Usuário:** admin
- **Senha:** admin123

### SQL Server
- **Server:** localhost,1433
- **Usuário:** sa
- **Senha:** Venice@2025

### MongoDB
- **Connection String:** mongodb://localhost:27017

### Redis
- **Host:** localhost
- **Port:** 6379

### RabbitMQ
- **Host:** localhost
- **Port:** 5672
- **Management UI:** http://localhost:15672
- **Usuário:** guest
- **Senha:** guest


## Observações
Apesar do teste não solicitar, mas uma pergunta pode ser feita que é "como tornar o sistema resiliente e tolerante a falhas?", garantindo que:
 - Nenhum dado perdido (mesmo com falha);
 - Nenhum pedido duplicado;
 - Fila e banco de dados permanecem consistentes (eventualmente);

Estes são pontos essenciais em sistemas distribuídos. E para responder isto de forma bem simples sugeriria 5 princípios:
- Transações locais + consistência eventual
  - Cada store com sua própria transação local e garantir consistência eventual via Outbox Pattern.
  - No caso do MongoDB, gravaria o pedido mesmo assim no SQL (status “PendenteDeItens”). Se falhar, salve uma entrada na tabela PendingOperations;
- Padrão Outbox
  - Seria gravar o evento na mesma transação do banco principal (SQL Server) em uma tabela espeficica para que depois, um worker lê essa tabela e envia os eventos para o RabbitMQ quando possível.
- Retry + Dead Letter + Idempotência
- Fallback e Circuit Breaker
- Observabilidade (logs, métricas, alertas)

| Situação                    | Sugestão                                                           |
| --------------------------- | ------------------------------------------------------------------ |
| **SQL Server** falha        | Retry com Polly + fallback (não processar pedidos até reconectar). |
| **MongoDB** falha           | Retry assíncrono (tabela de operações pendentes).                  |
| **RabbitMQ** falha          | Outbox Pattern. Worker publica depois.                             |
| **Desligamento inesperado** | Processos reentrantes e idempotentes (podem ser retomados).        |
| **Erros temporários**       | Retry exponencial com backoff.                                     |
| **Erros permanentes**       | DLQ (Dead Letter Queue) + log de falhas.                           |
| **Observabilidade**         | Logs estruturados + métricas + healthchecks.                       |



