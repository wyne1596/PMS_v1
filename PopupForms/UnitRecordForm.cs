// New / Edit Unit form. The layout is in UnitRecordForm.Designer.cs; the page fills and reads it
// through RecordForm (SetValues, Values, Validator).
//
// Occupied is set by leases, so it is not a choice. For an occupied unit, pass occupied: true:
// the status shows "Occupied" (locked) and the base rent is locked until the unit is vacant again.

#nullable disable

namespace PMS_v1   // kept as PMS_v1 so every page can see it
{
    public partial class UnitRecordForm : RecordForm
    {
        public UnitRecordForm(FormMode mode, bool occupied = false)
        {
            InitializeComponent();
            SetUp(mode, "Unit", lblHeader);

            AddField("unitNo", lblUnitNo, txtUnitNo);
            AddField("floor", lblFloor, numFloor);
            AddField("furnishing", lblFurnishing, cboFurnishing);
            AddField("baseRent", lblBaseRent, numBaseRent, FieldKind.Money);
            AddField("status", lblStatus, cboStatus);

            SetValue("furnishing", "Unfurnished");

            if (occupied)
            {
                SetOptions("status", new[] { "Occupied" });
                SetValue("status", "Occupied");
                SetLocked("status", true);
                SetLocked("baseRent", true);
            }
            else
            {
                SetValue("status", "Vacant");
            }
        }
    }
}
