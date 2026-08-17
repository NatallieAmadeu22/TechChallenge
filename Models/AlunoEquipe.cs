using System.ComponentModel.DataAnnotations;

namespace TechChallenge.Models;

public class AlunoEquipe
{
    [Required(ErrorMessage = "O aluno é obrigatório")]
    [Display(Name = "Aluno")]
    public int AlunoId { get; set; }

    public Aluno? Aluno { get; set; }

    [Required(ErrorMessage = "A equipe é obrigatória")]
    [Display(Name = "Equipe")]
    public int EquipeId { get; set; }

    public Equipe? Equipe { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de Entrada")]
    public DateTime DataEntrada { get; set; } = DateTime.Now;
}