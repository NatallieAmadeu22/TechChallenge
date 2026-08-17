using System.ComponentModel.DataAnnotations;
using TechChallenge.Models;

namespace TechChallenge;

public class Professor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    [Display(Name = "Nome Completo")]
    public required string Nome { get; set; }

    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido")]
    [Display(Name = "E-mail")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "A especialidade é obrigatória")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "A especialidade deve ter entre 3 e 50 caracteres")]
    [Display(Name = "Especialidade")]
    public required string Especialidade { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de Contratação")]
    public DateTime DataContratacao { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    public ICollection<Projeto>? Projetos { get; set; } = new List<Projeto>();
}