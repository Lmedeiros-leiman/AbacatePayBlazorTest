namespace GatosPagosBlazor.Models.Entities;
using GatosPagosBlazor.Models.ValueObjects;

public record User(
    EntityId<User> Id,
    string Name,
    Email Email
)
{
    public string Name { get; init; } = !(string.IsNullOrWhiteSpace(Name) || Name.Length < 3) 
    ? Name 
    : throw new ArgumentOutOfRangeException(nameof(Name), "Usuário deve ter um nome válido de no minimo 3 digitos.");
}
