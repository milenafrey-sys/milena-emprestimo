# Sistema de Empréstimos

Aplicação de console em C# para gerenciamento de usuários, equipamentos e empréstimos. Os dados ficam armazenados em memória durante a execução.

## Executar

```powershell
dotnet run
```

## Funcionalidades

- Cadastro, consulta, alteração, listagem e exclusão segura de usuários.
- Cadastro, consulta, alteração, listagem e exclusão segura de equipamentos.
- Empréstimos com múltiplos equipamentos, controle de disponibilidade e impedimento de itens repetidos.
- Registro de devolução e consulta de empréstimos ativos/finalizados.
- Validação de e-mail único, campos obrigatórios e vínculos históricos.

## Estrutura

- `Domain.cs`: entidades do domínio.
- `Sistema.cs`: regras de negócio e armazenamento em memória.
- `Program.cs`: interface interativa no console.
