# Backed-FEMEE[Documentação da API - femee-arena-hub Backend.md](https://github.com/user-attachments/files/25274632/Documentacao.da.API.-.femee-arena-hub.Backend.md)
# Documentação da API - femee-arena-hub Backend

Este documento descreve as rotas da API RESTful que devem ser implementadas no backend do projeto `femee-arena-hub` para suportar as funcionalidades do frontend. As rotas são organizadas por domínio e incluem detalhes sobre métodos HTTP, endpoints, exemplos de requisição e resposta.

## Base URL

A URL base para todas as requisições da API deve ser configurável, por exemplo:

`VITE_API_URL = http://localhost:5000/api`

## Autenticação

Todas as rotas que requerem autenticação devem esperar um token JWT no cabeçalho `Authorization` no formato `Bearer <token>`.

### 1. Autenticação e Usuários

| Rota HTTP | Método | Descrição | Corpo da Requisição (Exemplo) | Resposta (Exemplo) |
| :-------- | :----- | :-------- | :----------------------------- | :----------------- |
| `/auth/login` | `POST` | Autentica um usuário e retorna um token de acesso. | `{"email": "user@example.com", "password": "senha123"}` | `{"token": "jwt_token_aqui", "user": {"id": 1, "name": "Nome Usuário", "email": "user@example.com", "tipoUsuario": "ADMIN"}}` |
| `/auth/register` | `POST` | Registra um novo usuário. | `{"name": "Novo Usuário", "email": "newuser@example.com", "password": "senhaSegura", "tipoUsuario": "USER"}` | `{"message": "Usuário registrado com sucesso"}` |
| `/users/{id}` | `GET` | Obtém os detalhes de um usuário específico. | N/A | `{"id": 1, "name": "Nome Usuário", "email": "user@example.com", "tipoUsuario": "ADMIN"}` |
| `/users/{id}` | `PUT` | Atualiza os detalhes de um usuário. | `{"name": "Nome Atualizado", "email": "user@example.com"}` | `{"message": "Usuário atualizado com sucesso"}` |

### 2. Campeonatos

| Rota HTTP | Método | Descrição | Corpo da Requisição (Exemplo) | Resposta (Exemplo) |
| :-------- | :----- | :-------- | :----------------------------- | :----------------- |
| `/campeonatos` | `GET` | Lista todos os campeonatos. | N/A | `[{"id": 1, "name": "Campeonato A", "status": "ATIVO"}]` |
| `/campeonatos/{id}` | `GET` | Obtém um campeonato por ID. | N/A | `{"id": 1, "name": "Campeonato A", "status": "ATIVO"}` |
| `/campeonatos/status/{status}` | `GET` | Lista campeonatos por status (ex: ATIVO, FINALIZADO). | N/A | `[{"id": 2, "name": "Campeonato B", "status": "FINALIZADO"}]` |
| `/campeonatos/ativos` | `GET` | Lista campeonatos ativos (em andamento ou agendados). | N/A | `[{"id": 1, "name": "Campeonato A", "status": "ATIVO"}]` |
| `/campeonatos` | `POST` | Cria um novo campeonato. | `{"name": "Novo Campeonato", "startDate": "2026-03-01", "endDate": "2026-03-31"}` | `{"message": "Campeonato criado com sucesso"}` |
| `/campeonatos/{id}` | `PUT` | Atualiza um campeonato existente. | `{"name": "Campeonato Atualizado", "status": "FINALIZADO"}` | `{"message": "Campeonato atualizado com sucesso"}` |
| `/campeonatos/{id}` | `DELETE` | Exclui um campeonato. | N/A | `{"message": "Campeonato excluído com sucesso"}` |

### 3. Times

| Rota HTTP | Método | Descrição | Corpo da Requisição (Exemplo) | Resposta (Exemplo) |
| :-------- | :----- | :-------- | :----------------------------- | :----------------- |
| `/times` | `GET` | Lista todos os times (com paginação opcional). | N/A | `[{"id": 1, "name": "Time Alpha", "slug": "time-alpha"}]` |
| `/times/paged` | `GET` | Lista times com paginação. | `?page=1&pageSize=10` | `{"data": [{"id": 1, "name": "Time Alpha"}], "total": 100}` |
| `/times/{id}` | `GET` | Obtém um time por ID. | N/A | `{"id": 1, "name": "Time Alpha", "slug": "time-alpha"}` |
| `/times/slug/{slug}` | `GET` | Obtém um time por slug. | N/A | `{"id": 1, "name": "Time Alpha", "slug": "time-alpha"}` |
| `/times` | `POST` | Cria um novo time. | `{"name": "Novo Time", "coachId": 5}` | `{"message": "Time criado com sucesso"}` |
| `/times/{id}` | `PUT` | Atualiza um time existente. | `{"name": "Time Beta"}` | `{"message": "Time atualizado com sucesso"}` |
| `/times/{id}` | `DELETE` | Exclui um time. | N/A | `{"message": "Time excluído com sucesso"}` |

### 4. Notícias

| Rota HTTP | Método | Descrição | Corpo da Requisição (Exemplo) | Resposta (Exemplo) |
| :-------- | :----- | :-------- | :----------------------------- | :----------------- |
| `/noticias` | `GET` | Lista todas as notícias paginadas. | `?page=1&pageSize=10` | `{"data": [{"id": 1, "title": "Notícia 1"}], "total": 50}` |
| `/noticias/{id}` | `GET` | Obtém uma notícia por ID. | N/A | `{"id": 1, "title": "Notícia 1", "content": "Conteúdo da notícia"}` |
| `/noticias/slug/{slug}` | `GET` | Obtém uma notícia por slug. | N/A | `{"id": 1, "title": "Notícia 1", "content": "Conteúdo da notícia"}` |
| `/noticias` | `POST` | Cria uma nova notícia. | `{"title": "Nova Notícia", "content": "Conteúdo da nova notícia"}` | `{"message": "Notícia criada com sucesso"}` |
| `/noticias/{id}` | `PUT` | Atualiza uma notícia existente. | `{"title": "Notícia Atualizada"}` | `{"message": "Notícia atualizada com sucesso"}` |
| `/noticias/{id}` | `DELETE` | Exclui uma notícia. | N/A | `{"message": "Notícia excluída com sucesso"}` |

### 5. Inscrições

| Rota HTTP | Método | Descrição | Corpo da Requisição (Exemplo) | Resposta (Exemplo) |
| :-------- | :----- | :-------- | :----------------------------- | :----------------- |
| `/inscricoes-campeonato` | `POST` | Cria uma nova inscrição em um campeonato. | `{"campeonatoId": 1, "teamId": 5, "userId": 10}` | `{"message": "Inscrição criada com sucesso"}` |
| `/inscricoes-campeonato/{id}` | `GET` | Obtém uma inscrição por ID. | N/A | `{"id": 1, "campeonatoId": 1, "teamId": 5}` |
| `/inscricoes-campeonato/{campeonatoId}` | `GET` | Lista inscrições de um campeonato. | N/A | `[{"id": 1, "teamId": 5, "userId": 10}]` |
| `/inscricoes-time/{timeId}` | `GET` | Lista inscrições de um time. | N/A | `[{"id": 2, "campeonatoId": 2, "userId": 12}]` |
| `/inscricoes/{id}` | `PUT` | Atualiza uma inscrição existente. | `{"status": "APROVADA"}` | `{"message": "Inscrição atualizada com sucesso"}` |
| `/inscricoes/{id}` | `DELETE` | Exclui uma inscrição. | N/A | `{"message": "Inscrição excluída com sucesso"}` |

### 6. Ranking

| Rota HTTP | Método | Descrição | Corpo da Requisição (Exemplo) | Resposta (Exemplo) |
| :-------- | :----- | :-------- | :----------------------------- | :----------------- |
| `/ranking` | `GET` | Obtém o ranking geral. | N/A | `[{"teamName": "Time X", "score": 1500}]` |
| `/ranking/campeonato/{campeonatoId}` | `GET` | Obtém o ranking de um campeonato específico. | N/A | `[{"teamName": "Time Y", "score": 300}]` |

## Considerações de Implementação

*   **Validação de Dados:** Implemente validação robusta para todos os dados de entrada, tanto no corpo da requisição quanto nos parâmetros de URL.
*   **Tratamento de Erros:** Forneça mensagens de erro claras e códigos de status HTTP apropriados para diferentes cenários (ex: 400 Bad Request, 401 Unauthorized, 403 Forbidden, 404 Not Found, 500 Internal Server Error).
*   **Segurança:** Garanta que todas as rotas autenticadas verifiquem o token JWT e que as permissões de usuário sejam aplicadas corretamente (ex: apenas administradores podem criar/atualizar/excluir campeonatos).
*   **Paginação:** Para rotas que retornam listas grandes (ex: `/times`, `/noticias`), implemente paginação para otimizar o desempenho e a experiência do usuário.
*   **Logging:** Registre requisições, erros e eventos importantes para facilitar a depuração e monitoramento.

---

Documentação gerada por Manus AI.
