// One known database error (MySQL error number, optional text match) and the message to show for it.

using MySql.Data.MySqlClient;

namespace PMS_v1.ExceptionHandler
{
    public sealed class ErrorRule
    {
        // MySQL error number (for example 1062 = duplicate value)
        public int Number { get; }
        // Message to show; null = show the database's own message
        public string? Message { get; }
        // Optional: the error text must also contain this (for example a unique key name)
        public string? Contains { get; }
        // Optional message box title
        public string? Title { get; }
        // Optional message box icon
        public MessageBoxIcon Icon { get; }

        public ErrorRule(int number, string? message, string? contains = null,
            string? title = null, MessageBoxIcon icon = MessageBoxIcon.None)
        {
            Number = number;
            Message = message;
            Contains = contains;
            Title = title;
            Icon = icon;
        }

        // True when the exception is a MySQL error with this number (and text, if one is set)
        internal bool Matches(Exception ex) =>
            ex is MySqlException db && db.Number == Number &&
            (Contains == null || db.Message.Contains(Contains, StringComparison.Ordinal));
    }
}