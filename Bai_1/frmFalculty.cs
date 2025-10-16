using Bai_1.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Bai_1
{
    public partial class frmFalculty : Form
    {
        private Model1 db;


        public frmFalculty()
        {
            InitializeComponent();
        }

        private void frmFaculty_Load(object sender, EventArgs e)
        {
            db = new Model1();
            LoadFacultyData();
            dgvKhoa.CellClick += dgvKhoa_CellClick;
        }

        private void LoadFacultyData()
        {
            dgvKhoa.Rows.Clear();
            foreach (var f in db.Faculties.ToList())
            {
                int index = dgvKhoa.Rows.Add();
                dgvKhoa.Rows[index].Cells[0].Value = f.FacultyID;
                dgvKhoa.Rows[index].Cells[1].Value = f.FacultyName;
                dgvKhoa.Rows[index].Cells[2].Value = f.TotalProfessor;
            }
        }

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            try
            {
                string idText = txtMaKhoa.Text.Trim();
                if (string.IsNullOrEmpty(idText) || string.IsNullOrEmpty(txtTenKhoa.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                int id = int.Parse(idText);
                Faculty f = db.Faculties.FirstOrDefault(x => x.FacultyID == id);

                if (f == null)
                {
                    Faculty newF = new Faculty
                    {
                        FacultyID = id,
                        FacultyName = txtTenKhoa.Text.Trim(),
                        TotalProfessor = int.Parse(txtTongSoGS.Text)
                    };
                    db.Faculties.Add(newF);
                }
                else
                {
                    f.FacultyName = txtTenKhoa.Text.Trim();
                    f.TotalProfessor = int.Parse(txtTongSoGS.Text);
                }

                db.SaveChanges();
                LoadFacultyData();
                MessageBox.Show("Lưu thông tin thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtMaKhoa.Text);
                Faculty f = db.Faculties.FirstOrDefault(x => x.FacultyID == id);
                if (f == null)
                {
                    MessageBox.Show("Không tìm thấy khoa để xóa!");
                    return;
                }

                var confirm = MessageBox.Show("Bạn có chắc muốn xóa khoa này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    db.Faculties.Remove(f);
                    db.SaveChanges();
                    LoadFacultyData();
                    MessageBox.Show("Đã xóa thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaKhoa.Text = dgvKhoa.Rows[e.RowIndex].Cells[0].Value?.ToString();
                txtTenKhoa.Text = dgvKhoa.Rows[e.RowIndex].Cells[1].Value?.ToString();
                txtTongSoGS.Text = dgvKhoa.Rows[e.RowIndex].Cells[2].Value?.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
