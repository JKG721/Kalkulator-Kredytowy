using LoanApp.Models;
using LoanApp.Exceptions;
using Xunit;

public class LoanParametersTests
{
    [Fact]
    public void Principal_LessOrEqualZero_ThrowsException()
    {
        Assert.Throws<InvalidLoanParametersException>(() =>
        {
            new LoanParameters
            {
                Principal = 0,
                AnnualInterestRate = 5,
                TermMonths = 12,
                StartDate = DateTime.Today
            };
        });
    }
}
