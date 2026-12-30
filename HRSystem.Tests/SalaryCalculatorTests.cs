using HRSystem;
using Xunit;

public class SalaryCalculatorTests
{
    private readonly SalaryCalculator _sut = new();

    //SC-01
    [Fact]
    public void CalculateNetSalaryTests()
    {
        var baseSalary = 30000.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 0;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(30000, result);
    }

    //SC-02
    [Fact]
    public void CalculateNetSalary_With_10PercentTax()
    {
        var baseSalary = 60000;
        var overtimeHours = 10;
        var unpaidLeaves = 0;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(57375.00m, result);
    }

    //SC-03
    [Fact]
    public void CalculateNetSalary_With_20PercentTax()
    {
        var baseSalary = 120000.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 2;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(89600.00m, result);
    }

    //SC-04
    [Fact]
    public void CalculateNetSalary_Below_50K()
    {
        var baseSalary = 49999.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 0;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(49999, result);
    }

    //SC-05
    [Fact]
    public void CalculateNetSalary_50K()
    {
        var baseSalary = 50000.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 0;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(45000, result);
    }

    //SC-06
    [Fact]
    public void CalculateNetSalary_100K()
    {
        var baseSalary = 100000.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 0;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(90000, result);
    }

    //SC-07
    [Fact]
    public void CalculateNetSalary_100001()
    {
        var baseSalary = 100001.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 0;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(80000.80m, result);
    }

    //SC-08
    [Fact]
    public void CalculateNetSalary_51K()
    {
        var baseSalary = 51000.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 1;

        var result = _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves);
        Assert.Equal(49300.00m, result);
    }

    //SC-09
    [Fact]
    public void CalculateNetSalary_LessThanZero()
    {
        var baseSalary = -1.00m;
        var overtimeHours = 0;
        var unpaidLeaves = 0;

        Assert.Throws<ArgumentException>(() => _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves));
    }

    //SC-10
    [Fact]
    public void CalculateNetSalary_With_NegativeOT()
    {
        var baseSalary = 0.00m;
        var overtimeHours = -1;
        var unpaidLeaves = 0;

        Assert.Throws<ArgumentException>(() => _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves));
    }

    //SC-11
    [Fact]
    public void CalculateNetSalary_With_NegativeLeaves()
    {
        var baseSalary = 0.00m;
        var overtimeHours = 0;
        var unpaidLeaves = -1;

        Assert.Throws<ArgumentException>(() => _sut.CalculateNetSalary(baseSalary, overtimeHours, unpaidLeaves));
    }
}