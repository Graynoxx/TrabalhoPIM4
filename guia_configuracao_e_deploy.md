> Este é um guia completo para configurar e implantar a solução integrada do Sistema de Chamados, que inclui uma API REST centralizada, uma aplicação web e uma aplicação mobile. Siga os passos atentamente para garantir o funcionamento correto do sistema.

## Tabela de Conteúdos

1.  [Pré-requisitos](#pré-requisitos)
2.  [Configuração do Banco de Dados (PostgreSQL)](#configuração-do-banco-de-dados-postgresql)
3.  [Configuração e Execução da API REST](#configuração-e-execução-da-api-rest)
4.  [Configuração e Execução da Aplicação Web](#configuração-e-execução-da-aplicação-web)
5.  [Configuração e Execução da Aplicação Mobile (Android)](#configuração-e-execução-da-aplicação-mobile-android)
6.  [Deploy em Produção](#deploy-em-produção)

---

## Pré-requisitos

Antes de começar, garanta que você tenha os seguintes softwares instalados em seu ambiente de desenvolvimento:

| Software | Versão Mínima | Link para Download |
| :--- | :--- | :--- |
| **.NET SDK** | 8.0 | [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) |
| **PostgreSQL** | 13 | [postgresql.org/download](https://www.postgresql.org/download/) |
| **pgAdmin** | 4 ou superior | [pgadmin.org/download](https://www.pgadmin.org/download/) |
| **Android Studio** | Giraffe | [developer.android.com/studio](https://developer.android.com/studio) |
| **Git** | 2.x | [git-scm.com/downloads](https://git-scm.com/downloads) |

---

## Configuração do Banco de Dados (PostgreSQL)

O sistema utiliza um banco de dados PostgreSQL centralizado. Siga os passos abaixo para configurá-lo.

### 1. Criar o Banco de Dados

1.  Abra o **pgAdmin** e conecte-se ao seu servidor PostgreSQL.
2.  Clique com o botão direito em **Databases** e selecione **Create > Database**.
3.  No campo **Database**, digite `db_chamados_novo`.
4.  Clique em **Save**.

### 2. Executar o Script SQL

1.  Abra o banco de dados `db_chamados_novo` no pgAdmin.
2.  Abra a **Query Tool** (Ferramenta de Consulta).
3.  Copie o conteúdo do arquivo `create_database.sql` (localizado na raiz do projeto da API) e cole na Query Tool.
4.  **Importante**: Antes de executar, você precisa gerar um hash para a senha do usuário administrador. Substitua o valor de `$2a$11$YourHashedPasswordHere` pelo hash gerado. Você pode usar uma ferramenta online ou o próprio código da API para gerar o hash da senha `123456`.
5.  Execute o script (pressione F5). As tabelas e os dados iniciais serão criados.

---

## Configuração e Execução da API REST

A API REST é o coração do sistema, conectando todos os clientes ao banco de dados.

1.  **Extraia o arquivo** `TrabalhoPim4API.zip`.
2.  **Abra o projeto** em seu editor de código preferido (Visual Studio, VS Code, etc.).
3.  **Verifique a Connection String**: Abra o arquivo `appsettings.json` e confirme se a `DefaultConnection` está configurada corretamente com os dados do seu banco PostgreSQL (usuário, senha, porta, etc.).

    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Host=localhost;Port=5432;Database=db_chamados_novo;Username=postgres;Password=sua_senha;"
    }
    ```

4.  **Restaure as dependências**: Abra um terminal na raiz do projeto e execute:

    ```bash
    dotnet restore
    ```

5.  **Execute a API**: Pressione F5 no Visual Studio ou execute o seguinte comando no terminal:

    ```bash
    dotnet run
    ```

6.  A API estará em execução, geralmente em `https://localhost:7268` ou `http://localhost:5268`. A documentação Swagger estará disponível na raiz (`/`) para testar os endpoints.

---

## Configuração e Execução da Aplicação Web

A aplicação web foi adaptada para consumir a API REST.

1.  **Extraia o arquivo** `TrabalhoPim4Web_API.zip`.
2.  **Abra o projeto** no Visual Studio ou editor de sua preferência.
3.  **Configure a URL da API**: No arquivo `appsettings.json` do projeto web, ajuste a chave `ApiBaseUrl` para a URL onde sua API está rodando.

    ```json
    "ApiBaseUrl": "https://localhost:7268/api"
    ```

4.  **Execute a aplicação web**: Pressione F5 no Visual Studio ou use o comando `dotnet run`.
5.  A aplicação web abrirá no seu navegador. Agora, todas as operações (login, listagem de chamados, etc.) serão feitas através de chamadas à API central.

---

## Configuração e Execução da Aplicação Mobile (Android)

O aplicativo Android também se conecta à API central.

1.  **Extraia o arquivo** `mobile-app_API.zip`.
2.  **Abra o projeto** no Android Studio.
3.  **Aguarde a sincronização do Gradle**.
4.  **Configure a URL da API**: Abra o arquivo `ApiClient.java` (localizado em `app/src/main/java/com/trabalhopim4/mobile/api/`).
5.  Altere a constante `BASE_URL` para o endereço da sua API. **Atenção**:
    *   Se estiver usando um **emulador Android**, o `localhost` do seu computador é acessado pelo IP `10.0.2.2`.
    *   Se estiver usando um **dispositivo físico**, substitua pelo IP da sua máquina na rede local (ex: `http://192.168.1.100:5268/api/`).

    ```java
    // Exemplo para emulador
    private static final String BASE_URL = "http://10.0.2.2:5268/api/";
    ```

6.  **Execute o aplicativo**: Conecte um dispositivo ou inicie um emulador e clique em **Run** (▶️) no Android Studio.

---

## Deploy em Produção

Para implantar a solução em um ambiente de produção, siga estas diretrizes:

### 1. API REST

-   **Publicação**: Publique a API usando o comando `dotnet publish -c Release`.
-   **Hospedagem**: Hospede os arquivos publicados em um servidor web (IIS, Kestrel com Nginx/Apache, Azure App Service, etc.).
-   **Banco de Dados**: Utilize um servidor de banco de dados PostgreSQL robusto (ex: Amazon RDS, Azure Database for PostgreSQL).
-   **Segurança**: Configure HTTPS com um certificado SSL válido. Não use a chave secreta JWT de desenvolvimento.

### 2. Aplicação Web

-   **Publicação**: Publique a aplicação web da mesma forma que a API.
-   **Hospedagem**: Hospede em um servidor web, garantindo que a URL da API em `appsettings.Production.json` aponte para o endereço de produção da API.

### 3. Aplicação Mobile

-   **Geração do APK/AAB**: Gere um APK ou Android App Bundle assinado para produção.
-   **Distribuição**: Publique na Google Play Store ou distribua internamente na empresa.
-   **URL da API**: Certifique-se de que a `BASE_URL` no `ApiClient.java` aponte para o domínio público da sua API de produção.
