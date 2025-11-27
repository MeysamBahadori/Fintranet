using Fintranet.Congestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintranet.Congestion.Domain.Interfaces;

public interface ITollRuleRepository
{
    
    IEnumerable<TollRule> GetByCity(string city);
}