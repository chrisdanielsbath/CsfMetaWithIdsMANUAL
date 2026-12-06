/****************************
 * SqlServerCsfMetaWithIdsDbContextFactory.Custom.cs
 ****************************/
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.SqlServer
{
    /// <summary>
    /// EF Core SqlServer Design Time Database Context Factory for the CsfMetaModel model
    /// </summary>
    public partial class SqlServerCsfMetaWithIdsDbContextFactory : IDesignTimeDbContextFactory<SqlServerCsfMetaWithIdsDbContext>
    {

        #region Instance Methods
        public SqlServerCsfMetaWithIdsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SqlServerCsfMetaWithIdsDbContext>();
            optionsBuilder.UseSqlServer("Server=localhost; Database=CsfMetaWithIds_EXAMPLE; Trusted_Connection=True; TrustServerCertificate=True;");
            
            return new SqlServerCsfMetaWithIdsDbContext(optionsBuilder.Options);
        }

        #endregion
    }
}
