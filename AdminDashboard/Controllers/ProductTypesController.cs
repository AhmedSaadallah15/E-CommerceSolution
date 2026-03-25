using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdminDashboard.Controllers
{
    public class ProductTypesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductTypesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IActionResult> Index()
        {
            var types = await _unitOfWork.GetRepository<ProductType,int>().GetAllAsync();
            return View(types);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetByIdAsync(id);
            if (types is not null)
            {
                _unitOfWork.GetRepository<ProductType, int>().Remove(types);
                await _unitOfWork.SaveChangesAsync();

            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductType type)
        {
            try
            {
                await _unitOfWork.GetRepository<ProductType, int>().AddAsync(type);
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
