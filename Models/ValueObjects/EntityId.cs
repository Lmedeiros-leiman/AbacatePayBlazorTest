namespace GatosPagosBlazor.Models.ValueObjects;

/// <summary>
/// Base genérica para criar Strongly Typed IDs para entidades.
/// </summary>
/// <typeparam name="TEntity">O tipo da entidade que este ID representa</typeparam>
public readonly record struct EntityId<TEntity> where TEntity : class
{
    public Guid Value { get; init; }

    public EntityId()
    {
        Value = Guid.NewGuid();
    }

    public EntityId(Guid value)
    {
        Value = value;
    }

    // Conversão implícita para Guid
    public static implicit operator Guid(EntityId<TEntity> id) => id.Value;

    // Conversão explícita de Guid para EntityId
    public static explicit operator EntityId<TEntity>(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
