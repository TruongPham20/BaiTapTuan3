using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DanhSachTen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lvDanhSach.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDanhSach.SelectedItems[0];
                txtFirstName.Text = item.SubItems[0].Text;
                txtLastName.Text = item.SubItems[1].Text;
                txtPhone.Text = item.SubItems[2].Text;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if(txtFirstName.Text == "" || txtLastName.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }
            ListViewItem item = new ListViewItem(txtFirstName.Text);
            item.SubItems.Add(txtLastName.Text);
            item.SubItems.Add(txtPhone.Text);
            lvDanhSach.Items.Add(item);

            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if(lvDanhSach.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDanhSach.SelectedItems[0];
                item.SubItems[0].Text = txtFirstName.Text;
                item.SubItems[1].Text = txtLastName.Text;
                item.SubItems[2].Text = txtPhone.Text;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để sửa");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count > 0)
            {
                lvDanhSach.Items.Remove(lvDanhSach.SelectedItems[0]);
                txtFirstName.Clear();
                txtLastName.Clear();
                txtPhone.Clear();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục cần xóa");
            }
        }
    }
}
