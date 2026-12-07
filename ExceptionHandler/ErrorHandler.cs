// Shows errors in message boxes: matches known database errors to friendly messages
// and catches any error nobody else handled.

using MySql.Data.MySqlClient;

namespace PMS_v1.ExceptionHandler
{
    public static class ErrorHandler
    {
        private static bool installed;
        private static bool showing;   // stops a repeating error from stacking message boxes

        // Call once at the start of Main: unhandled errors then show a message instead of closing the app
        public static void Install()
        {
            if (installed) return;
            installed = true;

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => ShowUnexpected(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                if (e.ExceptionObject is Exception ex) ShowUnexpected(ex);
            };
        }

        // Returns the first matching rule's message, otherwise the error's own message
        public static string Describe(Exception ex, params ErrorRule[] rules)
        {
            ErrorRule? rule = Find(ex, rules);
            return rule?.Message ?? ex.Message;
        }

        // Shows an error in a message box using the first matching rule (or the error's own message)
        public static void Show(IWin32Window? owner, Exception ex, params ErrorRule[] rules)
        {
            ErrorRule? rule = Find(ex, rules);
            Display(owner, rule?.Message ?? ex.Message, rule?.Title, rule?.Icon ?? MessageBoxIcon.None);
        }

        // Shows that a page could not load its data (what = "report", "dashboard", ...)
        public static void ShowLoadError(IWin32Window? owner, string what, string title)
        {
            Display(owner, "The " + what + " couldn't be loaded. Check the database connection and try again.",
                title, MessageBoxIcon.Warning);
        }

        // Shows that the chosen file is not a picture the app can read
        public static void ShowInvalidPicture(IWin32Window? owner)
        {
            Display(owner, "That file couldn't be read as a picture. Choose a JPG, PNG or BMP.",
                "Can't use that file", MessageBoxIcon.Warning);
        }

        // Returns the first rule that matches the error, or null
        private static ErrorRule? Find(Exception ex, ErrorRule[] rules)
        {
            foreach (ErrorRule rule in rules)
                if (rule.Matches(ex)) return rule;
            return null;
        }

        // Shows an error nobody handled (one box at a time)
        private static void ShowUnexpected(Exception ex)
        {
            if (showing) return;
            showing = true;
            try
            {
                string text = ex is MySqlException
                    ? "A database error occurred. Check the database connection and try again.\n\n" + ex.Message
                    : "Something went wrong.\n\n" + ex.Message;
                Display(null, text, "Unexpected error", MessageBoxIcon.Error);
            }
            finally
            {
                showing = false;
            }
        }

        // Shows the message box; uses the plain form when there is no title or icon
        private static void Display(IWin32Window? owner, string message, string? title, MessageBoxIcon icon)
        {
            if (title == null && icon == MessageBoxIcon.None)
                MessageBox.Show(owner, message);
            else
                MessageBox.Show(owner, message, title ?? Application.ProductName, MessageBoxButtons.OK, icon);
        }
    }
}