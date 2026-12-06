/****************************
 * SqlServerCsfMetaWithIdsDbContext.Custom.cs
 ****************************/
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration;
using CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.SqlServer
{
    /// <summary>
    /// EF Core SqlServer Database Context for the CsfMetaModel model, to be used when persisting and retrieving entities
    /// </summary>
    public partial class SqlServerCsfMetaWithIdsDbContext : DbContext
    {

        #region Constructors

        /// <summary>
        /// Creates a new SqlServerCsfMetaWithIdsDbContext
        /// </summary>
        public SqlServerCsfMetaWithIdsDbContext() : base ()
        {
        }

        /// <summary>
        /// Creates a new SqlServerCsfMetaWithIdsDbContext
        /// </summary>
        /// <param name="options">options</param>
        public SqlServerCsfMetaWithIdsDbContext(DbContextOptions options) : base (options)
        {
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Configures the database connection to be used when persisting and retrieving entities
        /// </summary>
        /// <param name="optionsBuilder">the DbContextOptionsBuilder to be used</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                    "Server=localhost; Database=CsfMetaWithIds_EXAMPLE; Trusted_Connection=True; TrustServerCertificate=True;"
            );
        }

        #endregion
    }
}
