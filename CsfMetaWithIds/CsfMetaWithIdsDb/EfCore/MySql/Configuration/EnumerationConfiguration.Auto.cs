/****************************
 * EnumerationConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.Enumeration" /> entity
    /// </summary>
    public partial class EnumerationConfiguration
        : IEntityTypeConfiguration<DbEntities.Enumeration>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.Enumeration" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.Enumeration> builder)
        {
            // configure Enumeration class to map to Enumeration table
            builder.ToTable("Enumeration", "dbo");

            // configure primary key index PK_Enumeration
            builder.HasKey(entity => entity.EnumerationId)
                    .HasName("PK_Enumeration");

            // configure EnumerationId property (primary key field)
            builder.Property(entity => entity.EnumerationId).IsRequired()
                    .HasColumnName("EnumerationId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure ModelId property
            builder.Property(entity => entity.ModelId).IsRequired()
                    .HasColumnName("ModelId")
                    .HasColumnType("int");

            // configure EnumerationName property
            builder.Property(entity => entity.EnumerationName).IsRequired()
                    .HasColumnName("EnumerationName")
                    .HasColumnType("varchar(200)");

            // configure EnumerationDescription property
            builder.Property(entity => entity.EnumerationDescription).IsRequired(false)
                    .HasColumnName("EnumerationDescription")
                    .HasColumnType("varchar(400)");

            // configure DataTypeId property
            builder.Property(entity => entity.DataTypeId).IsRequired()
                    .HasColumnName("DataTypeId")
                    .HasColumnType("int");

            // configure relationship to Model (Model.Enumerations)
            builder.HasOne<DbEntities.Model>(entity => entity.Model)
                    .WithMany(referenced => referenced.Enumerations)
                    .HasForeignKey(entity => entity.ModelId)
                    .HasConstraintName("FK_Enumeration_ModelId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to DataType (Enumeration.DataType)
            builder.HasOne<DbEntities.DataType>(entity => entity.DataType)
                    .WithMany(referenced => referenced.Enumerations)
                    .HasForeignKey(entity => entity.DataTypeId)
                    .HasConstraintName("FK_Enumeration_DataTypeId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_Enumeration_ModelId_EnumerationName
            builder.HasIndex(entity => new {entity.ModelId, entity.EnumerationName})
                    .HasDatabaseName("AK_Enumeration_ModelId_EnumerationName")
                    .IsUnique();
        }

        #endregion
    }
}
