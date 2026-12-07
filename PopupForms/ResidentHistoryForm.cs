// One resident's history in four tabs: leases, bills, payments and maintenance requests.
// The layout is in ResidentHistoryForm.Designer.cs; this file fills the tables.

#nullable disable
using MySql.Data.MySqlClient;
using PMS_v1.Database;
using PMS_v1.ExceptionHandler;
using PMS_v1.UserControls;
using System.Globalization;

namespace PMS_v1.Pages
{
    public partial class ResidentHistoryForm : Form
    {
        // one entry per lease, bill, payment and maintenance request, for the All tab
        private sealed record HistoryRow(DateTime Date, string Type, string Details, decimal Amount, string Status);

        private readonly int residentId;
        private readonly List<HistoryRow> history = new List<HistoryRow>();

        public ResidentHistoryForm(int residentId, string residentName)
        {
            InitializeComponent();
            this.residentId = residentId;
            lblHeader.Text = "Resident History — " + residentName;

            foreach (var grid in new[] { dgvAll, dgvLeases, dgvBills, dgvPayments, dgvMaintenance })
                StyleGrid(grid);

            StatusBadge.Attach(dgvAll, "Status");
            StatusBadge.Attach(dgvLeases, "Status");
            StatusBadge.Attach(dgvBills, "Status");
            StatusBadge.Attach(dgvPayments, "Status");
            StatusBadge.Attach(dgvMaintenance, "Priority");
            StatusBadge.Attach(dgvMaintenance, "Status");
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadAll();
        }

        // the app's standard table look, then each header lines up with the cells under it
        private static void StyleGrid(DataGridView grid)
        {
            ModulePageLayout.ApplyStandardGridStyle(grid);

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderCell.Style.Alignment = column.DefaultCellStyle.Alignment;
                column.HeaderCell.Style.Padding = column.DefaultCellStyle.Padding;
            }
        }

        // Load
        private void LoadAll()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    history.Clear();
                    LoadLeases(conn);
                    LoadBills(conn);
                    LoadPayments(conn);
                    LoadMaintenance(conn);
                    FillAll();
                }
            }
            catch (MySqlException)
            {
                ErrorHandler.ShowLoadError(this, "resident history", "Resident History");
            }
        }

        private static string Date(object value) =>
            value is DateTime d ? d.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture) : "—";

        private static string Text_(object value) =>
            value == null || value is DBNull || string.IsNullOrWhiteSpace(value.ToString()) ? "—" : value.ToString();

        // newest first; entries on the same day stay in the order leases, bills, payments, maintenance
        private void FillAll()
        {
            dgvAll.Rows.Clear();
            foreach (var row in history.OrderByDescending(h => h.Date))
            {
                dgvAll.Rows.Add(
                    row.Date.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture),
                    row.Type,
                    row.Details,
                    Peso.Format(row.Amount),
                    row.Status);
            }
        }

        private void LoadLeases(MySqlConnection conn)
        {
            const string query = @"
                SELECT u.UNIT_NO, l.START_DATE, l.END_DATE, l.MONTHLY_RENT, l.DEPOSIT, l.STATUS
                FROM lease l
                JOIN units u ON u.UNIT_ID = l.UNIT_ID
                WHERE l.RESIDENT_ID = @id
                ORDER BY l.START_DATE DESC, l.LEASE_ID DESC";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", residentId);
                using (var r = cmd.ExecuteReader())
                {
                    dgvLeases.Rows.Clear();
                    while (r.Read())
                    {
                        dgvLeases.Rows.Add(
                            r["UNIT_NO"].ToString(),
                            Date(r["START_DATE"]),
                            Date(r["END_DATE"]),
                            Peso.Format(r["MONTHLY_RENT"]),
                            Peso.Format(r["DEPOSIT"]),
                            r["STATUS"].ToString());

                        history.Add(new HistoryRow(Convert.ToDateTime(r["START_DATE"]), "Lease",
                            "Unit " + r["UNIT_NO"] + " lease, " + Date(r["START_DATE"]) + " – " + Date(r["END_DATE"]),
                            Convert.ToDecimal(r["MONTHLY_RENT"]), r["STATUS"].ToString()));
                    }
                }
            }
        }

        private void LoadBills(MySqlConnection conn)
        {
            const string query = @"
                SELECT b.BILLING_ID, u.UNIT_NO, b.BILL_TYPE, b.BILL_DATE, b.DUE_DATE,
                       b.AMOUNT, b.AMOUNT_PAID, b.BALANCE, b.STATUS
                FROM v_billing b
                JOIN lease l ON l.LEASE_ID = b.LEASE_ID
                JOIN units u ON u.UNIT_ID = l.UNIT_ID
                WHERE l.RESIDENT_ID = @id
                ORDER BY b.BILL_DATE DESC, b.BILLING_ID DESC";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", residentId);
                using (var r = cmd.ExecuteReader())
                {
                    dgvBills.Rows.Clear();
                    while (r.Read())
                    {
                        dgvBills.Rows.Add(
                            "B-" + Convert.ToInt32(r["BILLING_ID"]).ToString("D4"),
                            r["UNIT_NO"].ToString(),
                            r["BILL_TYPE"].ToString(),
                            Date(r["BILL_DATE"]),
                            Date(r["DUE_DATE"]),
                            Peso.Format(r["AMOUNT"]),
                            Peso.Format(r["AMOUNT_PAID"]),
                            Peso.Format(r["BALANCE"]),
                            r["STATUS"].ToString());

                        history.Add(new HistoryRow(Convert.ToDateTime(r["BILL_DATE"]), "Bill",
                            "B-" + Convert.ToInt32(r["BILLING_ID"]).ToString("D4") + " · " + r["BILL_TYPE"] + " · Unit " + r["UNIT_NO"],
                            Convert.ToDecimal(r["AMOUNT"]), r["STATUS"].ToString()));
                    }
                }
            }
        }

        private void LoadPayments(MySqlConnection conn)
        {
            const string query = @"
                SELECT p.REF_NO, p.BILLING_ID, p.PAYMENT_DATE, p.PAYMENT_MODE, p.AMOUNT, p.STATUS
                FROM payment p
                JOIN billing b ON b.BILLING_ID = p.BILLING_ID
                JOIN lease l ON l.LEASE_ID = b.LEASE_ID
                WHERE l.RESIDENT_ID = @id
                ORDER BY p.PAYMENT_DATE DESC, p.PAYMENT_ID DESC";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", residentId);
                using (var r = cmd.ExecuteReader())
                {
                    dgvPayments.Rows.Clear();
                    while (r.Read())
                    {
                        dgvPayments.Rows.Add(
                            Text_(r["REF_NO"]),
                            "B-" + Convert.ToInt32(r["BILLING_ID"]).ToString("D4"),
                            Date(r["PAYMENT_DATE"]),
                            r["PAYMENT_MODE"].ToString(),
                            Peso.Format(r["AMOUNT"]),
                            r["STATUS"].ToString());

                        history.Add(new HistoryRow(Convert.ToDateTime(r["PAYMENT_DATE"]), "Payment",
                            Text_(r["REF_NO"]) + " · B-" + Convert.ToInt32(r["BILLING_ID"]).ToString("D4") + " · " + r["PAYMENT_MODE"],
                            Convert.ToDecimal(r["AMOUNT"]), r["STATUS"].ToString()));
                    }
                }
            }
        }

        private void LoadMaintenance(MySqlConnection conn)
        {
            const string query = @"
                SELECT m.DATE_REPORTED, u.UNIT_NO, m.MAINTENANCE_TYPE, m.PROBLEM,
                       m.PRIORITY, m.STATUS, m.DATE_COMPLETED, m.COST
                FROM maintenance_request m
                LEFT JOIN units u ON u.UNIT_ID = m.UNIT_ID
                WHERE m.RESIDENT_ID = @id
                ORDER BY m.DATE_REPORTED DESC, m.REPORT_ID DESC";

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", residentId);
                using (var r = cmd.ExecuteReader())
                {
                    dgvMaintenance.Rows.Clear();
                    while (r.Read())
                    {
                        dgvMaintenance.Rows.Add(
                            Date(r["DATE_REPORTED"]),
                            r["UNIT_NO"] is DBNull ? "Common area" : r["UNIT_NO"].ToString(),
                            r["MAINTENANCE_TYPE"].ToString(),
                            Text_(r["PROBLEM"]),
                            r["PRIORITY"].ToString(),
                            r["STATUS"].ToString(),
                            Date(r["DATE_COMPLETED"]),
                            Peso.Format(r["COST"]));

                        history.Add(new HistoryRow(Convert.ToDateTime(r["DATE_REPORTED"]), "Maintenance",
                            (r["UNIT_NO"] is DBNull ? "Common area" : "Unit " + r["UNIT_NO"]) + " · " + r["MAINTENANCE_TYPE"] + " · " + Text_(r["PROBLEM"]),
                            Convert.ToDecimal(r["COST"]), r["STATUS"].ToString()));
                    }
                }
            }
        }
    }
}