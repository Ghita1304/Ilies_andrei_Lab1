module StudentController
using Microsoft.AspNetCore.Mvc;

namespace NumeProiect.Controllers
{
    public class StudentController : Controller
    {
        // 1) Index: mesaj de bun venit
        public IActionResult Index()
        {
            return Content("Bun venit în aplicația mea!");
        }

        // 2) Metodă de salut (alegi tu numele)
        public IActionResult Salut()
        {
            return Content("Salut! Mă bucur să te văd aici 🙂");
        }

        // 3) Metodă cu parametru string + int (alegi tu numele)
        // Exemplu: /Student/Detalii?nume=Ana&varsta=21
        public IActionResult Detalii(string nume, int varsta)
        {
            return Content($"Mesaj: Nume = {nume}, Vârsta = {varsta}");
        }
    }
}

namespace NumeProiect.Controllers

open Microsoft.AspNetCore.Mvc

type StudentController() =
    inherit Controller()

    member _.Index() : IActionResult =
        base.Content("Bun venit în aplicația mea!")

    member _.Salut() : IActionResult =
        base.Content("Salut! Mă bucur să te văd aici 🙂")

    member _.Detalii(nume: string, varsta: int) : IActionResult =
        base.Content(sprintf "Mesaj: Nume = %s, Vârsta = %d" nume varsta)



