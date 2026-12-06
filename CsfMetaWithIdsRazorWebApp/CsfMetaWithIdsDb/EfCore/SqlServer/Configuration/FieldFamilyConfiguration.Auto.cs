/****************************
 * FieldFamilyConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.FieldFamily" /> entity
    /// </summary>
    public partial class FieldFamilyConfiguration
        : IEntityTypeConfiguration<RazorModels.FieldFamily>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.FieldFamily" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.FieldFamily> builder)
        {
            // configure FieldFamily class to map to FieldFamily table
            builder.ToTable("FieldFamily", "dbo");

            // configure primary key index PK_FieldFamily
            builder.HasKey(entity => entity.FieldFamilyId)
                    .HasName("PK_FieldFamily");

            // configure FieldFamilyId property (primary key field)
            builder.Property(entity => entity.FieldFamilyId).IsRequired()
                    .HasColumnName("FieldFamilyId")
                    .HasColumnType("int")
                    .UseIdentityColumn();

            // configure EntityId property
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int");

            // configure FieldFamilyName property
            builder.Property(entity => entity.FieldFamilyName).IsRequired()
                    .HasColumnName("FieldFamilyName")
                    .HasColumnType("nvarchar(200)");

            // configure FieldFamilySeqNo property
            builder.Property(entity => entity.FieldFamilySeqNo).IsRequired()
                    .HasColumnName("FieldFamilySeqNo")
                    .HasColumnType("int");

            // configure relationship to Entity (Entity.FieldFamilies)
            builder.HasOne<RazorModels.Entity>(entity => entity.Entity)
                    .WithMany(referenced => referenced.FieldFamilies)
                    .HasForeignKey(entity => entity.EntityId)
                    .HasConstraintName("FK_FieldFamily_EntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_FieldFamily_EntityId_FieldFamilyName
            builder.HasIndex(entity => new {entity.EntityId, entity.FieldFamilyName})
                    .HasDatabaseName("AK_FieldFamily_EntityId_FieldFamilyName")
                    .IsUnique();
        }

        #endregion
    }
}
