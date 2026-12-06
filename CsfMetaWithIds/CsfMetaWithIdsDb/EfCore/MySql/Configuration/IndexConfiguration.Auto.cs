/****************************
 * IndexConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.Index" /> entity
    /// </summary>
    public partial class IndexConfiguration
        : IEntityTypeConfiguration<DbEntities.Index>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.Index" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.Index> builder)
        {
            // configure Index class to map to Index table
            builder.ToTable("Index", "dbo");

            // configure primary key index PK_Index
            builder.HasKey(entity => entity.IndexId)
                    .HasName("PK_Index");

            // configure IndexId property (primary key field)
            builder.Property(entity => entity.IndexId).IsRequired()
                    .HasColumnName("IndexId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure EntityId property
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int");

            // configure IndexName property
            builder.Property(entity => entity.IndexName).IsRequired()
                    .HasColumnName("IndexName")
                    .HasColumnType("varchar(200)");

            // configure DbIndexName property
            builder.Property(entity => entity.DbIndexName).IsRequired(false)
                    .HasColumnName("DbIndexName")
                    .HasColumnType("varchar(200)");

            // configure IndexType property
            builder.Property(entity => entity.IndexType).IsRequired(false)
                    .HasColumnName("IndexType")
                    .HasColumnType("varchar(200)");

            // configure relationship to Entity (Entity.Indexes)
            builder.HasOne<DbEntities.Entity>(entity => entity.Entity)
                    .WithMany(referenced => referenced.Indexes)
                    .HasForeignKey(entity => entity.EntityId)
                    .HasConstraintName("FK_Index_EntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_Index_EntityId_IndexName
            builder.HasIndex(entity => new {entity.EntityId, entity.IndexName})
                    .HasDatabaseName("AK_Index_EntityId_IndexName")
                    .IsUnique();
        }

        #endregion
    }
}
