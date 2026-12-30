namespace HRSystem;

public class LeaveCalculator
{
    public const int BaseAnnualLeaves = 24;   
    public const int BonusLeaves = 5;         
    public const int MaxConsecutiveDays = 10; 

    
    public int GetAnnualLeaves(int yearsOfService)
    {
        if (yearsOfService < 0)
            throw new ArgumentException("Years of service cannot be negative.");

        return yearsOfService > 2
            ? BaseAnnualLeaves + BonusLeaves
            : BaseAnnualLeaves;
    }

    
    public int RequestLeave(int requestedDays, int availableBalance)
    {
        
        if (requestedDays <= 0)
            throw new ArgumentException("Requested days must be positive.");

        if (requestedDays > MaxConsecutiveDays)
            throw new ArgumentException($"Cannot request more than {MaxConsecutiveDays} consecutive days.");

        if (requestedDays > availableBalance)
            throw new InvalidOperationException("Requested days exceed available balance.");

        return availableBalance - requestedDays;
    }
}