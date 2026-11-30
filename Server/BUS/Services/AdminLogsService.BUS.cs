using System;
using System.Collections.Generic;
using TrangSach.Shared.DTO;

namespace TrangSach.BUS
{
    public class AdminLogsService
    {
        private readonly UserDao _userDao;

        public AdminLogsService() : this(new UserDao()) { }

        public AdminLogsService(UserDao userDao)
        {
            _userDao = userDao;
        }

        public AdminLogsService(BookStoreDao dao) : this(dao.Users) { }

        public List<ManagerAuditLogDto> GetLogs()
        {
            return _userDao.GetAuditLogs(500);
        }
    }
}
