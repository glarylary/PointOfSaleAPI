using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class BusinessRuleException(string message) : Exception(message);
}
