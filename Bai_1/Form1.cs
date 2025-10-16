using Bai_1.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Bai_1
{
    public partial class Form1 : Form
    {
        private Model1 studentDB;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            studentDB = new Model1();
            List<Student> listStudent = studentDB.Students.ToList();
            List<Faculty> listFaculty = studentDB.Faculties.ToList();

            FillCBBFaculty(listFaculty);
            FillDgvStudent(listStudent);

            dgvSinhvien.CellClick += dgvSinhvien_CellClick;
        }

        private void FillDgvStudent(List<Student> listStudent)
        {
            dgvSinhvien.Rows.Clear();
            foreach (Student student in listStudent)
            {
                int indexRow = dgvSinhvien.Rows.Add();
                dgvSinhvien.Rows[indexRow].Cells[0].Value = student.StudentID;
                dgvSinhvien.Rows[indexRow].Cells[1].Value = student.StudentName;
                dgvSinhvien.Rows[indexRow].Cells[2].Value = student.Gioitinh;
                dgvSinhvien.Rows[indexRow].Cells[3].Value = student.AverageScore;
                dgvSinhvien.Rows[indexRow].Cells[4].Value = student.Faculty.FacultyName;
            }
        }

        private void FillCBBFaculty(List<Faculty> listFaculty)
        {
            cbbKhoa.DataSource = listFaculty;
            cbbKhoa.DisplayMember = "FacultyName";
            cbbKhoa.ValueMember = "FacultyID";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                    string.IsNullOrWhiteSpace(txtHoten.Text) ||
                    string.IsNullOrWhiteSpace(txtDTB.Text) ||
                    cbbKhoa.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                string id = txtMSSV.Text.Trim();
                if (studentDB.Students.Any(s => s.StudentID == id))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }

                Student newStu = new Student
                {
                    StudentID = id,
                    StudentName = txtHoten.Text.Trim(),
                    Gioitinh = rdoNam.Checked ? "Nam" : "Nữ",
                    AverageScore = float.Parse(txtDTB.Text),
                    FacultyID = (int)cbbKhoa.SelectedValue
                };

                studentDB.Students.Add(newStu);
                studentDB.SaveChanges();

                FillDgvStudent(studentDB.Students.ToList());
                MessageBox.Show("Thêm sinh viên thành công!");
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string id = txtMSSV.Text.Trim();
                Student stu = studentDB.Students.FirstOrDefault(s => s.StudentID == id);

                if (stu == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }

                stu.StudentName = txtHoten.Text.Trim();
                stu.Gioitinh = rdoNam.Checked ? "Nam" : "Nữ";
                stu.AverageScore = float.Parse(txtDTB.Text);
                stu.FacultyID = (int)cbbKhoa.SelectedValue;

                studentDB.SaveChanges();

                FillDgvStudent(studentDB.Students.ToList());
                MessageBox.Show("Cập nhật thành công!");
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string id = txtMSSV.Text.Trim();
                Student stu = studentDB.Students.FirstOrDefault(s => s.StudentID == id);

                if (stu == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên để xoá!");
                    return;
                }

                var confirm = MessageBox.Show("Bạn có chắc muốn xoá sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    studentDB.Students.Remove(stu);
                    studentDB.SaveChanges();

                    FillDgvStudent(studentDB.Students.ToList());
                    MessageBox.Show("Xoá thành công!");
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xoá: " + ex.Message);
            }
        }

        private void dgvSinhvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhvien.Rows[e.RowIndex];
                txtMSSV.Text = row.Cells[0].Value?.ToString();
                txtHoten.Text = row.Cells[1].Value?.ToString();
                string gt = row.Cells[2].Value?.ToString();
                if (gt == "Nam") rdoNam.Checked = true; else rdoNu.Checked = true;
                txtDTB.Text = row.Cells[3].Value?.ToString();

                string facultyName = row.Cells[4].Value?.ToString();
                cbbKhoa.SelectedIndex = cbbKhoa.FindStringExact(facultyName);
            }
        }
        private void btnQuanLyKhoa_Click(object sender, EventArgs e)
        {
            frmFalculty f = new frmFalculty();
            f.ShowDialog(); 
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem f = new TimKiem();
            f.ShowDialog();  
        }


        private void ClearInput()
        {
            txtMSSV.Clear();
            txtHoten.Clear();
            txtDTB.Clear();
            rdoNu.Checked = true;
            cbbKhoa.SelectedIndex = 0;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
