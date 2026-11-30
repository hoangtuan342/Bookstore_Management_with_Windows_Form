using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class AuditLogDao
{
    public List<ManagerAuditLogDto> GetAuditLogs(int take = 500)
    {
        var list = new List<ManagerAuditLogDto>();
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT TOP (@take) Id, OccurredAt, ActorName, ActorCode, ActorRole, Action, Area, Resource, StatusCode, IpAddress
            FROM SystemAuditLog
            ORDER BY OccurredAt DESC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@take", take);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new ManagerAuditLogDto(
                r.GetInt64(0), r.GetDateTime(1), r.IsDBNull(2) ? "" : r.GetString(2), r.IsDBNull(3) ? null : r.GetString(3),
                r.IsDBNull(4) ? "Unknown" : r.GetString(4), r.GetString(5), r.IsDBNull(6) ? "" : r.GetString(6),
                r.IsDBNull(7) ? "" : r.GetString(7), r.IsDBNull(8) ? 0 : r.GetInt32(8), r.IsDBNull(9) ? null : r.GetString(9)));
        }
        return list;
    }

    public void InsertAuditLog(AuditLogCommandDto log)
    {
        using var conn = DbConnection.Open();
        var sql = @"INSERT INTO SystemAuditLog (OccurredAt, ActorAccountId, ActorName, ActorCode, ActorRole, Action, Area, Resource, StatusCode, IpAddress)
                    VALUES (GETUTCDATE(), @accId, @actorName, @actorCode, @actorRole, @action, @area, @resource, @status, @ip)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@accId", (object?)log.AccountId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@actorName", (object?)log.LoginIdentifier ?? "System");
        cmd.Parameters.AddWithValue("@actorCode", DBNull.Value);
        cmd.Parameters.AddWithValue("@actorRole", (object?)log.TokenRole ?? "Unknown");
        cmd.Parameters.AddWithValue("@action", log.Action);
        cmd.Parameters.AddWithValue("@area", (object?)log.Area ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@resource", (object?)log.Resource ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@status", (object?)log.StatusCode ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ip", (object?)log.IpAddress ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
}
