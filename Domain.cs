using System.ComponentModel.DataAnnotations;

public abstract class Cadastro
{
    public int Id { get; set; }
}

public sealed class Usuario : Cadastro
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
}

public sealed class Equipamento : Cadastro
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Disponivel { get; set; } = true;
}

public sealed class Emprestimo
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public List<Equipamento> Equipamentos { get; } = [];
    public DateTime DataRetirada { get; set; }
    public DateTime? DataDevolucao { get; set; }
    public bool Ativo => DataDevolucao is null;
}

public sealed class ValidationException(string message) : Exception(message);
