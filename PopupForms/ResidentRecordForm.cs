// New / Edit Resident form. The layout is in ResidentRecordForm.Designer.cs; the page fills and reads it
// through RecordForm (SetValues, Values, Validator).

#nullable disable

namespace PMS_v1   // kept as PMS_v1 so every page can see it
{
    public partial class ResidentRecordForm : RecordForm
    {
        public ResidentRecordForm(FormMode mode)
        {
            InitializeComponent();
            SetUp(mode, "Resident", lblHeader);

            AddField("firstName", lblFirstName, txtFirstName);
            AddField("lastName", lblLastName, txtLastName);
            AddField("contact", lblContact, txtContact, FieldKind.Phone, required: false);
            AddField("email", lblEmail, txtEmail, required: false);
            AddField("birthdate", lblBirthdate, dtpBirthdate, required: false);
            AddField("emergencyContact", lblEmergency, txtEmergency, FieldKind.Phone, required: false);
        }
    }
}
