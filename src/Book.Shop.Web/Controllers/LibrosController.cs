using System.Diagnostics;
using Book.Shop.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Book.Shop.Web.Controllers;

public class LibrosController : Controller
{
    private static readonly List<Libros> libros =
    [
        new()
        {
            Id = Guid.CreateVersion7(),
            Nombre = "Clean Code",
            Descripcion = "Buenas prácticas para escribir código mantenible.",
            ImagenUrl = "https://picsum.photos/600/400?random=1"
        },

        new()
        {
            Id = Guid.CreateVersion7(),
            Nombre = "DDD",
            Descripcion = "Diseño guiado por dominio aplicado a software.",
            ImagenUrl = "https://picsum.photos/600/400?random=2"
        },

        new()
        {
            Id = Guid.CreateVersion7(),
            Nombre = "ASP.NET Core",
            Descripcion = "Construcción de aplicaciones web modernas.",
            ImagenUrl = "https://picsum.photos/600/400?random=3"
        }
    ];

    public IActionResult Index()
    {
        return View(libros);
    }

    public IActionResult Detalle(Guid id)
    {
        var libro = libros.FirstOrDefault(x => x.Id == id);
        return View(libro);
    }

    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Crear(Libros libro)
    {
        libro.Id = Guid.CreateVersion7();
        libros.Add(libro);

        return RedirectToAction("Index");
    }

    public IActionResult Editar(Guid id)
    {
        var libro = libros.FirstOrDefault(x => x.Id == id);
        return View(libro);
    }

    [HttpPost]
    public IActionResult Editar(Libros libro)
    {
        var nuevoLibro = libros.FirstOrDefault(x => x.Id == libro.Id);
        nuevoLibro.Nombre = libro.Nombre;
        nuevoLibro.Descripcion = libro.Descripcion;
        nuevoLibro.ImagenUrl = libro.ImagenUrl;

        return RedirectToAction("Index");
    }

    public IActionResult Eliminar(Guid id)
    {
        var libro = libros.FirstOrDefault(x => x.Id == id);

        return View(libro);
    }

    [HttpPost]
    public IActionResult Eliminar(Libros libro)
    {
        var libroExistente = libros.FirstOrDefault(x => x.Id == libro.Id);

        libros.Remove(libroExistente);

        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class Libros
{
    public Guid Id { get; set; }

    public string Nombre { get; set; }

    public string Descripcion { get; set; }

    public string ImagenUrl { get; set; }
}