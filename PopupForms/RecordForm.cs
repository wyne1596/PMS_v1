// Shared logic for the New / Edit forms: ResidentRecordForm, UnitRecordForm, LeaseRecordForm, BillRecordForm,
// PaymentRecordForm and MaintenanceRecordForm. Each form's layout is in its own Designer file; this class reads
// and fills the inputs by key and checks them when Save is pressed. Also holds FormMode and ComboItem.

#nullable disable
using System.Text.RegularExpressions;
using System.ComponentModel;
using PMS_v1.Helper;
using PMS_v1.UserControls;

namespace PMS_v1   // kept as PMS_v1 so every page can see it
{
    public enum FormMode { New, Edit }

    // How an input is checked on Save. Auto is right for most: it follows the input's type.
    //   Phone -> an 11-digit mobile number starting with 09 (digits only while typing)
    //   Money -> a required money box must be greater than zero
    public enum FieldKind { Auto, Phone, Money }

    // A dropdown item that remembers its database id (Id = null means "no id", e.g. the "Common area" choice in Maintenance)
    public class ComboItem
    {
        public int? Id { get; private set; }
        public string Text { get; private set; }

        public ComboItem(int? id, string text)
        {
            Id = id;
            Text = text;
        }

        public override string ToString() { return Text; }
    }

    // Base of every New / Edit form. It only checks the input; the page saves to MySQL after DialogResult.OK.
    // Values after OK:
    //   TextBox                 -> string, or null when left blank
    //   NumericUpDown           -> decimal
    //   DateTimePicker          -> DateTime, or null when an optional date is unchecked
    //   Dropdown                -> the ComboItem's Id (int or null), or the text for plain choices
    public class RecordForm : Form
    {
        private static readonly Regex PhonePattern = new Regex(@"^09\d{9}$");

        // One input of the form, registered with AddField
        private sealed class Field
        {
            public string Key;          // short id, e.g. "amount"
            public Label Caption;       // the label beside the input (its text is used in messages)
            public Control Input;
            public FieldKind Kind;
            public bool Required;       // false = optional (blank saves as null)

            // the caption without the "(optional)" note, for messages
            public string Name { get { return Caption.Text.Replace(" (optional)", ""); } }
        }

        private readonly List<Field> fields = new List<Field>();
        private readonly Dictionary<string, Field> byKey = new Dictionary<string, Field>();

        public FormMode Mode { get; private set; }

        // Optional extra rules (end date after start date, amount not above the balance...). Return an error message to block Save, or null when everything is fine.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<Dictionary<string, object>, string> Validator { get; set; }

        // The Visual Studio designer needs this to open the forms that inherit from RecordForm
        public RecordForm() { }

        // Setting up (called by each form's constructor)

        // Sets the title (for example "New Resident" or "Edit Unit") on the form and its header label
        protected void SetUp(FormMode mode, string entityName, Label header)
        {
            Mode = mode;
            Text = (mode == FormMode.New ? "New " : "Edit ") + entityName;
            header.Text = Text;
        }

        // Registers one input under a key, e.g. AddField("amount", lblAmount, numAmount, FieldKind.Money).
        // Only registered inputs are read by Values and checked by Save.
        protected void AddField(string key, Label caption, Control input,
            FieldKind kind = FieldKind.Auto, bool required = true)
        {
            var field = new Field { Key = key, Caption = caption, Input = input, Kind = kind, Required = required };
            fields.Add(field);
            byKey[key] = field;

            // Entering a box puts the cursor at the end instead of highlighting all its text
            HighlightFix.Apply(input);

            if (kind == FieldKind.Phone)
                input.KeyPress += PhoneKeyPress;          // digits only
        }

        // Hides one row of the form's input table and makes the form shorter by that row's height
        // (used for the rows that only the Edit form needs)
        protected void HideRow(TableLayoutPanel table, int row)
        {
            int height = (int)table.RowStyles[row].Height;
            foreach (Control c in table.Controls)
                if (table.GetRow(c) == row) c.Visible = false;

            table.RowStyles[row].Height = 0;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - height);
        }

        // Reading and filling values

        // All values by key, e.g. Values["amount"]; read after DialogResult.OK
        public Dictionary<string, object> Values
        {
            get
            {
                var result = new Dictionary<string, object>();
                foreach (var f in fields)
                    result[f.Key] = GetValue(f.Key);
                return result;
            }
        }

        public object GetValue(string key)
        {
            Field field;
            if (!byKey.TryGetValue(key, out field)) return null;
            Control c = field.Input;

            var tb = c as TextBox;
            if (tb != null)
            {
                string t = tb.Text.Trim();
                return t.Length == 0 ? null : t;      // blank = null, so optional fields save as NULL
            }

            var num = c as NumericUpDown;
            if (num != null) return num.Value;

            var dtp = c as DateTimePicker;
            if (dtp != null)
                return (dtp.ShowCheckBox && !dtp.Checked) ? null : (object)dtp.Value.Date;

            var cbo = c as ComboBox;
            if (cbo != null)
            {
                var item = cbo.SelectedItem as ComboItem;
                if (item != null) return item.Id;     // the database id
                return cbo.SelectedItem;              // plain text choice
            }
            return null;
        }

        // The text the user sees in a dropdown (for messages, receipts and so on)
        public string GetText(string key)
        {
            var cbo = DropdownOf(key);
            if (cbo == null || cbo.SelectedItem == null) return null;
            return cbo.SelectedItem.ToString();
        }

        // Prefill one field (used for Edit); DBNull and null are ignored
        public void SetValue(string key, object value)
        {
            Field field;
            if (value == null || value is DBNull || !byKey.TryGetValue(key, out field)) return;
            Control c = field.Input;

            var tb = c as TextBox;
            if (tb != null) { tb.Text = value.ToString(); return; }

            var num = c as NumericUpDown;
            if (num != null) { SetNumeric(num, Convert.ToDecimal(value)); return; }

            var dtp = c as DateTimePicker;
            if (dtp != null)
            {
                if (dtp.ShowCheckBox) dtp.Checked = true;
                dtp.Value = Convert.ToDateTime(value);
                return;
            }

            var cbo = c as ComboBox;
            if (cbo != null) SelectItem(cbo, value);
        }

        // Prefill several fields at once (used for Edit)
        public void SetValues(IDictionary<string, object> values)
        {
            foreach (var pair in values)
                SetValue(pair.Key, pair.Value);
        }

        // Fill a dropdown with database rows: new ComboItem(id, "text")
        public void SetOptions(string key, IEnumerable<ComboItem> options)
        {
            var cbo = DropdownOf(key);
            if (cbo == null) return;

            cbo.Items.Clear();
            foreach (var option in options)
                cbo.Items.Add(option);

            var search = cbo as SearchComboBox;
            if (search != null) search.ResetSearch();   // the full list changed
        }

        // Replace a dropdown's choices with plain text
        public void SetOptions(string key, IEnumerable<string> options)
        {
            var cbo = DropdownOf(key);
            if (cbo == null) return;

            cbo.Items.Clear();
            foreach (var option in options)
                cbo.Items.Add(option);

            var search = cbo as SearchComboBox;
            if (search != null) search.ResetSearch();   // the full list changed
        }

        // Lock or unlock one field. A locked field is shown but can't be changed, and Save does not check it. Its value can still be set from code with SetValue.
        public void SetLocked(string key, bool locked)
        {
            Field field;
            if (byKey.TryGetValue(key, out field)) field.Input.Enabled = !locked;
        }

        // Run handler whenever a different choice is picked in a dropdown (for example, to fill another field from the chosen row). Call it after SetOptions / SetValues.
        public void OnChoiceChanged(string key, Action handler)
        {
            var cbo = DropdownOf(key);
            if (cbo != null) cbo.SelectedIndexChanged += (s, e) => handler();
        }

        private ComboBox DropdownOf(string key)
        {
            Field field;
            return byKey.TryGetValue(key, out field) ? field.Input as ComboBox : null;
        }

        // Behavior

        // Wired to the Save button in each form's designer
        protected void btnSave_Click(object sender, EventArgs e)
        {
            foreach (var field in fields)
            {
                var input = field.Input;
                if (!input.Enabled) continue;                       // read-only fields are not checked

                var searchBox = input as SearchComboBox;
                if (searchBox != null) searchBox.ResolveTyped();    // typed text -> the matching list entry

                bool isText = input is TextBox;
                bool isDropdown = input is ComboBox;
                string text = isText ? input.Text.Trim() : null;
                string name = field.Name;

                if (isDropdown && ((ComboBox)input).SelectedIndex < 0
                    && !string.IsNullOrWhiteSpace(input.Text))
                { Warn("\"" + input.Text.Trim() + "\" is not in the list. Please choose a value for " + name.ToLower() + " from the list.", input); return; }

                if (field.Required)
                {
                    if (isText && text.Length == 0)
                    { Warn(name + " is required.", input); return; }

                    if (isDropdown && ((ComboBox)input).SelectedIndex < 0)
                    { Warn("Please choose a value for " + name.ToLower() + ".", input); return; }

                    if (field.Kind == FieldKind.Money && ((NumericUpDown)input).Value <= 0)
                    { Warn(name + " must be greater than zero.", input); return; }
                }

                if (field.Kind == FieldKind.Phone && !string.IsNullOrEmpty(text) && !PhonePattern.IsMatch(text))
                { Warn("Enter an 11-digit mobile number starting with 09, for example 09171234567.", input); return; }
            }

            if (Validator != null)
            {
                string error = Validator(Values);
                if (!string.IsNullOrEmpty(error)) { Warn(error, null); return; }
            }

            DialogResult = DialogResult.OK;   // closes the form
        }

        private void Warn(string message, Control focusTarget)
        {
            MessageBox.Show(this, message, "Please check your input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (focusTarget != null) focusTarget.Focus();
        }

        private static void PhoneKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private static void SetNumeric(NumericUpDown n, decimal value)
        {
            n.Value = Math.Max(n.Minimum, Math.Min(n.Maximum, value));
        }

        // Select by database id (ComboItem), or by text
        private static void SelectItem(ComboBox cbo, object value)
        {
            if (value == null) { cbo.SelectedIndex = -1; return; }

            bool isNumber = value is int || value is long || value is short;

            for (int i = 0; i < cbo.Items.Count; i++)
            {
                var item = cbo.Items[i] as ComboItem;
                if (item != null && isNumber && item.Id.HasValue && item.Id.Value == Convert.ToInt32(value))
                { cbo.SelectedIndex = i; return; }

                if (string.Equals(cbo.Items[i].ToString(), value.ToString(), StringComparison.Ordinal))
                { cbo.SelectedIndex = i; return; }
            }

            // a plain-text value that is not in the list yet
            if (!isNumber && !string.IsNullOrWhiteSpace(value.ToString()))
                cbo.SelectedIndex = cbo.Items.Add(value.ToString());
        }
    }
}
