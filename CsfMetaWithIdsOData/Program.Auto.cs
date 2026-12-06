/****************************
 * Program.Auto.cs
 ****************************/
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OData;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.OData
{
    /// <summary>
    /// Program class for the CsfMetaWithIds OData Web Api
    /// </summary>
    public partial class Program
    {

        #region Static Methods

        /// <summary>
        /// Main Method - Entry Point to the OData Web Api
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                    .AddOData(options => options
                            .Select()
                            .Filter()
                            .OrderBy())
                    .AddOData(options => options
                            .EnableQueryFeatures()
                            .AddRouteComponents("odata", GetEdmModel()))
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.PropertyNamingPolicy = null; // to achieve PascalCasing in output
                    });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<CsfMetaWithIdsDbContext>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }

        /// <summary>
        /// This method returns the Entity Data Model.
        /// We have chosen to create all Keys here rather than through annotations.
        /// </summary>
        /// <returns></returns>
        private static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();

            // BusinessIndexFields
            var businessIndexFieldsEntitySet = builder.EntitySet<BusinessIndexField>("BusinessIndexFields");
            businessIndexFieldsEntitySet.EntityType
                    .HasKey(businessIndexField => businessIndexField.BusinessIndexFieldId);

            // BusinessRelationshipFields
            var businessRelationshipFieldsEntitySet = builder.EntitySet<BusinessRelationshipField>("BusinessRelationshipFields");
            businessRelationshipFieldsEntitySet.EntityType
                    .HasKey(businessRelationshipField => businessRelationshipField.BusinessRelationshipFieldId);

            // DataTypes
            var dataTypesEntitySet = builder.EntitySet<DataType>("DataTypes");
            dataTypesEntitySet.EntityType
                    .HasKey(dataType => dataType.DataTypeId);

            // Domains
            var domainsEntitySet = builder.EntitySet<Domain>("Domains");
            domainsEntitySet.EntityType
                    .HasKey(domain => domain.DomainId);

            // Entities
            var entitiesEntitySet = builder.EntitySet<Entity>("Entities");
            entitiesEntitySet.EntityType
                    .HasKey(entity => entity.EntityId);

            // EntityIncludePaths
            var entityIncludePathsEntitySet = builder.EntitySet<EntityIncludePath>("EntityIncludePaths");
            entityIncludePathsEntitySet.EntityType
                    .HasKey(entityIncludePath => entityIncludePath.EntityIncludePathId);

            // Enumerations
            var enumerationsEntitySet = builder.EntitySet<Enumeration>("Enumerations");
            enumerationsEntitySet.EntityType
                    .HasKey(enumeration => enumeration.EnumerationId);

            // EnumerationMembers
            var enumerationMembersEntitySet = builder.EntitySet<EnumerationMember>("EnumerationMembers");
            enumerationMembersEntitySet.EntityType
                    .HasKey(enumerationMember => enumerationMember.EnumerationMemberId);

            // Fields
            var fieldsEntitySet = builder.EntitySet<Field>("Fields");
            fieldsEntitySet.EntityType
                    .HasKey(field => field.FieldId);

            // FieldFamilies
            var fieldFamiliesEntitySet = builder.EntitySet<FieldFamily>("FieldFamilies");
            fieldFamiliesEntitySet.EntityType
                    .HasKey(fieldFamily => fieldFamily.FieldFamilyId);

            // Indexes
            var indexesEntitySet = builder.EntitySet<Index>("Indexes");
            indexesEntitySet.EntityType
                    .HasKey(index => index.IndexId);

            // IndexFields
            var indexFieldsEntitySet = builder.EntitySet<IndexField>("IndexFields");
            indexFieldsEntitySet.EntityType
                    .HasKey(indexField => indexField.IndexFieldId);

            // LogicalBusinessIndexFields
            var logicalBusinessIndexFieldsEntitySet = builder.EntitySet<LogicalBusinessIndexField>("LogicalBusinessIndexFields");
            logicalBusinessIndexFieldsEntitySet.EntityType
                    .HasKey(logicalBusinessIndexField => logicalBusinessIndexField.LogicalBusinessIndexFieldId);

            // LogicalBusinessRelationshipFields
            var logicalBusinessRelationshipFieldsEntitySet = builder.EntitySet<LogicalBusinessRelationshipField>("LogicalBusinessRelationshipFields");
            logicalBusinessRelationshipFieldsEntitySet.EntityType
                    .HasKey(logicalBusinessRelationshipField => logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId);

            // LogicalIndexFields
            var logicalIndexFieldsEntitySet = builder.EntitySet<LogicalIndexField>("LogicalIndexFields");
            logicalIndexFieldsEntitySet.EntityType
                    .HasKey(logicalIndexField => logicalIndexField.LogicalIndexFieldId);

            // LogicalRelationshipFields
            var logicalRelationshipFieldsEntitySet = builder.EntitySet<LogicalRelationshipField>("LogicalRelationshipFields");
            logicalRelationshipFieldsEntitySet.EntityType
                    .HasKey(logicalRelationshipField => logicalRelationshipField.LogicalRelationshipFieldId);

            // Models
            var modelsEntitySet = builder.EntitySet<Model>("Models");
            modelsEntitySet.EntityType
                    .HasKey(model => model.ModelId);

            // Relationships
            var relationshipsEntitySet = builder.EntitySet<Relationship>("Relationships");
            relationshipsEntitySet.EntityType
                    .HasKey(relationship => relationship.RelationshipId);

            // RelationshipFields
            var relationshipFieldsEntitySet = builder.EntitySet<RelationshipField>("RelationshipFields");
            relationshipFieldsEntitySet.EntityType
                    .HasKey(relationshipField => relationshipField.RelationshipFieldId);

            // SubTypes
            var subTypesEntitySet = builder.EntitySet<SubType>("SubTypes");
            subTypesEntitySet.EntityType
                    .HasKey(subType => subType.SubTypeId);

            // SubTypeFieldFamilies
            var subTypeFieldFamiliesEntitySet = builder.EntitySet<SubTypeFieldFamily>("SubTypeFieldFamilies");
            subTypeFieldFamiliesEntitySet.EntityType
                    .HasKey(subTypeFieldFamily => subTypeFieldFamily.SubTypeFieldFamilyId);

            return builder.GetEdmModel();
        }

        #endregion
    }
}
