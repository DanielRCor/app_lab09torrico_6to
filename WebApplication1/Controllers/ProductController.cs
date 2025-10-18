using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            List<ProductModel> products = new List<ProductModel>
            {
                new ProductModel { Id = 1, Name = "Leche", Price = 10.5f, ExpirationDate = DateTime.Now.AddDays(7) },
                new ProductModel { Id = 2, Name = "Pan", Price = 5.0f, ExpirationDate = DateTime.Now.AddDays(2) }
            };

            Session["Products"] = products;
            return View(products);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Edit/5
        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = (List<ProductModel>)Session["Products"];
            if (products == null)
            {
                return HttpNotFound("No hay productos en sesión.");
            }

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return HttpNotFound($"Producto con id {id} no encontrado.");
            }

            return View(product);
        }


        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                var products = (List<ProductModel>)Session["Products"];
                if (products == null)
                {
                    return HttpNotFound("No hay productos en sesión.");
                }

                var product = products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                {
                    return HttpNotFound($"Producto con id {id} no encontrado.");
                }

                // Actualizar producto con los datos del modelo recibido
                product.Name = model.Name;
                product.Price = model.Price;
                product.ExpirationDate = model.ExpirationDate;

                // Guardar la lista actualizada en sesión
                Session["Products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View(model);
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Product/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, ProductModel model)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
