/****************************
 * FieldFamilyConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.FieldFamily" /> entity
    /// </summary>
    public partial class FieldFamilyConfiguration
        : IEntityTypeConfiguration<DbEntities.FieldFamily>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.FieldFamily" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.FieldFamily> builder)
        {
            // configure FieldFamily class to map to FieldFamily table
            builder.ToTable("FieldFamily", "dbo");

            // configure primary key index PK_FieldFamily
            builder.HasKey(entity => entity.FieldFamilyId)
                    .HasName("PK_FieldFamily");

            // configure FieldFamilyId property (primary key field)
            builder.Property(entity => entity.FieldFamilyId).IsRequired()
                    .HasColumnName("FieldFamilyId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure EntityId property
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int");

            // configure FieldFamilyName property
            builder.Property(entity => entity.FieldFamilyName).IsRequired()
                    .HasColumnName("FieldFamilyName")
                    .HasColumnType("varchar(200)");

            // configure FieldFamilySeqNo property
            builder.Property(entity => entity.FieldFamilySeqNo).IsRequired()
                    .HasColumnName("FieldFamilySeqNo")
                    .HasColumnType("int");

            // configure relationship to Entity (Entity.FieldFamilies)
            builder.HasOne<DbEntities.Entity>(entity => entity.Entity)
                    .WithMany(referenced => referenced.FieldFamilies)
                    .HasForeignKey(entity => entity.EntityId)
                    .HasConstraintName("FK_FieldFamily_EntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_FieldFamily_EntityId_FieldFamilyName
            builder.HasIndex(entity => new {entity.EntityId, entity.FieldFamilyName})
                    .HasDatabaseName("AK_FieldFamily_EntityId_FieldFamilyName")
                    .IsUnique();
        }

        #endregion
    }
}
