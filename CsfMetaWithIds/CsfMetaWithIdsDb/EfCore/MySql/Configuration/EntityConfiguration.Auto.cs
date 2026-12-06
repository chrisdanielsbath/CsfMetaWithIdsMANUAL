/****************************
 * EntityConfiguration.Auto.cs
 ****************************/
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.Data.EntityFrameworkCore.Extensions;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore.MySql.Configuration
{
    /// <summary>
    /// EF Core MySql Configuration class for the <see cref="DbEntities.Entity" /> entity
    /// </summary>
    public partial class EntityConfiguration
        : IEntityTypeConfiguration<DbEntities.Entity>
    {

        #region Instance Methods

        /// <summary>
        /// Configures the <see cref="DbEntities.Entity" /> class
        /// </summary>
        /// <param name="builder">The EntityTypeBuilder to be configured</param>
        public void Configure(EntityTypeBuilder<DbEntities.Entity> builder)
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
                    .UseMySQLAutoIncrementColumn("int");

            // configure ModelId property
            builder.Property(entity => entity.ModelId).IsRequired()
                    .HasColumnName("ModelId")
                    .HasColumnType("int");

            // configure EntityName property
            builder.Property(entity => entity.EntityName).IsRequired()
                    .HasColumnName("EntityName")
                    .HasColumnType("varchar(200)");

            // configure DbSchemaName property
            builder.Property(entity => entity.DbSchemaName).IsRequired(false)
                    .HasColumnName("DbSchemaName")
                    .HasColumnType("varchar(200)");

            // configure DbTableName property
            builder.Property(entity => entity.DbTableName).IsRequired(false)
                    .HasColumnName("DbTableName")
                    .HasColumnType("varchar(200)");

            // configure EntityDescription property
            builder.Property(entity => entity.EntityDescription).IsRequired(false)
                    .HasColumnName("EntityDescription")
                    .HasColumnType("varchar(400)");

            // configure IsCollectionItem property
            builder.Property(entity => entity.IsCollectionItem).IsRequired(false)
                    .HasColumnName("IsCollectionItem")
                    .HasColumnType("bool");

            // configure ToStringExpression property
            builder.Property(entity => entity.ToStringExpression).IsRequired(false)
                    .HasColumnName("ToStringExpression")
                    .HasColumnType("varchar(200)");

            // configure IsCreatable property
            builder.Property(entity => entity.IsCreatable).IsRequired(false)
                    .HasColumnName("IsCreatable")
                    .HasColumnType("bool");

            // configure IsUpdatable property
            builder.Property(entity => entity.IsUpdatable).IsRequired(false)
                    .HasColumnName("IsUpdatable")
                    .HasColumnType("bool");

            // configure IsDeletable property
            builder.Property(entity => entity.IsDeletable).IsRequired(false)
                    .HasColumnName("IsDeletable")
                    .HasColumnType("bool");

            // configure relationship to Model (Model.Entities)
            builder.HasOne<DbEntities.Model>(entity => entity.Model)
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
