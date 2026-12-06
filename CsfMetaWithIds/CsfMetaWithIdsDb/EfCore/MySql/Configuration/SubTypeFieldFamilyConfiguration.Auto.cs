/****************************
 * SubTypeFieldFamilyConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.SubTypeFieldFamily" /> entity
    /// </summary>
    public partial class SubTypeFieldFamilyConfiguration
        : IEntityTypeConfiguration<DbEntities.SubTypeFieldFamily>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.SubTypeFieldFamily" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.SubTypeFieldFamily> builder)
        {
            // configure SubTypeFieldFamily class to map to SubTypeFieldFamily table
            builder.ToTable("SubTypeFieldFamily", "dbo");

            // configure primary key index PK_SubTypeFieldFamily
            builder.HasKey(entity => entity.SubTypeFieldFamilyId)
                    .HasName("PK_SubTypeFieldFamily");

            // configure SubTypeFieldFamilyId property (primary key field)
            builder.Property(entity => entity.SubTypeFieldFamilyId).IsRequired()
                    .HasColumnName("SubTypeFieldFamilyId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure SubTypeId property
            builder.Property(entity => entity.SubTypeId).IsRequired()
                    .HasColumnName("SubTypeId")
                    .HasColumnType("int");

            // configure FieldFamilyId property
            builder.Property(entity => entity.FieldFamilyId).IsRequired()
                    .HasColumnName("FieldFamilyId")
                    .HasColumnType("int");

            // configure SubTypeFieldFamilySeqNo property
            builder.Property(entity => entity.SubTypeFieldFamilySeqNo).IsRequired()
                    .HasColumnName("SubTypeFieldFamilySeqNo")
                    .HasColumnType("int");

            // configure relationship to SubType (SubType.SubTypeFieldFamilies)
            builder.HasOne<DbEntities.SubType>(entity => entity.SubType)
                    .WithMany(referenced => referenced.SubTypeFieldFamilies)
                    .HasForeignKey(entity => entity.SubTypeId)
                    .HasConstraintName("FK_SubTypeFieldFamily_SubTypeId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to FieldFamily (SubTypeFieldFamily.FieldFamily)
            builder.HasOne<DbEntities.FieldFamily>(entity => entity.FieldFamily)
                    .WithMany(referenced => referenced.FieldFamilyRefs)
                    .HasForeignKey(entity => entity.FieldFamilyId)
                    .HasConstraintName("FK_SubTypeFieldFamily_FieldFamilyId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_SubTypeFieldFamily_SubTypeId_FieldFamilyId
            builder.HasIndex(entity => new {entity.SubTypeId, entity.FieldFamilyId})
                    .HasDatabaseName("AK_SubTypeFieldFamily_SubTypeId_FieldFamilyId")
                    .IsUnique();
        }

        #endregion
    }
}
