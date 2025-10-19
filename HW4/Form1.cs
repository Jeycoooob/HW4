using System;
using System.Drawing;
using System.Windows.Forms;

namespace HW4
{
    public partial class Form1 : Form
    {
        private string imagePath = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        // === Browse Button Click ===
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog open = new OpenFileDialog())
                {
                    open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                    open.Title = "Select an Image";

                    if (open.ShowDialog() == DialogResult.OK)
                    {
                        imagePath = open.FileName;
                        pictureBox.Image = Image.FromFile(imagePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message,
                    "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // === Submit Registration Button Click ===
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // Gather data from the form
                string mobile = txtMobile.Text.Trim();
                string firstname = txtFirstname.Text.Trim();
                string lastname = txtLastname.Text.Trim();
                string sex = rbMale.Checked ? "Male" : rbFemale.Checked ? "Female" : "Unspecified";
                string status = txtStatus.Text.Trim();
                DateTime birthday = dtpBirthday.Value;
                string location = txtLocation.Text.Trim();

                // Validate required fields
                if (string.IsNullOrWhiteSpace(mobile) ||
                    string.IsNullOrWhiteSpace(firstname) ||
                    string.IsNullOrWhiteSpace(lastname))
                {
                    MessageBox.Show("Please fill in all required fields (Mobile, Firstname, Lastname).",
                        "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Pass data to Form2
                Form2 detailsForm = new Form2(
                    mobile,
                    firstname,
                    lastname,
                    sex,
                    status,
                    birthday,
                    location,
                    imagePath
                );

                // Show Form2 as a dialog
                detailsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting registration: " + ex.Message,
                    "Submission Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
