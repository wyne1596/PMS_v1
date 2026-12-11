// New Payment form. The layout is in PaymentRecordForm.Designer.cs; the page fills and reads it
// through RecordForm (SetOptions, SetValue, Values, Validator).
//
// Each payment is a row in the payment table; the bill's paid amount, balance and status come from those rows
// (v_billing view). Only money that arrived is recorded, so there is no status field (a returned payment is
// marked Refunded in the database).
// refNo: leave blank and the page creates one (like BT-20261103-0001); type one to keep an outside number,
// such as a bank or e-wallet transaction no.
// bill: fill from database with unpaid / partially paid bills, text like "B-0007 - Maria Santos - ₱ 6,000.00 left".
// Add a Validator in the page to stop an amount above the remaining balance.

#nullable disable

namespace PMS_v1   // kept as PMS_v1 so every page can see it
{
    public partial class PaymentRecordForm : RecordForm
    {
        public PaymentRecordForm()
        {
            InitializeComponent();
            SetUp(FormMode.New, "Payment", lblHeader);

            AddField("bill", lblBill, cboBill);
            AddField("amount", lblAmount, numAmount, FieldKind.Money);
            AddField("mode", lblMode, cboMode);
            AddField("paymentDate", lblPaymentDate, dtpPaymentDate);
            AddField("refNo", lblRefNo, txtRefNo, required: false);

            dtpPaymentDate.Value = DateTime.Today;
            SetValue("mode", "Cash");
        }
    }
}
