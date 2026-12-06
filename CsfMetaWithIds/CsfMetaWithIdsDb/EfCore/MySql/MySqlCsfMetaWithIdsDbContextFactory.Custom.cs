/****************************
 * MySqlCsfMetaWithIdsDbContextFactory.Custom.cs
 ****************************/
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql
{
    /// <summary>
    /// EF Core MySql Design Time Database Context Factory for the CsfMetaModel model
    /// </summary>
    public partial class MySqlCsfMetaWithIdsDbContextFactory : IDesignTimeDbContextFactory<MySqlCsfMetaWithIdsDbContext>
    {

        #region Instance Methods
        public MySqlCsfMetaWithIdsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MySqlCsfMetaWithIdsDbContext>();
            optionsBuilder.UseMySQL("Server=localhost; Database=CsfMetaWithIds_EXAMPLE; Trusted_Connection=True; TrustServerCertificate=True;");
            
            return new MySqlCsfMetaWithIdsDbContext(optionsBuilder.Options);
        }

        #endregion
    }
}
