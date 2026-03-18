using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Calculator.Models;

namespace Calculator.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public ViewResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        public ViewResult RsvpForm(Class model)
        {
            if (ModelState.IsValid)
            {
                double firstNumAsDouble = (double)model.firstnum;

                switch (model.oper)
                {
                    case "+":
                        model.Result = firstNumAsDouble + model.secondnum;
                        break;
                    case "-":
                        model.Result = firstNumAsDouble - model.secondnum;
                        break;
                    case "*":
                        model.Result = firstNumAsDouble * model.secondnum;
                        break;
                    case "/":
                        if (model.secondnum != 0)
                            model.Result = firstNumAsDouble / model.secondnum;
                        else
                            ModelState.AddModelError("secondnum", "Деление на ноль невозможно");
                        break;
                }
            }

            return View("Result", model);
        }
    }
}
