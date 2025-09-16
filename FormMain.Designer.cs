namespace Assignment4._2
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            txtStudentId = new TextBox();
            StudentId = new Label();
            txtStudentName = new TextBox();
            StudentName = new Label();
            txtGPA = new TextBox();
            StudentGPA = new Label();
            txtMajor = new TextBox();
            StudentMajor = new Label();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSaveTopStudent = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(555, 211);
            dataGridView1.TabIndex = 0;
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(606, 21);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(125, 27);
            txtStudentId.TabIndex = 1;
            txtStudentId.TextChanged += txtStudentId_TextChanged;
            // 
            // StudentId
            // 
            StudentId.AutoSize = true;
            StudentId.Location = new Point(606, 51);
            StudentId.Name = "StudentId";
            StudentId.Size = new Size(79, 20);
            StudentId.TabIndex = 2;
            StudentId.Text = "Student ID";
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(606, 90);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(125, 27);
            txtStudentName.TabIndex = 3;
            txtStudentName.TextChanged += txtStudentName_TextChanged;
            // 
            // StudentName
            // 
            StudentName.AutoSize = true;
            StudentName.Location = new Point(606, 120);
            StudentName.Name = "StudentName";
            StudentName.Size = new Size(104, 20);
            StudentName.TabIndex = 4;
            StudentName.Text = "Student Name";
            // 
            // txtGPA
            // 
            txtGPA.Location = new Point(606, 167);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(125, 27);
            txtGPA.TabIndex = 5;
            txtGPA.TextChanged += txtGPA_TextChanged;
            // 
            // StudentGPA
            // 
            StudentGPA.AutoSize = true;
            StudentGPA.Location = new Point(606, 197);
            StudentGPA.Name = "StudentGPA";
            StudentGPA.Size = new Size(91, 20);
            StudentGPA.TabIndex = 6;
            StudentGPA.Text = "Student GPA";
            // 
            // txtMajor
            // 
            txtMajor.Location = new Point(606, 238);
            txtMajor.Name = "txtMajor";
            txtMajor.Size = new Size(125, 27);
            txtMajor.TabIndex = 7;
            txtMajor.TextChanged += txtMajor_TextChanged;
            // 
            // StudentMajor
            // 
            StudentMajor.AutoSize = true;
            StudentMajor.Location = new Point(606, 268);
            StudentMajor.Name = "StudentMajor";
            StudentMajor.Size = new Size(103, 20);
            StudentMajor.TabIndex = 8;
            StudentMajor.Text = "Student Major";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(40, 314);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(124, 29);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(189, 314);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(118, 29);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete Student";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnSaveTopStudent
            // 
            btnSaveTopStudent.Location = new Point(345, 314);
            btnSaveTopStudent.Name = "btnSaveTopStudent";
            btnSaveTopStudent.Size = new Size(166, 29);
            btnSaveTopStudent.TabIndex = 11;
            btnSaveTopStudent.Text = "Save Top GPA student";
            btnSaveTopStudent.UseVisualStyleBackColor = true;
            btnSaveTopStudent.Click += btnSaveTopStudent_Click_1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSaveTopStudent);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(StudentMajor);
            Controls.Add(txtMajor);
            Controls.Add(StudentGPA);
            Controls.Add(txtGPA);
            Controls.Add(StudentName);
            Controls.Add(txtStudentName);
            Controls.Add(StudentId);
            Controls.Add(txtStudentId);
            Controls.Add(dataGridView1);
            Name = "FormMain";
            Text = "FormMain";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtStudentId;
        private Label StudentId;
        private TextBox txtStudentName;
        private Label StudentName;
        private TextBox txtGPA;
        private Label StudentGPA;
        private TextBox txtMajor;
        private Label StudentMajor;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSaveTopStudent;
    }
}