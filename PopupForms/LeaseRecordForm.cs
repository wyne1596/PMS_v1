// New / Edit Lease form. The layout is in LeaseRecordForm.Designer.cs; the page fills and reads it
// through RecordForm (SetOptions, SetValues, Values, Validator).
//
// resident: fill from database. unit: fill from database (vacant units only for a new lease).
// Pre-fill monthlyRent from the chosen unit's base rent in the page.
// startLocked (Edit only): the start date can change only while the lease is still Pending.

#nullable disable

namespace PMS_v1   // kept as PMS_v1 so every page can see it
{
    public partial class LeaseRecordForm : RecordForm
    {
        public LeaseRecordForm(FormMode mode, bool startLocked = false)
        {
            InitializeComponent();
            SetUp(mode, "Lease", lblHeader);
            bool edit = mode == FormMode.Edit;

            AddField("resident", lblTenant, cboTenant);
            AddField("unit", lblUnit, cboUnit);
            AddField("startDate", lblStartDate, dtpStartDate);
            AddField("endDate", lblEndDate, dtpEndDate);
            AddField("monthlyRent", lblMonthlyRent, numMonthlyRent, FieldKind.Money);
            AddField("deposit", lblDeposit, numDeposit, FieldKind.Money, required: false);
            AddField("status", lblStatus, cboStatus);

            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddYears(1);

            SetOptions("status", edit
                ? new[] { "Pending", "Active", "Expired", "Terminated" }
                : new[] { "Pending", "Active" });
            SetValue("status", "Pending");

            // tenant and unit can't change once the lease exists
            if (edit)
            {
                SetLocked("resident", true);
                SetLocked("unit", true);
            }
            SetLocked("startDate", startLocked);
        }
    }
}
