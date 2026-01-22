using LoanApp.Models;
using LoanApp.Loans;
using Xunit;

public class AnnuityLoanTests
{
    [Fact]
    public void GenerateSchedule_ReturnsCorrectInstallmentsCount()
    {
        var parameters = new LoanParameters
        {
            Principal = 100000,
            AnnualInterestRate = 6,
            TermMonths = 12,
            StartDate = DateTime.Today
        };

        var loan = new AnnuityLoan(parameters);
        var schedule = loan.GenerateSchedule();

        Assert.Equal(12, schedule.Count);
    }
    [Fact]
    public void LastInstallment_RemainingBalance_IsZero()
    {
        var parameters = new LoanParameters
        {
            Principal = 50000,
            AnnualInterestRate = 5,
            TermMonths = 24,
            StartDate = DateTime.Today
        };

        var loan = new AnnuityLoan(parameters);
        var last = loan.GenerateSchedule().Last();

        Assert.Equal(0m, last.RemainingBalance);
    }

}
