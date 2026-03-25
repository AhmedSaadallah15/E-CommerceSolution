using AdminDashboard.Helpers;
using AdminDashboard.Models.ProductView;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Specifications;
using E_Commerce.Shared;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdminDashboard.Controllers;




public class ProductsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var productRepo = _unitOfWork.GetRepository<Product, int>();
        var queryPrams = new ProductQueryParams();
        var spec = new ProductWithTypeAndBrandSpecification(queryPrams , true);
        var products = await productRepo.GetAllAsync(spec);

        var AllProducts = products.Select(p=> new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            PictureUrl = p.PictureUrl,
            BrandId = p.BrandId,
            TypeId = p.TypeId,
            Brand = p.ProductBrand,
            Type = p.ProductType
        });


        return View(AllProducts);
    }


    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (model.Image is not null)
            {
                model.PictureUrl = PictureSettings.UploadImage(model.Image , "products");
            }


            var mappedProduct = new Product()
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                BrandId = model.BrandId,
                TypeId = model.TypeId,
                PictureUrl = model.PictureUrl!
            };

            var productRepo = _unitOfWork.GetRepository<Product, int>();

            await productRepo.AddAsync(mappedProduct);
            await  _unitOfWork.SaveChangesAsync();

            return RedirectToAction("Index");
        }
     
        
            return View(model);

    }


    public async Task<IActionResult> Edit(int id)
    {
        var repo = _unitOfWork.GetRepository<Product, int>();
        var product = await repo.GetByIdAsync(id);

        var mappedProduct = new ProductViewModel()
        {
            Name = product.Name ,
            Description = product.Description ,
            Price = product.Price ,
            BrandId = product.BrandId ,
            TypeId = product.TypeId ,
            PictureUrl = product.PictureUrl ,
        };

        return View(mappedProduct);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id , ProductViewModel model)
    {
        var repo = _unitOfWork.GetRepository<Product, int>();
        var product = await repo.GetByIdAsync(id);


        if (id != model.Id)
        {
            return NotFound();
        }
        if (ModelState.IsValid)
        {
            if (model.Image != null)
            {
                if (!string.IsNullOrEmpty(product.PictureUrl))
                {
                    PictureSettings.DeleteImage("products", product.PictureUrl);
                }

                model.PictureUrl = PictureSettings.UploadImage(model.Image, "products");
            }
            else
            {
                model.PictureUrl = product.PictureUrl;
            }



            product.Name = model.Name;
              product.Description = model.Description;
            product.Price = model.Price;
            product.BrandId = model.BrandId;
            product.TypeId = model.TypeId;
            product.PictureUrl = model.PictureUrl;
            



            _unitOfWork.GetRepository<Product , int>().Update(product);
            await _unitOfWork.SaveChangesAsync();
           
          
        }

        return RedirectToAction("Index");

    }


    public async Task<IActionResult> Delete(int id)
    {
        var productRepo = _unitOfWork.GetRepository<Product, int>();

        var product = await productRepo.GetByIdAsync(id);

        if (product is not null)
        {
            PictureSettings.DeleteImage("products", product.PictureUrl);

            productRepo.Remove(product);
            await _unitOfWork.SaveChangesAsync();
           
        }

        return RedirectToAction("Index");

    }

}
