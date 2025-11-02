using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        //ApplicationDbContext _context = new ApplicationDbContext();
        ProductRepository _productRepository = new ProductRepository();
        Repository<Category> _categoryRepository = new Repository<Category>();
        Repository<Brand> _brandRepository = new Repository<Brand>();
        Repository<ProductSubImage> _productSubImageRepository = new Repository<ProductSubImage>();
        Repository<ProductColor> _productColorRepository = new Repository<ProductColor>();

        public async Task<ViewResult> Index(CancellationToken cancellationToken)
        {
            //var products = _context.Products.Include(p=>p.Category).Include(p=>p.Brand).AsQueryable();
            var products = await _productRepository.GetAsync(
                includes: [p => p.Category, p => p.Brand],
                cancellationToken:cancellationToken);
            return View(products.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            return View(new ProductVM()
            {
                //Categories= _context.Categories.ToList(),
                //Brands= _context.Brands.ToList(),
                Categories = await _categoryRepository.GetAsync(cancellationToken:cancellationToken),
                Brands = await _brandRepository.GetAsync(cancellationToken:cancellationToken),
            });
        }

        [HttpPost]
        public async Task<RedirectToActionResult> Create(Product product,IFormFile img, List<IFormFile> SubImages, List<string> Colors,CancellationToken cancellationToken)
        {
            if(img is not null)
            {
                if(img.Length>0)
                {
                    //var filename = Guid.NewGuid().ToString()+Path.GetExtension(img.FileName);
                    var filename = Guid.NewGuid().ToString() + "-" + img.FileName;
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products\\", filename);
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        img.CopyTo(stream);
                    }
                    product.MainImg = filename;
                }
            }

            //var AddedProduct= _context.Products.Add(product);
            //_context.SaveChanges();
            var AddedProduct =   await _productRepository.AddAsync(product);
            await _productRepository.CommitAsync(cancellationToken);

            if (SubImages is not null)
            {
                foreach(var item in SubImages)
                {
                    if (item.Length > 0)
                    {
                        //var filename = Guid.NewGuid().ToString()+Path.GetExtension(img.FileName);
                        var filenameSubImage = Guid.NewGuid().ToString() + "-" + item.FileName;
                        var filePathSubImage = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products\\ProductSubImages", filenameSubImage);
                        using (var stream = System.IO.File.Create(filePathSubImage))
                        {
                            item.CopyTo(stream);
                        }

                        var productSubImage = new ProductSubImage()
                        {
                            Img= filenameSubImage,
                            ProductId= AddedProduct.Entity.Id,
                        };

                        //_context.ProductSubImages.Add(productSubImage);
                        //_context.SaveChanges();
                        await _productSubImageRepository.AddAsync(productSubImage);
                        await _productSubImageRepository.CommitAsync(cancellationToken);
                    }
                }
            }

            if (Colors is not null && Colors.Count>0)
            {
                Colors=Colors.Distinct().ToList();

                foreach(var item in Colors)
                {
                    var productColors = new ProductColor()
                    {
                        Color=item,
                        ProductId= AddedProduct.Entity.Id,
                    };
                    //_context.ProductColors.Add(productColors);
                    await _productColorRepository.AddAsync(productColors);
                }
                //_context.SaveChanges();
                await _productColorRepository.CommitAsync(cancellationToken);
            }
          
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            //var product = _context.Products.Include(p=>p.ProductColors).Include(p=>p.ProductSubImages).FirstOrDefault(c=>c.Id==id);
            var product = await _productRepository.GetOneAsync(c => c.Id == id, includes: [p => p.ProductColors, p => p.ProductSubImages]);

            if (product is null)
                return RedirectToAction("NotFoundPage", "Home");
            return View(new ProductVM()
            {
                //Categories = _context.Categories.ToList(),
                //Brands = _context.Brands.ToList(),
                //Product= product,
                Categories = await _categoryRepository.GetAsync(),
                Brands=await _brandRepository.GetAsync(),
                Product= product,
            });

            //return View(product);
        }

        [HttpPost]
        public async Task<RedirectToActionResult> Update(Product product, IFormFile img, List<IFormFile> SubImages, List<String> Colors,CancellationToken cancellationToken)
        {
            //var currentProduct = _context.Products.AsNoTracking().FirstOrDefault(b => b.Id==product.Id);
            var currentProduct = await _productRepository.GetOneAsync(expression: b => b.Id == product.Id,tracked: false);

            //var currentProductColor = _context.ProductColors.Where(p => p.ProductId == product.Id);
            var currentProductColor = await _productColorRepository.GetAsync(p => p.ProductId == product.Id);

            // Insert Main Image
            if (img is not null)
            {
                if (img.Length>0)
                {
                    //var filename = Guid.NewGuid().ToString()+Path.GetExtension(img.FileName);
                    var filename = Guid.NewGuid().ToString() + "-" + img.FileName;
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products\\", filename);
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        img.CopyTo(stream);
                    }
                    product.MainImg = filename;

                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products\\", currentProduct.MainImg);

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
            }
            else
            {
                product.MainImg = currentProduct.MainImg;
            }

            if (SubImages is not null)
            {
                foreach (var item in SubImages)
                {
                    if (item.Length > 0)
                    {
                        //var filename = Guid.NewGuid().ToString()+Path.GetExtension(img.FileName);
                        var filenameSubImage = Guid.NewGuid().ToString() + "-" + item.FileName;
                        var filePathSubImage = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products\\ProductSubImages", filenameSubImage);
                        using (var stream = System.IO.File.Create(filePathSubImage))
                        {
                            item.CopyTo(stream);
                        }

                        var productSubImage = new ProductSubImage()
                        {
                            Img = filenameSubImage,
                            ProductId = product.Id,
                        };

                        //_context.ProductSubImages.Add(productSubImage);
                        //_context.SaveChanges();
                        await _productSubImageRepository.AddAsync(productSubImage);
                        await _productSubImageRepository.CommitAsync(cancellationToken);
                    }
                }
            }

            // Delete Colors
            if (currentProductColor is not null)
            {
                foreach (var item in currentProductColor)
                {
                    //_context.ProductColors.Remove(item);
                    _productColorRepository.Delete(item);
                }
            }

            // Insert Colors
            if (Colors is not null && Colors.Count > 0)
            {

                Colors = Colors.Distinct().ToList();

                foreach (var item in Colors)
                {
                    var productColors = new ProductColor()
                    {
                        Color = item,
                        ProductId = product.Id,
                    };
                    //_context.ProductColors.Add(productColors);
                    await _productColorRepository.AddAsync(productColors);
                }
                //_context.SaveChanges();
                await _productColorRepository.CommitAsync(cancellationToken);
            }

            //_context.Products.Update(product);
            //_context.SaveChanges();
            _productRepository.Update(product);
            await _productRepository.CommitAsync(cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id,CancellationToken cancellationToken)
        {
            //var product = _context.Products.Include(p => p.ProductSubImages).FirstOrDefault(c => c.Id == id);
            var product = await _productRepository.GetOneAsync(c => c.Id == id, includes: [p => p.ProductSubImages]);
            if (product is null)
                return RedirectToAction("NotFoundPage", "Home");

            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products", product.MainImg);

            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
            if (product.ProductSubImages.Count > 0)
            {
                foreach (var img in product.ProductSubImages)
                {
                    var subImgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products\\ProductSubImages", img.Img);
                    if (System.IO.File.Exists(subImgPath))
                    {
                        System.IO.File.Delete(subImgPath);
                    }
                }
            }

            //_context.Products.Remove(product);
            //_context.SaveChanges();
            _productRepository.Delete(product);
            await _productRepository.CommitAsync(cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteSubImage(int productId,string img,CancellationToken cancellationToken)
        {
            //var productSubImage = _context.ProductSubImages.FirstOrDefault(p => p.ProductId == productId && p.Img == img);
            var productSubImage = await _productSubImageRepository.GetOneAsync(expression: p => p.ProductId == productId && p.Img == img);

            if (productSubImage is null)
                return RedirectToAction("NotFoundPage", "Home");

            //_context.ProductSubImages.Remove(productSubImage);
            _productSubImageRepository.Delete(productSubImage);

            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Uploads\\Products\\ProductSubImages", productSubImage.Img);
            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }

            //_context.SaveChanges();
            await _productSubImageRepository.CommitAsync(cancellationToken);
            return RedirectToAction(nameof(Update), new { id = productId });
        }
    }
}
