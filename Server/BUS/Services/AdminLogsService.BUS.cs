using System;
using System.Collections.Generic;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class AdminLogsService
    {
        private readonly AuditLogDao _auditLogDao;

        public AdminLogsService() : this(new AuditLogDao()) { }

        public AdminLogsService(AuditLogDao auditLogDao)
        {
            _auditLogDao = auditLogDao;
        }

        public AdminLogsService(BookStoreDao dao) : this(dao.AuditLogs) { }

        public List<ManagerAuditLogDto> GetLogs()
        {
            return _auditLogDao.GetAuditLogs(500);
        }

        /// <summary>
        /// Tìm kiếm nâng cao danh sách nhật ký hệ thống trên List trong RAM theo từ khóa, chức năng và khoảng thời gian.
        /// </summary>
        public static List<ManagerAuditLogDto> SearchAuditLogsAdvanced(
            List<ManagerAuditLogDto> source,
            string? keyword = null,
            string? area = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var result = new List<ManagerAuditLogDto>();
            var kw = keyword?.Trim();

            foreach (var log in source)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    bool matched =
                        log.ActorName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        (log.ActorCode?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        log.ActorRole.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        log.Area.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        log.Action.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        log.Resource.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        (log.IpAddress?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false);
                    if (!matched) continue;
                }

                if (!string.IsNullOrWhiteSpace(area) &&
                    !string.Equals(log.Area, area, StringComparison.OrdinalIgnoreCase))
                    continue;

                var date = log.OccurredAt.ToLocalTime().Date;
                if (fromDate.HasValue && date < fromDate.Value.Date) continue;
                if (toDate.HasValue && date > toDate.Value.Date) continue;

                result.Add(log);
            }

            return result;
        }
    }
}
