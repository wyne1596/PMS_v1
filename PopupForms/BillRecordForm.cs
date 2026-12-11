// New / Edit Bill form. The layout is in BillRecordForm.Designer.cs; the page fills and reads it
// through RecordForm (SetOptions, SetValues, Values, Validator).
//
// lease: fill from database with active leases, text like "Maria Santos - Unit 101"; in Edit, fill it with just
// the bill's own lease (it is locked).
// Status is not asked: it comes from the payments (v_billing view), so a new bill is always Unpaid.
// Edit adds "Cancel bill", the only way to cancel a bill.

#nullable disable

namespace PMS_v1   // kept as PMS_v1 so every page can see it
{
    public partial class BillRecordForm : RecordForm
    {
        public BillRecordForm(FormMode mode)
        {
            InitializeComponent();
            SetUp(mode, "Bill", lblHeader);
            bool edit = mode == FormMode.Edit;

            AddField("lease", lblLease, cboLease);
            AddField("billType", lblBillType, cboBillType);
            AddField("billDate", lblBillDate, dtpBillDate);
            AddField("dueDate", lblDueDate, dtpDueDate);
            AddField("amount", lblAmount, numAmount, FieldKind.Money);

            dtpBillDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(10);
            SetValue("billType", "Rent");

            if (edit)
            {
                AddField("cancelled", lblCancel, cboCancel);
                SetValue("cancelled", "No");
                SetLocked("lease", true);
            }
            else
            {
                HideRow(tlpBody, 5);     // "Cancel bill" is only for Edit
            }
        }
    }
}
