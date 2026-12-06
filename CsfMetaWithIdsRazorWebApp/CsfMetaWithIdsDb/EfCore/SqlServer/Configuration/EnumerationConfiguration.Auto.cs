/****************************
 * EnumerationConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.Enumeration" /> entity
    /// </summary>
    public partial class EnumerationConfiguration
        : IEntityTypeConfiguration<RazorModels.Enumeration>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.Enumeration" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.Enumeration> builder)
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
                    .UseIdentityColumn();

            // configure ModelId property
            builder.Property(entity => entity.ModelId).IsRequired()
                    .HasColumnName("ModelId")
                    .HasColumnType("int");

            // configure EnumerationName property
            builder.Property(entity => entity.EnumerationName).IsRequired()
                    .HasColumnName("EnumerationName")
                    .HasColumnType("nvarchar(200)");

            // configure EnumerationDescription property
            builder.Property(entity => entity.EnumerationDescription).IsRequired(false)
                    .HasColumnName("EnumerationDescription")
                    .HasColumnType("nvarchar(400)");

            // configure DataTypeId property
            builder.Property(entity => entity.DataTypeId).IsRequired()
                    .HasColumnName("DataTypeId")
                    .HasColumnType("int");

            // configure relationship to Model (Model.Enumerations)
            builder.HasOne<RazorModels.Model>(entity => entity.Model)
                    .WithMany(referenced => referenced.Enumerations)
                    .HasForeignKey(entity => entity.ModelId)
                    .HasConstraintName("FK_Enumeration_ModelId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure relationship to DataType (Enumeration.DataType)
            builder.HasOne<RazorModels.DataType>(entity => entity.DataType)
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
