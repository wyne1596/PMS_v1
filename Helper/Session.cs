// Holds the signed-in user's role and IDs, and the permission checks derived from the role.

using PMS_v1.Forms;

namespace PMS_v1.Helper
{
    public static class Session
    {
        public static string Role { get; set; }

        // Signed-in IDs (system_user.USER_ID / personnel.PERSONNEL_ID); Settings uses them so an admin can't lock or delete themselves
        public static int UserId { get; set; }
        public static int PersonnelId { get; set; }

        // True for an admin login; used to show edit buttons
        public static bool IsAdmin =>
            string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public static bool IsManager =>
            string.Equals(Role, "Manager", StringComparison.OrdinalIgnoreCase);

        // Delete buttons: admins and managers only (staff can add and edit, not delete)
        public static bool CanDelete => IsAdmin || IsManager;

        // Settings page: admins (full) and managers (view personnel and add employees only)
        public static bool CanOpenSettings => IsAdmin || IsManager;
    }
}