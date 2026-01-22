using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanApp.Exceptions;

public sealed class InvalidLoanParametersException : LoanAppException
{
    public InvalidLoanParametersException(string message) : base(message) { }
}

