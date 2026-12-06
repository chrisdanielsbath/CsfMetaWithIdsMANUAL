/****************************
 * SubTypeConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.SubType" /> entity
    /// </summary>
    public partial class SubTypeConfiguration
        : IEntityTypeConfiguration<DbEntities.SubType>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.SubType" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.SubType> builder)
        {
            // configure SubType class to map to SubType table
            builder.ToTable("SubType", "dbo");

            // configure primary key index PK_SubType
            builder.HasKey(entity => entity.SubTypeId)
                    .HasName("PK_SubType");

            // configure SubTypeId property (primary key field)
            builder.Property(entity => entity.SubTypeId).IsRequired()
                    .HasColumnName("SubTypeId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure EntityId property
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int");

            // configure SubTypeName property
            builder.Property(entity => entity.SubTypeName).IsRequired()
                    .HasColumnName("SubTypeName")
                    .HasColumnType("varchar(200)");

            // configure SubTypeSeqNo property
            builder.Property(entity => entity.SubTypeSeqNo).IsRequired()
                    .HasColumnName("SubTypeSeqNo")
                    .HasColumnType("int");

            // configure relationship to Entity (Entity.SubTypes)
            builder.HasOne<DbEntities.Entity>(entity => entity.Entity)
                    .WithMany(referenced => referenced.SubTypes)
                    .HasForeignKey(entity => entity.EntityId)
                    .HasConstraintName("FK_SubType_EntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_SubType_EntityId_SubTypeName
            builder.HasIndex(entity => new {entity.EntityId, entity.SubTypeName})
                    .HasDatabaseName("AK_SubType_EntityId_SubTypeName")
                    .IsUnique();
        }

        #endregion
    }
}
