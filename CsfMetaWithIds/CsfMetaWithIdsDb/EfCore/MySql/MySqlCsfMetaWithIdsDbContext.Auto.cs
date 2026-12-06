/****************************
 * MySqlCsfMetaWithIdsDbContext.Auto.cs
 ****************************/
using Microsoft.EntityFrameworkCore;
using MySql.Data.EntityFrameworkCore.Extensions;
using CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration;
using CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql
{
    /// <summary>
    /// EF Core MySql Database Context for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// </summary>
    public partial class MySqlCsfMetaWithIdsDbContext
        : DbContext
    {

        #region Instance Properties
        public DbSet<BusinessIndexField> BusinessIndexFields { get; set; }
        public DbSet<BusinessRelationshipField> BusinessRelationshipFields { get; set; }
        public DbSet<DataType> DataTypes { get; set; }
        public DbSet<Domain> Domains { get; set; }
        public DbSet<Entity> Entities { get; set; }
        public DbSet<EntityIncludePath> EntityIncludePaths { get; set; }
        public DbSet<Enumeration> Enumerations { get; set; }
        public DbSet<EnumerationMember> EnumerationMembers { get; set; }
        public DbSet<Field> Fields { get; set; }
        public DbSet<FieldFamily> FieldFamilies { get; set; }
        public DbSet<Index> Indexes { get; set; }
        public DbSet<IndexField> IndexFields { get; set; }
        public DbSet<LogicalBusinessIndexField> LogicalBusinessIndexFields { get; set; }
        public DbSet<LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields { get; set; }
        public DbSet<LogicalIndexField> LogicalIndexFields { get; set; }
        public DbSet<LogicalRelationshipField> LogicalRelationshipFields { get; set; }
        public DbSet<Model> Models { get; set; }
        public DbSet<Relationship> Relationships { get; set; }
        public DbSet<RelationshipField> RelationshipFields { get; set; }
        public DbSet<SubType> SubTypes { get; set; }
        public DbSet<SubTypeFieldFamily> SubTypeFieldFamilies { get; set; }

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
