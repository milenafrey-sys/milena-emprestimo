var sistema = new Sistema();

while (true)
{
    Console.Clear();
    Console.WriteLine("=== SISTEMA DE EMPRÉSTIMOS ===");
    Console.WriteLine("1 - Usuários");
    Console.WriteLine("2 - Equipamentos");
    Console.WriteLine("3 - Empréstimos");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    try
    {
        switch (Console.ReadLine())
        {
            case "1": MenuUsuarios(sistema); break;
            case "2": MenuEquipamentos(sistema); break;
            case "3": MenuEmprestimos(sistema); break;
            case "0": return;
            default: Aviso("Opção inválida."); break;
        }
    }
    catch (ValidationException ex) { Aviso(ex.Message); }
    catch (Exception ex) { Aviso($"Entrada inválida: {ex.Message}"); }
}

static void MenuUsuarios(Sistema s)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== USUÁRIOS ===");
        Console.WriteLine("1 Cadastrar | 2 Consultar | 3 Listar | 4 Alterar | 5 Excluir | 0 Voltar");
        Console.Write("Opção: ");
        var opcao = Console.ReadLine();
        if (opcao == "0") return;
        try
        {
            switch (opcao)
            {
                case "1":
                    var u = s.CadastrarUsuario(Ler("Nome"), Ler("E-mail"), Ler("Telefone"));
                    Aviso($"Usuário cadastrado com ID {u.Id}."); break;
                case "2":
                    var cu = s.BuscarUsuario(LerInt("ID"));
                    Aviso($"ID {cu.Id} | {cu.Nome} | {cu.Email} | {cu.Telefone}"); break;
                case "3":
                    if (s.Usuarios.Count == 0) Aviso("Nenhum usuário cadastrado.");
                    else foreach (var usuario in s.Usuarios) Console.WriteLine($"{usuario.Id}: {usuario.Nome} | {usuario.Email} | {usuario.Telefone}");
                    if (s.Usuarios.Count > 0) Pausa();
                    break;
                case "4":
                    var id = LerInt("ID");
                    var au = s.AlterarUsuario(id, Ler("Novo nome"), Ler("Novo e-mail"), Ler("Novo telefone"));
                    Aviso($"Usuário {au.Id} alterado."); break;
                case "5":
                    s.ExcluirUsuario(LerInt("ID")); Aviso("Usuário excluído."); break;
                default: Aviso("Opção inválida."); break;
            }
        }
        catch (ValidationException ex) { Aviso(ex.Message); }
        catch (Exception ex) { Aviso($"Entrada inválida: {ex.Message}"); }
    }
}

static void MenuEquipamentos(Sistema s)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== EQUIPAMENTOS ===");
        Console.WriteLine("1 Cadastrar | 2 Consultar | 3 Listar | 4 Alterar | 5 Excluir | 0 Voltar");
        Console.Write("Opção: ");
        var opcao = Console.ReadLine();
        if (opcao == "0") return;
        try
        {
            switch (opcao)
            {
                case "1":
                    var e = s.CadastrarEquipamento(Ler("Nome"), Ler("Descrição"));
                    Aviso($"Equipamento cadastrado com ID {e.Id}."); break;
                case "2":
                    var ce = s.BuscarEquipamento(LerInt("ID"));
                    Aviso($"ID {ce.Id} | {ce.Nome} | {ce.Descricao} | {(ce.Disponivel ? "Disponível" : "Indisponível")}"); break;
                case "3":
                    if (s.Equipamentos.Count == 0) Aviso("Nenhum equipamento cadastrado.");
                    else foreach (var equipamento in s.Equipamentos) Console.WriteLine($"{equipamento.Id}: {equipamento.Nome} | {equipamento.Descricao} | {(equipamento.Disponivel ? "Disponível" : "Indisponível")}");
                    if (s.Equipamentos.Count > 0) Pausa();
                    break;
                case "4":
                    var ae = s.AlterarEquipamento(LerInt("ID"), Ler("Novo nome"), Ler("Nova descrição"));
                    Aviso($"Equipamento {ae.Id} alterado."); break;
                case "5":
                    s.ExcluirEquipamento(LerInt("ID")); Aviso("Equipamento excluído."); break;
                default: Aviso("Opção inválida."); break;
            }
        }
        catch (ValidationException ex) { Aviso(ex.Message); }
        catch (Exception ex) { Aviso($"Entrada inválida: {ex.Message}"); }
    }
}

static void MenuEmprestimos(Sistema s)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== EMPRÉSTIMOS ===");
        Console.WriteLine("1 Registrar | 2 Devolver | 3 Ativos | 4 Finalizados | 0 Voltar");
        Console.Write("Opção: ");
        var opcao = Console.ReadLine();
        if (opcao == "0") return;
        try
        {
            switch (opcao)
            {
                case "1":
                    var usuarioId = LerInt("ID do usuário");
                    Console.WriteLine("Informe os IDs dos equipamentos separados por vírgula:");
                    var idsTexto = Ler("IDs");
                    var ids = idsTexto.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                      .Select(int.Parse).ToArray();
                    var emprestimo = s.RegistrarEmprestimo(usuarioId, ids);
                    Aviso($"Empréstimo {emprestimo.Id} registrado."); break;
                case "2":
                    s.RegistrarDevolucao(LerInt("ID do empréstimo")); Aviso("Devolução registrada."); break;
                case "3":
                    ListarEmprestimos(s.ConsultarEmprestimos(true)); break;
                case "4":
                    ListarEmprestimos(s.ConsultarEmprestimos(false)); break;
                default: Aviso("Opção inválida."); break;
            }
        }
        catch (ValidationException ex) { Aviso(ex.Message); }
        catch (FormatException) { Aviso("Informe IDs numéricos separados por vírgula."); }
        catch (Exception ex) { Aviso($"Entrada inválida: {ex.Message}"); }
    }
}

static void ListarEmprestimos(IReadOnlyList<Emprestimo> emprestimos)
{
    if (emprestimos.Count == 0) { Aviso("Nenhum empréstimo encontrado."); return; }
    foreach (var emprestimo in emprestimos)
    {
        var itens = string.Join(", ", emprestimo.Equipamentos.Select(i => $"#{i.Id} {i.Nome}"));
        Console.WriteLine($"#{emprestimo.Id} | Usuário #{emprestimo.UsuarioId} {emprestimo.Usuario?.Nome} | Retirada: {emprestimo.DataRetirada:dd/MM/yyyy HH:mm} | Devolução: {(emprestimo.DataDevolucao?.ToString("dd/MM/yyyy HH:mm") ?? "-")} | Itens: {itens}");
    }
    Pausa();
}

static string Ler(string campo)
{
    Console.Write($"{campo}: ");
    return Console.ReadLine() ?? string.Empty;
}

static int LerInt(string campo)
{
    if (!int.TryParse(Ler(campo), out var valor)) throw new ValidationException("Informe um número inteiro válido.");
    return valor;
}

static void Aviso(string mensagem)
{
    Console.WriteLine(mensagem);
    Pausa();
}

static void Pausa()
{
    Console.WriteLine("Pressione Enter para continuar...");
    Console.ReadLine();
}
