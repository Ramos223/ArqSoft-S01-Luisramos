using Catalogo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Catalogo.Controllers
{
    public class CatalogoController : Controller
    {
        private static List<Item> _items = new()
        {
            new Item
            {
                Id = 1,
                Titulo = "Devil May Cry 4",
                Genero = "Hack and Slash",
                Ano = 2008,
                Consola = "Multiplataforma",
                Descripcion = "Videojuego que se considera uno de los mejores en cuestiones en su de selae de batallas y historia ..."
            },
            new Item
            {
                Id = 2,
                Titulo = "Castlevania: Symphony of the Night",
                Genero = "Metroidvania",
                Ano = 1997,
                Consola = "PlayStation 2",
                Descripcion = "Videojuego que trata de un cazador..."
            },
            new Item
            {
                Id = 3,
                Titulo = "NieR: Automata",
                Genero = "Action RPG",
                Ano = 2017,
                Consola = "PlayStation 4",
                Descripcion = "Videojuego de acción y rol en un mundo postapocalíptico..."
            },
            new Item
            {
                Id = 4,
                Titulo = "Forza Horizon 6",
                Genero = "Mundo Abirto",
                Ano = 2026,
                Consola = "Xbox X/S",
                Descripcion ="Es un juego de cimulaciones de carres en donde puedes copetir en un mundo abierto con otros jugadores..."
            },
            new Item
            {
                Id = 5,
                Titulo = "Destiny",
                Genero = "Mundo Abirto",
                Ano = 2015,
                Consola ="Multi plataforma",
                Descripcion ="Este es un juego que fue diseñado para peliar y luchar contras deidades y explora mundos y jugar con direnter presonaje que tines poderes unicos que ayuda al luchar cotras enemigos...",
            },
            new Item
            {
                Id = 6,
                Titulo = "Final Fantasy VII Rebirth",
                Genero = "JRPG / Rol",
                Ano = 2025,
                Consola = "PC, PS5",
                Descripcion ="Segunda parte del remake de Final Fantasy VII, con gráficos espectaculares y narrativa expandida.."
            },
            new Item
            {
                Id =7,
                Titulo = "Dynasty Warriors: Origins",
                Genero = "Hack and Slash / Acción",
                Ano = 2025,
                Consola = "PC, PS5, Xbox Series X/S",
                Descripcion = "Luchas contra ejércitos enteros en batallas épicas ambientadas en la antigua China..."
            }
        };

        // Lista — con filtro opcional por género
        public IActionResult Index(string? genero)
        {
            var resultado = string.IsNullOrEmpty(genero)
                ? _items
                : _items.Where(i => i.Genero == genero).ToList();

            ViewBag.Generos = _items.Select(i => i.Genero).Distinct().ToList();
            ViewBag.GeneroActual = genero;

            return View(resultado);
        }

        // Detalle
        public IActionResult Detalle(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            return item == null ? NotFound() : View(item);
        }

        // Formulario — GET
        public IActionResult Agregar()
        {
            return View();
        }

        // Formulario — POST
        [HttpPost]
        public IActionResult Agregar(Item item)
        {
            item.Id = _items.Count + 1;
            _items.Add(item);
            return RedirectToAction("Index");
        }
    }
}
