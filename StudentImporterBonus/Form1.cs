using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace StudentImporterBonus
{
    public partial class Form1 : Form
    {
        private List<string> _emails = new List<string>();

        public Form1()
        {
            InitializeComponent();
            btnLoad.Click += btnLoad_Click;
        }

        private Student Validate(StudentDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Element boşdur");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("E-poçt boşdur");

            int age;
            if (!int.TryParse(dto.Age, out age))
                throw new InvalidAgeException("Yaş ədəd deyil: " + dto.Age);

            if (age < 16 || age > 60)
                throw new InvalidAgeException("Yaş 16–60 aralığında olmalıdır: " + age);

            string email = dto.Email.Trim();
            string normalizedEmail = email.ToLowerInvariant();
            if (_emails.Contains(normalizedEmail))
                throw new DuplicateEmailException(email);

            _emails.Add(normalizedEmail);

            return new Student
            {
                Name = dto.Name,
                Age = age,
                Email = email
            };
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Yüklənir...";
            lstErrors.Items.Clear();
            _emails.Clear();
            List<Student> students = new List<Student>();

            try
            {
                string json;
                using (StreamReader sr = new StreamReader("students.json", Encoding.UTF8))
                {
                    json = sr.ReadToEnd();
                }

                List<StudentDto> items =
                    JsonConvert.DeserializeObject<List<StudentDto>>(json);

                if (items == null)
                {
                    dgvStudents.DataSource = null;
                    lblStatus.Text = "Fayl boşdur (0 element)";
                    return;
                }

                for (int i = 0; i < items.Count; i++)
                {
                    try
                    {
                        students.Add(Validate(items[i]));
                    }
                    catch (InvalidAgeException ex)
                    {
                        lstErrors.Items.Add("Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (DuplicateEmailException ex)
                    {
                        lstErrors.Items.Add("Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        lstErrors.Items.Add("Element " + (i + 1) + ": " + ex.Message);
                    }
                }

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;

                if (dgvStudents.Columns["Name"] != null) dgvStudents.Columns["Name"].HeaderText = "Ad Soyad";
                if (dgvStudents.Columns["Age"] != null) dgvStudents.Columns["Age"].HeaderText = "Yaş";
                if (dgvStudents.Columns["Email"] != null) dgvStudents.Columns["Email"].HeaderText = "E-poçt";

                if (lstErrors.Items.Count > 0)
                {
                    SaveErrorLog();
                }

                lblStatus.Text = "Hazırdır: " + students.Count + " düzgün, "
                    + lstErrors.Items.Count + " xətalı element";
            }
            catch (FileNotFoundException)
            {
                dgvStudents.DataSource = null;
                MessageBox.Show("students.json faylı tapılmadı.", "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xəta";
            }
            catch (JsonException ex)
            {
                dgvStudents.DataSource = null;
                MessageBox.Show("JSON faylı düzgün deyil: " + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xəta";
            }
            finally
            {
                lblStatus.Text += " (əməliyyat bitdi)";
            }
        }

        private void SaveErrorLog()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("errors.log", true, Encoding.UTF8))
                {
                    sw.WriteLine("=== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
                    foreach (object item in lstErrors.Items)
                    {
                        sw.WriteLine(item.ToString());
                    }
                    sw.WriteLine();
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show("errors.log yazıla bilmədi: " + ex.Message, "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}