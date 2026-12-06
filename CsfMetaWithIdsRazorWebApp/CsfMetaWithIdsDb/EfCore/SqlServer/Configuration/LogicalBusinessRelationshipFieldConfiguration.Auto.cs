/****************************
 * LogicalBusinessRelationshipFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.LogicalBusinessRelationshipField" /> entity
    /// </summary>
    public partial class LogicalBusinessRelationshipFieldConfiguration
        : IEntityTypeConfiguration<RazorModels.LogicalBusinessRelationshipField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.LogicalBusinessRelationshipField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.LogicalBusinessRelationshipField> builder)
        {
            // configure LogicalBusinessRelationshipField class to map to LogicalBusinessRelationshipField table
            builder.ToTable("LogicalBusinessRelationshipField", "dbo");

            // configure primary key index PK_LogicalBusinessRelationshipField
            builder.HasKey(entity => entity.LogicalBusinessRelationshipFieldId)
                    .HasName("PK_LogicalBusinessRelationshipField");

            // configure LogicalBusinessRelationshipFieldId property (primary key field)
            builder.Property(entity => entity.LogicalBusinessRelationshipFieldId).IsRequired()
                    .HasColumnName("LogicalBusinessRelationshipFieldId")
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

            // configure ParentLogicalBusinessIndexFieldId property
            builder.Property(entity => entity.ParentLogicalBusinessIndexFieldId).IsRequired()
                    .HasColumnName("ParentLogicalBusinessIndexFieldId")
                    .HasColumnType("int");

            // configure relationship to Relationship (Relationship.LogicalBusinessRelationshipFields)
            builder.HasOne<RazorModels.Relationship>(entity => entity.Relationship)
                    .WithMany(referenced => referenced.LogicalBusinessRelationshipFields)
                    .HasForeignKey(entity => entity.RelationshipId)
                    .HasConstraintName("FK_LogicalBusinessRelationshipField_RelationshipId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ChildField (LogicalBusinessRelationshipField.ChildField)
            builder.HasOne<RazorModels.Field>(entity => entity.ChildField)
                    .WithMany(referenced => referenced.LogicalBusinessRelationshipFields)
                    .HasForeignKey(entity => entity.ChildFieldId)
                    .HasConstraintName("FK_LogicalBusinessRelationshipField_ChildFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ParentLogicalBusinessIndexField (LogicalBusinessRelationshipField.ParentLogicalBusinessIndexField)
            builder.HasOne<RazorModels.LogicalBusinessIndexField>(entity => entity.ParentLogicalBusinessIndexField)
                    .WithMany(referenced => referenced.LogicalBusinessRelationshipFields)
                    .HasForeignKey(entity => entity.ParentLogicalBusinessIndexFieldId)
                    .HasConstraintName("FK_LogicalBusinessRelationshipField_ParentLogicalBusinessIndexFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_LogicalBusinessRelationshipField_RelationshipId_ChildFieldId
            builder.HasIndex(entity => new {entity.RelationshipId, entity.ChildFieldId})
                    .HasDatabaseName("AK_LogicalBusinessRelationshipField_RelationshipId_ChildFieldId")
                    .IsUnique();
        }

        #endregion
    }
}
