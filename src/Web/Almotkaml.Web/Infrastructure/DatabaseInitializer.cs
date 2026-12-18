using System.Configuration;
using System.Data.SqlClient;
using Almotkaml.Accounting.EntityCore;
using Almotkaml.HR.EntityCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace Almotkaml.Web.Infrastructure
{
    /// <summary>
    /// تهيئة قاعدة البيانات الموحدة AlmotkamlERP:
    /// إنشاء القاعدة إن لم تكن موجودة، ثم إنشاء جداول كل وحدة إن كانت غائبة.
    /// تعمل مرة واحدة عند بدء التطبيق وبشكل آمن عند كل تشغيل.
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            var accConn = ConfigurationManager.AppSettings["ConnectionString"];
            if (string.IsNullOrEmpty(accConn))
                return;

            var hrConn = ConfigurationManager.AppSettings["HrConnectionString"] ?? accConn;

            EnsureDatabaseExists(accConn);

            // جداول وحدة المحاسبة (العلامة: جدول Users)
            if (!TableExists(accConn, "dbo.Users"))
            {
                using (var ctx = new AccountingDbContext(accConn, 0))
                {
                    var creator = ctx.GetService<IRelationalDatabaseCreator>();
                    creator.CreateTables();
                }
            }

            // جداول وحدة الموارد البشرية (العلامة: جدول HrUsers بعد التسمية الجديدة)
            if (!TableExists(accConn, "dbo.HrUsers"))
            {
                using (var ctx = new HrDbContext(hrConn, 0))
                {
                    var creator = ctx.GetService<IRelationalDatabaseCreator>();
                    creator.CreateTables();
                }
            }
        }

        private static void EnsureDatabaseExists(string connectionString)
        {
            var csb = new SqlConnectionStringBuilder(connectionString);
            var dbName = csb.InitialCatalog;
            if (string.IsNullOrEmpty(dbName))
                return;
            csb.InitialCatalog = "master";
            using (var conn = new SqlConnection(csb.ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "IF DB_ID(N'" + dbName.Replace("'", "''") + "') IS NULL CREATE DATABASE [" + dbName.Replace("]", "]]") + "]";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static bool TableExists(string connectionString, string tableFullName)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT CASE WHEN OBJECT_ID(@t, N'U') IS NULL THEN 0 ELSE 1 END";
                    cmd.Parameters.AddWithValue("@t", tableFullName);
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
        }
    }
}
