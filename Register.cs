using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginandRegister
{

    public partial class Register : Form
    {
        string captchaText;
        public Register()
        {
            InitializeComponent();
            txtPassword.TextChanged += txtPassword_TextChanged;
            lblPasswordSafety.Text= "Password safety";
        }

        private void CheckPasswordStrength(string password)
        {
            int score = 0;
            if (password.Length >= 6)
                score++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]"))
                score++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[a-z]"))
                score++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[0-9]"))
                score++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[\W]"))
                score++;
            UpdateStars(score);
        }
        private void UpdateStars(int score)
        {
            Label[] stars = { lblstar1, lblstar2, lblstar3, lblstar4, lblstar5 };
            for (int i = 0; i < stars.Length; i++)
            {
                if (i < score)
                    stars[i].ForeColor = Color.Yellow;
                else
                    stars[i].ForeColor= Color.LightGray;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }
            if(string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is Required!","Validation Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            if(string.IsNullOrWhiteSpace(txtconfPassword.Text))
            {
                MessageBox.Show("Confirm Password is Required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtconfPassword.Focus();
                return;
            }
            if(txtPassword.Text!=txtconfPassword.Text)
            {
                MessageBox.Show("Passwords do not match", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtconfPassword.Focus();
                return;
            }
            if (txtCaptchaInput.Text.Trim().ToUpper() != captchaText)
            {
                MessageBox.Show("Captcha is incorrect. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCaptchaInput.Clear();
                LoadCaptcha();
                return;
            }

            MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
             Login loginForm = new Login();
            loginForm.Show();
                this.Close();
        }

        private void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            LoadCaptcha();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            LoadCaptcha();
        }

        private void LoadCaptcha()
        {
            string text = GenerateCaptchaText(6);
            picCaptcha.Image = GenerateCaptchaImage(text);
        }

        private string GenerateCaptchaText(int length)
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            captchaText = "";
            for (int i = 0; i < 6; i++)
            {
                captchaText += (chars[random.Next(chars.Length)]);
            }
            return captchaText;
        }

        private Bitmap GenerateCaptchaImage(string text)
        {
            Bitmap bitmap = new Bitmap(180, 50);
            Graphics g = Graphics.FromImage(bitmap);
            g.Clear(Color.White);
            Random random = new Random();
            for (int i = 0; i < 10; i++)
            {
                g.DrawLine(Pens.Gray, random.Next(180), random.Next(50), random.Next(180), random.Next(50));
            }
            Font font = new Font("Arial",22, FontStyle.Bold);
            Brush brush = new SolidBrush(Color.Black);
            g.DrawString(text, font, brush,10,5);
            g.Dispose();
            return bitmap;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            CheckPasswordStrength(txtPassword.Text);
        }
    }
}
