/****************************
 * IndexConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.Index" /> entity
    /// </summary>
    public partial class IndexConfiguration
        : IEntityTypeConfiguration<RazorModels.Index>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.Index" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.Index> builder)
        {
            // configure Index class to map to Index table
            builder.ToTable("Index", "dbo");

            // configure primary key index PK_Index
            builder.HasKey(entity => entity.IndexId)
                    .HasName("PK_Index");

            // configure IndexId property (primary key field)
            builder.Property(entity => entity.IndexId).IsRequired()
                    .HasColumnName("IndexId")
                    .HasColumnType("int")
                    .UseIdentityColumn();

            // configure EntityId property
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int");

            // configure IndexName property
            builder.Property(entity => entity.IndexName).IsRequired()
                    .HasColumnName("IndexName")
                    .HasColumnType("nvarchar(200)");

            // configure DbIndexName property
            builder.Property(entity => entity.DbIndexName).IsRequired(false)
                    .HasColumnName("DbIndexName")
                    .HasColumnType("nvarchar(200)");

            // configure IndexType property
            builder.Property(entity => entity.IndexType).IsRequired(false)
                    .HasColumnName("IndexType")
                    .HasColumnType("nvarchar(200)");

            // configure relationship to Entity (Entity.Indexes)
            builder.HasOne<RazorModels.Entity>(entity => entity.Entity)
                    .WithMany(referenced => referenced.Indexes)
                    .HasForeignKey(entity => entity.EntityId)
                    .HasConstraintName("FK_Index_EntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_Index_EntityId_IndexName
            builder.HasIndex(entity => new {entity.EntityId, entity.IndexName})
                    .HasDatabaseName("AK_Index_EntityId_IndexName")
                    .IsUnique();
        }

        #endregion
    }
}
