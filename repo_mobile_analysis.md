# Análise do Repositório Mobile - Desenvolver-vers-o-mobile-do-c-digo-web-em-Android-Studio

## Informações Gerais
- **URL**: https://github.com/Graynoxx/Desenvolver-vers-o-mobile-do-c-digo-web-em-Android-Studio
- **Tecnologia**: Android (Java)
- **Tipo**: Aplicação Mobile Android

## Estrutura do Projeto
- **Activities**: LoginActivity, MainActivity, NovoChamadoActivity, DetalhesChamadoActivity
- **Adapters**: ChamadoAdapter, ComentarioAdapter
- **Models**: Chamado, Comentario, Usuario
- **API**: ApiClient, ApiService
- **Utils**: SessionManager

## Linguagem
- Java 100.0%

## Funcionalidades Implementadas
1. **Tela de Login**: Autenticação de usuários com SharedPreferences
2. **Lista de Chamados**: Visualização, filtros por status, busca
3. **Novo Chamado**: Criação de chamados com título, descrição, categoria e imagens
4. **Detalhes do Chamado**: Visualização completa e comentários

## Integração com API
**BASE_URL configurada**: `http://10.0.2.2:5000/api/`

**Observações**:
- URL configurada para emulador Android (10.0.2.2 = localhost do host)
- Porta 5000 (não corresponde à porta padrão do ASP.NET Core que é 5000-5001 ou 7000-7001)
- Usa Retrofit2 para comunicação HTTP
- Usa Gson para serialização JSON
- Implementa HttpLoggingInterceptor para debug

## Modelos de Dados Compatíveis
- **Chamado**: id, idUsuario, titulo, descricao, status, categoria, dataAbertura
- **Usuario**: id, nome, email, senha
- **Comentario**: id, idChamado, autor, texto, dataHora

## Bibliotecas Utilizadas
- AndroidX AppCompat
- Material Design Components
- RecyclerView e CardView
- Retrofit 2 (comunicação API)
- Gson (serialização JSON)
- Glide (carregamento de imagens)
- OkHttp3 (cliente HTTP)

## SDK
- Mínimo: Android 7.0 (API 24)
- Alvo: Android 14 (API 34)

## Próximos Passos
1. Ajustar BASE_URL para apontar para API centralizada
2. Garantir compatibilidade de modelos de dados
3. Implementar autenticação via API
4. Sincronizar com banco de dados PostgreSQL via API
