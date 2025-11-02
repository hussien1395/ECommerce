using Microsoft.AspNetCore.Mvc;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        //ApplicationDbContext _context = new ApplicationDbContext();
        Repository<Brand> _brandRepository = new Repository<Brand>();
        public async Task<ViewResult> Index(CancellationToken cancellationToken)
        {
            //var brands = _context.Brands.AsQueryable();
            var brands = await _brandRepository.GetAsync(cancellationToken: cancellationToken);
            return View(brands.AsEnumerable());
        }

        [HttpGet]
        public ViewResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateBrandVM createBrandVM,CancellationToken cancellationToken)
        {
            //ModelState.Remove(nameof(FormImg));

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid Inputs";
                return View(createBrandVM);
            }

            //var brand = new Brand()
            //{
            //    Name = createBrandVM.Name,
            //    Description = createBrandVM.Description,
            //    Status = createBrandVM.Status,
            //};

            var brand = createBrandVM.Adapt<Brand>();

            if (createBrandVM.FormImg is not null)
            {
                if(createBrandVM.FormImg.Length>0)
                {
                    //var filename = Guid.NewGuid().ToString()+Path.GetExtension(img.FileName);
                    var filename = Guid.NewGuid().ToString() + "-" + createBrandVM.FormImg.FileName;
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Brands\\", filename);
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        createBrandVM.FormImg.CopyTo(stream);
                    }
                    brand.Img = filename;
                }
            }

            //_context.Brands.Add(brand);
            //_context.SaveChanges();
            await _brandRepository.AddAsync(brand, cancellationToken);
            await _brandRepository.CommitAsync(cancellationToken);

            TempData["Success"]= "Brand Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id,CancellationToken cancellationToken)
        {
            //var brand = _context.Brands.FirstOrDefault(c=>c.Id==id);
            var brand = await _brandRepository.GetOneAsync(c => c.Id == id, cancellationToken: cancellationToken);

            if (brand is null)
                return RedirectToAction("NotFoundPage", "Home");

            //var updateBrandVM = new UpdateBrandVM()
            //{
            //    Id = brand.Id,
            //    Name=brand.Name,
            //    Img = brand.Img,
            //    Description=brand.Description,
            //    Status=brand.Status,
            //};

            var updateBrandVM = brand.Adapt<UpdateBrandVM>();

            return View(updateBrandVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateBrandVM updateBrandVM, CancellationToken cancellationToken)
        {
            //var currentBrand = _context.Brands.AsNoTracking().FirstOrDefault(b => b.Id == updateBrandVM.Id);
            var currentBrand = await _brandRepository.GetOneAsync(b => b.Id == updateBrandVM.Id,cancellationToken:cancellationToken,tracked:false);

            if (!ModelState.IsValid)
            {
                updateBrandVM.Img = currentBrand.Img;
                return View(updateBrandVM);
            }

            //var brand = new Brand()
            //{
            //    Id = updateBrandVM.Id,
            //    Name = updateBrandVM.Name,
            //    Description = updateBrandVM.Description,
            //    Status = updateBrandVM.Status,
            //};

            var brand = updateBrandVM.Adapt<Brand>(); 

            if (updateBrandVM.FormImg is not null)
            {
                if (updateBrandVM.FormImg.Length>0)
                {
                    //var filename = Guid.NewGuid().ToString()+Path.GetExtension(img.FileName);
                    var filename = Guid.NewGuid().ToString() + "-" + updateBrandVM.FormImg.FileName;
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Brands\\", filename);
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        updateBrandVM.FormImg.CopyTo(stream);
                    }
                    brand.Img = filename;

                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Brands\\", currentBrand.Img);

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
            }
            else
            {
                brand.Img = currentBrand.Img;
            }

            //_context.Brands.Update(brand);
            //_context.SaveChanges();
            _brandRepository.Update(brand);
            await _brandRepository.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            //var brand = _context.Brands.FirstOrDefault(c => c.Id == id);
            var brand = await _brandRepository.GetOneAsync(c => c.Id == id,cancellationToken:cancellationToken);

            if (brand is null)
                return RedirectToAction("NotFoundPage", "Home");

            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Brands\\", brand.Img);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }

            //_context.Brands.Remove(brand);
            //_context.SaveChanges();
            _brandRepository.Delete(brand);
            await _brandRepository.CommitAsync(cancellationToken);
            return RedirectToAction(nameof(Index));
        }
    }
}
