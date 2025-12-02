# Arquitetura de Integração Unificada - Sistema de Chamados

## Visão Geral

O sistema será composto por três camadas principais que compartilham o mesmo banco de dados PostgreSQL através de uma API REST centralizada. Esta arquitetura garante consistência de dados, escalabilidade e facilita a manutenção do sistema.

## Componentes da Arquitetura

### 1. Banco de Dados Centralizado (PostgreSQL)

O banco de dados PostgreSQL será o único repositório de dados do sistema, garantindo consistência entre todas as plataformas. A estrutura do banco incluirá as seguintes tabelas principais:

**Tabela: usuarios**
- id (SERIAL PRIMARY KEY)
- nome (VARCHAR(100) NOT NULL)
- email (VARCHAR(100) UNIQUE NOT NULL)
- senha_hash (VARCHAR(255) NOT NULL)
- data_criacao (TIMESTAMP DEFAULT CURRENT_TIMESTAMP)
- ativo (BOOLEAN DEFAULT TRUE)

**Tabela: chamados**
- id (SERIAL PRIMARY KEY)
- id_usuario (INTEGER REFERENCES usuarios(id))
- titulo (VARCHAR(200) NOT NULL)
- descricao (TEXT NOT NULL)
- categoria (VARCHAR(50))
- status (VARCHAR(20) DEFAULT 'Aberto')
- data_abertura (TIMESTAMP DEFAULT CURRENT_TIMESTAMP)
- data_atualizacao (TIMESTAMP DEFAULT CURRENT_TIMESTAMP)

**Tabela: comentarios**
- id (SERIAL PRIMARY KEY)
- id_chamado (INTEGER REFERENCES chamados(id))
- id_usuario (INTEGER REFERENCES usuarios(id))
- texto (TEXT NOT NULL)
- data_hora (TIMESTAMP DEFAULT CURRENT_TIMESTAMP)

**Tabela: anexos**
- id (SERIAL PRIMARY KEY)
- id_chamado (INTEGER REFERENCES chamados(id))
- nome_arquivo (VARCHAR(255))
- caminho_arquivo (VARCHAR(500))
- tipo_mime (VARCHAR(100))
- tamanho (INTEGER)
- data_upload (TIMESTAMP DEFAULT CURRENT_TIMESTAMP)

### 2. API REST Centralizada (ASP.NET Core)

A API REST será desenvolvida em ASP.NET Core e servirá como ponte entre todas as aplicações cliente e o banco de dados. Esta camada implementará toda a lógica de negócio e garantirá a segurança e validação dos dados.

**Endpoints Principais:**

**Autenticação:**
- POST /api/auth/login - Autenticar usuário
- POST /api/auth/register - Registrar novo usuário
- POST /api/auth/logout - Encerrar sessão
- GET /api/auth/profile - Obter perfil do usuário autenticado

**Usuários:**
- GET /api/usuarios - Listar usuários
- GET /api/usuarios/{id} - Obter usuário por ID
- PUT /api/usuarios/{id} - Atualizar usuário
- DELETE /api/usuarios/{id} - Desativar usuário

**Chamados:**
- GET /api/chamados - Listar chamados (com filtros)
- GET /api/chamados/{id} - Obter chamado por ID
- POST /api/chamados - Criar novo chamado
- PUT /api/chamados/{id} - Atualizar chamado
- DELETE /api/chamados/{id} - Excluir chamado
- GET /api/chamados/usuario/{idUsuario} - Listar chamados por usuário

**Comentários:**
- GET /api/chamados/{idChamado}/comentarios - Listar comentários de um chamado
- POST /api/chamados/{idChamado}/comentarios - Adicionar comentário
- DELETE /api/comentarios/{id} - Excluir comentário

**Anexos:**
- GET /api/chamados/{idChamado}/anexos - Listar anexos de um chamado
- POST /api/chamados/{idChamado}/anexos - Upload de anexo
- GET /api/anexos/{id}/download - Download de anexo
- DELETE /api/anexos/{id} - Excluir anexo

**Tecnologias da API:**
- ASP.NET Core 8.0
- Entity Framework Core (ORM)
- Npgsql (Provider PostgreSQL)
- JWT Bearer Authentication
- Swagger/OpenAPI para documentação
- CORS configurado para permitir acesso web e mobile

### 3. Aplicação Web (ASP.NET Core MVC)

A aplicação web será refatorada para consumir a API REST ao invés de acessar diretamente o banco de dados. Manterá a interface MVC existente, mas os Controllers farão chamadas HTTP para a API.

**Características:**
- Interface responsiva com Bootstrap
- Autenticação via JWT armazenado em cookies
- Views Razor para renderização server-side
- JavaScript para interações dinâmicas
- Compatível com navegadores desktop e mobile

**Fluxo de Dados:**
1. Usuário interage com a View
2. Controller recebe a requisição
3. Controller faz chamada HTTP para API REST
4. API processa e retorna dados
5. Controller passa dados para View
6. View renderiza a resposta ao usuário

### 4. Aplicação Mobile (Android)

A aplicação Android será ajustada para consumir a API REST centralizada, garantindo sincronização de dados em tempo real com as outras plataformas.

**Características:**
- Interface nativa Android com Material Design
- Retrofit2 para comunicação com API
- Autenticação via JWT armazenado em SharedPreferences
- Cache local para modo offline (Room Database)
- Notificações push para atualizações de chamados
- Upload de fotos via câmera ou galeria

**Fluxo de Dados:**
1. Usuário interage com Activity/Fragment
2. Activity chama ApiService via Retrofit
3. Retrofit faz requisição HTTP para API REST
4. API processa e retorna JSON
5. Gson deserializa JSON para objetos Java
6. Adapter atualiza RecyclerView com dados

### 5. Aplicação Desktop (Opcional - Electron ou WPF)

Para garantir compatibilidade desktop completa, podemos desenvolver uma aplicação desktop que também consumirá a API REST.

**Opções:**
- **Electron + React/Vue**: Aplicação cross-platform (Windows, Mac, Linux)
- **WPF (Windows Presentation Foundation)**: Aplicação nativa Windows em C#
- **Blazor Desktop**: Aplicação .NET com WebView

## Fluxo de Autenticação Unificado

O sistema utilizará **JWT (JSON Web Tokens)** para autenticação em todas as plataformas:

1. **Login**: Usuário envia credenciais para `/api/auth/login`
2. **Validação**: API valida credenciais no banco de dados
3. **Token**: API gera JWT com informações do usuário e tempo de expiração
4. **Armazenamento**: 
   - Web: Cookie HttpOnly ou LocalStorage
   - Mobile: SharedPreferences (Android)
   - Desktop: Arquivo de configuração criptografado
5. **Requisições**: Todas as requisições subsequentes incluem o token no header `Authorization: Bearer {token}`
6. **Validação**: API valida o token em cada requisição
7. **Renovação**: Token pode ser renovado antes da expiração

## Segurança

**Medidas de Segurança Implementadas:**

1. **Autenticação JWT**: Tokens com tempo de expiração
2. **HTTPS**: Todas as comunicações via SSL/TLS
3. **Hash de Senhas**: BCrypt ou PBKDF2 para armazenar senhas
4. **CORS**: Configurado para permitir apenas origens confiáveis
5. **Validação de Entrada**: Validação de dados em todos os endpoints
6. **Rate Limiting**: Limitar número de requisições por IP
7. **SQL Injection Protection**: Entity Framework com queries parametrizadas
8. **XSS Protection**: Sanitização de inputs nas views
9. **CSRF Protection**: Tokens anti-CSRF nas requisições web

## Escalabilidade

A arquitetura proposta permite escalabilidade horizontal e vertical:

**Escalabilidade Horizontal:**
- Múltiplas instâncias da API REST atrás de um load balancer
- Banco de dados PostgreSQL com replicação master-slave
- Cache distribuído com Redis para sessões e dados frequentes

**Escalabilidade Vertical:**
- Aumento de recursos (CPU, RAM) do servidor da API
- Otimização de queries com índices no banco de dados
- Connection pooling para gerenciar conexões ao banco

## Compatibilidade entre Plataformas

Todas as plataformas compartilharão:

1. **Mesmos Modelos de Dados**: Estruturas idênticas para Usuário, Chamado, Comentário
2. **Mesma API REST**: Endpoints unificados para todas as operações
3. **Mesmo Banco de Dados**: PostgreSQL como fonte única de verdade
4. **Mesma Lógica de Negócio**: Regras implementadas na API, não nos clientes
5. **Mesmo Sistema de Autenticação**: JWT em todas as plataformas

## Vantagens da Arquitetura Proposta

1. **Separação de Responsabilidades**: Frontend e backend completamente desacoplados
2. **Reutilização de Código**: Lógica de negócio centralizada na API
3. **Facilidade de Manutenção**: Mudanças na lógica afetam apenas a API
4. **Testabilidade**: API pode ser testada independentemente dos clientes
5. **Flexibilidade**: Novos clientes (iOS, web app, etc.) podem ser adicionados facilmente
6. **Consistência de Dados**: Única fonte de verdade (banco de dados)
7. **Segurança Centralizada**: Validações e autenticação em um único ponto
8. **Monitoramento**: Logs e métricas centralizados na API

## Diagrama de Arquitetura

```
┌─────────────────────────────────────────────────────────────┐
│                     CAMADA DE CLIENTES                      │
├─────────────────┬─────────────────┬─────────────────────────┤
│   Web Browser   │  Mobile Android │   Desktop App           │
│   (ASP.NET MVC) │    (Java)       │ (Electron/WPF/Blazor)   │
└────────┬────────┴────────┬────────┴──────────┬──────────────┘
         │                 │                   │
         │    HTTP/HTTPS   │   HTTP/HTTPS      │  HTTP/HTTPS
         │    (JSON)       │   (JSON)          │  (JSON)
         │                 │                   │
         └─────────────────┼───────────────────┘
                           │
                           ▼
         ┌─────────────────────────────────────┐
         │      API REST (ASP.NET Core)        │
         │  ┌──────────────────────────────┐   │
         │  │  Controllers                 │   │
         │  │  - AuthController            │   │
         │  │  - UsuariosController        │   │
         │  │  - ChamadosController        │   │
         │  │  - ComentariosController     │   │
         │  └──────────────────────────────┘   │
         │  ┌──────────────────────────────┐   │
         │  │  Services (Lógica Negócio)   │   │
         │  └──────────────────────────────┘   │
         │  ┌──────────────────────────────┐   │
         │  │  Data Access (EF Core)       │   │
         │  └──────────────────────────────┘   │
         └──────────────┬──────────────────────┘
                        │
                        │ Npgsql
                        │ (PostgreSQL Provider)
                        │
                        ▼
         ┌─────────────────────────────────────┐
         │   BANCO DE DADOS PostgreSQL         │
         │  ┌──────────────────────────────┐   │
         │  │  Tabelas:                    │   │
         │  │  - usuarios                  │   │
         │  │  - chamados                  │   │
         │  │  - comentarios               │   │
         │  │  - anexos                    │   │
         │  └──────────────────────────────┘   │
         └─────────────────────────────────────┘
```

## Próximos Passos de Implementação

1. Criar projeto da API REST em ASP.NET Core
2. Configurar Entity Framework Core com PostgreSQL
3. Implementar modelos de dados e DbContext
4. Criar migrations para estrutura do banco
5. Implementar controllers e endpoints da API
6. Configurar autenticação JWT
7. Implementar validações e tratamento de erros
8. Refatorar aplicação web para consumir API
9. Ajustar aplicação mobile para nova API
10. Desenvolver aplicação desktop (se necessário)
11. Implementar testes automatizados
12. Configurar ambiente de produção
13. Documentar API com Swagger
14. Criar guias de instalação e uso
