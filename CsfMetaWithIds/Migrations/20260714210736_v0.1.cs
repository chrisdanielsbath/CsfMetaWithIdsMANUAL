using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CsfMetaWithIds.Migrations
{
    /// <inheritdoc />
    public partial class v01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Model",
                schema: "dbo",
                columns: table => new
                {
                    ModelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ModelPurpose = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DefaultStringLength = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Model", x => x.ModelId);
                });

            migrationBuilder.CreateTable(
                name: "DataType",
                schema: "dbo",
                columns: table => new
                {
                    DataTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    DataTypeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SqlServerDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OracleDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MySqlDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MongoDbDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DotNetDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    JavaDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    XmlDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ExampleValueAsString = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    JsonDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    JsonFormat = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OpenApiDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OpenApiFormat = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ErsDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BasicDataType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MinLength = table.Column<int>(type: "int", nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    TotalDigits = table.Column<int>(type: "int", nullable: true),
                    DecimalPlaces = table.Column<int>(type: "int", nullable: true),
                    DatePrecision = table.Column<int>(type: "int", nullable: true),
                    HasLength = table.Column<bool>(type: "bit", nullable: true),
                    HasTotalDigits = table.Column<bool>(type: "bit", nullable: true),
                    HasDecimalPlaces = table.Column<bool>(type: "bit", nullable: true),
                    HasIdentity = table.Column<bool>(type: "bit", nullable: true),
                    HasDatePrecision = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataType", x => x.DataTypeId);
                    table.ForeignKey(
                        name: "FK_DataType_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "dbo",
                        principalTable: "Model",
                        principalColumn: "ModelId");
                });

            migrationBuilder.CreateTable(
                name: "Entity",
                schema: "dbo",
                columns: table => new
                {
                    EntityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DbSchemaName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DbTableName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EntityDescription = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    IsCollectionItem = table.Column<bool>(type: "bit", nullable: true),
                    ToStringExpression = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsCreatable = table.Column<bool>(type: "bit", nullable: true),
                    IsUpdatable = table.Column<bool>(type: "bit", nullable: true),
                    IsDeletable = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entity", x => x.EntityId);
                    table.ForeignKey(
                        name: "FK_Entity_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "dbo",
                        principalTable: "Model",
                        principalColumn: "ModelId");
                });

            migrationBuilder.CreateTable(
                name: "Enumeration",
                schema: "dbo",
                columns: table => new
                {
                    EnumerationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    EnumerationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EnumerationDescription = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    DataTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enumeration", x => x.EnumerationId);
                    table.ForeignKey(
                        name: "FK_Enumeration_DataTypeId",
                        column: x => x.DataTypeId,
                        principalSchema: "dbo",
                        principalTable: "DataType",
                        principalColumn: "DataTypeId");
                    table.ForeignKey(
                        name: "FK_Enumeration_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "dbo",
                        principalTable: "Model",
                        principalColumn: "ModelId");
                });

            migrationBuilder.CreateTable(
                name: "EntityIncludePath",
                schema: "dbo",
                columns: table => new
                {
                    EntityIncludePathId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    IncludePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityIncludePath", x => x.EntityIncludePathId);
                    table.ForeignKey(
                        name: "FK_EntityIncludePath_EntityId",
                        column: x => x.EntityId,
                        principalSchema: "dbo",
                        principalTable: "Entity",
                        principalColumn: "EntityId");
                });

            migrationBuilder.CreateTable(
                name: "FieldFamily",
                schema: "dbo",
                columns: table => new
                {
                    FieldFamilyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    FieldFamilyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FieldFamilySeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldFamily", x => x.FieldFamilyId);
                    table.ForeignKey(
                        name: "FK_FieldFamily_EntityId",
                        column: x => x.EntityId,
                        principalSchema: "dbo",
                        principalTable: "Entity",
                        principalColumn: "EntityId");
                });

            migrationBuilder.CreateTable(
                name: "Index",
                schema: "dbo",
                columns: table => new
                {
                    IndexId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    IndexName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DbIndexName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IndexType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Index", x => x.IndexId);
                    table.ForeignKey(
                        name: "FK_Index_EntityId",
                        column: x => x.EntityId,
                        principalSchema: "dbo",
                        principalTable: "Entity",
                        principalColumn: "EntityId");
                });

            migrationBuilder.CreateTable(
                name: "SubType",
                schema: "dbo",
                columns: table => new
                {
                    SubTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    SubTypeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SubTypeSeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubType", x => x.SubTypeId);
                    table.ForeignKey(
                        name: "FK_SubType_EntityId",
                        column: x => x.EntityId,
                        principalSchema: "dbo",
                        principalTable: "Entity",
                        principalColumn: "EntityId");
                });

            migrationBuilder.CreateTable(
                name: "Domain",
                schema: "dbo",
                columns: table => new
                {
                    DomainId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    DomainName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DomainType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DomainDescription = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    DataTypeId = table.Column<int>(type: "int", nullable: true),
                    EnumerationId = table.Column<int>(type: "int", nullable: true),
                    BasedOnDomainId = table.Column<int>(type: "int", nullable: true),
                    ExampleValueAsString = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MinLength = table.Column<int>(type: "int", nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    TotalDigits = table.Column<int>(type: "int", nullable: true),
                    DecimalPlaces = table.Column<int>(type: "int", nullable: true),
                    DatePrecision = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Domain", x => x.DomainId);
                    table.ForeignKey(
                        name: "FK_Domain_BasedOnDomainId",
                        column: x => x.BasedOnDomainId,
                        principalSchema: "dbo",
                        principalTable: "Domain",
                        principalColumn: "DomainId");
                    table.ForeignKey(
                        name: "FK_Domain_DataTypeId",
                        column: x => x.DataTypeId,
                        principalSchema: "dbo",
                        principalTable: "DataType",
                        principalColumn: "DataTypeId");
                    table.ForeignKey(
                        name: "FK_Domain_EnumerationId",
                        column: x => x.EnumerationId,
                        principalSchema: "dbo",
                        principalTable: "Enumeration",
                        principalColumn: "EnumerationId");
                    table.ForeignKey(
                        name: "FK_Domain_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "dbo",
                        principalTable: "Model",
                        principalColumn: "ModelId");
                });

            migrationBuilder.CreateTable(
                name: "EnumerationMember",
                schema: "dbo",
                columns: table => new
                {
                    EnumerationMemberId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumerationId = table.Column<int>(type: "int", nullable: false),
                    EnumeratedValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EnumeratedValueDescription = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationMember", x => x.EnumerationMemberId);
                    table.ForeignKey(
                        name: "FK_EnumerationMember_EnumerationId",
                        column: x => x.EnumerationId,
                        principalSchema: "dbo",
                        principalTable: "Enumeration",
                        principalColumn: "EnumerationId");
                });

            migrationBuilder.CreateTable(
                name: "Relationship",
                schema: "dbo",
                columns: table => new
                {
                    RelationshipId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    RelationshipName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DbForeignKeyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChildCollectionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChildItemName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChildPropertySeq = table.Column<int>(type: "int", nullable: true),
                    ChildPropertyDescription = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ChildVerbPhrase = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChildQualifier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChildEntityId = table.Column<int>(type: "int", nullable: false),
                    ParentPropertyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ParentPropertyDescription = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ParentPropertySeq = table.Column<int>(type: "int", nullable: true),
                    ParentVerbPhrase = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ParentQualifier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ParentEntityId = table.Column<int>(type: "int", nullable: false),
                    ParentIndexId = table.Column<int>(type: "int", nullable: false),
                    ChildFieldFamilyId = table.Column<int>(type: "int", nullable: false),
                    ParentFieldFamilyId = table.Column<int>(type: "int", nullable: false),
                    GrandparentQualifier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ConceptualRelationshipType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsPropagating = table.Column<bool>(type: "bit", nullable: true),
                    MinOccurrences = table.Column<int>(type: "int", nullable: true),
                    MaxOccurrences = table.Column<int>(type: "int", nullable: true),
                    SelectorType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RelationshipType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OutputExplicitXmlCollectionElement = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relationship", x => x.RelationshipId);
                    table.ForeignKey(
                        name: "FK_Relationship_ChildEntityId",
                        column: x => x.ChildEntityId,
                        principalSchema: "dbo",
                        principalTable: "Entity",
                        principalColumn: "EntityId");
                    table.ForeignKey(
                        name: "FK_Relationship_ChildFieldFamilyId",
                        column: x => x.ChildFieldFamilyId,
                        principalSchema: "dbo",
                        principalTable: "FieldFamily",
                        principalColumn: "FieldFamilyId");
                    table.ForeignKey(
                        name: "FK_Relationship_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "dbo",
                        principalTable: "Model",
                        principalColumn: "ModelId");
                    table.ForeignKey(
                        name: "FK_Relationship_ParentEntityId",
                        column: x => x.ParentEntityId,
                        principalSchema: "dbo",
                        principalTable: "Entity",
                        principalColumn: "EntityId");
                    table.ForeignKey(
                        name: "FK_Relationship_ParentFieldFamilyId",
                        column: x => x.ParentFieldFamilyId,
                        principalSchema: "dbo",
                        principalTable: "FieldFamily",
                        principalColumn: "FieldFamilyId");
                    table.ForeignKey(
                        name: "FK_Relationship_ParentIndexId",
                        column: x => x.ParentIndexId,
                        principalSchema: "dbo",
                        principalTable: "Index",
                        principalColumn: "IndexId");
                });

            migrationBuilder.CreateTable(
                name: "SubTypeFieldFamily",
                schema: "dbo",
                columns: table => new
                {
                    SubTypeFieldFamilyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubTypeId = table.Column<int>(type: "int", nullable: false),
                    FieldFamilyId = table.Column<int>(type: "int", nullable: false),
                    SubTypeFieldFamilySeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubTypeFieldFamily", x => x.SubTypeFieldFamilyId);
                    table.ForeignKey(
                        name: "FK_SubTypeFieldFamily_FieldFamilyId",
                        column: x => x.FieldFamilyId,
                        principalSchema: "dbo",
                        principalTable: "FieldFamily",
                        principalColumn: "FieldFamilyId");
                    table.ForeignKey(
                        name: "FK_SubTypeFieldFamily_SubTypeId",
                        column: x => x.SubTypeId,
                        principalSchema: "dbo",
                        principalTable: "SubType",
                        principalColumn: "SubTypeId");
                });

            migrationBuilder.CreateTable(
                name: "Field",
                schema: "dbo",
                columns: table => new
                {
                    FieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DbColumnName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DomainId = table.Column<int>(type: "int", nullable: false),
                    IsNullable = table.Column<bool>(type: "bit", nullable: true),
                    IsIdentity = table.Column<bool>(type: "bit", nullable: true),
                    IsUpdatable = table.Column<bool>(type: "bit", nullable: true),
                    FieldDescription = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    FieldLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ExampleValueAsString = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FieldUsage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsScalarFieldToSerialiseInPersistenceModel = table.Column<bool>(type: "bit", nullable: true),
                    IsScalarFieldToSerialiseInDomainModel = table.Column<bool>(type: "bit", nullable: true),
                    IsSeqNoField = table.Column<bool>(type: "bit", nullable: true),
                    IsDiscriminatorField = table.Column<bool>(type: "bit", nullable: true),
                    FieldFamilyId = table.Column<int>(type: "int", nullable: true),
                    PropertySeq = table.Column<int>(type: "int", nullable: true),
                    IsXmlAttribute = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Field", x => x.FieldId);
                    table.ForeignKey(
                        name: "FK_Field_DomainId",
                        column: x => x.DomainId,
                        principalSchema: "dbo",
                        principalTable: "Domain",
                        principalColumn: "DomainId");
                    table.ForeignKey(
                        name: "FK_Field_EntityId",
                        column: x => x.EntityId,
                        principalSchema: "dbo",
                        principalTable: "Entity",
                        principalColumn: "EntityId");
                    table.ForeignKey(
                        name: "FK_Field_FieldFamilyId",
                        column: x => x.FieldFamilyId,
                        principalSchema: "dbo",
                        principalTable: "FieldFamily",
                        principalColumn: "FieldFamilyId");
                });

            migrationBuilder.CreateTable(
                name: "BusinessIndexField",
                schema: "dbo",
                columns: table => new
                {
                    BusinessIndexFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndexId = table.Column<int>(type: "int", nullable: false),
                    FieldId = table.Column<int>(type: "int", nullable: false),
                    SeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessIndexField", x => x.BusinessIndexFieldId);
                    table.ForeignKey(
                        name: "FK_BusinessIndexField_FieldId",
                        column: x => x.FieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_BusinessIndexField_IndexId",
                        column: x => x.IndexId,
                        principalSchema: "dbo",
                        principalTable: "Index",
                        principalColumn: "IndexId");
                });

            migrationBuilder.CreateTable(
                name: "IndexField",
                schema: "dbo",
                columns: table => new
                {
                    IndexFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndexId = table.Column<int>(type: "int", nullable: false),
                    FieldId = table.Column<int>(type: "int", nullable: false),
                    SeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndexField", x => x.IndexFieldId);
                    table.ForeignKey(
                        name: "FK_IndexField_FieldId",
                        column: x => x.FieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_IndexField_IndexId",
                        column: x => x.IndexId,
                        principalSchema: "dbo",
                        principalTable: "Index",
                        principalColumn: "IndexId");
                });

            migrationBuilder.CreateTable(
                name: "LogicalBusinessIndexField",
                schema: "dbo",
                columns: table => new
                {
                    LogicalBusinessIndexFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndexId = table.Column<int>(type: "int", nullable: false),
                    FieldId = table.Column<int>(type: "int", nullable: false),
                    SeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogicalBusinessIndexField", x => x.LogicalBusinessIndexFieldId);
                    table.ForeignKey(
                        name: "FK_LogicalBusinessIndexField_FieldId",
                        column: x => x.FieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_LogicalBusinessIndexField_IndexId",
                        column: x => x.IndexId,
                        principalSchema: "dbo",
                        principalTable: "Index",
                        principalColumn: "IndexId");
                });

            migrationBuilder.CreateTable(
                name: "LogicalIndexField",
                schema: "dbo",
                columns: table => new
                {
                    LogicalIndexFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndexId = table.Column<int>(type: "int", nullable: false),
                    FieldId = table.Column<int>(type: "int", nullable: false),
                    SeqNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogicalIndexField", x => x.LogicalIndexFieldId);
                    table.ForeignKey(
                        name: "FK_LogicalIndexField_FieldId",
                        column: x => x.FieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_LogicalIndexField_IndexId",
                        column: x => x.IndexId,
                        principalSchema: "dbo",
                        principalTable: "Index",
                        principalColumn: "IndexId");
                });

            migrationBuilder.CreateTable(
                name: "BusinessRelationshipField",
                schema: "dbo",
                columns: table => new
                {
                    BusinessRelationshipFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelationshipId = table.Column<int>(type: "int", nullable: false),
                    ChildFieldId = table.Column<int>(type: "int", nullable: false),
                    ParentBusinessIndexFieldId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRelationshipField", x => x.BusinessRelationshipFieldId);
                    table.ForeignKey(
                        name: "FK_BusinessRelationshipField_ChildFieldId",
                        column: x => x.ChildFieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_BusinessRelationshipField_ParentBusinessIndexFieldId",
                        column: x => x.ParentBusinessIndexFieldId,
                        principalSchema: "dbo",
                        principalTable: "BusinessIndexField",
                        principalColumn: "BusinessIndexFieldId");
                    table.ForeignKey(
                        name: "FK_BusinessRelationshipField_RelationshipId",
                        column: x => x.RelationshipId,
                        principalSchema: "dbo",
                        principalTable: "Relationship",
                        principalColumn: "RelationshipId");
                });

            migrationBuilder.CreateTable(
                name: "RelationshipField",
                schema: "dbo",
                columns: table => new
                {
                    RelationshipFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelationshipId = table.Column<int>(type: "int", nullable: false),
                    ChildFieldId = table.Column<int>(type: "int", nullable: false),
                    ParentIndexFieldId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelationshipField", x => x.RelationshipFieldId);
                    table.ForeignKey(
                        name: "FK_RelationshipField_ChildFieldId",
                        column: x => x.ChildFieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_RelationshipField_ParentIndexFieldId",
                        column: x => x.ParentIndexFieldId,
                        principalSchema: "dbo",
                        principalTable: "IndexField",
                        principalColumn: "IndexFieldId");
                    table.ForeignKey(
                        name: "FK_RelationshipField_RelationshipId",
                        column: x => x.RelationshipId,
                        principalSchema: "dbo",
                        principalTable: "Relationship",
                        principalColumn: "RelationshipId");
                });

            migrationBuilder.CreateTable(
                name: "LogicalBusinessRelationshipField",
                schema: "dbo",
                columns: table => new
                {
                    LogicalBusinessRelationshipFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelationshipId = table.Column<int>(type: "int", nullable: false),
                    ChildFieldId = table.Column<int>(type: "int", nullable: false),
                    ParentLogicalBusinessIndexFieldId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogicalBusinessRelationshipField", x => x.LogicalBusinessRelationshipFieldId);
                    table.ForeignKey(
                        name: "FK_LogicalBusinessRelationshipField_ChildFieldId",
                        column: x => x.ChildFieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_LogicalBusinessRelationshipField_ParentLogicalBusinessIndexFieldId",
                        column: x => x.ParentLogicalBusinessIndexFieldId,
                        principalSchema: "dbo",
                        principalTable: "LogicalBusinessIndexField",
                        principalColumn: "LogicalBusinessIndexFieldId");
                    table.ForeignKey(
                        name: "FK_LogicalBusinessRelationshipField_RelationshipId",
                        column: x => x.RelationshipId,
                        principalSchema: "dbo",
                        principalTable: "Relationship",
                        principalColumn: "RelationshipId");
                });

            migrationBuilder.CreateTable(
                name: "LogicalRelationshipField",
                schema: "dbo",
                columns: table => new
                {
                    LogicalRelationshipFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelationshipId = table.Column<int>(type: "int", nullable: false),
                    ChildFieldId = table.Column<int>(type: "int", nullable: false),
                    ParentLogicalIndexFieldId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogicalRelationshipField", x => x.LogicalRelationshipFieldId);
                    table.ForeignKey(
                        name: "FK_LogicalRelationshipField_ChildFieldId",
                        column: x => x.ChildFieldId,
                        principalSchema: "dbo",
                        principalTable: "Field",
                        principalColumn: "FieldId");
                    table.ForeignKey(
                        name: "FK_LogicalRelationshipField_ParentLogicalIndexFieldId",
                        column: x => x.ParentLogicalIndexFieldId,
                        principalSchema: "dbo",
                        principalTable: "LogicalIndexField",
                        principalColumn: "LogicalIndexFieldId");
                    table.ForeignKey(
                        name: "FK_LogicalRelationshipField_RelationshipId",
                        column: x => x.RelationshipId,
                        principalSchema: "dbo",
                        principalTable: "Relationship",
                        principalColumn: "RelationshipId");
                });

            migrationBuilder.CreateIndex(
                name: "AK_BusinessIndexField_IndexId_FieldId",
                schema: "dbo",
                table: "BusinessIndexField",
                columns: new[] { "IndexId", "FieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessIndexField_FieldId",
                schema: "dbo",
                table: "BusinessIndexField",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "AK_BusinessRelationshipField_RelationshipId_ChildFieldId",
                schema: "dbo",
                table: "BusinessRelationshipField",
                columns: new[] { "RelationshipId", "ChildFieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRelationshipField_ChildFieldId",
                schema: "dbo",
                table: "BusinessRelationshipField",
                column: "ChildFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRelationshipField_ParentBusinessIndexFieldId",
                schema: "dbo",
                table: "BusinessRelationshipField",
                column: "ParentBusinessIndexFieldId");

            migrationBuilder.CreateIndex(
                name: "AK_DataType_ModelId_DataTypeName",
                schema: "dbo",
                table: "DataType",
                columns: new[] { "ModelId", "DataTypeName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_Domain_ModelId_DomainName",
                schema: "dbo",
                table: "Domain",
                columns: new[] { "ModelId", "DomainName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Domain_BasedOnDomainId",
                schema: "dbo",
                table: "Domain",
                column: "BasedOnDomainId");

            migrationBuilder.CreateIndex(
                name: "IX_Domain_DataTypeId",
                schema: "dbo",
                table: "Domain",
                column: "DataTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Domain_EnumerationId",
                schema: "dbo",
                table: "Domain",
                column: "EnumerationId");

            migrationBuilder.CreateIndex(
                name: "AK_Entity_ModelId_EntityName",
                schema: "dbo",
                table: "Entity",
                columns: new[] { "ModelId", "EntityName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_EntityIncludePath_EntityId_IncludePath",
                schema: "dbo",
                table: "EntityIncludePath",
                columns: new[] { "EntityId", "IncludePath" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_Enumeration_ModelId_EnumerationName",
                schema: "dbo",
                table: "Enumeration",
                columns: new[] { "ModelId", "EnumerationName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enumeration_DataTypeId",
                schema: "dbo",
                table: "Enumeration",
                column: "DataTypeId");

            migrationBuilder.CreateIndex(
                name: "AK_EnumerationMember_EnumerationId_EnumeratedValue",
                schema: "dbo",
                table: "EnumerationMember",
                columns: new[] { "EnumerationId", "EnumeratedValue" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_Field_EntityId_FieldName",
                schema: "dbo",
                table: "Field",
                columns: new[] { "EntityId", "FieldName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Field_DomainId",
                schema: "dbo",
                table: "Field",
                column: "DomainId");

            migrationBuilder.CreateIndex(
                name: "IX_Field_FieldFamilyId",
                schema: "dbo",
                table: "Field",
                column: "FieldFamilyId");

            migrationBuilder.CreateIndex(
                name: "AK_FieldFamily_EntityId_FieldFamilyName",
                schema: "dbo",
                table: "FieldFamily",
                columns: new[] { "EntityId", "FieldFamilyName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_Index_EntityId_IndexName",
                schema: "dbo",
                table: "Index",
                columns: new[] { "EntityId", "IndexName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_IndexField_IndexId_FieldId",
                schema: "dbo",
                table: "IndexField",
                columns: new[] { "IndexId", "FieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IndexField_FieldId",
                schema: "dbo",
                table: "IndexField",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "AK_LogicalBusinessIndexField_IndexId_FieldId",
                schema: "dbo",
                table: "LogicalBusinessIndexField",
                columns: new[] { "IndexId", "FieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LogicalBusinessIndexField_FieldId",
                schema: "dbo",
                table: "LogicalBusinessIndexField",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "AK_LogicalBusinessRelationshipField_RelationshipId_ChildFieldId",
                schema: "dbo",
                table: "LogicalBusinessRelationshipField",
                columns: new[] { "RelationshipId", "ChildFieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LogicalBusinessRelationshipField_ChildFieldId",
                schema: "dbo",
                table: "LogicalBusinessRelationshipField",
                column: "ChildFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_LogicalBusinessRelationshipField_ParentLogicalBusinessIndexFieldId",
                schema: "dbo",
                table: "LogicalBusinessRelationshipField",
                column: "ParentLogicalBusinessIndexFieldId");

            migrationBuilder.CreateIndex(
                name: "AK_LogicalIndexField_IndexId_FieldId",
                schema: "dbo",
                table: "LogicalIndexField",
                columns: new[] { "IndexId", "FieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LogicalIndexField_FieldId",
                schema: "dbo",
                table: "LogicalIndexField",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "AK_LogicalRelationshipField_RelationshipId_ChildFieldId",
                schema: "dbo",
                table: "LogicalRelationshipField",
                columns: new[] { "RelationshipId", "ChildFieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LogicalRelationshipField_ChildFieldId",
                schema: "dbo",
                table: "LogicalRelationshipField",
                column: "ChildFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_LogicalRelationshipField_ParentLogicalIndexFieldId",
                schema: "dbo",
                table: "LogicalRelationshipField",
                column: "ParentLogicalIndexFieldId");

            migrationBuilder.CreateIndex(
                name: "AK_Model_ModelName",
                schema: "dbo",
                table: "Model",
                column: "ModelName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_Relationship_ModelId_RelationshipName",
                schema: "dbo",
                table: "Relationship",
                columns: new[] { "ModelId", "RelationshipName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Relationship_ChildEntityId",
                schema: "dbo",
                table: "Relationship",
                column: "ChildEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationship_ChildFieldFamilyId",
                schema: "dbo",
                table: "Relationship",
                column: "ChildFieldFamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationship_ParentEntityId",
                schema: "dbo",
                table: "Relationship",
                column: "ParentEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationship_ParentFieldFamilyId",
                schema: "dbo",
                table: "Relationship",
                column: "ParentFieldFamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationship_ParentIndexId",
                schema: "dbo",
                table: "Relationship",
                column: "ParentIndexId");

            migrationBuilder.CreateIndex(
                name: "AK_RelationshipField_RelationshipId_ChildFieldId",
                schema: "dbo",
                table: "RelationshipField",
                columns: new[] { "RelationshipId", "ChildFieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RelationshipField_ChildFieldId",
                schema: "dbo",
                table: "RelationshipField",
                column: "ChildFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_RelationshipField_ParentIndexFieldId",
                schema: "dbo",
                table: "RelationshipField",
                column: "ParentIndexFieldId");

            migrationBuilder.CreateIndex(
                name: "AK_SubType_EntityId_SubTypeName",
                schema: "dbo",
                table: "SubType",
                columns: new[] { "EntityId", "SubTypeName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "AK_SubTypeFieldFamily_SubTypeId_FieldFamilyId",
                schema: "dbo",
                table: "SubTypeFieldFamily",
                columns: new[] { "SubTypeId", "FieldFamilyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubTypeFieldFamily_FieldFamilyId",
                schema: "dbo",
                table: "SubTypeFieldFamily",
                column: "FieldFamilyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessRelationshipField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EntityIncludePath",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EnumerationMember",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LogicalBusinessRelationshipField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LogicalRelationshipField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RelationshipField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SubTypeFieldFamily",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "BusinessIndexField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LogicalBusinessIndexField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LogicalIndexField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "IndexField",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Relationship",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SubType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Field",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Index",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Domain",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "FieldFamily",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Enumeration",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "DataType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Model",
                schema: "dbo");
        }
    }
}
