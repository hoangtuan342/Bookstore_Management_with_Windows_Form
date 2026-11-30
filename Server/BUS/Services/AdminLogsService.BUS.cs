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
    }
}
