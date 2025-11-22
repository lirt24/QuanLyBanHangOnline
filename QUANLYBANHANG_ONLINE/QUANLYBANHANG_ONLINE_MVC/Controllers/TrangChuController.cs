using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Net.Http; // <--- Thêm thư viện HttpClient
using Newtonsoft.Json; // <--- Thêm thư viện Json
using System.Threading.Tasks; // <--- Thêm thư viện Task (vì gọi API là bất đồng bộ)
using QUANLYBANHANG_ONLINE_MVC;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class TrangchuController : Controller
    {
        // 1. CHỈNH SỬA URL NÀY
        // Thay thế "XXXX" bằng số cổng (port) của project API của bạn
        // (Bạn có thể xem nó khi chạy API hoặc trong file launchSettings.json của API)
        private readonly string apiBaseUrl = "https://localhost:7007/api";

        // 2. Tạo một HttpClient để tái sử dụng
        // Chúng ta sẽ bỏ qua cảnh báo SSL cho việc test ở localhost
        private static readonly HttpClient httpClient;

        static TrangchuController()
        {
            var handler = new HttpClientHandler
            {
                // Tắt kiểm tra SSL (chỉ dùng cho LẬP TRÌNH, không dùng khi deploy)
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            httpClient = new HttpClient(handler);
        }

        // 3. Sửa hàm Index() để "gọi" API
        public async Task<ActionResult> Index()
        {
            // === Lấy Danh mục từ API ===
            List<tbDANHMUC> danhSachDM = new List<tbDANHMUC>();
            try
            {
                // Gọi đến .../api/DanhMucs
                var responseDM = await httpClient.GetAsync($"{apiBaseUrl}/DanhMucs");
                if (responseDM.IsSuccessStatusCode)
                {
                    var jsonData = await responseDM.Content.ReadAsStringAsync();
                    danhSachDM = JsonConvert.DeserializeObject<List<tbDANHMUC>>(jsonData);
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nếu không kết nối được API
                ViewBag.ApiError = "Không thể kết nối đến API Danh mục: " + ex.Message;
            }

            // === Lấy Sản phẩm từ API ===
            List<tbSANPHAM> danhSachSP = new List<tbSANPHAM>();
            try
            {
                // Gọi đến .../api/SanPhams
                var responseSP = await httpClient.GetAsync($"{apiBaseUrl}/SanPhams");
                if (responseSP.IsSuccessStatusCode)
                {
                    var jsonData = await responseSP.Content.ReadAsStringAsync();
                    danhSachSP = JsonConvert.DeserializeObject<List<tbSANPHAM>>(jsonData);
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nếu không kết nối được API
                ViewBag.ApiError = "Không thể kết nối đến API Sản phẩm: " + ex.Message;
            }

            // === Gửi 2 danh sách ra View (giống hệt cách làm của bạn ở bài Web Forms) ===
            ViewBag.DanhSachSanPham = danhSachSP;
            ViewBag.DanhSachDanhMuc = danhSachDM;

            return View();
        }

        // 4. Sửa hàm Details() để "gọi" API
        public async Task<ActionResult> Details(int id)
        {
            tbSANPHAM sanPham = null;
            try
            {
                // Gọi đến .../api/SanPhams/5 (ví dụ)
                var response = await httpClient.GetAsync($"{apiBaseUrl}/SanPhams/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    sanPham = JsonConvert.DeserializeObject<tbSANPHAM>(jsonData);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ApiError = "Không thể kết nối đến API Chi tiết: " + ex.Message;
            }

            if (sanPham == null)
            {
                // return HttpNotFound();
                ViewBag.ErrorMessage = "Không tìm thấy sản phẩm hoặc API lỗi.";
                return View(); // Trả về view rỗng để hiển thị lỗi
            }

            return View(sanPham); // Trả về 1 sản phẩm cho View
        }
    }
}