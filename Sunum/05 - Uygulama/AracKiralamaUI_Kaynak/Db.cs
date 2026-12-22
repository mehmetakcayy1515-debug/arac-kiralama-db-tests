using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AracKiralamaUI;

/// <summary>SQL Server erişim katmanı (AracKiralama14DB).</summary>
public static class Db
{
    /// <summary>
    /// Varsayılan bağlantı: yerel SQL Server, Windows kimlik doğrulaması.
    /// Farklı bir sunucu için ARAC_CONNSTR ortam değişkeni tanımlanabilir.
    /// </summary>
    public static string ConnStr { get; } =
        Environment.GetEnvironmentVariable("ARAC_CONNSTR")
        ?? "Server=localhost;Database=AracKiralama14DB;Trusted_Connection=True;TrustServerCertificate=True;";

    public const string DatabaseName = "AracKiralama14DB";

    private static SqlCommand Build(SqlConnection conn, SqlTransaction tx, string sql, bool isSp, (string name, object value)[] ps)
    {
        var cmd = new SqlCommand(sql, conn, tx)
        {
            CommandType = isSp ? CommandType.StoredProcedure : CommandType.Text,
            CommandTimeout = 30
        };
        foreach (var (name, value) in ps ?? Array.Empty<(string, object)>())
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    /// <summary>Serbest SQL çalıştırır ve sonucu DataTable olarak döndürür.</summary>
    public static DataTable Query(string sql, params (string name, object value)[] ps)
    {
        using var conn = new SqlConnection(ConnStr);
        using var cmd = Build(conn, null, sql, false, ps);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    /// <summary>Saklı yordamı çalıştırır, varsa sonuç kümesini DataTable olarak döndürür.</summary>
    public static DataTable Sp(string procedure, params (string name, object value)[] ps)
        => Query(procedure, true, ps);

    /// <summary>Sonuç kümesi döndürmeyen saklı yordamları çalıştırır.</summary>
    public static int Exec(string procedure, params (string name, object value)[] ps)
    {
        using var conn = new SqlConnection(ConnStr);
        using var cmd = Build(conn, null, procedure, true, ps);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    /// <summary>Parametreli INSERT/UPDATE/DELETE çalıştırır.</summary>
    public static int ExecSql(string sql, params (string name, object value)[] ps)
    {
        using var conn = new SqlConnection(ConnStr);
        using var cmd = Build(conn, null, sql, false, ps);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    private static DataTable Query(string procedure, bool isSp, (string name, object value)[] ps)
    {
        using var conn = new SqlConnection(ConnStr);
        using var cmd = Build(conn, null, procedure, isSp, ps);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    /// <summary>Bağlantıyı dener; (başarılı, sunucu adı) döndürür.</summary>
    public static (bool ok, string info) TestConnection()
    {
        try
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var cmd = new SqlCommand("SELECT @@SERVERNAME + ' · ' + DB_NAME()", conn);
            var info = cmd.ExecuteScalar()?.ToString() ?? conn.DataSource;
            return (true, info);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}
