/****************************
 * RelationshipFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.RelationshipField" /> entity
    /// </summary>
    public partial class RelationshipFieldConfiguration
        : IEntityTypeConfiguration<RazorModels.RelationshipField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.RelationshipField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.RelationshipField> builder)
        {
            // configure RelationshipField class to map to RelationshipField table
            builder.ToTable("RelationshipField", "dbo");

            // configure primary key index PK_RelationshipField
            builder.HasKey(entity => entity.RelationshipFieldId)
                    .HasName("PK_RelationshipField");

            // configure RelationshipFieldId property (primary key field)
            builder.Property(entity => entity.RelationshipFieldId).IsRequired()
                    .HasColumnName("RelationshipFieldId")
                    .HasColumnType("int")
                    .UseIdentityColumn();

            // configure RelationshipId property
            builder.Property(entity => entity.RelationshipId).IsRequired()
                    .HasColumnName("RelationshipId")
                    .HasColumnType("int");

            // configure ChildFieldId property
            builder.Property(entity => entity.ChildFieldId).IsRequired()
                    .HasColumnName("ChildFieldId")
                    .HasColumnType("int");

            // configure ParentIndexFieldId property
            builder.Property(entity => entity.ParentIndexFieldId).IsRequired()
                    .HasColumnName("ParentIndexFieldId")
                    .HasColumnType("int");

            // configure relationship to Relationship (Relationship.RelationshipFields)
            builder.HasOne<RazorModels.Relationship>(entity => entity.Relationship)
                    .WithMany(referenced => referenced.RelationshipFields)
                    .HasForeignKey(entity => entity.RelationshipId)
                    .HasConstraintName("FK_RelationshipField_RelationshipId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ChildField (RelationshipField.ChildField)
            builder.HasOne<RazorModels.Field>(entity => entity.ChildField)
                    .WithMany(referenced => referenced.RelationshipFields)
                    .HasForeignKey(entity => entity.ChildFieldId)
                    .HasConstraintName("FK_RelationshipField_ChildFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ParentIndexField (RelationshipField.ParentIndexField)
            builder.HasOne<RazorModels.IndexField>(entity => entity.ParentIndexField)
                    .WithMany(referenced => referenced.RelationshipFields)
                    .HasForeignKey(entity => entity.ParentIndexFieldId)
                    .HasConstraintName("FK_RelationshipField_ParentIndexFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_RelationshipField_RelationshipId_ChildFieldId
            builder.HasIndex(entity => new {entity.RelationshipId, entity.ChildFieldId})
                    .HasDatabaseName("AK_RelationshipField_RelationshipId_ChildFieldId")
                    .IsUnique();
        }

        #endregion
    }
}
