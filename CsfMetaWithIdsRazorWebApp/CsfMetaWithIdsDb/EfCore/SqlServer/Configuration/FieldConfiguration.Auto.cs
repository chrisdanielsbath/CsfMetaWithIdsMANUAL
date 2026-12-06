/****************************
 * FieldConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.Field" /> entity
    /// </summary>
    public partial class FieldConfiguration
        : IEntityTypeConfiguration<RazorModels.Field>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.Field" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.Field> builder)
        {
            // configure Field class to map to Field table
            builder.ToTable("Field", "dbo");

            // configure primary key index PK_Field
            builder.HasKey(entity => entity.FieldId)
                    .HasName("PK_Field");

            // configure FieldId property (primary key field)
            builder.Property(entity => entity.FieldId).IsRequired()
                    .HasColumnName("FieldId")
                    .HasColumnType("int")
                    .UseIdentityColumn();

            // configure EntityId property
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int");

            // configure FieldName property
            builder.Property(entity => entity.FieldName).IsRequired()
                    .HasColumnName("FieldName")
                    .HasColumnType("nvarchar(200)");

            // configure DbColumnName property
            builder.Property(entity => entity.DbColumnName).IsRequired(false)
                    .HasColumnName("DbColumnName")
                    .HasColumnType("nvarchar(200)");

            // configure DomainId property
            builder.Property(entity => entity.DomainId).IsRequired()
                    .HasColumnName("DomainId")
                    .HasColumnType("int");

            // configure IsNullable property
            builder.Property(entity => entity.IsNullable).IsRequired(false)
                    .HasColumnName("IsNullable")
                    .HasColumnType("bit");

            // configure IsIdentity property
            builder.Property(entity => entity.IsIdentity).IsRequired(false)
                    .HasColumnName("IsIdentity")
                    .HasColumnType("bit");

            // configure IsUpdatable property
            builder.Property(entity => entity.IsUpdatable).IsRequired(false)
                    .HasColumnName("IsUpdatable")
                    .HasColumnType("bit");

            // configure FieldDescription property
            builder.Property(entity => entity.FieldDescription).IsRequired(false)
                    .HasColumnName("FieldDescription")
                    .HasColumnType("nvarchar(400)");

            // configure FieldLabel property
            builder.Property(entity => entity.FieldLabel).IsRequired(false)
                    .HasColumnName("FieldLabel")
                    .HasColumnType("nvarchar(200)");

            // configure ExampleValueAsString property
            builder.Property(entity => entity.ExampleValueAsString).IsRequired(false)
                    .HasColumnName("ExampleValueAsString")
                    .HasColumnType("nvarchar(200)");

            // configure FieldUsage property
            builder.Property(entity => entity.FieldUsage).IsRequired(false)
                    .HasColumnName("FieldUsage")
                    .HasColumnType("nvarchar(200)");

            // configure IsScalarFieldToSerialiseInPersistenceModel property
            builder.Property(entity => entity.IsScalarFieldToSerialiseInPersistenceModel).IsRequired(false)
                    .HasColumnName("IsScalarFieldToSerialiseInPersistenceModel")
                    .HasColumnType("bit");

            // configure IsScalarFieldToSerialiseInDomainModel property
            builder.Property(entity => entity.IsScalarFieldToSerialiseInDomainModel).IsRequired(false)
                    .HasColumnName("IsScalarFieldToSerialiseInDomainModel")
                    .HasColumnType("bit");

            // configure IsSeqNoField property
            builder.Property(entity => entity.IsSeqNoField).IsRequired(false)
                    .HasColumnName("IsSeqNoField")
                    .HasColumnType("bit");

            // configure IsDiscriminatorField property
            builder.Property(entity => entity.IsDiscriminatorField).IsRequired(false)
                    .HasColumnName("IsDiscriminatorField")
                    .HasColumnType("bit");

            // configure FieldFamilyId property
            builder.Property(entity => entity.FieldFamilyId).IsRequired(false)
                    .HasColumnName("FieldFamilyId")
                    .HasColumnType("int");

            // configure PropertySeq property
            builder.Property(entity => entity.PropertySeq).IsRequired(false)
                    .HasColumnName("PropertySeq")
                    .HasColumnType("int");

            // configure IsXmlAttribute property
            builder.Property(entity => entity.IsXmlAttribute).IsRequired(false)
                    .HasColumnName("IsXmlAttribute")
                    .HasColumnType("bit");

            // configure relationship to Entity (Entity.Fields)
            builder.HasOne<RazorModels.Entity>(entity => entity.Entity)
                    .WithMany(referenced => referenced.Fields)
                    .HasForeignKey(entity => entity.EntityId)
                    .HasConstraintName("FK_Field_EntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to Domain (Field.Domain)
            builder.HasOne<RazorModels.Domain>(entity => entity.Domain)
                    .WithMany(referenced => referenced.DerivedFields)
                    .HasForeignKey(entity => entity.DomainId)
                    .HasConstraintName("FK_Field_DomainId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to FieldFamily (Field.FieldFamily)
            builder.HasOne<RazorModels.FieldFamily>(entity => entity.FieldFamily)
                    .WithMany(referenced => referenced.Fields)
                    .HasForeignKey(entity => entity.FieldFamilyId)
                    .HasConstraintName("FK_Field_FieldFamilyId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_Field_EntityId_FieldName
            builder.HasIndex(entity => new {entity.EntityId, entity.FieldName})
                    .HasDatabaseName("AK_Field_EntityId_FieldName")
                    .IsUnique();
        }

        #endregion
    }
}
