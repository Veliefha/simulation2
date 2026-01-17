using cctv.DAL;
using cctv.Models;
using cctv.Utilities.enums;
using cctv.Utilities.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace cctv.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class HomeController : Controller
    {

        private readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;
        public HomeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Slide> slides = await _context.Slides.ToListAsync();
            return View(slides);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Slide slide)
        {
            if (!ModelState.IsValid)
            {
                return View(slide);
            }
            if (slide.Photo == null)
            {
                ModelState.AddModelError("Photo", "image is required");
                return View(slide);
            }
            if(!slide.Photo.ValidateType("img/"))
            {
                ModelState.AddModelError("Photo", "file type is not valid");
            }
            if(slide.Photo.ValidateSize(filesize.Mb,2))
            {
                ModelState.AddModelError("Photo", "file size must be less than 2mb");
            }
          
            string filename = Guid.NewGuid().ToString() + Path.GetExtension(slide.Photo.FileName);

            
            string path = Path.Combine(_env.WebRootPath, "img", filename);

            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                await slide.Photo.CopyToAsync(stream);
            }

           
            slide.Image = filename;
            await _context.Slides.AddAsync(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction("index");
        }
       
        public async Task<ActionResult> Update(int? id)
        {
            if (id == null) return NotFound();
            Slide slide = await _context.Slides.FindAsync(id);
            if (slide == null) return NotFound();

            return View(slide);
        }
        [HttpPost]
        public async Task<ActionResult> Update(int id, Slide slide)
        {
            if (id != slide.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                return View(slide);
            }
            var existSlide = await _context.Slides.FindAsync(id);
            if (existSlide == null) return NotFound();
            existSlide.FullName = slide.FullName;
            existSlide.Designation = slide.Designation;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Slide slide = await _context.Slides.FirstOrDefaultAsync(s => s.Id==id);
            if (slide is null) return NotFound();
            _context.Slides.Remove(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Detail(int? id)
        {
            if(id==null || id<1) return BadRequest();
            Slide slide = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (slide is null) return NotFound();
            return View(slide);

        }


    }
}

