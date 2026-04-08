using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcCalculator.Models
{
    public class CalculatorModel
    {
        public long Operand1 { get; set; }
        public long Operand2 { get; set; }
        public string Operation { get; set; }
        public decimal Result { get; set; }
    }
}