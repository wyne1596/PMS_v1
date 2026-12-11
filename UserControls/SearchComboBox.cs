// Dropdown you can also type in (used by the New / Edit record forms).
// It lives here, not inside RecordForm, so the Visual Studio designer can place it on a form.

namespace PMS_v1.UserControls
{
    // A dropdown you can also type in: typing narrows the list to entries containing the text (handy for a long list of residents). Only list entries are accepted: the typed text is matched to an entry when the box is left or Save is pressed.
    public class SearchComboBox : ComboBox
    {
        private List<object> master;    // the full list, kept while the visible list is narrowed
        private int quiet;              // above 0 while the list is rebuilt, so no change events fire

        public SearchComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDown;
            AutoCompleteMode = AutoCompleteMode.None;
        }

        // Call after the items are replaced from code
        public void ResetSearch()
        {
            master = null;
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            if (quiet == 0) base.OnSelectedIndexChanged(e);
            if (!ContainsFocus) ClearHighlight();   // set from code, not by the user
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ClearHighlight();
        }

        protected override void OnSelectionChangeCommitted(EventArgs e)
        {
            base.OnSelectionChangeCommitted(e);
            ClearHighlight();   // the user picked an entry
        }

        // A drop-down combo highlights all its text when an entry is set or picked; this puts the cursor at the end instead
        private void ClearHighlight()
        {
            if (!IsHandleCreated) return;
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed) return;
                SelectionStart = Text.Length;
                SelectionLength = 0;
            }));
        }

        protected override void OnTextUpdate(EventArgs e)
        {
            base.OnTextUpdate(e);
            if (quiet != 0 || !IsHandleCreated || !ContainsFocus) return;   // only while the user is typing

            // picking an entry also updates the text; nothing to narrow then
            if (SelectedIndex >= 0 &&
                string.Equals(Items[SelectedIndex].ToString(), Text, StringComparison.CurrentCultureIgnoreCase))
                return;

            Narrow();
        }

        protected override void OnDropDownClosed(EventArgs e)
        {
            base.OnDropDownClosed(e);
            Restore();
        }

        protected override void OnLeave(EventArgs e)
        {
            ResolveTyped();
            base.OnLeave(e);
            ClearHighlight();
        }

        // Selects the list entry that matches the typed text (exact match, or the only entry containing it)
        public void ResolveTyped()
        {
            Restore();

            string typed = Text.Trim();
            if (typed.Length == 0)
            {
                if (SelectedIndex >= 0)
                {
                    quiet++;
                    try { SelectedIndex = -1; }
                    finally { quiet--; }
                }
                return;
            }

            if (SelectedIndex >= 0 &&
                string.Equals(Items[SelectedIndex].ToString(), typed, StringComparison.CurrentCultureIgnoreCase))
                return;     // already on the right entry

            int exact = -1, containing = -1, containingCount = 0;
            for (int i = 0; i < Items.Count; i++)
            {
                string itemText = Items[i].ToString();
                if (string.Equals(itemText, typed, StringComparison.CurrentCultureIgnoreCase))
                { exact = i; break; }

                if (itemText.IndexOf(typed, StringComparison.CurrentCultureIgnoreCase) >= 0)
                { containing = i; containingCount++; }
            }

            if (exact >= 0) SelectedIndex = exact;
            else if (containingCount == 1) SelectedIndex = containing;
            else if (SelectedIndex >= 0)
            {
                // the text no longer matches the entry that was picked, so nothing is chosen
                quiet++;
                try { SelectedIndex = -1; Text = typed; }
                finally { quiet--; }
            }
        }

        private void Narrow()
        {
            string typed = Text;
            int caret = SelectionStart;

            if (master == null)
            {
                master = new List<object>();
                foreach (object item in Items) master.Add(item);
            }

            quiet++;
            try
            {
                BeginUpdate();
                Items.Clear();
                foreach (object item in master)
                {
                    if (typed.Length == 0 ||
                        item.ToString().IndexOf(typed, StringComparison.CurrentCultureIgnoreCase) >= 0)
                        Items.Add(item);
                }
                EndUpdate();

                Text = typed;                       // clearing the list also clears the box
                SelectionStart = caret;
                SelectionLength = 0;

                if (Items.Count > 0 && !DroppedDown) DroppedDown = true;
                Cursor.Current = Cursors.Default;   // opening the list hides the mouse pointer

                if (Text != typed)
                {
                    Text = typed;
                    SelectionStart = caret;
                    SelectionLength = 0;
                }
            }
            finally { quiet--; }
        }

        // put the full list back after a narrowed one, keeping the chosen entry
        private void Restore()
        {
            if (master == null || Items.Count == master.Count) return;

            object chosen = SelectedItem;
            string typed = Text;

            quiet++;
            try
            {
                BeginUpdate();
                Items.Clear();
                Items.AddRange(master.ToArray());
                EndUpdate();

                if (chosen != null) SelectedItem = chosen;
                else Text = typed;
            }
            finally { quiet--; }
        }
    }
}
