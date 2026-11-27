using System.Text.RegularExpressions;

public sealed class Sistema
{
    private readonly List<Usuario> usuarios = [];
    private readonly List<Equipamento> equipamentos = [];
    private readonly List<Emprestimo> emprestimos = [];

    public IReadOnlyList<Usuario> Usuarios => usuarios;
    public IReadOnlyList<Equipamento> Equipamentos => equipamentos;
    public IReadOnlyList<Emprestimo> Emprestimos => emprestimos;

    public Usuario CadastrarUsuario(string nome, string email, string telefone)
    {
        nome = nome.Trim(); email = email.Trim(); telefone = telefone.Trim();
        if (nome.Length < 3) throw new ValidationException("Nome inválido: informe pelo menos 3 caracteres.");
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new ValidationException("E-mail inválido.");
        if (usuarios.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase))) throw new ValidationException("E-mail já cadastrado.");
        if (telefone.Length < 8) throw new ValidationException("Telefone inválido: informe pelo menos 8 caracteres.");

        var usuario = new Usuario { Id = ProximoId(usuarios.Select(u => u.Id)), Nome = nome, Email = email, Telefone = telefone };
        usuarios.Add(usuario);
        return usuario;
    }

    public Usuario AlterarUsuario(int id, string nome, string email, string telefone)
    {
        var usuario = BuscarUsuario(id);
        nome = nome.Trim(); email = email.Trim(); telefone = telefone.Trim();
        if (nome.Length < 3) throw new ValidationException("Nome inválido: informe pelo menos 3 caracteres.");
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new ValidationException("E-mail inválido.");
        if (usuarios.Any(u => u.Id != id && u.Email.Equals(email, StringComparison.OrdinalIgnoreCase))) throw new ValidationException("E-mail já cadastrado.");
        if (telefone.Length < 8) throw new ValidationException("Telefone inválido: informe pelo menos 8 caracteres.");

        usuario.Nome = nome; usuario.Email = email; usuario.Telefone = telefone;
        return usuario;
    }

    public Usuario BuscarUsuario(int id) => usuarios.FirstOrDefault(u => u.Id == id) ?? throw new ValidationException("Usuário não encontrado.");

    public void ExcluirUsuario(int id)
    {
        var usuario = BuscarUsuario(id);
        if (emprestimos.Any(e => e.UsuarioId == id)) throw new ValidationException("Usuário possui vínculo com empréstimos e não pode ser excluído.");
        usuarios.Remove(usuario);
    }

    public Equipamento CadastrarEquipamento(string nome, string descricao)
    {
        nome = nome.Trim(); descricao = descricao.Trim();
        if (nome.Length < 2) throw new ValidationException("Nome do equipamento inválido.");
        if (equipamentos.Any(e => e.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))) throw new ValidationException("Já existe equipamento com esse nome.");
        var equipamento = new Equipamento { Id = ProximoId(equipamentos.Select(e => e.Id)), Nome = nome, Descricao = descricao };
        equipamentos.Add(equipamento);
        return equipamento;
    }

    public Equipamento AlterarEquipamento(int id, string nome, string descricao)
    {
        var equipamento = BuscarEquipamento(id);
        nome = nome.Trim(); descricao = descricao.Trim();
        if (nome.Length < 2) throw new ValidationException("Nome do equipamento inválido.");
        if (equipamentos.Any(e => e.Id != id && e.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))) throw new ValidationException("Já existe equipamento com esse nome.");
        equipamento.Nome = nome; equipamento.Descricao = descricao;
        return equipamento;
    }

    public Equipamento BuscarEquipamento(int id) => equipamentos.FirstOrDefault(e => e.Id == id) ?? throw new ValidationException("Equipamento não encontrado.");

    public void ExcluirEquipamento(int id)
    {
        var equipamento = BuscarEquipamento(id);
        if (emprestimos.Any(e => e.Equipamentos.Any(i => i.Id == id))) throw new ValidationException("Equipamento possui vínculo com empréstimos e não pode ser excluído.");
        equipamentos.Remove(equipamento);
    }

    public Emprestimo RegistrarEmprestimo(int usuarioId, IEnumerable<int> equipamentoIds, DateTime? dataRetirada = null)
    {
        var usuario = BuscarUsuario(usuarioId);
        var ids = equipamentoIds.ToList();
        if (ids.Count == 0) throw new ValidationException("Informe pelo menos um equipamento.");
        if (ids.Distinct().Count() != ids.Count) throw new ValidationException("Não é permitido repetir equipamentos no mesmo empréstimo.");

        var itens = new List<Equipamento>();
        foreach (var id in ids)
        {
            var item = BuscarEquipamento(id);
            if (!item.Disponivel) throw new ValidationException($"O equipamento '{item.Nome}' está indisponível.");
            itens.Add(item);
        }

        var emprestimo = new Emprestimo
        {
            Id = ProximoId(emprestimos.Select(e => e.Id)),
            UsuarioId = usuario.Id,
            Usuario = usuario,
            DataRetirada = dataRetirada ?? DateTime.Now
        };
        foreach (var item in itens)
        {
            emprestimo.Equipamentos.Add(item);
            item.Disponivel = false;
        }
        emprestimos.Add(emprestimo);
        return emprestimo;
    }

    public Emprestimo RegistrarDevolucao(int emprestimoId, DateTime? dataDevolucao = null)
    {
        var emprestimo = emprestimos.FirstOrDefault(e => e.Id == emprestimoId) ?? throw new ValidationException("Empréstimo não encontrado.");
        if (!emprestimo.Ativo) throw new ValidationException("Este empréstimo já foi devolvido.");
        var devolucao = dataDevolucao ?? DateTime.Now;
        if (devolucao < emprestimo.DataRetirada) throw new ValidationException("A devolução não pode ocorrer antes da retirada.");
        emprestimo.DataDevolucao = devolucao;
        foreach (var item in emprestimo.Equipamentos) item.Disponivel = true;
        return emprestimo;
    }

    public IReadOnlyList<Emprestimo> ConsultarEmprestimos(bool apenasAtivos)
        => emprestimos.Where(e => apenasAtivos ? e.Ativo : !e.Ativo).ToList();

    private static int ProximoId(IEnumerable<int> ids)
        => ids.Any() ? ids.Max() + 1 : 1;
}
