# HR System — Unit Testing Suite (C# / xUnit)

A complete unit test suite for a dummy HR Management System's business logic, built to practice white-box testing, boundary value analysis, and exception handling.

## Modules Covered (30+ Tests)

| Module | Rules Covered | Key Logic |
| :--- | :--- | :--- |
| **LeaveCalculator** | LC-01 to LC-05 | 24 base leaves, +5 bonus after 2 years, max 10 consecutive days, balance checks |
| **SalaryCalculator** | SC-01 to SC-06 | Overtime 1.5x (base/30/8), unpaid leave deduction, flat tax slabs (0% / 10% / 20%) |
| **AttendanceEvaluator** | AE-01 to AE-05 | 9:00 AM start, 15-min grace, Late till 10:00, HalfDay after, monthly warning after 3 lates |

## Testing Practices Applied

- **xUnit** (`[Fact]`, `[Theory]`, `[InlineData]`)
- **AAA Pattern** (Arrange–Act–Assert)
- **Boundary Value Analysis** (e.g., 09:15 vs 09:16, 50,000 vs 49,999)
- **Exception Testing** (`Assert.Throws<ArgumentException>` / `InvalidOperationException`)
- **Validation Order Verification** (LC-05 → LC-03 → LC-04)

## How to Run Tests

```bash
cd HRManagement
dotnet test