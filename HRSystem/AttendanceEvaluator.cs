namespace HRSystem;

public enum AttendanceStatus { OnTime, Late, HalfDay }
public enum MonthlyResult { NoPenalty, Warning }

public class AttendanceEvaluator
{
    private static readonly TimeSpan GraceEnd = new TimeSpan(9, 15, 0); 
    private static readonly TimeSpan LateEnd  = new TimeSpan(10, 0, 0); 

    
    public AttendanceStatus EvaluateArrival(TimeSpan arrivalTime)
    {
        if (arrivalTime < TimeSpan.Zero || arrivalTime >= TimeSpan.FromDays(1))
            throw new ArgumentException("Arrival time must be within the day.");

        if (arrivalTime <= GraceEnd) return AttendanceStatus.OnTime; 
        if (arrivalTime <= LateEnd)  return AttendanceStatus.Late;   
        return AttendanceStatus.HalfDay;                             
    }

    
    public MonthlyResult EvaluateMonth(int lateCount)
    {
        if (lateCount < 0)
            throw new ArgumentException("Late count cannot be negative.");
        return lateCount > 3 ? MonthlyResult.Warning : MonthlyResult.NoPenalty;
    }
}