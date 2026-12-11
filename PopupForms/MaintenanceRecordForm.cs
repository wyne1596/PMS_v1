// New / Edit Maintenance request form. The layout is in MaintenanceRecordForm.Designer.cs; the page fills and
// reads it through RecordForm (SetOptions, SetValues, Values, Validator).
//
// unit: fill from database and add new ComboItem(null, "Common area") as the first choice.
// resident / technician: fill from database (optional).
// Statuses are the database names: Open, In Progress, Resolved, Closed.
// Edit adds status, technician, completion date, cost and repair details.

#nullable disable

namespace PMS_v1   // kept as PMS_v1 so every page can see it
{
    public partial class MaintenanceRecordForm : RecordForm
    {
        public MaintenanceRecordForm(FormMode mode)
        {
            InitializeComponent();
            SetUp(mode, "Request", lblHeader);

            AddField("unit", lblUnit, cboUnit);
            AddField("resident", lblResident, cboResident, required: false);
            AddField("problem", lblProblem, txtProblem);
            AddField("maintenanceType", lblType, cboType);
            AddField("priority", lblPriority, cboPriority);
            AddField("dateReported", lblDateReported, dtpDateReported);

            dtpDateReported.Value = DateTime.Today;
            SetValue("priority", "Medium");

            if (mode == FormMode.Edit)
            {
                AddField("status", lblStatus, cboStatus);
                AddField("technician", lblTechnician, cboTechnician, required: false);
                AddField("dateCompleted", lblDateCompleted, dtpDateCompleted, required: false);
                AddField("cost", lblCost, numCost, FieldKind.Money, required: false);
                AddField("repairDetails", lblRepairDetails, txtRepairDetails, required: false);

                SetValue("status", "Open");
            }
            else
            {
                // these rows are only for Edit
                for (int row = 10; row >= 6; row--)
                    HideRow(tlpBody, row);
            }
        }
    }
}
