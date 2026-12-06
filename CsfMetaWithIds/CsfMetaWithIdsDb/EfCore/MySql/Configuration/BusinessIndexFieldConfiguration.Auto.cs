/****************************
 * BusinessIndexFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.BusinessIndexField" /> entity
    /// </summary>
    public partial class BusinessIndexFieldConfiguration
        : IEntityTypeConfiguration<DbEntities.BusinessIndexField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.BusinessIndexField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.BusinessIndexField> builder)
        {
            // configure BusinessIndexField class to map to BusinessIndexField table
            builder.ToTable("BusinessIndexField", "dbo");

            // configure primary key index PK_BusinessIndexField
            builder.HasKey(entity => entity.BusinessIndexFieldId)
                    .HasName("PK_BusinessIndexField");

            // configure BusinessIndexFieldId property (primary key field)
            builder.Property(entity => entity.BusinessIndexFieldId).IsRequired()
                    .HasColumnName("BusinessIndexFieldId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure IndexId property
            builder.Property(entity => entity.IndexId).IsRequired()
                    .HasColumnName("IndexId")
                    .HasColumnType("int");

            // configure FieldId property
            builder.Property(entity => entity.FieldId).IsRequired()
                    .HasColumnName("FieldId")
                    .HasColumnType("int");

            // configure SeqNo property
            builder.Property(entity => entity.SeqNo).IsRequired()
                    .HasColumnName("SeqNo")
                    .HasColumnType("int");

            // configure relationship to Index (Index.BusinessFields)
            builder.HasOne<DbEntities.Index>(entity => entity.Index)
                    .WithMany(referenced => referenced.BusinessFields)
                    .HasForeignKey(entity => entity.IndexId)
                    .HasConstraintName("FK_BusinessIndexField_IndexId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to Field (BusinessIndexField.Field)
            builder.HasOne<DbEntities.Field>(entity => entity.Field)
                    .WithMany(referenced => referenced.BusinessIndexFields)
                    .HasForeignKey(entity => entity.FieldId)
                    .HasConstraintName("FK_BusinessIndexField_FieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_BusinessIndexField_IndexId_FieldId
            builder.HasIndex(entity => new {entity.IndexId, entity.FieldId})
                    .HasDatabaseName("AK_BusinessIndexField_IndexId_FieldId")
                    .IsUnique();
        }

        #endregion
    }
}
