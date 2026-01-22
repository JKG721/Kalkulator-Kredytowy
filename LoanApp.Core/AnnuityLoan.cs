using System;
using System.Collections.Generic;
using LoanApp.Exceptions;
using LoanApp.Models;

namespace LoanApp.Loans;

public sealed class AnnuityLoan : Loan
{
    public AnnuityLoan(LoanParameters parameters) : base(parameters) { }

    public override string GetDisplayName()
    {
        return "Raty równe";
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

            decimal installmentTotal;

            if (r == 0m)
            {
                installmentTotal = Round2(p / n);
            }
            else
            {
                decimal pow = (decimal)Math.Pow((double)(1m + r), n);
                installmentTotal = Round2(p * r * pow / (pow - 1m));
            }

            for (int i = 1; i <= n; i++)
            {
                DateTime date = Parameters.StartDate.AddMonths(i);

                decimal interest = Round2(balance * r);
                decimal capital = Round2(installmentTotal - interest);

                if (i == n)
                {
                    capital = Round2(balance);
                    installmentTotal = Round2(capital + interest);
                }

                balance = Round2(balance - capital);
                if (balance < 0) balance = 0;

                Installment inst = new Installment();
                inst.Number = i;
                inst.Date = date;
                inst.InterestPart = interest;
                inst.CapitalPart = capital;
                inst.Total = installmentTotal;
                inst.RemainingBalance = balance;

                schedule.Add(inst);
            }

            return schedule;
        }
        catch (Exception ex)
        {
            throw new ScheduleCalculationException("Błąd obliczeń podczas liczenia rat równych.", ex);
        }
    }
}
