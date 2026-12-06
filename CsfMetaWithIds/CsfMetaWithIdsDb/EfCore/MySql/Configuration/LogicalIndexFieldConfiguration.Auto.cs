/****************************
 * LogicalIndexFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.LogicalIndexField" /> entity
    /// </summary>
    public partial class LogicalIndexFieldConfiguration
        : IEntityTypeConfiguration<DbEntities.LogicalIndexField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.LogicalIndexField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.LogicalIndexField> builder)
        {
            // configure LogicalIndexField class to map to LogicalIndexField table
            builder.ToTable("LogicalIndexField", "dbo");

            // configure primary key index PK_LogicalIndexField
            builder.HasKey(entity => entity.LogicalIndexFieldId)
                    .HasName("PK_LogicalIndexField");

            // configure LogicalIndexFieldId property (primary key field)
            builder.Property(entity => entity.LogicalIndexFieldId).IsRequired()
                    .HasColumnName("LogicalIndexFieldId")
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

            // configure relationship to Index (Index.LogicalIndexFields)
            builder.HasOne<DbEntities.Index>(entity => entity.Index)
                    .WithMany(referenced => referenced.LogicalIndexFields)
                    .HasForeignKey(entity => entity.IndexId)
                    .HasConstraintName("FK_LogicalIndexField_IndexId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to Field (LogicalIndexField.Field)
            builder.HasOne<DbEntities.Field>(entity => entity.Field)
                    .WithMany(referenced => referenced.LogicalIndexFields)
                    .HasForeignKey(entity => entity.FieldId)
                    .HasConstraintName("FK_LogicalIndexField_FieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_LogicalIndexField_IndexId_FieldId
            builder.HasIndex(entity => new {entity.IndexId, entity.FieldId})
                    .HasDatabaseName("AK_LogicalIndexField_IndexId_FieldId")
                    .IsUnique();
        }

        #endregion
    }
}
