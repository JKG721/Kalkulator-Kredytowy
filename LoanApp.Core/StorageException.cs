using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanApp.Exceptions;

public sealed class StorageException : LoanAppException
{
    public StorageException(string message, Exception inner) : base(message, inner) { }
}
