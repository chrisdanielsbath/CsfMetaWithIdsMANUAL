/****************************
 * LogicalBusinessIndexFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.LogicalBusinessIndexField" /> entity
    /// </summary>
    public partial class LogicalBusinessIndexFieldConfiguration
        : IEntityTypeConfiguration<DbEntities.LogicalBusinessIndexField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.LogicalBusinessIndexField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.LogicalBusinessIndexField> builder)
        {
            // configure LogicalBusinessIndexField class to map to LogicalBusinessIndexField table
            builder.ToTable("LogicalBusinessIndexField", "dbo");

            // configure primary key index PK_LogicalBusinessIndexField
            builder.HasKey(entity => entity.LogicalBusinessIndexFieldId)
                    .HasName("PK_LogicalBusinessIndexField");

            // configure LogicalBusinessIndexFieldId property (primary key field)
            builder.Property(entity => entity.LogicalBusinessIndexFieldId).IsRequired()
                    .HasColumnName("LogicalBusinessIndexFieldId")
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

            // configure relationship to Index (Index.LogicalBusinessFields)
            builder.HasOne<DbEntities.Index>(entity => entity.Index)
                    .WithMany(referenced => referenced.LogicalBusinessFields)
                    .HasForeignKey(entity => entity.IndexId)
                    .HasConstraintName("FK_LogicalBusinessIndexField_IndexId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to Field (LogicalBusinessIndexField.Field)
            builder.HasOne<DbEntities.Field>(entity => entity.Field)
                    .WithMany(referenced => referenced.LogicalBusinessIndexFields)
                    .HasForeignKey(entity => entity.FieldId)
                    .HasConstraintName("FK_LogicalBusinessIndexField_FieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_LogicalBusinessIndexField_IndexId_FieldId
            builder.HasIndex(entity => new {entity.IndexId, entity.FieldId})
                    .HasDatabaseName("AK_LogicalBusinessIndexField_IndexId_FieldId")
                    .IsUnique();
        }

        #endregion
    }
}
