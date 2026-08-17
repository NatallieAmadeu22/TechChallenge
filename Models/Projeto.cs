using System.ComponentModel.DataAnnotations;

namespace TechChallenge.Models;

public class Projeto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do projeto é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    [Display(Name = "Nome do Projeto")]
    public required string Nome { get; set; }

    [StringLength(500, ErrorMessage = "A descrição não pode exceder 500 caracteres")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Início")]
    public DateTime DataInicio { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de Fim")]
    public DateTime? DataFim { get; set; }

    [Range(0, 1000, ErrorMessage = "A pontuação deve estar entre 0 e 1000")]
    [Display(Name = "Pontuação")]
    public int Pontuacao { get; set; }

    [Required(ErrorMessage = "O professor é obrigatório")]
    [Display(Name = "Professor")]
    public int ProfessorId { get; set; }

    [Required(ErrorMessage = "A categoria é obrigatória")]
    [Display(Name = "Categoria")]
    public int CategoriaId { get; set; }

    [Display(Name = "Equipe")]
    public int EquipeId { get; set; }

    public Professor? Professor { get; set; }
    public Categoria? Categoria { get; set; }
    public Equipe? Equipe { get; set; }
}