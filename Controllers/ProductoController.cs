using Microsoft.AspNetCore.Mvc;
using BackendCarritoWeb.Models;

namespace BackendCarritoWeb.Controllers
{
    public class ProductoController : Controller
    {
        private static List<Producto> productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 1000, Stock = 10 },
            new Producto { Id = 2, Nombre = "Teléfono", Precio = 500, Stock = 20 },
            new Producto { Id = 3, Nombre = "Tablet", Precio = 300, Stock = 15 },
            new Producto { Id = 4, Nombre = "Monitor", Precio = 250, Stock = 8 },
            new Producto { Id = 5, Nombre = "Auriculares", Precio = 150, Stock = 25 },
            new Producto { Id = 6, Nombre = "Teclado", Precio = 80, Stock = 30 },
            new Producto { Id = 7, Nombre = "Mouse", Precio = 50, Stock = 40 }
        };

        public IActionResult Index()
        {
            return View(productos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                producto.Id = productos.Max(p => p.Id) + 1;
                productos.Add(producto);
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        public IActionResult Edit(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        [HttpPost]
        public IActionResult Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                var existingProducto = productos.FirstOrDefault(p => p.Id == producto.Id);
                if (existingProducto != null)
                {
                    existingProducto.Nombre = producto.Nombre;
                    existingProducto.Precio = producto.Precio;
                    existingProducto.Stock = producto.Stock;
                }
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);
            if (producto != null)
            {
                productos.Remove(producto);
            }
            return RedirectToAction("Index");
        }
    }
}
