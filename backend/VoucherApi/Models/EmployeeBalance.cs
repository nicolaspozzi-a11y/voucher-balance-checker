namespace VoucherApi.Models;

public class EmployeeBalance
{
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public decimal MealVouchersBalance { get; set; }
    public decimal GiftVouchersBalance { get; set; }
}
