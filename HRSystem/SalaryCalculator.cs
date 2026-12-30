namespace HRSystem;

public class SalaryCalculator
{
    public decimal CalculateNetSalary(decimal baseSalary, int overtimeHours, int unpaidLeaveDays)
    {
        if (baseSalary < 0)
            throw new ArgumentException("Base salary cannot be negative.");

        if (overtimeHours < 0)
            throw new ArgumentException("Overtime hours cannot be negative.");

        if (unpaidLeaveDays < 0)
            throw new ArgumentException("Unpaid leave days cannot be negative.");

        var hourlyRate = baseSalary / 30m / 8m;

        var overtimePay = overtimeHours * hourlyRate * 1.5m;

        var gross = baseSalary + overtimePay;

        var deduction = unpaidLeaveDays * (baseSalary / 30m);

        var taxable = gross - deduction;

        var tax = CalculateTax(taxable);

        return Math.Round(taxable - tax, 2);
    }

    private decimal CalculateTax(decimal taxable)
    {
        if (taxable < 50_000m) return 0m;
        if (taxable <= 100_000m) return taxable * 0.10m;
        return taxable * 0.20m;
    }
}