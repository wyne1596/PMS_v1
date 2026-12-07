// Top header bar; raises MenuToggleClicked when the hamburger button is clicked.

namespace PMS_v1.UserControls
{
    public partial class Header : UserControl
    {
        public event EventHandler? MenuToggleClicked;
        public Header()
        {
            InitializeComponent();

        }

        private void btnHamburger_Click(object sender, EventArgs e)
            => MenuToggleClicked?.Invoke(this, EventArgs.Empty);
    }
}