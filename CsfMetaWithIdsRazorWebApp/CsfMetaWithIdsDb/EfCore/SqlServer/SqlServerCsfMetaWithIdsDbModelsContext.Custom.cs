/****************************
 * SqlServerCsfMetaWithIdsDbModelsContext.Custom.cs
 ****************************/
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer
{
    /// <summary>
    /// EF Core SqlServer Database Context for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// </summary>
    public partial class SqlServerCsfMetaWithIdsDbModelsContext
        : DbContext
    {

        #region Constructors

        /// <summary>
        /// Creates a new SqlServerCsfMetaWithIdsDbModelsContext
        /// </summary>
        public SqlServerCsfMetaWithIdsDbModelsContext()
            : base ()
        {
        }

        /// <summary>
        /// Creates a new SqlServerCsfMetaWithIdsDbModelsContext
        /// </summary>
        /// <param name="options">options</param>
        public SqlServerCsfMetaWithIdsDbModelsContext(DbContextOptions options)
            : base (options)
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
