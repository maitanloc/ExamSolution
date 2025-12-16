using System;
using Exam.Core;
using NUnit.Framework;

namespace Exam.Tests
{
    [TestFixture]
    public class StudentGraderTests
    {
        private StudentGrader _grader;

        // ------------------------------------------------------------
        // PHƯƠNG THỨC SETUP - KHỞI TẠO ĐỐI TƯỢNG TRƯỚC MỖI TEST
        // ------------------------------------------------------------

        /// <summary>
        /// Phương thức Setup chạy trước mỗi test case
        /// Mục đích: Khởi tạo đối tượng StudentGrader để dùng chung cho tất cả test
        /// </summary>
        [SetUp]
        public void KhoiTaoDoiTuongGrader()
        {
            _grader = new StudentGrader();
        }

        // ------------------------------------------------------------
        // TEST CASE 1: KIỂM TRA ĐIỂM XUẤT SẮC (EXCELLENT)
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra khi nhập điểm 9.5 thì phải trả về "Excellent"
        /// Điểm từ 9.0 đến 10.0 được xếp loại Xuất Sắc
        /// </summary>
        [Test]
        public void KiemTra_Diem9_5_TraVe_XepLoai_Excellent()
        {
            // Arrange - Chuẩn bị dữ liệu đầu vào
            double diemNhapVao = 9.5;
            string xepLoaiMongDoi = "Excellent";

            // Act - Thực hiện hành động test
            string ketQuaThucTe = _grader.GetGrade(diemNhapVao);

            // Assert - Kiểm tra kết quả
            Assert.That(ketQuaThucTe, Is.EqualTo(xepLoaiMongDoi),
                $"✅ TEST PASSED: Điểm {diemNhapVao} phải xếp loại {xepLoaiMongDoi}");
        }

        // ------------------------------------------------------------
        // TEST CASE 2: KIỂM TRA ĐIỂM TỐT (GOOD)
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra khi nhập điểm 8.0 thì phải trả về "Good"
        /// Điểm từ 7.0 đến dưới 9.0 được xếp loại Tốt
        /// </summary>
        [Test]
        public void KiemTra_Diem8_0_TraVe_XepLoai_Good()
        {
            // Arrange
            double diemNhapVao = 8.0;
            string xepLoaiMongDoi = "Good";

            // Act
            string ketQuaThucTe = _grader.GetGrade(diemNhapVao);

            // Assert
            Assert.That(ketQuaThucTe, Is.EqualTo(xepLoaiMongDoi),
                $"✅ TEST PASSED: Điểm {diemNhapVao} phải xếp loại {xepLoaiMongDoi}");
        }

        // ------------------------------------------------------------
        // TEST CASE 3: KIỂM TRA ĐIỂM TRUNG BÌNH (AVERAGE)
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra khi nhập điểm 6.0 thì phải trả về "Average"
        /// Điểm từ 5.0 đến dưới 7.0 được xếp loại Trung Bình
        /// </summary>
        [Test]
        public void KiemTra_Diem6_0_TraVe_XepLoai_Average()
        {
            // Arrange
            double diemNhapVao = 6.0;
            string xepLoaiMongDoi = "Average";

            // Act
            string ketQuaThucTe = _grader.GetGrade(diemNhapVao);

            // Assert
            Assert.That(ketQuaThucTe, Is.EqualTo(xepLoaiMongDoi),
                $"✅ TEST PASSED: Điểm {diemNhapVao} phải xếp loại {xepLoaiMongDoi}");
        }

        // ------------------------------------------------------------
        // TEST CASE 4: KIỂM TRA ĐIỂM KHÔNG ĐẠT (FAIL)
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra khi nhập điểm 4.0 thì phải trả về "Fail"
        /// Điểm dưới 5.0 được xếp loại Không Đạt
        /// </summary>
        [Test]
        public void KiemTra_Diem4_0_TraVe_XepLoai_Fail()
        {
            // Arrange
            double diemNhapVao = 4.0;
            string xepLoaiMongDoi = "Fail";

            // Act
            string ketQuaThucTe = _grader.GetGrade(diemNhapVao);

            // Assert
            Assert.That(ketQuaThucTe, Is.EqualTo(xepLoaiMongDoi),
                $"✅ TEST PASSED: Điểm {diemNhapVao} phải xếp loại {xepLoaiMongDoi}");
        }

        // ------------------------------------------------------------
        // TEST CASE 5: KIỂM TRA CÁC TRƯỜNG HỢP BIÊN (BOUNDARY CASES)
        // ------------------------------------------------------------

        /// <summary>
        /// Test này sử dụng [TestCase] để kiểm tra các trường hợp biên
        /// Kiểm tra các điểm nằm ở ranh giới giữa các mức xếp loại
        /// [TestCase] cho phép chạy nhiều test case trong một phương thức
        /// </summary>
        [TestCase(8.9, "Good", TestName = "Test_Bien_Điểm_8.9_Phải_Xếp_Loại_Good")]
        [TestCase(9.0, "Excellent", TestName = "Test_Bien_Điểm_9.0_Phải_Xếp_Loại_Excellent")]
        [TestCase(10.0, "Excellent", TestName = "Test_Bien_Điểm_10.0_Phải_Xếp_Loại_Excellent")]
        [TestCase(6.9, "Average", TestName = "Test_Bien_Điểm_6.9_Phải_Xếp_Loại_Average")]
        [TestCase(7.0, "Good", TestName = "Test_Bien_Điểm_7.0_Phải_Xếp_Loại_Good")]
        [TestCase(4.9, "Fail", TestName = "Test_Bien_Điểm_4.9_Phải_Xếp_Loại_Fail")]
        [TestCase(5.0, "Average", TestName = "Test_Bien_Điểm_5.0_Phải_Xếp_Loại_Average")]
        [TestCase(0.0, "Fail", TestName = "Test_Bien_Điểm_0.0_Phải_Xếp_Loại_Fail")]
        public void KiemTra_CacTruongHopBien(double diemNhapVao, string xepLoaiMongDoi)
        {
            // Act
            string ketQuaThucTe = _grader.GetGrade(diemNhapVao);

            // Assert
            Assert.That(ketQuaThucTe, Is.EqualTo(xepLoaiMongDoi),
                $"✅ TEST PASSED: Điểm {diemNhapVao} (biên) đúng là {xepLoaiMongDoi}");
        }

        // ------------------------------------------------------------
        // TEST CASE 6: KIỂM TRA NGOẠI LỆ KHI ĐIỂM ÂM
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra khi nhập điểm âm (-1.0)
        /// Hàm GetGrade phải ném ra ngoại lệ ArgumentOutOfRangeException
        /// Vì điểm số hợp lệ phải từ 0.0 đến 10.0
        /// </summary>
        [Test]
        public void KiemTra_DiemAm_Phai_Nem_NgoaiLe()
        {
            // Arrange - Chuẩn bị điểm không hợp lệ
            double diemKhongHopLe = -1.0;

            // Act & Assert - Kiểm tra có ném ngoại lệ không
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _grader.GetGrade(diemKhongHopLe),
                $"✅ TEST PASSED: Điểm {diemKhongHopLe} phải ném ngoại lệ");
        }

        // ------------------------------------------------------------
        // TEST CASE 7: KIỂM TRA NGOẠI LỆ KHI ĐIỂM LỚN HƠN 10
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra khi nhập điểm lớn hơn 10 (11.0)
        /// Hàm GetGrade phải ném ra ngoại lệ ArgumentOutOfRangeException
        /// Vì điểm số hợp lệ phải từ 0.0 đến 10.0
        /// </summary>
        [Test]
        public void KiemTra_DiemLonHon10_Phai_Nem_NgoaiLe()
        {
            // Arrange - Chuẩn bị điểm không hợp lệ
            double diemKhongHopLe = 11.0;

            // Act & Assert - Kiểm tra có ném ngoại lệ không
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _grader.GetGrade(diemKhongHopLe),
                $"✅ TEST PASSED: Điểm {diemKhongHopLe} phải ném ngoại lệ");
        }

        // ------------------------------------------------------------
        // TEST CASE 8: KIỂM TRA THÔNG ĐIỆP NGOẠI LỆ CHÍNH XÁC
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra không chỉ có ngoại lệ mà còn kiểm tra thông điệp lỗi
        /// Khi nhập điểm không hợp lệ, thông điệp lỗi phải chứa "Score must be between 0 and 10"
        /// </summary>
        [Test]
        public void KiemTra_ThongDiepNgoaiLe_Chua_Chuoi_CanTim()
        {
            // Arrange
            double diemKhongHopLe = -5.0;

            // Act & Assert - Kiểm tra ngoại lệ và thông điệp
            var ngoaiLe = Assert.Throws<ArgumentOutOfRangeException>(() =>
                _grader.GetGrade(diemKhongHopLe));

            // Kiểm tra thông điệp lỗi có chứa chuỗi mong đợi
            Assert.That(ngoaiLe.Message, Does.Contain("Score must be between 0 and 10"),
                $"✅ TEST PASSED: Thông điệp lỗi chính xác");
        }

        // ------------------------------------------------------------
        // TEST CASE 9: KIỂM TRA CÁC TRƯỜNG HỢP ĐẶC BIỆT
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra một số trường hợp đặc biệt
        /// Sử dụng [TestCase] để kiểm tra nhiều giá trị khác nhau
        /// </summary>
        [TestCase(9.8, "Excellent", TestName = "Test_DacBiet_Điểm_9.8_Excellent")]
        [TestCase(7.5, "Good", TestName = "Test_DacBiet_Điểm_7.5_Good")]
        [TestCase(5.5, "Average", TestName = "Test_DacBiet_Điểm_5.5_Average")]
        [TestCase(2.5, "Fail", TestName = "Test_DacBiet_Điểm_2.5_Fail")]
        [TestCase(1.0, "Fail", TestName = "Test_DacBiet_Điểm_1.0_Fail")]
        public void KiemTra_CacTruongHopDacBiet(double diemNhapVao, string xepLoaiMongDoi)
        {
            // Act
            string ketQuaThucTe = _grader.GetGrade(diemNhapVao);

            // Assert
            Assert.That(ketQuaThucTe, Is.EqualTo(xepLoaiMongDoi),
                $"✅ TEST PASSED: Điểm đặc biệt {diemNhapVao} đúng là {xepLoaiMongDoi}");
        }

        // ------------------------------------------------------------
        // TEST CASE 10: KIỂM TRA TÍNH TOÀN VẸN CỦA PHÂN VÙNG ĐIỂM
        // ------------------------------------------------------------

        /// <summary>
        /// Test này kiểm tra tính toàn vẹn của các phân vùng điểm
        /// Mỗi phân vùng phải có kết quả xếp loại đúng
        /// </summary>
        [Test]
        public void KiemTra_ToanVen_PhanVung_Diem()
        {
            // Kiểm tra toàn bộ các phân vùng
            Assert.Multiple(() =>
            {
                // Phân vùng Excellent (9.0 - 10.0)
                Assert.That(_grader.GetGrade(9.1), Is.EqualTo("Excellent"), "9.1 phải là Excellent");
                Assert.That(_grader.GetGrade(9.9), Is.EqualTo("Excellent"), "9.9 phải là Excellent");

                // Phân vùng Good (7.0 - 8.9)
                Assert.That(_grader.GetGrade(7.1), Is.EqualTo("Good"), "7.1 phải là Good");
                Assert.That(_grader.GetGrade(8.8), Is.EqualTo("Good"), "8.8 phải là Good");

                // Phân vùng Average (5.0 - 6.9)
                Assert.That(_grader.GetGrade(5.1), Is.EqualTo("Average"), "5.1 phải là Average");
                Assert.That(_grader.GetGrade(6.8), Is.EqualTo("Average"), "6.8 phải là Average");

                // Phân vùng Fail (0.0 - 4.9)
                Assert.That(_grader.GetGrade(0.1), Is.EqualTo("Fail"), "0.1 phải là Fail");
                Assert.That(_grader.GetGrade(4.8), Is.EqualTo("Fail"), "4.8 phải là Fail");
            });
        }
    }
}