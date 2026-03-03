namespace GatosPagosBlazor.Models.Enums;

public enum PurchaseStatus
{
   // Estados Pendentes (< 10)
   PENDING = 0,
   
   // Estados Válidos (10-19)
   VALID = 10,
   
   // Estados Cancelados/Inválidos (20-29)
   CANCELED = 20,
   INVALID = 21,
   REFUNDED = 22
}
