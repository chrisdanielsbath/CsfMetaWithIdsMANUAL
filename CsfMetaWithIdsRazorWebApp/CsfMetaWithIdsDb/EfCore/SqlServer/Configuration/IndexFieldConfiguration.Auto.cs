/****************************
 * IndexFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.IndexField" /> entity
    /// </summary>
    public partial class IndexFieldConfiguration
        : IEntityTypeConfiguration<RazorModels.IndexField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.IndexField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.IndexField> builder)
        {
            // configure IndexField class to map to IndexField table
            builder.ToTable("IndexField", "dbo");

            // configure primary key index PK_IndexField
            builder.HasKey(entity => entity.IndexFieldId)
                    .HasName("PK_IndexField");

            // configure IndexFieldId property (primary key field)
            builder.Property(entity => entity.IndexFieldId).IsRequired()
                    .HasColumnName("IndexFieldId")
                    .HasColumnType("int")
                    .UseIdentityColumn();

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

            // configure relationship to Index (Index.IndexFields)
            builder.HasOne<RazorModels.Index>(entity => entity.Index)
                    .WithMany(referenced => referenced.IndexFields)
                    .HasForeignKey(entity => entity.IndexId)
                    .HasConstraintName("FK_IndexField_IndexId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to Field (IndexField.Field)
            builder.HasOne<RazorModels.Field>(entity => entity.Field)
                    .WithMany(referenced => referenced.IndexFields)
                    .HasForeignKey(entity => entity.FieldId)
                    .HasConstraintName("FK_IndexField_FieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_IndexField_IndexId_FieldId
            builder.HasIndex(entity => new {entity.IndexId, entity.FieldId})
                    .HasDatabaseName("AK_IndexField_IndexId_FieldId")
                    .IsUnique();
        }

        #endregion
    }
}
