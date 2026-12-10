// Stops a box from highlighting all of its text when you enter it; the cursor goes to the end instead.

using Krypton.Toolkit;

namespace PMS_v1.Helper
{
    public static class HighlightFix
    {
        public static void Apply(Control control)
        {
            switch (control)
            {
                case KryptonTextBox krypton: ForTextBox(krypton.TextBox); break;
                case TextBoxBase text: ForTextBox(text); break;
                case ComboBox combo: ForCombo(combo); break;
                case NumericUpDown number: ForNumber(number); break;
            }
        }

        private static void ForTextBox(TextBoxBase box)
        {
            box.Enter += (s, e) =>
            {
                // A mouse click already puts the cursor where you click
                if (Control.MouseButtons != MouseButtons.None) return;
                box.BeginInvoke(new Action(() =>
                {
                    if (box.IsDisposed) return;
                    box.SelectionStart = box.TextLength;
                    box.SelectionLength = 0;
                }));
            };
        }

        // An editable dropdown highlights its text on a mouse click too, so this also runs for clicks
        private static void ForCombo(ComboBox box)
        {
            box.Enter += (s, e) =>
            {
                if (box.DropDownStyle == ComboBoxStyle.DropDownList) return;
                box.BeginInvoke(new Action(() =>
                {
                    if (box.IsDisposed) return;
                    box.SelectionStart = box.Text.Length;
                    box.SelectionLength = 0;
                }));
            };
        }

        private static void ForNumber(NumericUpDown box)
        {
            box.Enter += (s, e) =>
            {
                if (Control.MouseButtons != MouseButtons.None) return;
                box.BeginInvoke(new Action(() =>
                {
                    if (box.IsDisposed) return;
                    box.Select(box.Text.Length, 0);
                }));
            };
        }
    }
}
