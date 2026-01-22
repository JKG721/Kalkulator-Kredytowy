using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanApp.Exceptions;

public class LoanAppException : Exception
{
    public LoanAppException(string message) : base(message) { }
    public LoanAppException(string message, Exception inner) : base(message, inner) { }
}

