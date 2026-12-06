/****************************
 * RelationshipConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.Relationship" /> entity
    /// </summary>
    public partial class RelationshipConfiguration
        : IEntityTypeConfiguration<DbEntities.Relationship>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.Relationship" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.Relationship> builder)
        {
            // configure Relationship class to map to Relationship table
            builder.ToTable("Relationship", "dbo");

            // configure primary key index PK_Relationship
            builder.HasKey(entity => entity.RelationshipId)
                    .HasName("PK_Relationship");

            // configure RelationshipId property (primary key field)
            builder.Property(entity => entity.RelationshipId).IsRequired()
                    .HasColumnName("RelationshipId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure ModelId property
            builder.Property(entity => entity.ModelId).IsRequired()
                    .HasColumnName("ModelId")
                    .HasColumnType("int");

            // configure RelationshipName property
            builder.Property(entity => entity.RelationshipName).IsRequired()
                    .HasColumnName("RelationshipName")
                    .HasColumnType("varchar(200)");

            // configure DbForeignKeyName property
            builder.Property(entity => entity.DbForeignKeyName).IsRequired(false)
                    .HasColumnName("DbForeignKeyName")
                    .HasColumnType("varchar(200)");

            // configure ChildCollectionName property
            builder.Property(entity => entity.ChildCollectionName).IsRequired(false)
                    .HasColumnName("ChildCollectionName")
                    .HasColumnType("varchar(200)");

            // configure ChildItemName property
            builder.Property(entity => entity.ChildItemName).IsRequired(false)
                    .HasColumnName("ChildItemName")
                    .HasColumnType("varchar(200)");

            // configure ChildPropertySeq property
            builder.Property(entity => entity.ChildPropertySeq).IsRequired(false)
                    .HasColumnName("ChildPropertySeq")
                    .HasColumnType("int");

            // configure ChildPropertyDescription property
            builder.Property(entity => entity.ChildPropertyDescription).IsRequired(false)
                    .HasColumnName("ChildPropertyDescription")
                    .HasColumnType("varchar(400)");

            // configure ChildVerbPhrase property
            builder.Property(entity => entity.ChildVerbPhrase).IsRequired(false)
                    .HasColumnName("ChildVerbPhrase")
                    .HasColumnType("varchar(200)");

            // configure ChildQualifier property
            builder.Property(entity => entity.ChildQualifier).IsRequired(false)
                    .HasColumnName("ChildQualifier")
                    .HasColumnType("varchar(200)");

            // configure ChildEntityId property
            builder.Property(entity => entity.ChildEntityId).IsRequired()
                    .HasColumnName("ChildEntityId")
                    .HasColumnType("int");

            // configure ParentPropertyName property
            builder.Property(entity => entity.ParentPropertyName).IsRequired(false)
                    .HasColumnName("ParentPropertyName")
                    .HasColumnType("varchar(200)");

            // configure ParentPropertyDescription property
            builder.Property(entity => entity.ParentPropertyDescription).IsRequired(false)
                    .HasColumnName("ParentPropertyDescription")
                    .HasColumnType("varchar(400)");

            // configure ParentPropertySeq property
            builder.Property(entity => entity.ParentPropertySeq).IsRequired(false)
                    .HasColumnName("ParentPropertySeq")
                    .HasColumnType("int");

            // configure ParentVerbPhrase property
            builder.Property(entity => entity.ParentVerbPhrase).IsRequired(false)
                    .HasColumnName("ParentVerbPhrase")
                    .HasColumnType("varchar(200)");

            // configure ParentQualifier property
            builder.Property(entity => entity.ParentQualifier).IsRequired(false)
                    .HasColumnName("ParentQualifier")
                    .HasColumnType("varchar(200)");

            // configure ParentEntityId property
            builder.Property(entity => entity.ParentEntityId).IsRequired()
                    .HasColumnName("ParentEntityId")
                    .HasColumnType("int");

            // configure ParentIndexId property
            builder.Property(entity => entity.ParentIndexId).IsRequired()
                    .HasColumnName("ParentIndexId")
                    .HasColumnType("int");

            // configure ChildFieldFamilyId property
            builder.Property(entity => entity.ChildFieldFamilyId).IsRequired()
                    .HasColumnName("ChildFieldFamilyId")
                    .HasColumnType("int");

            // configure ParentFieldFamilyId property
            builder.Property(entity => entity.ParentFieldFamilyId).IsRequired()
                    .HasColumnName("ParentFieldFamilyId")
                    .HasColumnType("int");

            // configure GrandparentQualifier property
            builder.Property(entity => entity.GrandparentQualifier).IsRequired(false)
                    .HasColumnName("GrandparentQualifier")
                    .HasColumnType("varchar(200)");

            // configure ConceptualRelationshipType property
            builder.Property(entity => entity.ConceptualRelationshipType).IsRequired(false)
                    .HasColumnName("ConceptualRelationshipType")
                    .HasColumnType("varchar(200)");

            // configure IsPropagating property
            builder.Property(entity => entity.IsPropagating).IsRequired(false)
                    .HasColumnName("IsPropagating")
                    .HasColumnType("bool");

            // configure MinOccurrences property
            builder.Property(entity => entity.MinOccurrences).IsRequired(false)
                    .HasColumnName("MinOccurrences")
                    .HasColumnType("int");

            // configure MaxOccurrences property
            builder.Property(entity => entity.MaxOccurrences).IsRequired(false)
                    .HasColumnName("MaxOccurrences")
                    .HasColumnType("int");

            // configure SelectorType property
            builder.Property(entity => entity.SelectorType).IsRequired(false)
                    .HasColumnName("SelectorType")
                    .HasColumnType("varchar(200)");

            // configure RelationshipType property
            builder.Property(entity => entity.RelationshipType).IsRequired(false)
                    .HasColumnName("RelationshipType")
                    .HasColumnType("varchar(200)");

            // configure OutputExplicitXmlCollectionElement property
            builder.Property(entity => entity.OutputExplicitXmlCollectionElement).IsRequired(false)
                    .HasColumnName("OutputExplicitXmlCollectionElement")
                    .HasColumnType("bool");

            // configure relationship to Model (Model.Relationships)
            builder.HasOne<DbEntities.Model>(entity => entity.Model)
                    .WithMany(referenced => referenced.Relationships)
                    .HasForeignKey(entity => entity.ModelId)
                    .HasConstraintName("FK_Relationship_ModelId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ChildEntity (Relationship.ChildEntity)
            builder.HasOne<DbEntities.Entity>(entity => entity.ChildEntity)
                    .WithMany(referenced => referenced.ParentRelationships)
                    .HasForeignKey(entity => entity.ChildEntityId)
                    .HasConstraintName("FK_Relationship_ChildEntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ParentEntity (Relationship.ParentEntity)
            builder.HasOne<DbEntities.Entity>(entity => entity.ParentEntity)
                    .WithMany(referenced => referenced.ChildRelationships)
                    .HasForeignKey(entity => entity.ParentEntityId)
                    .HasConstraintName("FK_Relationship_ParentEntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ParentIndex (Relationship.ParentIndex)
            builder.HasOne<DbEntities.Index>(entity => entity.ParentIndex)
                    .WithMany(referenced => referenced.ChildRelationships)
                    .HasForeignKey(entity => entity.ParentIndexId)
                    .HasConstraintName("FK_Relationship_ParentIndexId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ChildFieldFamily (Relationship.ChildFieldFamily)
            builder.HasOne<DbEntities.FieldFamily>(entity => entity.ChildFieldFamily)
                    .WithMany(referenced => referenced.ParentRelationships)
                    .HasForeignKey(entity => entity.ChildFieldFamilyId)
                    .HasConstraintName("FK_Relationship_ChildFieldFamilyId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to ParentFieldFamily (Relationship.ParentFieldFamily)
            builder.HasOne<DbEntities.FieldFamily>(entity => entity.ParentFieldFamily)
                    .WithMany(referenced => referenced.ChildRelationships)
                    .HasForeignKey(entity => entity.ParentFieldFamilyId)
                    .HasConstraintName("FK_Relationship_ParentFieldFamilyId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_Relationship_ModelId_RelationshipName
            builder.HasIndex(entity => new {entity.ModelId, entity.RelationshipName})
                    .HasDatabaseName("AK_Relationship_ModelId_RelationshipName")
                    .IsUnique();
        }

        #endregion
    }
}
