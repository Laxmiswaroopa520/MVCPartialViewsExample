namespace PartialViewExamplee.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using PartialViewExamplee.ViewModels;
    using System;
    using System.Linq;
    using PartialViewExamplee.Data;

    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        
        // SHOW PRODUCT LIST
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            var categories = _context.Categories.ToList();

            return View(products);// Passing list of items to index.cshtml in views.Product
        }

      
        // LOAD PARTIAL VIEW INTO POPUP     //get meethod when you click on edit (1,2,3) it will run.
        public IActionResult Edit(int id)           //Called when you want to LOAD the Edit page / modal.
        {
            var product = _context.Products.Find(id);

            var vm = new ProductEditViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Categories = _context.Categories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList()
            };

            return PartialView("_EditProductPartial", vm);
        }

       
        // SAVE EDIT
      
        [HttpPost]          // when a user clicks save . then post request
        public IActionResult Edit(ProductEditViewModel model)       //Called when you SUBMIT the Edit form.
        {
            var product = _context.Products.Find(model.Id);

            product.Name = model.Name;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }

}
