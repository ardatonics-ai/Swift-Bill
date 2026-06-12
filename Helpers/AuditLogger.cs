using System;
using System.Data.SQLite;
using Swift_Bill.Data;

namespace Swift_Bill.Helpers
{
    public static class AuditLogger
    {
        public static void Log(
            int userId,
            int firmId,
            string action,
            string tableName,
            int recordId,
            string remarks = "")
        {
            try
            {
                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

INSERT INTO audit_log
(
    user_id,
    firm_id,
    action,
    table_name,
    record_id,
    remarks
)
VALUES
(
    @user,
    @firm,
    @action,
    @table,
    @record,
    @remarks
)

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@user",
                        userId);

                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firmId);

                    cmd.Parameters.AddWithValue(
                        "@action",
                        action);

                    cmd.Parameters.AddWithValue(
                        "@table",
                        tableName);

                    cmd.Parameters.AddWithValue(
                        "@record",
                        recordId);

                    cmd.Parameters.AddWithValue(
                        "@remarks",
                        remarks ?? "");

                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Never break business workflow
                // because audit logging failed.
            }
        }
    }
}