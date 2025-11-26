using VoucherApi.Models;

namespace VoucherApi.Services;

public class EmployeeDataService
{
    private readonly Dictionary<string, EmployeeBalance> _employeeBalances;
    private readonly Dictionary<string, List<Transaction>> _transactions;

    public EmployeeDataService()
    {
        // Initialize hardcoded employee data
        _employeeBalances = new Dictionary<string, EmployeeBalance>
        {
            {
                "E001",
                new EmployeeBalance
                {
                    EmployeeId = "E001",
                    EmployeeName = "John Smith",
                    MealVouchersBalance = 250.50m,
                    GiftVouchersBalance = 180.00m
                }
            },
            {
                "E002",
                new EmployeeBalance
                {
                    EmployeeId = "E002",
                    EmployeeName = "Sarah Johnson",
                    MealVouchersBalance = 420.75m,
                    GiftVouchersBalance = 350.00m
                }
            },
            {
                "E003",
                new EmployeeBalance
                {
                    EmployeeId = "E003",
                    EmployeeName = "Michael Chen",
                    MealVouchersBalance = 185.25m,
                    GiftVouchersBalance = 200.00m
                }
            },
            {
                "E004",
                new EmployeeBalance
                {
                    EmployeeId = "E004",
                    EmployeeName = "Emma Williams",
                    MealVouchersBalance = 315.00m,
                    GiftVouchersBalance = 425.50m
                }
            }
        };

        // Initialize hardcoded transactions
        _transactions = new Dictionary<string, List<Transaction>>
        {
            {
                "E001",
                new List<Transaction>
                {
                    new Transaction { Date = "2025-11-25", Type = "Meal Voucher", Amount = 15.50m, Description = "Lunch at Cafe Central" },
                    new Transaction { Date = "2025-11-24", Type = "Meal Voucher", Amount = 22.00m, Description = "Restaurant Le Gourmet" },
                    new Transaction { Date = "2025-11-23", Type = "Gift Voucher", Amount = 50.00m, Description = "Shopping at BookStore" },
                    new Transaction { Date = "2025-11-22", Type = "Meal Voucher", Amount = 18.75m, Description = "Lunch at Bistro" },
                    new Transaction { Date = "2025-11-21", Type = "Meal Voucher", Amount = 12.25m, Description = "Cafe Express" }
                }
            },
            {
                "E002",
                new List<Transaction>
                {
                    new Transaction { Date = "2025-11-25", Type = "Gift Voucher", Amount = 75.00m, Description = "Electronics Store" },
                    new Transaction { Date = "2025-11-24", Type = "Meal Voucher", Amount = 28.50m, Description = "Fine Dining Restaurant" },
                    new Transaction { Date = "2025-11-23", Type = "Meal Voucher", Amount = 16.25m, Description = "Quick Lunch" },
                    new Transaction { Date = "2025-11-22", Type = "Gift Voucher", Amount = 100.00m, Description = "Department Store" },
                    new Transaction { Date = "2025-11-21", Type = "Meal Voucher", Amount = 19.00m, Description = "Italian Restaurant" }
                }
            },
            {
                "E003",
                new List<Transaction>
                {
                    new Transaction { Date = "2025-11-25", Type = "Meal Voucher", Amount = 14.75m, Description = "Sandwich Shop" },
                    new Transaction { Date = "2025-11-24", Type = "Meal Voucher", Amount = 21.50m, Description = "Sushi Restaurant" },
                    new Transaction { Date = "2025-11-23", Type = "Gift Voucher", Amount = 45.00m, Description = "Sports Equipment" },
                    new Transaction { Date = "2025-11-22", Type = "Meal Voucher", Amount = 17.25m, Description = "Pizza Place" },
                    new Transaction { Date = "2025-11-21", Type = "Meal Voucher", Amount = 13.00m, Description = "Coffee & Snacks" }
                }
            },
            {
                "E004",
                new List<Transaction>
                {
                    new Transaction { Date = "2025-11-25", Type = "Gift Voucher", Amount = 120.00m, Description = "Fashion Boutique" },
                    new Transaction { Date = "2025-11-24", Type = "Meal Voucher", Amount = 25.75m, Description = "Steakhouse" },
                    new Transaction { Date = "2025-11-23", Type = "Meal Voucher", Amount = 19.50m, Description = "Asian Fusion" },
                    new Transaction { Date = "2025-11-22", Type = "Gift Voucher", Amount = 80.00m, Description = "Home Decor" },
                    new Transaction { Date = "2025-11-21", Type = "Meal Voucher", Amount = 16.00m, Description = "Brunch Cafe" }
                }
            }
        };
    }

    public EmployeeBalance? GetEmployeeBalance(string employeeId)
    {
        _employeeBalances.TryGetValue(employeeId, out var balance);
        return balance;
    }

    public List<Transaction> GetEmployeeTransactions(string employeeId)
    {
        _transactions.TryGetValue(employeeId, out var transactions);
        return transactions ?? new List<Transaction>();
    }
}
