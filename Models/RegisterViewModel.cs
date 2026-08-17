using System.ComponentModel.DataAnnotations;

namespace TechChallenge;

public class RegisterViewModel
{
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    [Display(Name = "Nome Completo")]
    public required string Nome { get; set; }

    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido")]
    [Display(Name = "E-mail")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public required string Senha { get; set; }

    [Compare("Senha", ErrorMessage = "A confirmação de senha não corresponde à senha")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar Senha")]
    public required string ConfirmarSenha { get; set; }

    [Required(ErrorMessage = "O tipo de usuário é obrigatório")]
    [StringLength(50)]
    [Display(Name = "Tipo de Usuário")]
    public required string Role { get; set; } // Aluno ou Professor
}
