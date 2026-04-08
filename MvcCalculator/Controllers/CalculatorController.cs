using System.Collections.Generic;
using System.Web.Mvc;
using MvcCalculator.Models;

namespace MvcCalculator.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            SetOperations();
            return View(new CalculatorModel());
        }

        [HttpPost]
        public ActionResult Index(CalculatorModel model)
        {
            switch (model.Operation)
            {
                case "+":
                    model.Result = model.Operand1 + model.Operand2;
                    break;

                case "-":
                    model.Result = model.Operand1 - model.Operand2;
                    break;

                case "*":
                    model.Result = model.Operand1 * model.Operand2;
                    break;

                case "/":
                    if (model.Operand2 != 0)
                    {
                        model.Result = (decimal)model.Operand1 / model.Operand2;
                    }
                    else
                    {
                        ModelState.AddModelError("", "Деление на ноль невозможно.");
                    }
                    break;

                default:
                    ModelState.AddModelError("", "Выберите операцию.");
                    break;
            }

            ModelState.Remove("Result");
            SetOperations();
            return View(model);
        }

        private void SetOperations()
        {
            ViewBag.OperationList = new List<SelectListItem>
            {
                new SelectListItem { Text = "+", Value = "+" },
                new SelectListItem { Text = "-", Value = "-" },
                new SelectListItem { Text = "*", Value = "*" },
                new SelectListItem { Text = "/", Value = "/" }
            };
        }
    }
}