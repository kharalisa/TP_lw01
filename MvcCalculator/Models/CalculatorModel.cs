using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcCalculator.Models
{
    public class CalculatorModel
    {
        // ============================================================
        // ЧАСТЬ 1 ПУНКТ 3: Класс модели калькулятора
        // Вариант 7: операнды - long, результат - decimal
        // ============================================================
        public long Operand1 { get; set; }
        public long Operand2 { get; set; }
        public string Operation { get; set; }
        public decimal Result { get; set; }
    }
}