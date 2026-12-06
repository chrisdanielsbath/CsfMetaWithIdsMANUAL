/****************************
 * EntityIncludePathConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.EntityIncludePath" /> entity
    /// </summary>
    public partial class EntityIncludePathConfiguration
        : IEntityTypeConfiguration<DbEntities.EntityIncludePath>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.EntityIncludePath" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.EntityIncludePath> builder)
        {
            // configure EntityIncludePath class to map to EntityIncludePath table
            builder.ToTable("EntityIncludePath", "dbo");

            // configure primary key index PK_EntityIncludePath
            builder.HasKey(entity => entity.EntityIncludePathId)
                    .HasName("PK_EntityIncludePath");

            // configure EntityIncludePathId property (primary key field)
            builder.Property(entity => entity.EntityIncludePathId).IsRequired()
                    .HasColumnName("EntityIncludePathId")
                    .HasColumnType("int")
                    .UseMySQLAutoIncrementColumn("int");

            // configure EntityId property
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int");

            // configure IncludePath property
            builder.Property(entity => entity.IncludePath).IsRequired()
                    .HasColumnName("IncludePath")
                    .HasColumnType("varchar(200)");

            // configure SeqNo property
            builder.Property(entity => entity.SeqNo).IsRequired()
                    .HasColumnName("SeqNo")
                    .HasColumnType("int");

            // configure relationship to Entity (Entity.Includes)
            builder.HasOne<DbEntities.Entity>(entity => entity.Entity)
                    .WithMany(referenced => referenced.Includes)
                    .HasForeignKey(entity => entity.EntityId)
                    .HasConstraintName("FK_EntityIncludePath_EntityId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_EntityIncludePath_EntityId_IncludePath
            builder.HasIndex(entity => new {entity.EntityId, entity.IncludePath})
                    .HasDatabaseName("AK_EntityIncludePath_EntityId_IncludePath")
                    .IsUnique();
        }

        #endregion
    }
}
