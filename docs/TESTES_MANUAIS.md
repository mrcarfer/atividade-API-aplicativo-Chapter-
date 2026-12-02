# Testes manuais registrados — Chapter API

Os testes abaixo foram executados localmente no Swagger durante o desenvolvimento do projeto.

| Recurso | Método / rota | Resultado observado |
|---|---|---|
| Listar livros | `GET /api/livros` | `200 OK`, retornou os registros de exemplo |
| Consultar livro | `GET /api/livros/3` | `200 OK`, retornou o livro criado para teste |
| Login | `POST /api/auth/login` | `200 OK`, emitiu token JWT |
| Cadastrar livro | `POST /api/livros` | `201 Created`, retornou o novo livro com ID `3` |
| Atualizar livro | `PUT /api/livros/3` | `204 No Content` |
| Atualizar parcialmente | `PATCH /api/livros/3` | `204 No Content` |
| Excluir livro | `DELETE /api/livros/3` | `204 No Content` |
| Confirmar exclusão | `GET /api/livros/3` | `404 Not Found`, registro não encontrado |

## Limite desta evidência

Esta tabela registra testes manuais observados no Swagger. Ela não representa uma suíte automatizada de testes unitários ou de integração. Para repetir os testes, siga os exemplos da seção Swagger do `README.md`.
