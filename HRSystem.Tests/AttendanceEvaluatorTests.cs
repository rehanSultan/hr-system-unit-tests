using HRSystem;
using Xunit;

public class AttendanceEvaluatorTests
{
    private static readonly AttendanceEvaluator attendanceStatus = new();

    //AE-01
    
    [Fact]
    public void EvaluateAttendance_OnTime_ReturnsOnTime()
    {
        TimeSpan time = new(8, 5, 5);
        AttendanceStatus expectedStatus = AttendanceStatus.OnTime;

        var result = attendanceStatus.EvaluateArrival(time);
        Assert.Equal(expectedStatus, result);
    }

    //AE-02
    [Fact]
    public void EvaluateAttendance_ExactlyOnTime()
    {
        TimeSpan time = new(9, 0, 0);
        AttendanceStatus expectedStatus = AttendanceStatus.OnTime;

        var result = attendanceStatus.EvaluateArrival(time);
        Assert.Equal(expectedStatus, result);
    }

    //AE-03
    [Fact]
    public void EvaluateAttendance_BoundaryLevel_OnTime()
    {
        TimeSpan time = new(9,15,0);
        AttendanceStatus expectedStatus = AttendanceStatus.OnTime;

        var result = attendanceStatus.EvaluateArrival(time);
        Assert.Equal(expectedStatus, result);
    }

    //AE-04
    [Fact]
    public void EvaluateAttendance_BoundaryLevel_Late()
    {
        TimeSpan time = new(9,16,0);
        AttendanceStatus expectedStatus = AttendanceStatus.Late;

        var result = attendanceStatus.EvaluateArrival(time);
        Assert.Equal(expectedStatus, result);
    }

    //AE-05
    [Fact]
    public void EvaluateAttendance_LastMinuteLate()
    {
        TimeSpan time = new(10, 0, 0);
        AttendanceStatus expectedStatus = AttendanceStatus.Late;

        var result = attendanceStatus.EvaluateArrival(time);
        Assert.Equal(expectedStatus, result);
    }

    //AE-06
    [Fact]
    public void EvaluateAttendance_HalfDay_FirstMinute_BoundaryLevel()
    {
        TimeSpan time = new(10, 1, 0);
        AttendanceStatus expectedStatus = AttendanceStatus.HalfDay;

        var result = attendanceStatus.EvaluateArrival(time);
        Assert.Equal(expectedStatus, result);
    }

    //AE-07
    [Fact]
    public void EvaluateAttendance_HalfDay()
    {
        TimeSpan time = new(13, 30, 0);
        AttendanceStatus expectedStatus = AttendanceStatus.HalfDay;

        var result = attendanceStatus.EvaluateArrival(time);
        Assert.Equal(expectedStatus, result);
    }

    //AE-08
    [Fact]
    public void EvaluateMonth_LateCount0()
    {
        var lateCount = 0;
        var expectedResult = attendanceStatus.EvaluateMonth(lateCount);

        var result = MonthlyResult.NoPenalty;
        Assert.Equal(expectedResult, result);
    }

    //AE-09
    [Fact]
    public void EvaluateMonth_LateCount3()
    {
        var lateCount = 3;
        var expectedResult = attendanceStatus.EvaluateMonth(lateCount);

        var result = MonthlyResult.NoPenalty;
        Assert.Equal(expectedResult, result);
    }

    //AE-10
    [Fact]
    public void EvaluateMonth_LateCount4()
    {
        var lateCount = 4;
        var expectedResult = attendanceStatus.EvaluateMonth(lateCount);

        var result = MonthlyResult.Warning;
        Assert.Equal(expectedResult, result);
    }

    //AE-11
    [Fact]
    public void EvaluateMonth_LateCount10()
    {
        var lateCount = 10;
        var expectedResult = attendanceStatus.EvaluateMonth(lateCount);

        var result = MonthlyResult.Warning;
        Assert.Equal(expectedResult, result);
    }
}