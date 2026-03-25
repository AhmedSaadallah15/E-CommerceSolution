using AdminDashboard.Models.ProductView;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdminDashboard.Controllers
{
    public class ProductBrandsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductBrandsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IActionResult> Index()
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
        
            return View(brands);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _unitOfWork.GetRepository<ProductBrand , int>().GetByIdAsync(id);
            if(brand is not null)
            {
              _unitOfWork.GetRepository<ProductBrand , int>().Remove(brand);
             await  _unitOfWork.SaveChangesAsync();
                    
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductBrand brand)
        {
            try
            {
                await _unitOfWork.GetRepository<ProductBrand , int>().AddAsync(brand);
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch (System.Exception)
            {
                ModelState.AddModelError("Name", "Please enter new name");
                return RedirectToAction("Index");
            }
        }

    }
}
