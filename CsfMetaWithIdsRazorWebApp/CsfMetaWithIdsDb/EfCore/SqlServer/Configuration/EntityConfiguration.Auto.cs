/****************************
 * EntityConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore.SqlServer.Configuration
{
    /// <summary>
    /// EF Core SqlServer Configuration class for the <see cref="RazorModels.Entity" /> entity
    /// </summary>
    public partial class EntityConfiguration
        : IEntityTypeConfiguration<RazorModels.Entity>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="RazorModels.Entity" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<RazorModels.Entity> builder)
        {
            // configure Entity class to map to Entity table
            builder.ToTable("Entity", "dbo");

            // configure primary key index PK_Entity
            builder.HasKey(entity => entity.EntityId)
                    .HasName("PK_Entity");

            // configure EntityId property (primary key field)
            builder.Property(entity => entity.EntityId).IsRequired()
                    .HasColumnName("EntityId")
                    .HasColumnType("int")
                    .UseIdentityColumn();

            // configure ModelId property
            builder.Property(entity => entity.ModelId).IsRequired()
                    .HasColumnName("ModelId")
                    .HasColumnType("int");

            // configure EntityName property
            builder.Property(entity => entity.EntityName).IsRequired()
                    .HasColumnName("EntityName")
                    .HasColumnType("nvarchar(200)");

            // configure DbSchemaName property
            builder.Property(entity => entity.DbSchemaName).IsRequired(false)
                    .HasColumnName("DbSchemaName")
                    .HasColumnType("nvarchar(200)");

            // configure DbTableName property
            builder.Property(entity => entity.DbTableName).IsRequired(false)
                    .HasColumnName("DbTableName")
                    .HasColumnType("nvarchar(200)");

            // configure EntityDescription property
            builder.Property(entity => entity.EntityDescription).IsRequired(false)
                    .HasColumnName("EntityDescription")
                    .HasColumnType("nvarchar(400)");

            // configure IsCollectionItem property
            builder.Property(entity => entity.IsCollectionItem).IsRequired(false)
                    .HasColumnName("IsCollectionItem")
                    .HasColumnType("bit");

            // configure ToStringExpression property
            builder.Property(entity => entity.ToStringExpression).IsRequired(false)
                    .HasColumnName("ToStringExpression")
                    .HasColumnType("nvarchar(200)");

            // configure IsCreatable property
            builder.Property(entity => entity.IsCreatable).IsRequired(false)
                    .HasColumnName("IsCreatable")
                    .HasColumnType("bit");

            // configure IsUpdatable property
            builder.Property(entity => entity.IsUpdatable).IsRequired(false)
                    .HasColumnName("IsUpdatable")
                    .HasColumnType("bit");

            // configure IsDeletable property
            builder.Property(entity => entity.IsDeletable).IsRequired(false)
                    .HasColumnName("IsDeletable")
                    .HasColumnType("bit");

            // configure relationship to Model (Model.Entities)
            builder.HasOne<RazorModels.Model>(entity => entity.Model)
                    .WithMany(referenced => referenced.Entities)
                    .HasForeignKey(entity => entity.ModelId)
                    .HasConstraintName("FK_Entity_ModelId")
                    .OnDelete(DeleteBehavior.ClientNoAction);

            // configure alternate key index AK_Entity_ModelId_EntityName
            builder.HasIndex(entity => new {entity.ModelId, entity.EntityName})
                    .HasDatabaseName("AK_Entity_ModelId_EntityName")
                    .IsUnique();
        }

        #endregion
    }
}
