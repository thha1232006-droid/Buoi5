using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Buoi5
{
    public partial class Form1 : Form
    {
        private int _selectedId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents(bool onlyPassed = false)
        {
            try
            {
                using var db = new AppDbContext();

                var query = db.Students.AsNoTracking().AsQueryable();

                if (onlyPassed)
                {
                    query = query.Where(s => s.Grade >= 5.0);
                }

                var data = query
                    .OrderBy(s => s.Id)
                    .Select(s => new
                    {
                        s.Id,
                        HoTen = s.FullName,
                        Diem = s.Grade
                    })
                    .ToList();

                dgvSinhVien.DataSource = data;

                if (dgvSinhVien.Columns["Id"] != null)
                    dgvSinhVien.Columns["Id"].HeaderText = "Mã SV";
                if (dgvSinhVien.Columns["HoTen"] != null)
                    dgvSinhVien.Columns["HoTen"].HeaderText = "Họ tên";
                if (dgvSinhVien.Columns["Diem"] != null)
                    dgvSinhVien.Columns["Diem"].HeaderText = "Điểm";

                SetStatus(
                    onlyPassed
                        ? $"Đang lọc {data.Count} sinh viên đạt (>= 5.0)."
                        : $"Đã tải {data.Count} sinh viên.",
                    isError: false);
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi tải dữ liệu: " + ex.Message, isError: true);
            }
        }

        private bool TryGetInput(out string fullName, out double grade)
        {
            fullName = txtHoTen.Text.Trim();
            grade = 0;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                SetStatus("Vui lòng nhập họ tên sinh viên.", isError: true);
                txtHoTen.Focus();
                return false;
            }

            if (!double.TryParse(txtDiem.Text.Trim(), out grade) || grade < 0 || grade > 10)
            {
                SetStatus("Điểm phải là số hợp lệ trong khoảng 0 - 10.", isError: true);
                txtDiem.Focus();
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!TryGetInput(out string fullName, out double grade))
                return;

            try
            {
                using var db = new AppDbContext();
                var student = new Student
                {
                    FullName = fullName,
                    Grade = grade
                };

                db.Students.Add(student);
                db.SaveChanges();

                ResetForm();
                LoadStudents();
                SetStatus("Thêm sinh viên thành công.", isError: false);
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi thêm sinh viên: " + ex.Message, isError: true);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedId <= 0)
            {
                SetStatus("Hãy chọn sinh viên cần sửa trên bảng.", isError: true);
                return;
            }

            if (!TryGetInput(out string fullName, out double grade))
                return;

            try
            {
                using var db = new AppDbContext();
                var student = db.Students.FirstOrDefault(s => s.Id == _selectedId);
                if (student == null)
                {
                    SetStatus("Không tìm thấy sinh viên trong CSDL.", isError: true);
                    LoadStudents();
                    return;
                }

                student.FullName = fullName;
                student.Grade = grade;
                db.SaveChanges();

                LoadStudents();
                SetStatus("Cập nhật sinh viên thành công.", isError: false);
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi sửa sinh viên: " + ex.Message, isError: true);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedId <= 0)
            {
                SetStatus("Hãy chọn sinh viên cần xóa trên bảng.", isError: true);
                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using var db = new AppDbContext();
                var student = db.Students.FirstOrDefault(s => s.Id == _selectedId);
                if (student == null)
                {
                    SetStatus("Sinh viên không tồn tại.", isError: true);
                    LoadStudents();
                    return;
                }

                db.Students.Remove(student);
                db.SaveChanges();

                ResetForm();
                LoadStudents();
                SetStatus("Xóa sinh viên thành công.", isError: false);
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi xóa sinh viên: " + ex.Message, isError: true);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            ResetForm();
            LoadStudents(onlyPassed: false);
        }

        private void btnLocDat_Click(object sender, EventArgs e)
        {
            LoadStudents(onlyPassed: true);
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null || dgvSinhVien.CurrentRow.DataBoundItem == null)
                return;

            var row = dgvSinhVien.CurrentRow;
            if (row.Cells["Id"]?.Value != null &&
                int.TryParse(row.Cells["Id"].Value.ToString(), out int id))
            {
                _selectedId = id;
                txtHoTen.Text = row.Cells["HoTen"]?.Value?.ToString() ?? string.Empty;
                txtDiem.Text = row.Cells["Diem"]?.Value?.ToString() ?? string.Empty;
            }
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtHoTen.Clear();
            txtDiem.Clear();
            txtHoTen.Focus();
        }

        private void SetStatus(string message, bool isError)
        {
            lblTrangThai.Text = message;
            lblTrangThai.ForeColor = isError ? Color.Crimson : Color.DarkGreen;
        }
    }
}