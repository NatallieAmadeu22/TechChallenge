using System.ComponentModel.DataAnnotations;

namespace TechChallenge.Models;
public class Equipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da equipe é obrigatório")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 50 caracteres")]
    [Display(Name = "Nome da Equipe")]
    public required string Nome { get; set; }

    [StringLength(200, ErrorMessage = "A descrição não pode exceder 200 caracteres")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de Criação")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    [Display(Name = "Ativa")]
    public bool Ativa { get; set; } = true;

    public ICollection<AlunoEquipe> AlunosEquipes { get; set; } = new List<AlunoEquipe>();
    public ICollection<Projeto> Projetos { get; set; } = new List<Projeto>();
}