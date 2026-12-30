using System.Runtime.InteropServices;
using HRSystem;
using Xunit;

public class LeaveCalculatorTests
{
    private readonly LeaveCalculator _sut = new();

    //LC-01
    [Fact]
    public void GetAnnualLeaves_1Year_Return24()
    {
        int expectedLeaves = 24;
        int yearsOfService = 1;

        var result = _sut.GetAnnualLeaves(yearsOfService);

        Assert.Equal(expectedLeaves, result);
    }

    //LC-02
    [Fact]
    public void GetAnnualLeaves_Exactly2Years_Returns24()
    {
        int yearsOfService = 2;
        int expectedLeaves = 24;

        var result = _sut.GetAnnualLeaves(yearsOfService);
        Assert.Equal(expectedLeaves, result);
    }

    [Fact]
    public void GetAnnualLeaves_3Years_Returns29()
    {
        int yearsOfService = 3;
        int expectedLeaves = 29;

        var result = _sut.GetAnnualLeaves(yearsOfService);

        Assert.Equal(expectedLeaves, result);
    }

    //LC-03
    [Fact]
    public void RequestLeaves_10Days_Balance24_Return14()
    {
        int requestedLeaves = 10;
        int availableBalance = 24;
        
        var result = _sut.RequestLeave(requestedLeaves, availableBalance);

        Assert.Equal(14, result);
    }

    [Fact]
    public void RequestLeave_11Days_Throws_ArgumentException()
    {
        int requestedLeaves = 11;
        int availableBalance = 24;


        Assert.Throws<ArgumentException>(()=> _sut.RequestLeave(requestedLeaves, availableBalance));
    }

    //LC-04

    [Fact]
    public void RequestLeaves_10Days_Balance10_Return0()
    {
        int requestedLeaves = 10;
        int availableBalance = 10;

        var result = _sut.RequestLeave(requestedLeaves, availableBalance);

        Assert.Equal(0, result);
    }

    [Fact]
    public void RequestLeaves_5Days_Balance4_Throws_InvalidOperationException()
    {
        int requestedLeaves = 5;
        int availableBalance = 4;


        Assert.Throws<InvalidOperationException>(() => _sut.RequestLeave(requestedLeaves, availableBalance));
    }

    //LC-05

    [Fact]
    public void RequestLeaves_Minus3Days_Balance24_Throws_ArgumentException()
    {
        int requestedLeaves = -3;
        int availableBalance = 24;

        Assert.Throws<ArgumentException>(() => _sut.RequestLeave(requestedLeaves, availableBalance));
    }

}