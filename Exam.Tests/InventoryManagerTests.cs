using System;
using System.Collections.Generic;
using Exam.Core;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Exam.Tests
{
    [TestFixture]
    public class InventoryManagerTests
    {
        private InventoryManager _inventoryManager;

        /// <summary>
        /// Phương thức thiết lập trước mỗi test case
        /// Chức năng: Khởi tạo đối tượng InventoryManager mới trước mỗi test
        /// Lý do: Đảm bảo mỗi test case bắt đầu với trạng thái mới, tránh ảnh hưởng giữa các test
        /// </summary>
        [SetUp]
        public void KhoiTaoTruocMoiTest()
        {
            _inventoryManager = new InventoryManager();
        }

        /// <summary>
        /// Phương thức dọn dẹp sau mỗi test case
        /// Chức năng: Xóa toàn bộ dữ liệu trong kho hàng sau khi test hoàn thành
        /// Lý do: Đảm bảo test case tiếp theo không bị ảnh hưởng bởi dữ liệu từ test trước đó
        /// Vai trò trong bài test: Tạo môi trường test độc lập, đảm bảo tính ổn định của các test case
        /// </summary>
        [TearDown]
        public void DonDepSauMoiTest()
        {
            _inventoryManager.Clear();
            Console.WriteLine("✅ Đã xóa dữ liệu kho hàng sau khi test hoàn thành.");
        }

        // ===============================================
        // TEST CASE 1: THÊM 3 SẢN PHẨM VÀO KHO HÀNG
        // ===============================================

        /// <summary>
        /// Test case thêm 3 sản phẩm vào kho: "Apple", "Banana", "Orange"
        /// Chức năng: Kiểm tra khả năng thêm nhiều sản phẩm vào kho hàng
        /// Mục tiêu kiểm tra:
        /// 1. Số lượng sản phẩm trong kho phải bằng 3
        /// 2. Kho hàng phải chứa sản phẩm "Banana"
        /// Lý do test: Đảm bảo phương thức AddItem hoạt động chính xác và 
        /// phương thức GetItems trả về đầy đủ dữ liệu
        /// </summary>
        [Test]
        [Category("AddLogic")]
        public void ThemBaSanPham_VaoKhoHang()
        {
            // Arrange - Chuẩn bị dữ liệu test
            Console.WriteLine("🛒 Bắt đầu test thêm 3 sản phẩm vào kho hàng...");
            var sanPham1 = "Apple";
            var sanPham2 = "Banana";
            var sanPham3 = "Orange";

            // Act - Thực hiện hành động test
            Console.WriteLine($"📦 Thêm sản phẩm: {sanPham1}");
            _inventoryManager.AddItem(sanPham1);

            Console.WriteLine($"📦 Thêm sản phẩm: {sanPham2}");
            _inventoryManager.AddItem(sanPham2);

            Console.WriteLine($"📦 Thêm sản phẩm: {sanPham3}");
            _inventoryManager.AddItem(sanPham3);

            // Lấy danh sách sản phẩm từ kho hàng
            var danhSachSanPham = _inventoryManager.GetItems();

            // Assert - Kiểm tra kết quả
            Console.WriteLine($"🔍 Kiểm tra tổng số sản phẩm: {danhSachSanPham.Count}");

            // Kiểm tra 1: Số lượng sản phẩm phải bằng 3
            Assert.That(danhSachSanPham.Count, Is.EqualTo(3),
                "❌ Số lượng sản phẩm trong kho không đúng. Mong đợi: 3, Thực tế: " + danhSachSanPham.Count);

            // Kiểm tra 2: Kho hàng phải chứa sản phẩm "Banana"
            Assert.That(danhSachSanPham, Does.Contain("Banana"),
                "❌ Kho hàng không chứa sản phẩm 'Banana'");

            Console.WriteLine("✅ Test thêm 3 sản phẩm hoàn thành thành công!");
        }

        // ===============================================
        // TEST CASE 2: KIỂM TRA TÍNH DUY NHẤT CỦA DANH SÁCH
        // ===============================================

        /// <summary>
        /// Test case kiểm tra tính duy nhất của danh sách sản phẩm
        /// Chức năng: Kiểm tra xem hai danh sách sản phẩm giống nhau có được xem là tương đương không
        /// Mục tiêu kiểm tra:
        /// 1. Hai danh sách chứa cùng các phần tử (không quan tâm thứ tự) phải được coi là tương đương
        /// 2. Đảm bảo phương thức GetItems trả về bản copy, không phải tham chiếu đến danh sách gốc
        /// Lý do test: Kiểm tra tính toàn vẹn của dữ liệu và tính bảo mật (không cho phép thay đổi danh sách gốc từ bên ngoài)
        /// </summary>
        [Test]
        [Category("AddLogic")]
        public void KiemTraTinhDuyNhat_HaiDanhSachGiongNhau()
        {
            // Arrange - Chuẩn bị dữ liệu test
            Console.WriteLine("🔗 Bắt đầu test kiểm tra tính duy nhất của danh sách...");

            // Tạo danh sách 1
            var danhSach1 = new List<string> { "Laptop", "Mouse", "Keyboard" };

            // Tạo danh sách 2 (giống danh sách 1)
            var danhSach2 = new List<string> { "Keyboard", "Laptop", "Mouse" };

            Console.WriteLine("📝 Danh sách 1: " + string.Join(", ", danhSach1));
            Console.WriteLine("📝 Danh sách 2: " + string.Join(", ", danhSach2));

            // Thêm các sản phẩm từ danh sách 1 vào kho hàng
            Console.WriteLine("🔄 Thêm sản phẩm từ danh sách 1 vào kho hàng...");
            foreach (var sanPham in danhSach1)
            {
                _inventoryManager.AddItem(sanPham);
                Console.WriteLine($"   ➕ Thêm: {sanPham}");
            }

            // Act - Lấy danh sách sản phẩm từ kho hàng
            var danhSachTuKho = _inventoryManager.GetItems();

            Console.WriteLine("📊 Danh sách từ kho hàng: " + string.Join(", ", danhSachTuKho));

            // Assert - Kiểm tra tính tương đương của các danh sách
            Console.WriteLine("🔍 Kiểm tra tính tương đương giữa các danh sách...");

            // Sử dụng CollectionAssert.AreEquivalent để kiểm tra
            // Phương thức này kiểm tra hai collection có chứa cùng các phần tử không (không quan tâm thứ tự)
            CollectionAssert.AreEquivalent(danhSach1, danhSach2,
                "❌ Hai danh sách chứa cùng phần tử nhưng không được công nhận là tương đương");

            // Kiểm tra thêm: Danh sách từ kho hàng cũng phải tương đương với danh sách 1 và 2
            CollectionAssert.AreEquivalent(danhSachTuKho, danhSach1,
                "❌ Danh sách từ kho hàng không tương đương với danh sách gốc");

            Console.WriteLine("✅ Test tính duy nhất của danh sách hoàn thành thành công!");
        }

        // ===============================================
        // TEST CASE 3: KIỂM TRA CHỨC NĂNG TIỆN ÍCH
        // ===============================================

        /// <summary>
        /// Test case kiểm tra chức năng tiện ích của InventoryManager
        /// Chức năng: Kiểm tra các phương thức hỗ trợ như Clear() và trả về bản copy
        /// Mục tiêu kiểm tra:
        /// 1. Phương thức Clear() xóa toàn bộ dữ liệu trong kho
        /// 2. GetItems() trả về bản copy, không phải tham chiếu trực tiếp
        /// Lý do test: Đảm bảo tính bảo mật và tính toàn vẹn của dữ liệu kho hàng
        /// </summary>
        [Test]
        [Category("Utility")]
        public void KiemTraChucNangTienIch_XoaVaTraVeBanCopy()
        {
            // Arrange - Chuẩn bị dữ liệu test
            Console.WriteLine("🛠️ Bắt đầu test chức năng tiện ích...");

            // Thêm một số sản phẩm vào kho
            var sanPhamTest = new List<string> { "Monitor", "Printer", "Scanner" };
            foreach (var sanPham in sanPhamTest)
            {
                _inventoryManager.AddItem(sanPham);
                Console.WriteLine($"📦 Đã thêm: {sanPham}");
            }

            // Act 1: Lấy danh sách sản phẩm (bản copy)
            var danhSachBanDau = _inventoryManager.GetItems();
            Console.WriteLine($"📊 Số lượng sản phẩm ban đầu: {danhSachBanDau.Count}");

            // Thử xóa một phần tử từ danh sách copy
            danhSachBanDau.RemoveAt(0);
            Console.WriteLine($"🔄 Đã xóa 1 sản phẩm từ danh sách copy. Số lượng còn lại: {danhSachBanDau.Count}");

            // Lấy lại danh sách từ kho hàng
            var danhSachSauKhiXoaCopy = _inventoryManager.GetItems();
            Console.WriteLine($"📊 Số lượng sản phẩm trong kho sau khi xóa từ copy: {danhSachSauKhiXoaCopy.Count}");

            // Assert 1: Kiểm tra GetItems() trả về bản copy
            Assert.That(danhSachSauKhiXoaCopy.Count, Is.EqualTo(3),
                "❌ GetItems() không trả về bản copy! Dữ liệu gốc đã bị thay đổi từ bên ngoài.");

            // Act 2: Sử dụng phương thức Clear()
            Console.WriteLine("🧹 Đang xóa toàn bộ kho hàng...");
            _inventoryManager.Clear();

            var danhSachSauKhiXoa = _inventoryManager.GetItems();
            Console.WriteLine($"📊 Số lượng sản phẩm sau khi Clear(): {danhSachSauKhiXoa.Count}");

            // Assert 2: Kiểm tra Clear() hoạt động đúng
            Assert.That(danhSachSauKhiXoa.Count, Is.EqualTo(0),
                "❌ Phương thức Clear() không xóa hết dữ liệu trong kho hàng");

            Console.WriteLine("✅ Test chức năng tiện ích hoàn thành thành công!");
        }

        // ===============================================
        // TEST CASE 4: KIỂM TRA XỬ LÝ NGOẠI LỆ
        // ===============================================

        /// <summary>
        /// Test case kiểm tra xử lý ngoại lệ khi thêm sản phẩm không hợp lệ
        /// Chức năng: Kiểm tra phương thức AddItem() ném ngoại lệ khi đầu vào không hợp lệ
        /// Mục tiêu kiểm tra:
        /// 1. Khi thêm chuỗi rỗng hoặc null, phải ném ArgumentNullException
        /// 2. Đảm bảo tính ổn định của hệ thống khi nhận đầu vào không hợp lệ
        /// Lý do test: Phòng ngừa lỗi và đảm bảo tính bền vững của ứng dụng
        /// </summary>
        [Test]
        [Category("Utility")]
        public void ThemSanPhamKhongHopLe_PhaiNemNgoaiLe()
        {
            // Arrange - Chuẩn bị dữ liệu test không hợp lệ
            Console.WriteLine("⚠️ Bắt đầu test xử lý ngoại lệ...");

            // Test với chuỗi rỗng
            Console.WriteLine("🔍 Test thêm chuỗi rỗng...");

            // Assert - Kiểm tra ngoại lệ
            Assert.Throws<ArgumentNullException>(() =>
            {
                _inventoryManager.AddItem("");
            }, "❌ Không ném ngoại lệ khi thêm chuỗi rỗng");

            // Test với chuỗi chỉ chứa khoảng trắng
            Console.WriteLine("🔍 Test thêm chuỗi chỉ chứa khoảng trắng...");

            Assert.Throws<ArgumentNullException>(() =>
            {
                _inventoryManager.AddItem("   ");
            }, "❌ Không ném ngoại lệ khi thêm chuỗi chỉ chứa khoảng trắng");

            // Test với null
            Console.WriteLine("🔍 Test thêm null...");

            Assert.Throws<ArgumentNullException>(() =>
            {
                _inventoryManager.AddItem(null);
            }, "❌ Không ném ngoại lệ khi thêm null");

            Console.WriteLine("✅ Test xử lý ngoại lệ hoàn thành thành công!");
        }

        // ===============================================
        // TEST CASE 5: KIỂM TRA TÍNH NHẤT QUÁN CỦA DANH SÁCH
        // ===============================================

        /// <summary>
        /// Test case kiểm tra tính nhất quán của danh sách sản phẩm
        /// Chức năng: Kiểm tra danh sách trả về luôn theo thứ tự được thêm vào
        /// Mục tiêu kiểm tra:
        /// 1. Danh sách sản phẩm phải giữ nguyên thứ tự như khi được thêm vào
        /// 2. Đảm bảo tính nhất quán trong việc quản lý kho hàng
        /// Lý do test: Trong thực tế, thứ tự sản phẩm có thể quan trọng cho báo cáo hoặc hiển thị
        /// </summary>
        [Test]
        [Category("Utility")]
        public void KiemTraTinhNhatQuan_ThuTuSanPham()
        {
            // Arrange - Chuẩn bị dữ liệu test với thứ tự cụ thể
            Console.WriteLine("📋 Bắt đầu test tính nhất quán của danh sách...");

            var danhSachTheoThuTu = new List<string>
            {
                "First Product",
                "Second Product",
                "Third Product"
            };

            Console.WriteLine("📝 Thứ tự sản phẩm mong đợi: " + string.Join(" → ", danhSachTheoThuTu));

            // Act - Thêm sản phẩm theo thứ tự
            foreach (var sanPham in danhSachTheoThuTu)
            {
                _inventoryManager.AddItem(sanPham);
                Console.WriteLine($"   ➕ Đã thêm: {sanPham}");
            }

            var danhSachTuKho = _inventoryManager.GetItems();
            Console.WriteLine("📊 Thứ tự sản phẩm từ kho: " + string.Join(" → ", danhSachTuKho));

            // Assert - Kiểm tra thứ tự của danh sách
            Console.WriteLine("🔍 Kiểm tra thứ tự của danh sách...");

            for (int i = 0; i < danhSachTheoThuTu.Count; i++)
            {
                Assert.That(danhSachTuKho[i], Is.EqualTo(danhSachTheoThuTu[i]),
                    $"❌ Thứ tự sản phẩm không đúng ở vị trí {i}. " +
                    $"Mong đợi: '{danhSachTheoThuTu[i]}', Thực tế: '{danhSachTuKho[i]}'");
            }

            Console.WriteLine("✅ Test tính nhất quán của danh sách hoàn thành thành công!");
        }
    }
}