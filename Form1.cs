using System.Text.RegularExpressions;

namespace PasswordCheckerApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password = textBox1.Text;
            string strength;
            string[] feedback = CheckPasswordStrength(password, out strength);

            label1.Text = $"Password Strength: {strength}";

            // Color feedback
            if (strength.Contains("Strong"))
                label2.ForeColor = System.Drawing.Color.Green;
            else if (strength.Contains("Moderate"))
                label2.ForeColor = System.Drawing.Color.Orange;
            else
                label2.ForeColor = System.Drawing.Color.Red;

            // Show suggestions in ListBox
            listBox1.Items.Clear();
            foreach (string f in feedback)
            {
                listBox1.Items.Add(f);
            }
        }

        private string[] CheckPasswordStrength(string password, out string strength)
        {
            bool lengthError = password.Length < 8;
            bool lowercaseError = !Regex.IsMatch(password, "[a-z]");
            bool uppercaseError = !Regex.IsMatch(password, "[A-Z]");
            bool digitError = !Regex.IsMatch(password, "[0-9]");
            bool specialCharError = !Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]");

            int score = 5 - Convert.ToInt32(lengthError) - Convert.ToInt32(lowercaseError)
                          - Convert.ToInt32(uppercaseError) - Convert.ToInt32(digitError)
                          - Convert.ToInt32(specialCharError);

            if (score == 5)
                strength = "Strong ✅";
            else if (score >= 3)
                strength = "Moderate ⚠️";
            else
                strength = "Weak ❌";

            var feedback = new System.Collections.Generic.List<string>();
            if (lengthError) feedback.Add("Password should be at least 8 characters long.");
            if (lowercaseError) feedback.Add("Include lowercase letters.");
            if (uppercaseError) feedback.Add("Include uppercase letters.");
            if (digitError) feedback.Add("Include numbers.");
            if (specialCharError) feedback.Add("Include special characters.");

            return feedback.ToArray();
        }
    }
}
