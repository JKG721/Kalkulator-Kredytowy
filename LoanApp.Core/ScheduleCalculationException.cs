using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanApp.Exceptions;

public sealed class ScheduleCalculationException : LoanAppException
{
    public ScheduleCalculationException(string message, Exception inner) : base(message, inner) { }
}
