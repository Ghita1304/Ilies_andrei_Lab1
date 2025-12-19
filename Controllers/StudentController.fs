namespace Ilies_andrei_Lab1.Controllers

open Microsoft.AspNetCore.Mvc

type StudentController() =
    inherit Controller()

    member _.Index() : IActionResult =
        base.Content("Bun venit în aplicația mea!") :> IActionResult

    member _.Salut() : IActionResult =
        base.Content("Salut! Mă bucur să te văd aici 🙂") :> IActionResult

    // /Student/Detalii?nume=Ana&varsta=21
    member _.Detalii(nume: string, varsta: int) : IActionResult =
        base.Content(sprintf ("Mesaj: Nume = %s, Vârsta = %d") nume varsta) :> IActionResult