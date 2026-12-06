/****************************
 * MySqlCsfMetaWithIdsDbContext.Custom.cs
 ****************************/
using Microsoft.EntityFrameworkCore;
using MySql.Data.EntityFrameworkCore.Extensions;
using CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration;
using CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql
{
    /// <summary>
    /// EF Core MySql Database Context for the CsfMetaModel model, to be used when persisting and retrieving entities
    /// </summary>
    public partial class MySqlCsfMetaWithIdsDbContext : DbContext
    {

        #region Constructors

        /// <summary>
        /// Creates a new MySqlCsfMetaWithIdsDbContext
        /// </summary>
        public MySqlCsfMetaWithIdsDbContext() : base ()
        {
        }

        /// <summary>
        /// Creates a new MySqlCsfMetaWithIdsDbContext
        /// </summary>
        /// <param name="options">options</param>
        public MySqlCsfMetaWithIdsDbContext(DbContextOptions options) : base (options)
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
            optionsBuilder.UseMySQL(
                    "Server=localhost; Database=CsfMetaWithIds_EXAMPLE; Trusted_Connection=True; TrustServerCertificate=True;"
            );
        }

        #endregion
    }
}
