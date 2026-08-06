using Microsoft.AspNetCore.Identity;

namespace VisualNotes.API.Entities;

public class ApplicationUser : IdentityUser
{
    // Adicionamos a propriedade Name para salvar o nome completo do usuário
    public string? Name { get; set; } = string.Empty;
}
