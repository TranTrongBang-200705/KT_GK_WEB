using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KT_GK_WEB.Data;
using KT_GK_WEB.Models;
using Newtonsoft.Json;
using System.Globalization;

namespace KT_GK_WEB.Controllers
{
    public class HocPhanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HocPhanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /HocPhan/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để xem danh sách đăng ký!";
                return RedirectToAction("Login", "Account");
            }

            // Lấy tất cả đăng ký học phần (Admin thấy tất cả, User chỉ thấy của mình)
            var role = HttpContext.Session.GetString("Role");

            IQueryable<DangKy> query = _context.DangKys
                .Include(d => d.SinhVien)
                .Include(d => d.ChiTietDangKys)
                    .ThenInclude(ct => ct.HocPhan)
                .OrderByDescending(d => d.NgayDK);

            // Nếu là User (sinh viên) thì chỉ xem của mình
            if (role == "User")
            {
                query = query.Where(d => d.MaSV == username);
            }

            var danhSachDangKy = await query.ToListAsync();
            return View(danhSachDangKy);
        }

        // GET: /HocPhan/DangKy
        [HttpGet]
        public IActionResult DangKy()
        {
            // Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đăng ký học phần!";
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin sinh viên
            var sinhVien = _context.SinhViens
                .FirstOrDefault(s => s.MaSV == username);

            if (sinhVien == null)
            {
                ViewBag.MaSV = username;
                ViewBag.HoTen = HttpContext.Session.GetString("FullName") ?? username;
            }
            else
            {
                ViewBag.MaSV = sinhVien.MaSV;
                ViewBag.HoTen = sinhVien.HoTen;
            }

            // Lấy danh sách học phần
            var hocPhans = _context.HocPhans.ToList();
            return View(hocPhans);
        }

        // POST: /HocPhan/ThemVaoGio - ĐÃ SỬA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemVaoGio(string maHP)
        {
            // Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin học phần
            var hocPhan = _context.HocPhans.Find(maHP);
            if (hocPhan == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy học phần!";
                return RedirectToAction("DangKy");
            }

            // Lấy giỏ đăng ký từ Session
            var gioDangKy = HttpContext.Session.GetString("GioDangKy");
            List<dynamic> dsHocPhan;

            if (string.IsNullOrEmpty(gioDangKy))
            {
                dsHocPhan = new List<dynamic>();
            }
            else
            {
                dsHocPhan = JsonConvert.DeserializeObject<List<dynamic>>(gioDangKy) ?? new List<dynamic>();
            }

            // Kiểm tra học phần đã có trong giỏ chưa
            if (dsHocPhan.Any(x => x.MaHP == maHP))
            {
                TempData["ErrorMessage"] = "Học phần đã có trong giỏ đăng ký!";
                return RedirectToAction("DangKy");
            }

            // Thêm vào giỏ
            dsHocPhan.Add(new
            {
                MaHP = hocPhan.MaHP,
                TenHP = hocPhan.TenHP,
                SoTinChi = hocPhan.SoTinChi ?? 0
            });

            // Lưu lại Session
            HttpContext.Session.SetString("GioDangKy", JsonConvert.SerializeObject(dsHocPhan));

            TempData["SuccessMessage"] = $"Thêm học phần {hocPhan.TenHP} thành công!";
            return RedirectToAction("DangKy");
        }

        // GET: /HocPhan/GioDangKy
        [HttpGet]
        public IActionResult GioDangKy()
        {
            // Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để xem giỏ đăng ký!";
                return RedirectToAction("Login", "Account");
            }

            // Lấy giỏ đăng ký từ Session
            var gioDangKy = HttpContext.Session.GetString("GioDangKy");
            List<dynamic> dsHocPhan;

            if (string.IsNullOrEmpty(gioDangKy))
            {
                dsHocPhan = new List<dynamic>();
            }
            else
            {
                dsHocPhan = JsonConvert.DeserializeObject<List<dynamic>>(gioDangKy) ?? new List<dynamic>();
            }

            // Lấy thông tin sinh viên
            var sinhVien = _context.SinhViens
                .FirstOrDefault(s => s.MaSV == username);

            ViewBag.MaSV = username;
            ViewBag.HoTen = sinhVien?.HoTen ?? HttpContext.Session.GetString("FullName") ?? username;
            ViewBag.NgayDK = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            ViewBag.DanhSachHocPhan = dsHocPhan;
            ViewBag.TongSoTinChi = dsHocPhan.Sum(x => (int?)x.SoTinChi ?? 0);

            return View();
        }

        // POST: /HocPhan/XoaKhoiGio
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaKhoiGio(string maHP)
        {
            // Lấy giỏ đăng ký từ Session
            var gioDangKy = HttpContext.Session.GetString("GioDangKy");
            if (string.IsNullOrEmpty(gioDangKy))
            {
                return RedirectToAction("DangKy");
            }

            var dsHocPhan = JsonConvert.DeserializeObject<List<dynamic>>(gioDangKy) ?? new List<dynamic>();

            // Xóa học phần khỏi giỏ
            dsHocPhan.RemoveAll(x => x.MaHP == maHP);

            // Lưu lại Session
            HttpContext.Session.SetString("GioDangKy", JsonConvert.SerializeObject(dsHocPhan));

            TempData["SuccessMessage"] = "Đã xóa học phần khỏi giỏ đăng ký!";
            return RedirectToAction("GioDangKy");
        }

        // POST: /HocPhan/LuuDangKy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LuuDangKy()
        {
            // Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Account");
            }

            // Lấy giỏ đăng ký từ Session
            var gioDangKy = HttpContext.Session.GetString("GioDangKy");
            if (string.IsNullOrEmpty(gioDangKy))
            {
                TempData["ErrorMessage"] = "Giỏ đăng ký trống!";
                return RedirectToAction("GioDangKy");
            }

            var dsHocPhan = JsonConvert.DeserializeObject<List<dynamic>>(gioDangKy);
            if (dsHocPhan == null || dsHocPhan.Count == 0)
            {
                TempData["ErrorMessage"] = "Không có học phần nào để đăng ký!";
                return RedirectToAction("GioDangKy");
            }

            try
            {
                // KIỂM TRA SỐ LƯỢNG TRƯỚC KHI LƯU
                foreach (var hp in dsHocPhan)
                {
                    string maHP = hp.MaHP;
                    var hocPhan = await _context.HocPhans.FindAsync(maHP);

                    if (hocPhan == null)
                    {
                        TempData["ErrorMessage"] = $"Học phần {maHP} không tồn tại!";
                        return RedirectToAction("GioDangKy");
                    }

                    if (hocPhan.SoLuongDuKien <= 0)
                    {
                        TempData["ErrorMessage"] = $"Học phần {hocPhan.TenHP} đã hết chỗ!";
                        return RedirectToAction("GioDangKy");
                    }
                }

                // Tạo đăng ký mới
                var dangKy = new DangKy
                {
                    MaSV = username,
                    NgayDK = DateTime.Now
                };

                _context.DangKys.Add(dangKy);
                await _context.SaveChangesAsync();

                // Thêm chi tiết đăng ký và GIẢM SỐ LƯỢNG
                foreach (var hp in dsHocPhan)
                {
                    string maHP = hp.MaHP;

                    // Thêm chi tiết đăng ký
                    var chiTiet = new ChiTietDangKy
                    {
                        MaDK = dangKy.MaDK,
                        MaHP = maHP
                    };
                    _context.ChiTietDangKys.Add(chiTiet);

                    // GIẢM SỐ LƯỢNG DỰ KIẾN ĐI 1
                    var hocPhan = await _context.HocPhans.FindAsync(maHP);
                    if (hocPhan != null)
                    {
                        hocPhan.SoLuongDuKien -= 1;
                        _context.HocPhans.Update(hocPhan);
                    }
                }

                await _context.SaveChangesAsync();

                // Xóa giỏ đăng ký khỏi Session
                HttpContext.Session.Remove("GioDangKy");

                TempData["SuccessMessage"] = "Đăng ký học phần thành công!";
                return RedirectToAction("DangKyThanhCong", new { id = dangKy.MaDK });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
                return RedirectToAction("GioDangKy");
            }
        }

        // GET: /HocPhan/DangKyThanhCong/5
        [HttpGet]
        public IActionResult DangKyThanhCong(int id)
        {
            var dangKy = _context.DangKys
                .Include(d => d.SinhVien)
                .Include(d => d.ChiTietDangKys)
                    .ThenInclude(ct => ct.HocPhan)
                .FirstOrDefault(d => d.MaDK == id);

            if (dangKy == null)
            {
                return NotFound();
            }

            return View(dangKy);
        }

        // GET: /HocPhan/LichSuDangKy
        [HttpGet]
        public IActionResult LichSuDangKy()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            var lichSu = _context.DangKys
                .Include(d => d.SinhVien)
                .Include(d => d.ChiTietDangKys)
                    .ThenInclude(ct => ct.HocPhan)
                .Where(d => d.MaSV == username)
                .OrderByDescending(d => d.NgayDK)
                .ToList();

            return View(lichSu);
        }
    }
}