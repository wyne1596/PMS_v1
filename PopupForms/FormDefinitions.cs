// Extra rules for each page's New / Edit form, used as the form's Validator
// (return an error message to block Save, or null when everything is fine).
// The fields themselves are laid out in the Designer forms (ResidentRecordForm, UnitRecordForm, LeaseRecordForm,
// BillRecordForm, PaymentRecordForm, MaintenanceRecordForm).

#nullable disable
using System.Text.RegularExpressions;

namespace PMS_v1   // keep as PMS_v1 so every page can see it
{
    public static class FormDefinitions
    {
        // Resident
        public static string ValidateResident(Dictionary<string, object> v)
        {
            var email = v["email"] as string;
            if (email != null && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "Enter a valid email address.";

            if (v["birthdate"] is DateTime && (DateTime)v["birthdate"] > DateTime.Today)
                return "Birthdate can't be in the future.";

            return null;
        }

        // Unit
        public static string ValidateUnit(Dictionary<string, object> v)
        {
            var floor = (decimal)v["floor"];
            if (floor < 1 || floor > 10)
                return "Floor must be between 1 and 10.";
            return null;
        }

        // Lease
        public static string ValidateLease(Dictionary<string, object> v)
        {
            if ((DateTime)v["endDate"] <= (DateTime)v["startDate"])
                return "End date must be after the start date.";

            if (v["status"] as string == "Active")
            {
                if ((DateTime)v["startDate"] > DateTime.Today)
                    return "An Active lease can't start in the future.";
                if ((DateTime)v["endDate"] < DateTime.Today)
                    return "An Active lease can't have an end date that has passed.";
            }
            return null;
        }

        // Billing
        public static string ValidateBill(Dictionary<string, object> v)
        {
            if ((DateTime)v["dueDate"] < (DateTime)v["billDate"])
                return "Due date can't be before the bill date.";
            return null;
        }

        // Maintenance
        public static string ValidateMaintenance(Dictionary<string, object> v)
        {
            if (v["dateReported"] is DateTime && (DateTime)v["dateReported"] > DateTime.Today)
                return "Date reported can't be in the future.";

            if (v.ContainsKey("status"))
            {
                var status = v["status"] as string;
                if ((status == "Resolved" || status == "Closed") && v["dateCompleted"] == null)
                    return "Enter the completion date for a resolved request.";
                if ((status == "Open" || status == "In Progress") && v["dateCompleted"] != null)
                    return "Only a resolved or closed request can have a completion date.";
            }

            if (v.ContainsKey("dateCompleted") && v["dateCompleted"] is DateTime)
            {
                var completed = (DateTime)v["dateCompleted"];
                if (completed < (DateTime)v["dateReported"])
                    return "Completion date can't be before the date reported.";
                if (completed > DateTime.Today)
                    return "Completion date can't be in the future.";
            }
            return null;
        }
    }
}