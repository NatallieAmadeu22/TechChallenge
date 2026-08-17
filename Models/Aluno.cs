using System.ComponentModel.DataAnnotations;

namespace TechChallenge;

public class Aluno
{
    [Required(ErrorMessage = "O campo ID é obrigatório")]
    public int Id { get; set; } // Primary Key

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    [Display(Name = "Nome Completo")]
    public required string Nome { get; set; }

    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido")]
    [Display(Name = "E-mail")]
    public required string Email { get; set; }

    [Phone(ErrorMessage = "Formato de telefone inválido")]
    [StringLength(20, ErrorMessage = "O telefone não pode exceder 20 caracteres")]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de Nascimento")]
    public DateTime DataNascimento { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de Cadastro")]
    public DateTime DataCadastro { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; }
}