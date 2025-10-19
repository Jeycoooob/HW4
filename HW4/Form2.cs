using System;
using System.Drawing;
using System.Windows.Forms;

namespace HW4
{
    public partial class Form2 : Form
    {
        public Form2(string mobile, string firstname, string lastname, string sex, string status, DateTime birthday, string location, string imagePath)
        {
            InitializeComponent();

            // Set values to controls
            txtMobile.Text = mobile;
            txtFirstname.Text = firstname;
            txtLastname.Text = lastname;
            if (sex == "Male")
                rbMale.Checked = true;
            else if (sex == "Female")
                rbFemale.Checked = true;
            else
            {
                rbMale.Checked = false;
                rbFemale.Checked = false;
            }
            txtStatus.Text = status;
            dtpBirthday.Value = birthday;
            txtLocation.Text = location;

            if (!string.IsNullOrEmpty(imagePath))
            {
                try
                {
                    pictureBox.Image = Image.FromFile(imagePath);
                }
                catch
                {
                    // ignore image load error
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}

