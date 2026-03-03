namespace GatosPagosBlazor.Models.ValueObjects;

public record Email
{
   public string Value { get; init; } = string.Empty;

   public Email(string input)
   {
         if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Email cannot be empty.");
   
         if (!input.Contains('@'))
            throw new ArgumentException("Email must contain '@' symbol.");
   
         Value = input;
   }

   public static implicit operator string(Email email) => email.Value;
}
