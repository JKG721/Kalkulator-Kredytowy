using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanApp.Models;

namespace LoanApp.Abstractions;

public interface IScheduleProvider
{
    List<Installment> GenerateSchedule();
}
