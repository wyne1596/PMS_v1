// Adds a show/hide eye button to a password text box.

using Krypton.Toolkit;

namespace PMS_v1.Helper
{
    public static class PasswordToggle
    {
        // Starts hidden; each click on the button toggles the password visibility and swaps the eye icon
        public static void Attach(KryptonTextBox box, ButtonSpecAny spec)
        {
            box.UseSystemPasswordChar = true;
            spec.Image = Resources.Resources.EyeClose;

            spec.Click += (s, e) =>
            {
                bool hidden = box.UseSystemPasswordChar;
                box.UseSystemPasswordChar = !hidden;
                spec.Image = hidden ? Resources.Resources.EyeOpen : Resources.Resources.EyeClose;
            };
        }
    }
}