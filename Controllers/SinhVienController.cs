using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KT_GK_WEB.Data;
using KT_GK_WEB.Models;

namespace KT_GK_WEB.Controllers
{
    public class SinhVienController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SinhVienController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: SinhVien
        public async Task<IActionResult> Index()
        {
            var sinhViens = await _context.SinhViens
                .Include(s => s.NganhHoc)
                .ToListAsync();
            return View(sinhViens);
        }

        // GET: SinhVien/Create
        public IActionResult Create()
        {
            ViewData["MaNganh"] = new SelectList(_context.NganhHocs, "MaNganh", "TenNganh");
            return View();
        }

        // POST: SinhVien/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SinhVien sinhVien, IFormFile? HinhFile)
        {
            try
            {
                // Xử lý upload hình ảnh
                if (HinhFile != null && HinhFile.Length > 0)
                {
                    // Tạo tên file duy nhất
                    string fileName = Path.GetFileNameWithoutExtension(HinhFile.FileName);
                    string extension = Path.GetExtension(HinhFile.FileName);
                    string newFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";

                    // Đường dẫn lưu file
                    string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "sinhvien");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    string filePath = Path.Combine(uploadPath, newFileName);

                    // Copy file vào thư mục
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await HinhFile.CopyToAsync(stream);
                    }

                    // Lưu đường dẫn vào database
                    sinhVien.Hinh = "/images/sinhvien/" + newFileName;
                }
                else
                {
                    sinhVien.Hinh = "/images/no-image.jpg";
                }

                _context.Add(sinhVien);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm sinh viên thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: SinhVien/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinhVien = await _context.SinhViens.FindAsync(id);
            if (sinhVien == null)
            {
                return NotFound();
            }

            ViewData["MaNganh"] = new SelectList(_context.NganhHocs, "MaNganh", "TenNganh", sinhVien.MaNganh);
            return View(sinhVien);
        }

        // POST: SinhVien/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, SinhVien sinhVien, IFormFile? HinhFile)
        {
            if (id != sinhVien.MaSV)
            {
                return NotFound();
            }

            try
            {
                // Lấy thông tin sinh viên hiện tại
                var existingSinhVien = await _context.SinhViens.AsNoTracking().FirstOrDefaultAsync(s => s.MaSV == id);

                // Xử lý hình ảnh
                if (HinhFile != null && HinhFile.Length > 0)
                {
                    // Xóa hình cũ
                    if (!string.IsNullOrEmpty(existingSinhVien.Hinh) && existingSinhVien.Hinh != "/images/no-image.jpg")
                    {
                        string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, existingSinhVien.Hinh.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Upload hình mới
                    string fileName = Path.GetFileNameWithoutExtension(HinhFile.FileName);
                    string extension = Path.GetExtension(HinhFile.FileName);
                    string newFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";

                    string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "sinhvien");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    string filePath = Path.Combine(uploadPath, newFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await HinhFile.CopyToAsync(stream);
                    }

                    sinhVien.Hinh = "/images/sinhvien/" + newFileName;
                }
                else
                {
                    sinhVien.Hinh = existingSinhVien.Hinh;
                }

                _context.Update(sinhVien);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cập nhật sinh viên thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: SinhVien/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinhVien = await _context.SinhViens
                .Include(s => s.NganhHoc)
                .FirstOrDefaultAsync(m => m.MaSV == id);
            if (sinhVien == null)
            {
                return NotFound();
            }

            return View(sinhVien);
        }

        // POST: SinhVien/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var sinhVien = await _context.SinhViens.FindAsync(id);
            if (sinhVien != null)
            {
                // Xóa hình nếu có
                if (!string.IsNullOrEmpty(sinhVien.Hinh) && sinhVien.Hinh != "/images/no-image.jpg")
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, sinhVien.Hinh.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.SinhViens.Remove(sinhVien);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa sinh viên thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
        // GET: SinhVien/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinhVien = await _context.SinhViens
                .Include(s => s.NganhHoc)
                .Include(s => s.DangKys)
                    .ThenInclude(dk => dk.ChiTietDangKys)
                        .ThenInclude(ct => ct.HocPhan)
                .FirstOrDefaultAsync(m => m.MaSV == id);

            if (sinhVien == null)
            {
                return NotFound();
            }

            return View(sinhVien);
        }
    }
}