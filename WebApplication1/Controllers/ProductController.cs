using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            var products = (List<ProductModel>)Session["Product"];
            if (products == null)
            {
                products = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Audifonos", Price = 10.99f , ExpirationDate = DateTime.Now.AddDays(10)},
                    new ProductModel { Id = 2, Name = "Celular", Price = 259.99f , ExpirationDate = DateTime.Now.AddDays(10)},
                    new ProductModel { Id = 3, Name = "Parlante", Price = 550.29f , ExpirationDate = DateTime.Now.AddDays(10)},
                };
                Session["Product"] = products;
            }
            return View(products);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = (List<ProductModel>)Session["Product"];
            var product = products?.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();
            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductModel model)
        {
            if (ModelState.IsValid)
            {
                var products = (List<ProductModel>)Session["Product"] ?? new List<ProductModel>();
                model.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
                products.Add(model);
                Session["Product"] = products;
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = (List<ProductModel>)Session["Product"];
            var product = products?.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();
            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductModel model)
        {
            if (ModelState.IsValid)
            {
                var products = (List<ProductModel>)Session["Product"];
                var product = products?.FirstOrDefault(p => p.Id == model.Id);
                if (product != null)
                {
                    product.Name = model.Name;
                    product.Price = model.Price;
                    product.ExpirationDate = model.ExpirationDate;
                    Session["Product"] = products;
                }
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = (List<ProductModel>)Session["Product"];
            var product = products?.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();
            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var products = (List<ProductModel>)Session["Product"];
            var product = products?.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                products.Remove(product);
                Session["Product"] = products;
            }
            return RedirectToAction("Index");
        }
    }
}
