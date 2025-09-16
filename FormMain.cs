using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment4._2
{
    public partial class FormMain : Form
    {
        private List<Student> students = new List<Student>();
        public FormMain()
        {
            InitializeComponent();
            // Mock Data
            students.Add(new Student { StudentId = 1, StudentName = "Alice", GPA = 3.8, Major = "CS" });
            students.Add(new Student { StudentId = 2, StudentName = "Bob", GPA = 3.4, Major = "Math" });
            students.Add(new Student { StudentId = 3, StudentName = "Charlie", GPA = 3.9, Major = "Physics" });

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (int.TryParse(txtStudentId.Text, out int id) &&
                double.TryParse(txtGPA.Text, out double gpa) &&
                !string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                students.Add(new Student
                {
                    StudentId = id,
                    StudentName = txtStudentName.Text,
                    GPA = gpa,
                    Major = txtMajor.Text
                });

                RefreshGrid();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please enter valid student details.");
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var student = dataGridView1.CurrentRow.DataBoundItem as Student;
                if (student != null)
                {
                    var confirm = MessageBox.Show($"Delete {student.StudentName}?",
                        "Confirm Delete", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        students.Remove(student);
                        RefreshGrid();
                    }
                }
            }
        }

        private void btnSaveTopStudent_Click_1(object sender, EventArgs e)
        {
            if (students.Any())
            {
                var topStudent = students.OrderByDescending(s => s.GPA).First();
                string filePath = "TopStudent.txt";
                File.WriteAllText(filePath, $"Top Student: {topStudent.StudentName}, GPA: {topStudent.GPA}");
                MessageBox.Show($"Top student saved to {filePath}");
            }
        }

        private void ClearFields()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            txtGPA.Clear();
            txtMajor.Clear();
        }

     
        private void txtStudentId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGPA_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMajor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
