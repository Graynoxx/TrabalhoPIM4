> Esta é a documentação completa da API REST para o Sistema de Chamados. A API foi desenvolvida em ASP.NET Core 8 e utiliza autenticação JWT para segurança. Todos os endpoints retornam respostas em formato JSON.

## Tabela de Conteúdos

1.  [URL Base](#url-base)
2.  [Autenticação](#autenticação)
3.  [Endpoints de Autenticação](#endpoints-de-autenticação)
4.  [Endpoints de Chamados](#endpoints-de-chamados)
5.  [Endpoints de Comentários](#endpoints-de-comentários)
6.  [Modelos de Dados (DTOs)](#modelos-de-dados-dtos)
7.  [Códigos de Status HTTP](#códigos-de-status-http)

---

## URL Base

A URL base para todas as chamadas da API é:

```
/api
```

**Exemplo em ambiente de desenvolvimento:** `https://localhost:7268/api`

---

## Autenticação

A API utiliza **JWT (JSON Web Token)** para autenticar as requisições. Para acessar os endpoints protegidos, você deve primeiro obter um token através do endpoint `/auth/login` e, em seguida, incluir este token em todas as requisições subsequentes no header `Authorization`.

**Formato do Header:**

```
Authorization: Bearer {seu_token_jwt}
```

---

## Endpoints de Autenticação

### 1. Login de Usuário

Autentica um usuário e retorna um token JWT.

-   **Endpoint**: `POST /auth/login`
-   **Autenticação**: Nenhuma
-   **Corpo da Requisição** (`LoginRequestDTO`):

    ```json
    {
      "email": "admin@trabalhopim4.com",
      "senha": "123456"
    }
    ```

-   **Resposta de Sucesso (200 OK)** (`AuthResponseDTO`):

    ```json
    {
      "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
      "usuario": {
        "id": 1,
        "nome": "Administrador",
        "email": "admin@trabalhopim4.com",
        "dataCriacao": "2024-05-22T10:00:00Z",
        "ativo": true
      }
    }
    ```

-   **Resposta de Erro (401 Unauthorized)**: Credenciais inválidas.

### 2. Registro de Novo Usuário

Cria um novo usuário no sistema.

-   **Endpoint**: `POST /auth/register`
-   **Autenticação**: Nenhuma
-   **Corpo da Requisição** (`RegisterRequestDTO`):

    ```json
    {
      "nome": "Novo Usuário",
      "email": "novo@email.com",
      "senha": "senha_segura_123"
    }
    ```

-   **Resposta de Sucesso (201 Created)**: Retorna o mesmo formato do login.
-   **Resposta de Erro (400 Bad Request)**: Email já cadastrado ou dados inválidos.

---

## Endpoints de Chamados

Todos os endpoints de chamados requerem autenticação JWT.

### 1. Listar Chamados

Retorna uma lista de chamados, com suporte a filtros.

-   **Endpoint**: `GET /chamados`
-   **Parâmetros de Query (opcionais)**:
    -   `status` (string): Filtra por status (ex: "Aberto", "Em Andamento").
    -   `categoria` (string): Filtra por categoria.
    -   `busca` (string): Busca por texto no título ou descrição.
-   **Resposta de Sucesso (200 OK)**: Array de `ChamadoDTO`.

### 2. Obter Chamado por ID

-   **Endpoint**: `GET /chamados/{id}`
-   **Resposta de Sucesso (200 OK)**: Objeto `ChamadoDTO`.
-   **Resposta de Erro (404 Not Found)**: Chamado não encontrado.

### 3. Criar Novo Chamado

-   **Endpoint**: `POST /chamados`
-   **Corpo da Requisição** (`CreateChamadoDTO`):

    ```json
    {
      "titulo": "Título do novo chamado",
      "descricao": "Descrição detalhada do problema.",
      "categoria": "Técnico"
    }
    ```

-   **Resposta de Sucesso (201 Created)**: Objeto `ChamadoDTO` do chamado criado.

### 4. Atualizar Chamado

-   **Endpoint**: `PUT /chamados/{id}`
-   **Corpo da Requisição** (`UpdateChamadoDTO`):

    ```json
    {
      "status": "Resolvido"
    }
    ```

-   **Resposta de Sucesso (204 No Content)**.
-   **Resposta de Erro (404 Not Found)**: Chamado não encontrado.

### 5. Excluir Chamado

-   **Endpoint**: `DELETE /chamados/{id}`
-   **Resposta de Sucesso (204 No Content)**.
-   **Resposta de Erro (404 Not Found)**: Chamado não encontrado.

---

## Endpoints de Comentários

### 1. Listar Comentários de um Chamado

-   **Endpoint**: `GET /chamados/{idChamado}/comentarios`
-   **Resposta de Sucesso (200 OK)**: Array de `ComentarioDTO`.
-   **Resposta de Erro (404 Not Found)**: Chamado não encontrado.

### 2. Adicionar Comentário a um Chamado

-   **Endpoint**: `POST /chamados/{idChamado}/comentarios`
-   **Corpo da Requisição** (`CreateComentarioDTO`):

    ```json
    {
      "texto": "Este é um novo comentário no chamado."
    }
    ```

-   **Resposta de Sucesso (201 Created)**: Objeto `ComentarioDTO` do comentário criado.

---

## Modelos de Dados (DTOs)

| DTO | Campos |
| :--- | :--- |
| **`UsuarioDTO`** | `id`, `nome`, `email`, `dataCriacao`, `ativo` |
| **`ChamadoDTO`** | `id`, `idUsuario`, `titulo`, `descricao`, `categoria`, `status`, `dataAbertura`, `dataAtualizacao`, `nomeUsuario` |
| **`ComentarioDTO`**| `id`, `idChamado`, `idUsuario`, `texto`, `dataHora`, `nomeUsuario` |

---

## Códigos de Status HTTP

-   **200 OK**: Requisição bem-sucedida.
-   **201 Created**: Recurso criado com sucesso.
-   **204 No Content**: Requisição bem-sucedida, sem conteúdo para retornar.
-   **400 Bad Request**: Requisição inválida (ex: dados faltando).
-   **401 Unauthorized**: Autenticação falhou ou token JWT inválido/expirado.
-   **403 Forbidden**: Usuário autenticado, mas sem permissão para acessar o recurso.
-   **404 Not Found**: Recurso não encontrado.
-   **500 Internal Server Error**: Erro inesperado no servidor.
