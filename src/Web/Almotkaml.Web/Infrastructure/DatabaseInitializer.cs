using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Reflection;
using System.Text.RegularExpressions;
using Almotkaml.Accounting.EntityCore;
using Almotkaml.HR.EntityCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Almotkaml.Extensions;
using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Web.Infrastructure
{
    /// <summary>
    /// تهيئة قاعدة AlmotkamlERP الموحدة:
    /// - إنشاء القاعدة إن لم تكن موجودة.
    /// - جداول المحاسبة + جداول الموارد في نفس القاعدة.
    /// - جدول Users مشترك بالبنية الكاملة (مكملة) ليعمل المستخدم في المنطقتين.
    /// - كل الإنشاءات محمية بشرط وجود الجدول (يعيد تشغيله بأمان).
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

            var usersExist = TableExists(accConn, "dbo.Users");
            var hrDone = TableExists(accConn, "dbo.Employees");

            if (!usersExist)
            {
                // أول تشغيل: إنشاء جداول المحاسبة أولًا…
                CreateTablesGuarded(new AccountingDbContext(accConn, 0), accConn);
                // …ثم حذف جدول Users الفارغ (وقيوده) لإعادة إنشائه ببنية الموارد الكاملة
                DropTableWithForeignKeys(accConn, "dbo.Users");
                // …وأخيرًا جداول الموارد التي تُنشئ الجدول المشترك بالبنية المكملة
                CreateTablesGuarded(new HrDbContext(hrConn, 0), accConn);
            }
            else if (!hrDone)
            {
                // حالة ناقصة (مثل استعادة قاعدة جزئية): إكمال جداول الموارد بأمان
                CreateTablesGuarded(new HrDbContext(hrConn, 0), accConn);
            }

            // EF يُشغّل Migrate() عند أول طلب — نسجّل كل الترحيلات كمُطبَّقة
            // لأن الجداول أُنشئت أصلًا بسكربتاتنا (وإلا فشل بقول "الجدول موجود")
            MarkMigrationsApplied(accConn, typeof(AccountingDbContext).Assembly);
            MarkMigrationsApplied(accConn, typeof(HrDbContext).Assembly);

            SeedIfEmpty(accConn);

            // إصلاح القاعدة المزروعة مسبقًا: كلمة المرور كانت نصًا صريحًا
            // والاستعلام يقارن بـ MD5 — نُحوّل 'admin' النصية فقط (آمن ومحسوب)
            var adminHash = Almotkaml.Accounting.EntityCore.Configurations.ToPasswordHash("admin");
            ExecuteSql(accConn,
                "IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [UserName] = N'admin' AND ([Password] = N'admin' OR [Password] = N'21232f297a57a5a743894a0e4a801fc3')) " +
                "UPDATE [dbo].[Users] SET [Password] = N'" + adminHash + "' " +
                "WHERE [UserName] = N'admin' AND ([Password] = N'admin' OR [Password] = N'21232f297a57a5a743894a0e4a801fc3')");
        }

        /// <summary>
        /// تسجيل كل ترحيلات EF المجمّدة في المشروع كمُطبَّقة مسبقًا في
        /// __EFMigrationsHistory — لأن الجداول أُنشئت بسكربتاتنا المحمية،
        /// وبذلك يصبح Database.Migrate() (الذي يُستدعى عند أول طلب) بلا عمل.
        /// </summary>
        private static void MarkMigrationsApplied(string connectionString, Assembly migrationsAssembly)
        {
            ExecuteSql(connectionString,
                "IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]') IS NULL " +
                "CREATE TABLE [dbo].[__EFMigrationsHistory] (" +
                "[MigrationId] nvarchar(150) NOT NULL, " +
                "[ProductVersion] nvarchar(32) NOT NULL, " +
                "CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId]))");

            Type[] types;
            try { types = migrationsAssembly.GetTypes(); }
            catch (ReflectionTypeLoadException ex) { types = ex.Types.Where(x => x != null).ToArray(); }

            foreach (var type in types)
            {
                if (type.IsAbstract || !typeof(Migration).IsAssignableFrom(type))
                    continue;
                var attr = (MigrationAttribute)Attribute.GetCustomAttribute(type, typeof(MigrationAttribute));
                if (attr == null || string.IsNullOrEmpty(attr.Id))
                    continue;
                ExecuteSql(connectionString,
                    "IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = @n) " +
                    "INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (@n, N'1.1.0')",
                    attr.Id);
            }
        }

        /// <summary>
        /// عند القاعدة الفارغة: سنة مالية + مستخدم تجريبي admin بكل الصلاحيات في المنطقتين
        /// ليكون النظام قابلًا للاختبار فور النشر.
        /// </summary>
        private static void SeedIfEmpty(string connectionString)
        {
            // سنة مالية (مطلوبة لتسجيل الدخول في المحاسبة)
            if (ScalarInt(connectionString, "SELECT COUNT(*) FROM FiscalYears") == 0)
            {
                var year = DateTime.Now.Year;
                ExecuteSql(connectionString,
                    "INSERT INTO FiscalYears (Year, IsClosed, _CreatedBy, _DateCreated, _DateModified, _ModifiedBy) " +
                    "VALUES (" + year + ", 0, 0, GETDATE(), GETDATE(), 0)");
            }

            if (ScalarInt(connectionString, "SELECT COUNT(*) FROM Users") > 0)
                return; // توجد بيانات فعلية → لا نزرع شيء

            // صلاحيات كاملة (JSON لكل خاصية bool = true)
            var accPermJson = FullPermissionsJson(typeof(Almotkaml.Accounting.Permission));
            var hrPermJson  = FullPermissionsJson(typeof(Almotkaml.HR.Permission));
            var notifyJson  = new Almotkaml.Accounting.Permission().ToSerializedObject(); // Notify كحقن احتياطي

            // مجموعة صلاحيات المحاسبة
            var accGroupId = ExecuteScalar(connectionString,
                "INSERT INTO UserGroups (Name, _Permissions, _CreatedBy, _DateCreated, _DateModified, _ModifiedBy) " +
                "VALUES (N'المدير الكامل', @p, 0, GETDATE(), GETDATE(), 0); SELECT SCOPE_IDENTITY();", accPermJson);

            // مجموعة صلاحيات الموارد
            var hrGroupId = ExecuteScalar(connectionString,
                "INSERT INTO HrUserGroups (Name, _Permissions, _CreatedBy, _DateCreated, _DateModified, _ModifiedBy) " +
                "VALUES (N'المدير الكامل', @p, 0, GETDATE(), GETDATE(), 0); SELECT SCOPE_IDENTITY();", hrPermJson);

            // المستخدم التجريبي في الجدول المشترك
            var adminHashSeed = Almotkaml.Accounting.EntityCore.Configurations.ToPasswordHash("admin");
            ExecuteSql(connectionString,
                "INSERT INTO Users (Title, UserName, Password, UserGroupId, HrUserGroupId, CheckUserPerm, TechnicalSupport, " +
                "_CreatedBy, _DateCreated, _DateModified, _ModifiedBy, _Notify) " +
                "VALUES (N'مدير النظام', 'admin', '" + adminHashSeed + "', " + accGroupId + ", " + hrGroupId + ", 0, 0, 0, GETDATE(), GETDATE(), 0, @n)",
                notifyJson);
        }

        private static string FullPermissionsJson(Type permissionType)
        {
            var instance = Activator.CreateInstance(permissionType);
            foreach (var prop in permissionType.GetProperties())
            {
                if (prop.PropertyType == typeof(bool) && prop.CanWrite)
                    prop.SetValue(instance, true);
            }
            return instance.ToSerializedObject();
        }

        private static int ScalarInt(string connectionString, string sql)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private static object ExecuteScalar(string connectionString, string sql, string paramValue = null)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    if (paramValue != null)
                        cmd.Parameters.AddWithValue("@p", paramValue);
                    var result = cmd.ExecuteScalar();
                    return Convert.ToDecimal(result);
                }
            }
        }

        /// <summary>
        /// تنفيذ سكربت إنشاء الجداول على دفعات مع شرط عدم وجود الجدول (IF OBJECT_ID IS NULL)
        /// ليعمل عند كل تشغيل دون أخطاء "الجدول موجود مسبقًا".
        /// </summary>
        private static void CreateTablesGuarded(DbContext ctx, string connectionString)
        {
            var creator = ctx.GetService<IRelationalDatabaseCreator>();
            string script = null;
            try
            {
                var mi = creator.GetType().GetMethod("GetCreateTablesScript",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (mi != null)
                    script = mi.Invoke(creator, null) as string;
            }
            catch
            {
                script = null;
            }

            if (string.IsNullOrEmpty(script))
            {
                creator.CreateTables();
                return;
            }

            var batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            foreach (var raw in batches)
            {
                var sql = raw.Trim();
                if (sql.Length == 0)
                    continue;

                // حماية CREATE TABLE: IF OBJECT_ID(...) IS NULL CREATE TABLE ...
                sql = Regex.Replace(sql,
                    @"CREATE TABLE\s+(\[dbo\]\.\[[^\]]+\])",
                    "IF OBJECT_ID(N'$1', N'U') IS NULL CREATE TABLE $1",
                    RegexOptions.IgnoreCase);

                var isIndexScript = Regex.IsMatch(sql, @"CREATE\s+(?:UNIQUE\s+)?INDEX", RegexOptions.IgnoreCase);

                try
                {
                    ExecuteSql(connectionString, sql);
                }
                catch (SqlException)
                {
                    // فهارس مكررة أو جداول موجودة في حالة استعادة جزئية → تجاهل
                    if (!isIndexScript)
                        throw;
                }
            }
        }

        private static void DropTableWithForeignKeys(string connectionString, string tableFullName)
        {
            var sql = @"
DECLARE @sql nvarchar(max) = N'';
SELECT @sql += N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id)) + N'.' + QUOTENAME(OBJECT_NAME(parent_object_id))
             + N' DROP CONSTRAINT ' + QUOTENAME(name) + N';'
FROM sys.foreign_keys
WHERE referenced_object_id = OBJECT_ID(N'" + tableFullName + @"');
IF @sql <> N'' EXEC sp_executesql @sql;
IF OBJECT_ID(N'" + tableFullName + @"', N'U') IS NOT NULL DROP TABLE " + tableFullName + @";";
            ExecuteSql(connectionString, sql);
        }

        private static void ExecuteSql(string connectionString, string sql, string paramValue = null)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.CommandTimeout = 300;
                    if (paramValue != null)
                        cmd.Parameters.AddWithValue("@n", paramValue);
                    cmd.ExecuteNonQuery();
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
