using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.Config;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.UI
{



    public partial class MainForm : Form
    {
        private readonly StudentService _studentService;
        private DataGridView dgvStudents;
        private Button btnAdd, btnUpdate, btnDelete, btnRefresh;
        private TextBox txtStudentId, txtName, txtAge, txtGrade;
        private Label lblStudentId, lblName, lblAge, lblGrade, lblTitle, lblStatus;
        private Panel pnlHeader, pnlForm, pnlButtons;
        private int _selectedId = 0;

        public MainForm()
        {
            _studentService = new StudentService();
            InitializeComponent();
            LoadStudents();
            TestDatabaseConnection();
        }

        private void InitializeComponent()
        {

            this.Text = $"{DbConfig.AppName} - GUI";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9F);


            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = ColorTranslator.FromHtml("#0D47A1")
            };

            lblTitle = new Label
            {
                Text = "📚 Student Management System",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblStatus = new Label
            {
                Text = "Version 1.0.0 | Philippine Grading System (75+ Passing)",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(20, 50)
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblStatus);


            pnlForm = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(350, 300),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 245, 245)
            };


            lblStudentId = new Label
            {
                Text = "Student ID:",
                Location = new Point(10, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            txtStudentId = new TextBox
            {
                Location = new Point(120, 18),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F)
            };


            lblName = new Label
            {
                Text = "Name:",
                Location = new Point(10, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            txtName = new TextBox
            {
                Location = new Point(120, 58),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F)
            };


            lblAge = new Label
            {
                Text = "Age:",
                Location = new Point(10, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            txtAge = new TextBox
            {
                Location = new Point(120, 98),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F)
            };


            lblGrade = new Label
            {
                Text = "Grade (0-100):",
                Location = new Point(10, 140),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            
            txtGrade = new TextBox
            {
                Location = new Point(120, 138),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F)
            };
            

            pnlForm.Controls.AddRange(new Control[] { 
                lblStudentId, txtStudentId, lblName, txtName, lblAge, txtAge, lblGrade, txtGrade 
            });


            pnlButtons = new Panel
            {
                Location = new Point(20, 410),
                Size = new Size(350, 200),
                BackColor = Color.Transparent
            };

            btnAdd = CreateButton("➕ Add Student", new Point(0, 0), Color.FromArgb(76, 175, 80));
            btnUpdate = CreateButton("✏️ Update Student", new Point(0, 50), Color.FromArgb(33, 150, 243));
            btnDelete = CreateButton("🗑️ Delete Student", new Point(0, 100), Color.FromArgb(244, 67, 54));
            btnRefresh = CreateButton("🔄 Refresh List", new Point(0, 150), Color.FromArgb(255, 152, 0));

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;

            pnlButtons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnRefresh });


            dgvStudents = new DataGridView
            {
                Location = new Point(390, 100),
                Size = new Size(580, 540),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Segoe UI", 9F)
            };
            dgvStudents.SelectionChanged += DgvStudents_SelectionChanged;


            this.Controls.AddRange(new Control[] { 
                pnlHeader, pnlForm, pnlButtons, dgvStudents 
            });
        }

        private Button CreateButton(string text, Point location, Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = new Size(350, 40),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void TestDatabaseConnection()
        {
            if (MySqlConnectionFactory.TestConnection(out string error))
            {
                lblStatus.Text = "✓ Database Connected | Philippine Grading System (75+ Passing)";
            }
            else
            {
                lblStatus.Text = $"✗ Database Error: {error}";
                lblStatus.ForeColor = Color.Yellow;
            }
        }

        private void LoadStudents()
        {
            try
            {
                var students = _studentService.GetAllStudents();
                dgvStudents.DataSource = students;


                if (dgvStudents.Columns.Count > 0)
                {
                    dgvStudents.Columns["Id"].Visible = false;
                    dgvStudents.Columns["StudentId"].HeaderText = "Student ID";
                    dgvStudents.Columns["StudentId"].Width = 120;
                    dgvStudents.Columns["Name"].HeaderText = "Student Name";
                    dgvStudents.Columns["Name"].Width = 200;
                    dgvStudents.Columns["Age"].HeaderText = "Age";
                    dgvStudents.Columns["Age"].Width = 60;
                    dgvStudents.Columns["Grade"].HeaderText = "Grade";
                    dgvStudents.Columns["Grade"].Width = 80;
                    dgvStudents.Columns["Status"].HeaderText = "Status";
                    dgvStudents.Columns["Status"].Width = 100;
                    

                    if (dgvStudents.Columns.Contains("IsPassed"))
                        dgvStudents.Columns["IsPassed"].Visible = false;
                }


                foreach (DataGridViewRow row in dgvStudents.Rows)
                {
                    if (row.Cells["Status"].Value?.ToString() == "PASSED")
                    {
                        row.Cells["Status"].Style.BackColor = Color.LightGreen;
                        row.Cells["Status"].Style.ForeColor = Color.DarkGreen;
                        row.Cells["Status"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                    else
                    {
                        row.Cells["Status"].Style.BackColor = Color.LightCoral;
                        row.Cells["Status"].Style.ForeColor = Color.DarkRed;
                        row.Cells["Status"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                var row = dgvStudents.SelectedRows[0];
                _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtStudentId.Text = row.Cells["StudentId"].Value?.ToString();
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtAge.Text = row.Cells["Age"].Value?.ToString();
                txtGrade.Text = row.Cells["Grade"].Value?.ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string studentId, out string name, out int age, out int grade))
                return;

            var result = _studentService.CreateStudent(studentId, name, age, grade);
            
            if (result.Success)
            {
                MessageBox.Show(result.Message, "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadStudents();
            }
            else
            {
                MessageBox.Show(result.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Please select a student to update.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string studentId, out string name, out int age, out int grade))
                return;

            var result = _studentService.EditStudent(_selectedId, studentId, name, age, grade);
            
            if (result.Success)
            {
                MessageBox.Show(result.Message, "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadStudents();
            }
            else
            {
                MessageBox.Show(result.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Please select a student to delete.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show(
                $"Are you sure you want to delete student '{txtStudentId.Text}'?\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                var result = _studentService.RemoveStudent(_selectedId);
                
                if (result.Success)
                {
                    MessageBox.Show(result.Message, "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadStudents();
                }
                else
                {
                    MessageBox.Show(result.Message, "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
            ClearFields();
            MessageBox.Show("Student list refreshed!", "Information", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ValidateInput(out string studentId, out string name, out int age, out int grade)
        {
            studentId = txtStudentId.Text.Trim();
            name = txtName.Text.Trim();
            age = 0;
            grade = 0;

            if (string.IsNullOrWhiteSpace(studentId))
            {
                MessageBox.Show("Please enter Student ID.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter student name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (!int.TryParse(txtAge.Text, out age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age (positive number).", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return false;
            }

            if (!int.TryParse(txtGrade.Text, out grade) || grade < 0 || grade > 100)
            {
                MessageBox.Show("Please enter a valid grade (0-100).", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGrade.Focus();
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            _selectedId = 0;
            txtStudentId.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtGrade.Clear();
            txtStudentId.Focus();
        }
    }
}
