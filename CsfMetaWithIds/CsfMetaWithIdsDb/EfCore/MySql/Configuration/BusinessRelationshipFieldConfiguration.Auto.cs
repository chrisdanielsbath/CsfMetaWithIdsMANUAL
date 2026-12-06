/****************************
 * BusinessRelationshipFieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.BusinessRelationshipField" /> entity
    /// </summary>
    public partial class BusinessRelationshipFieldConfiguration
        : IEntityTypeConfiguration<DbEntities.BusinessRelationshipField>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.BusinessRelationshipField" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.BusinessRelationshipField> builder)
        {
            // configure BusinessRelationshipField class to map to BusinessRelationshipField table
            builder.ToTable("BusinessRelationshipField", "dbo");

            // configure primary key index PK_BusinessRelationshipField
            builder.HasKey(entity => entity.BusinessRelationshipFieldId)
                    .HasName("PK_BusinessRelationshipField");

            // configure BusinessRelationshipFieldId property (primary key field)
            builder.Property(entity => entity.BusinessRelationshipFieldId).IsRequired()
                    .HasColumnName("BusinessRelationshipFieldId")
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

            // configure ParentBusinessIndexFieldId property
            builder.Property(entity => entity.ParentBusinessIndexFieldId).IsRequired()
                    .HasColumnName("ParentBusinessIndexFieldId")
                    .HasColumnType("int");

            // configure relationship to Relationship (Relationship.BusinessRelationshipFields)
            builder.HasOne<DbEntities.Relationship>(entity => entity.Relationship)
                    .WithMany(referenced => referenced.BusinessRelationshipFields)
                    .HasForeignKey(entity => entity.RelationshipId)
                    .HasConstraintName("FK_BusinessRelationshipField_RelationshipId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ChildField (BusinessRelationshipField.ChildField)
            builder.HasOne<DbEntities.Field>(entity => entity.ChildField)
                    .WithMany(referenced => referenced.BusinessRelationshipFields)
                    .HasForeignKey(entity => entity.ChildFieldId)
                    .HasConstraintName("FK_BusinessRelationshipField_ChildFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ParentBusinessIndexField (BusinessRelationshipField.ParentBusinessIndexField)
            builder.HasOne<DbEntities.BusinessIndexField>(entity => entity.ParentBusinessIndexField)
                    .WithMany(referenced => referenced.BusinessRelationshipFields)
                    .HasForeignKey(entity => entity.ParentBusinessIndexFieldId)
                    .HasConstraintName("FK_BusinessRelationshipField_ParentBusinessIndexFieldId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_BusinessRelationshipField_RelationshipId_ChildFieldId
            builder.HasIndex(entity => new {entity.RelationshipId, entity.ChildFieldId})
                    .HasDatabaseName("AK_BusinessRelationshipField_RelationshipId_ChildFieldId")
                    .IsUnique();
        }

        #endregion
    }
}
