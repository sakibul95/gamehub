using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using Infrastructure.Helpers.Models.RoktodanDB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.DataContext
{
    public class RoktodanDBContext : DbContext
    {
        public RoktodanDBContext()
        {
        }

        public RoktodanDBContext(DbContextOptions<RoktodanDBContext> options)
            : base(options)
        {
        }

        #region Tables
        public DbSet<roktodan_userInfo> roktodan_userInfo { get; set; }
        #endregion
        #region procedure
        public DbSet<GetUsersBasedOnParamsModel> GetUsersBasedOnParamsModel { get; set; }
        #endregion
    }
}
