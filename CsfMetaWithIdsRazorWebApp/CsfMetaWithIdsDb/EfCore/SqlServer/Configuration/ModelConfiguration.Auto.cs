/****************************
 * ModelConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.Model" /> entity
    /// </summary>
    public partial class ModelConfiguration
        : IEntityTypeConfiguration<RazorModels.Model>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.Model" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.Model> builder)
        {
            // configure Model class to map to Model table
            builder.ToTable("Model", "dbo");

            // configure primary key index PK_Model
            builder.HasKey(entity => entity.ModelId)
                    .HasName("PK_Model");

            // configure ModelId property (primary key field)
            builder.Property(entity => entity.ModelId).IsRequired()
                    .HasColumnName("ModelId")
                    .HasColumnType("int")
                    .UseIdentityColumn();

            // configure ModelName property
            builder.Property(entity => entity.ModelName).IsRequired()
                    .HasColumnName("ModelName")
                    .HasColumnType("nvarchar(200)");

            // configure ModelPurpose property
            builder.Property(entity => entity.ModelPurpose).IsRequired()
                    .HasColumnName("ModelPurpose")
                    .HasColumnType("nvarchar(200)");

            // configure DefaultStringLength property
            builder.Property(entity => entity.DefaultStringLength).IsRequired(false)
                    .HasColumnName("DefaultStringLength")
                    .HasColumnType("int");

            // configure alternate key index AK_Model_ModelName
            builder.HasIndex(entity => entity.ModelName)
                    .HasDatabaseName("AK_Model_ModelName")
                    .IsUnique();
        }

        #endregion
    }
}
