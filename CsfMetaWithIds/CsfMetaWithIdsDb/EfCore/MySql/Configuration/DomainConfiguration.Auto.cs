/****************************
 * DomainConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.Domain" /> entity
    /// </summary>
    public partial class DomainConfiguration
        : IEntityTypeConfiguration<DbEntities.Domain>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.Domain" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.Domain> builder)
        {
            // configure Domain class to map to Domain table
            builder.ToTable("Domain", "dbo");

            // configure primary key index PK_Domain
            builder.HasKey(entity => entity.DomainId)
                    .HasName("PK_Domain");

            // configure DomainId property (primary key field)
            builder.Property(entity => entity.DomainId).IsRequired()
                    .HasColumnName("DomainId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure ModelId property
            builder.Property(entity => entity.ModelId).IsRequired()
                    .HasColumnName("ModelId")
                    .HasColumnType("int");

            // configure DomainName property
            builder.Property(entity => entity.DomainName).IsRequired()
                    .HasColumnName("DomainName")
                    .HasColumnType("varchar(200)");

            // configure DomainType property
            builder.Property(entity => entity.DomainType).IsRequired(false)
                    .HasColumnName("DomainType")
                    .HasColumnType("varchar(200)");

            // configure DomainDescription property
            builder.Property(entity => entity.DomainDescription).IsRequired(false)
                    .HasColumnName("DomainDescription")
                    .HasColumnType("varchar(400)");

            // configure DataTypeId property
            builder.Property(entity => entity.DataTypeId).IsRequired(false)
                    .HasColumnName("DataTypeId")
                    .HasColumnType("int");

            // configure EnumerationId property
            builder.Property(entity => entity.EnumerationId).IsRequired(false)
                    .HasColumnName("EnumerationId")
                    .HasColumnType("int");

            // configure BasedOnDomainId property
            builder.Property(entity => entity.BasedOnDomainId).IsRequired(false)
                    .HasColumnName("BasedOnDomainId")
                    .HasColumnType("int");

            // configure ExampleValueAsString property
            builder.Property(entity => entity.ExampleValueAsString).IsRequired(false)
                    .HasColumnName("ExampleValueAsString")
                    .HasColumnType("varchar(200)");

            // configure MinLength property
            builder.Property(entity => entity.MinLength).IsRequired(false)
                    .HasColumnName("MinLength")
                    .HasColumnType("int");

            // configure MaxLength property
            builder.Property(entity => entity.MaxLength).IsRequired(false)
                    .HasColumnName("MaxLength")
                    .HasColumnType("int");

            // configure MinValue property
            builder.Property(entity => entity.MinValue).IsRequired(false)
                    .HasColumnName("MinValue")
                    .HasColumnType("decimal(18, 3)");

            // configure MaxValue property
            builder.Property(entity => entity.MaxValue).IsRequired(false)
                    .HasColumnName("MaxValue")
                    .HasColumnType("decimal(18, 3)");

            // configure TotalDigits property
            builder.Property(entity => entity.TotalDigits).IsRequired(false)
                    .HasColumnName("TotalDigits")
                    .HasColumnType("int");

            // configure DecimalPlaces property
            builder.Property(entity => entity.DecimalPlaces).IsRequired(false)
                    .HasColumnName("DecimalPlaces")
                    .HasColumnType("int");

            // configure DatePrecision property
            builder.Property(entity => entity.DatePrecision).IsRequired(false)
                    .HasColumnName("DatePrecision")
                    .HasColumnType("int");

            // configure relationship to Model (Model.Domains)
            builder.HasOne<DbEntities.Model>(entity => entity.Model)
                    .WithMany(referenced => referenced.Domains)
                    .HasForeignKey(entity => entity.ModelId)
                    .HasConstraintName("FK_Domain_ModelId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to DataType (Domain.DataType)
            builder.HasOne<DbEntities.DataType>(entity => entity.DataType)
                    .WithMany(referenced => referenced.Domains)
                    .HasForeignKey(entity => entity.DataTypeId)
                    .HasConstraintName("FK_Domain_DataTypeId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to Enumeration (Domain.Enumeration)
            builder.HasOne<DbEntities.Enumeration>(entity => entity.Enumeration)
                    .WithMany(referenced => referenced.DerivedDomains)
                    .HasForeignKey(entity => entity.EnumerationId)
                    .HasConstraintName("FK_Domain_EnumerationId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to BasedOnDomain (Domain.BasedOnDomain)
            builder.HasOne<DbEntities.Domain>(entity => entity.BasedOnDomain)
                    .WithMany(referenced => referenced.DerivedDomains)
                    .HasForeignKey(entity => entity.BasedOnDomainId)
                    .HasConstraintName("FK_Domain_BasedOnDomainId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_Domain_ModelId_DomainName
            builder.HasIndex(entity => new {entity.ModelId, entity.DomainName})
                    .HasDatabaseName("AK_Domain_ModelId_DomainName")
                    .IsUnique();
        }

        #endregion
    }
}
