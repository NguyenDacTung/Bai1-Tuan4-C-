using Bai_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bai_1
{
    public partial class TimKiem : Form
    {
        private Model1 db;

        public TimKiem()
        {
            InitializeComponent();
        }

        private void TimKiem_Load(object sender, EventArgs e)
        {
            db = new Model1();
            cbbKhoa.DataSource = db.Faculties.ToList();
            cbbKhoa.DisplayMember = "FacultyName";
            cbbKhoa.ValueMember = "FacultyID";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            string hoten = txtHoten.Text.Trim();
            int? khoaID = cbbKhoa.SelectedValue as int?;

            var query = db.Students.AsQueryable();

            if (!string.IsNullOrEmpty(mssv))
                query = query.Where(s => s.StudentID.Contains(mssv));
            if (!string.IsNullOrEmpty(hoten))
                query = query.Where(s => s.StudentName.Contains(hoten));
            if (khoaID != null)
                query = query.Where(s => s.FacultyID == khoaID);

            var result = query.ToList();
            FillResult(result);
            txtSoKetQua.Text = result.Count.ToString();
        }

        private void FillResult(List<Student> list)
        {
            dgvKetQua.Rows.Clear();
            foreach (var s in list)
            {
                int index = dgvKetQua.Rows.Add();
                dgvKetQua.Rows[index].Cells[0].Value = s.StudentID;
                dgvKetQua.Rows[index].Cells[1].Value = s.StudentName;
                dgvKetQua.Rows[index].Cells[2].Value = s.Gioitinh;
                dgvKetQua.Rows[index].Cells[3].Value = s.AverageScore;
                dgvKetQua.Rows[index].Cells[4].Value = s.Faculty.FacultyName;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtMSSV.Clear();
            txtHoten.Clear();
            cbbKhoa.SelectedIndex = 0;
            dgvKetQua.Rows.Clear();
            txtSoKetQua.Clear();
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
