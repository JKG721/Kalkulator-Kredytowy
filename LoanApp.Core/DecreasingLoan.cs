using System;
using System.Collections.Generic;
using LoanApp.Exceptions;
using LoanApp.Models;

namespace LoanApp.Loans;

public sealed class DecreasingLoan : Loan
{
    public DecreasingLoan(LoanParameters parameters) : base(parameters) { }

    public override string GetDisplayName()
    {
        return "Raty malejące";
    }

    public override List<Installment> GenerateSchedule()
    {
        try
        {
            decimal p = Parameters.Principal;
            int n = Parameters.TermMonths;
            decimal r = MonthlyRate;

            List<Installment> schedule = new List<Installment>(n);
            decimal balance = p;

            decimal capitalFixed = Round2(p / n);

            for (int i = 1; i <= n; i++)
            {
                DateTime date = Parameters.StartDate.AddMonths(i);

                decimal interest = Round2(balance * r);
                decimal capital = capitalFixed;

                if (i == n)
                {
                    capital = Round2(balance);
                }

                decimal total = Round2(capital + interest);

                balance = Round2(balance - capital);
                if (balance < 0) balance = 0;

                Installment inst = new Installment();
                inst.Number = i;
                inst.Date = date;
                inst.InterestPart = interest;
                inst.CapitalPart = capital;
                inst.Total = total;
                inst.RemainingBalance = balance;

                schedule.Add(inst);
            }

            return schedule;
        }
        catch (Exception ex)
        {
            throw new ScheduleCalculationException("Błąd obliczeń podczas liczenia rat malejących.", ex);
        }
    }
}
