/****************************
 * LogicalRelationshipFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.LogicalRelationshipField" /> entity
    /// </summary>
    public partial class LogicalRelationshipFieldConfiguration
        : IEntityTypeConfiguration<DbEntities.LogicalRelationshipField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.LogicalRelationshipField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.LogicalRelationshipField> builder)
        {
            // configure LogicalRelationshipField class to map to LogicalRelationshipField table
            builder.ToTable("LogicalRelationshipField", "dbo");

            // configure primary key index PK_LogicalRelationshipField
            builder.HasKey(entity => entity.LogicalRelationshipFieldId)
                    .HasName("PK_LogicalRelationshipField");

            // configure LogicalRelationshipFieldId property (primary key field)
            builder.Property(entity => entity.LogicalRelationshipFieldId).IsRequired()
                    .HasColumnName("LogicalRelationshipFieldId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure RelationshipId property
            builder.Property(entity => entity.RelationshipId).IsRequired()
                    .HasColumnName("RelationshipId")
                    .HasColumnType("int");

            // configure ChildFieldId property
            builder.Property(entity => entity.ChildFieldId).IsRequired()
                    .HasColumnName("ChildFieldId")
                    .HasColumnType("int");

            // configure ParentLogicalIndexFieldId property
            builder.Property(entity => entity.ParentLogicalIndexFieldId).IsRequired()
                    .HasColumnName("ParentLogicalIndexFieldId")
                    .HasColumnType("int");

            // configure relationship to Relationship (Relationship.LogicalRelationshipFields)
            builder.HasOne<DbEntities.Relationship>(entity => entity.Relationship)
                    .WithMany(referenced => referenced.LogicalRelationshipFields)
                    .HasForeignKey(entity => entity.RelationshipId)
                    .HasConstraintName("FK_LogicalRelationshipField_RelationshipId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ChildField (LogicalRelationshipField.ChildField)
            builder.HasOne<DbEntities.Field>(entity => entity.ChildField)
                    .WithMany(referenced => referenced.LogicalRelationshipFields)
                    .HasForeignKey(entity => entity.ChildFieldId)
                    .HasConstraintName("FK_LogicalRelationshipField_ChildFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ParentLogicalIndexField (LogicalRelationshipField.ParentLogicalIndexField)
            builder.HasOne<DbEntities.LogicalIndexField>(entity => entity.ParentLogicalIndexField)
                    .WithMany(referenced => referenced.LogicalRelationshipFields)
                    .HasForeignKey(entity => entity.ParentLogicalIndexFieldId)
                    .HasConstraintName("FK_LogicalRelationshipField_ParentLogicalIndexFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_LogicalRelationshipField_RelationshipId_ChildFieldId
            builder.HasIndex(entity => new {entity.RelationshipId, entity.ChildFieldId})
                    .HasDatabaseName("AK_LogicalRelationshipField_RelationshipId_ChildFieldId")
                    .IsUnique();
        }

        #endregion
    }
}
