using Microsoft.AspNetCore.Mvc;
using test.Models;
using System.Linq;

namespace test.Controllers
{
    public class ProductosController : Controller
    {
        private readonly InventarioContext _context;

        public ProductosController(InventarioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var lista = _context.Productos.ToList();
            return View(lista);
        }

        [HttpPost]
        public IActionResult Agregar(string producto, int stock, decimal precio)
        {
            if (string.IsNullOrEmpty(producto))
            {
                ViewBag.Mensaje = "Debe ingresar un nombre de producto.";
                var lista = _context.Productos.ToList();
                return View("Index", lista);
            }

            var nuevo = new Producto
            {
                Producto1 = producto,
                Stock = stock,
                Precio = precio
            };

            _context.Productos.Add(nuevo);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Buscar(string producto)
        {
            var lista = _context.Productos.ToList();

            if (string.IsNullOrEmpty(producto))
            {
                ViewBag.Resultado = "Ingrese un producto para buscar.";
                return View("Index", lista);
            }

            var encontrado = _context.Productos.FirstOrDefault(x => x.Producto1 == producto);

            if (encontrado == null)
            {
                ViewBag.Resultado = "Producto no encontrado.";
            }
            else
            {
                ViewBag.Resultado = $"Stock: {encontrado.Stock}, Precio: ₡{encontrado.Precio}";
            }

            return View("Index", lista);
        }

        public IActionResult Edit(int id)
        {
            var producto = _context.Productos.FirstOrDefault(x => x.Id == id);
            return View(producto);
        }

        [HttpPost]
        public IActionResult Edit(Producto p)
        {
            var producto = _context.Productos.FirstOrDefault(x => x.Id == p.Id);

            if (producto != null)
            {
                producto.Producto1 = p.Producto1;
                producto.Stock = p.Stock;
                producto.Precio = p.Precio;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var producto = _context.Productos.FirstOrDefault(x => x.Id == id);
            return View(producto);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var producto = _context.Productos.FirstOrDefault(x => x.Id == id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
