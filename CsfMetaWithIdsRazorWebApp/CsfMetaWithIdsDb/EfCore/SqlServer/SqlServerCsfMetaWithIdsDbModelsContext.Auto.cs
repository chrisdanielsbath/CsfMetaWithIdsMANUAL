/****************************
 * SqlServerCsfMetaWithIdsDbModelsContext.Auto.cs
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

        #region Instance Properties
        public DbSet<RazorModels.BusinessIndexField> BusinessIndexFields { get; set; }
        public DbSet<RazorModels.BusinessRelationshipField> BusinessRelationshipFields { get; set; }
        public DbSet<RazorModels.DataType> DataTypes { get; set; }
        public DbSet<RazorModels.Domain> Domains { get; set; }
        public DbSet<RazorModels.Entity> Entities { get; set; }
        public DbSet<RazorModels.EntityIncludePath> EntityIncludePaths { get; set; }
        public DbSet<RazorModels.Enumeration> Enumerations { get; set; }
        public DbSet<RazorModels.EnumerationMember> EnumerationMembers { get; set; }
        public DbSet<RazorModels.Field> Fields { get; set; }
        public DbSet<RazorModels.FieldFamily> FieldFamilies { get; set; }
        public DbSet<RazorModels.Index> Indexes { get; set; }
        public DbSet<RazorModels.IndexField> IndexFields { get; set; }
        public DbSet<RazorModels.LogicalBusinessIndexField> LogicalBusinessIndexFields { get; set; }
        public DbSet<RazorModels.LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields { get; set; }
        public DbSet<RazorModels.LogicalIndexField> LogicalIndexFields { get; set; }
        public DbSet<RazorModels.LogicalRelationshipField> LogicalRelationshipFields { get; set; }
        public DbSet<RazorModels.Model> Models { get; set; }
        public DbSet<RazorModels.Relationship> Relationships { get; set; }
        public DbSet<RazorModels.RelationshipField> RelationshipFields { get; set; }
        public DbSet<RazorModels.SubType> SubTypes { get; set; }
        public DbSet<RazorModels.SubTypeFieldFamily> SubTypeFieldFamilies { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Configures the database tables that store entity details
        /// </summary>
        /// <param name="modelBuilder">the ModelBuilder to be used</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new BusinessIndexFieldConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRelationshipFieldConfiguration());
            modelBuilder.ApplyConfiguration(new DataTypeConfiguration());
            modelBuilder.ApplyConfiguration(new DomainConfiguration());
            modelBuilder.ApplyConfiguration(new EntityConfiguration());
            modelBuilder.ApplyConfiguration(new EntityIncludePathConfiguration());
            modelBuilder.ApplyConfiguration(new EnumerationConfiguration());
            modelBuilder.ApplyConfiguration(new EnumerationMemberConfiguration());
            modelBuilder.ApplyConfiguration(new FieldConfiguration());
            modelBuilder.ApplyConfiguration(new FieldFamilyConfiguration());
            modelBuilder.ApplyConfiguration(new IndexConfiguration());
            modelBuilder.ApplyConfiguration(new IndexFieldConfiguration());
            modelBuilder.ApplyConfiguration(new LogicalBusinessIndexFieldConfiguration());
            modelBuilder.ApplyConfiguration(new LogicalBusinessRelationshipFieldConfiguration());
            modelBuilder.ApplyConfiguration(new LogicalIndexFieldConfiguration());
            modelBuilder.ApplyConfiguration(new LogicalRelationshipFieldConfiguration());
            modelBuilder.ApplyConfiguration(new ModelConfiguration());
            modelBuilder.ApplyConfiguration(new RelationshipConfiguration());
            modelBuilder.ApplyConfiguration(new RelationshipFieldConfiguration());
            modelBuilder.ApplyConfiguration(new SubTypeConfiguration());
            modelBuilder.ApplyConfiguration(new SubTypeFieldFamilyConfiguration());
        }

        #endregion
    }
}
