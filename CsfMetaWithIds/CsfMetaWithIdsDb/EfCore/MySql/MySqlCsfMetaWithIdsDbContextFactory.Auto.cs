/****************************
 * MySqlCsfMetaWithIdsDbContextFactory.Auto.cs
 ****************************/
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql
{
    /// <summary>
    /// EF Core MySql Design Time Database Context Factory for the CsfMetaWithIds model
    /// </summary>
    public partial class MySqlCsfMetaWithIdsDbContextFactory
        : IDesignTimeDbContextFactory<MySqlCsfMetaWithIdsDbContext>
    {
    }
}
