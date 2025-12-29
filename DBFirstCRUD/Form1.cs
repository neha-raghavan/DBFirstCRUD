using DBFirstCRUD.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBFirstCRUD
{
    public partial class Form1 : Form
    {
        int id = 0;
        Student model=new Student();
        DBFirstEntities dB = new DBFirstEntities();
        public Form1()
        {
            InitializeComponent();
            bindGridView();
        }

        void bindGridView()
        {
            dataGridView1.DataSource = dB.Students.ToList<Student>();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            model.Name=txtName.Text.Trim();
            model.Gender=cmbGender.SelectedItem.ToString();
            model.Age=Convert.ToInt32(txtAge.Text.Trim());
            model.Standard=Convert.ToInt32(txtClass.Text.Trim());
            dB.Students.Add(model); 
            int a=dB.SaveChanges();
            if(a>0)
            {
                MessageBox.Show("Data Inserted Successfully !!","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                bindGridView();
                ResetControls();
            }
            else
            {
                MessageBox.Show("Data Insertion Failed !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }
        void ResetControls()
        {
            txtName.Clear();
            txtClass.Clear();
            txtAge.Clear();
            cmbGender.SelectedItem = null;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetControls();
        }

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
            model=dB.Students.Where(x=>x.ID==id).FirstOrDefault();
            txtName.Text = model.Name;
            txtClass.Text = model.Standard.ToString();
            txtAge.Text = model.Age.ToString();
            cmbGender.SelectedItem = model.Gender.ToString();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            model.ID = id;
            model.Name = txtName.Text.Trim();
            model.Gender = cmbGender.SelectedItem.ToString();
            model.Age = Convert.ToInt32(txtAge.Text.Trim());
            model.Standard = Convert.ToInt32(txtClass.Text.Trim());
            dB.Entry(model).State = EntityState.Modified;
            int a = dB.SaveChanges();
            if (a > 0)
            {
                MessageBox.Show("Data Updated Successfully !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bindGridView();
                ResetControls();
            }
            else
            {
                MessageBox.Show("Data Updation Failed !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            model = dB.Students.Where(x => x.ID == id).FirstOrDefault();
            dB.Entry(model).State= EntityState.Deleted;
            int a = dB.SaveChanges();
            if (a > 0)
            {
                MessageBox.Show("Data Deleted Successfully !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bindGridView();
                ResetControls();
            }
            else
            {
                MessageBox.Show("Data Deletion Failed !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
