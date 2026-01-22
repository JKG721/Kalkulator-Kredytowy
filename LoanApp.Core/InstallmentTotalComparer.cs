using System.Collections.Generic;
using LoanApp.Models;

namespace LoanApp.Comparers;

public sealed class InstallmentTotalComparer : IComparer<Installment>
{
    public int Compare(Installment? x, Installment? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        return x.Total.CompareTo(y.Total);
    }
}
