/****************************
 * DataType.java
 ****************************/
Package CsfMetaWithIds.entity;

import java.io.Serializable;
import javax.persistence.Column;
import javax.persistence.Entity;
import javax.persistence.Table;
import javax.persistence.GeneratedValue;
import javax.persistence.GenerationType;
import javax.persistence.Id;
import javax.persistence.JoinColumn;
import javax.persistence.ManyToOne;
import javax.persistence.OneToMany;
import org.hibernate.annotations.Type;

/**
 * A basic data type that determines the type of values a scalar variable may take
 */
@Entity
@Table(name = "DataType", schema = "dbo")
public class DataType {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "DataTypeId")
    private Integer dataTypeId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "DataTypeName")
    private String dataTypeName;

    @Column(name = "SqlServerDataType")
    private String sqlServerDataType;

    @Column(name = "OracleDataType")
    private String oracleDataType;

    @Column(name = "MySqlDataType")
    private String mySqlDataType;

    @Column(name = "MongoDbDataType")
    private String mongoDbDataType;

    @Column(name = "DotNetDataType")
    private String dotNetDataType;

    @Column(name = "JavaDataType")
    private String javaDataType;

    @Column(name = "XmlDataType")
    private String xmlDataType;

    @Column(name = "ExampleValueAsString")
    private String exampleValueAsString;

    @Column(name = "JsonDataType")
    private String jsonDataType;

    @Column(name = "JsonFormat")
    private String jsonFormat;

    @Column(name = "OpenApiDataType")
    private String openApiDataType;

    @Column(name = "OpenApiFormat")
    private String openApiFormat;

    @Column(name = "ErsDataType")
    private String ersDataType;

    @Column(name = "BasicDataType")
    private String basicDataType;

    @Column(name = "MinLength")
    private Integer minLength;

    @Column(name = "MaxLength")
    private Integer maxLength;

    @Column(name = "MinValue")
    private Double minValue;

    @Column(name = "MaxValue")
    private Double maxValue;

    @Column(name = "TotalDigits")
    private Integer totalDigits;

    @Column(name = "DecimalPlaces")
    private Integer decimalPlaces;

    @Column(name = "DatePrecision")
    private Integer datePrecision;

    @Column(name = "HasLength")
    private Boolean hasLength;

    @Column(name = "HasTotalDigits")
    private Boolean hasTotalDigits;

    @Column(name = "HasDecimalPlaces")
    private Boolean hasDecimalPlaces;

    @Column(name = "HasIdentity")
    private Boolean hasIdentity;

    @Column(name = "HasDatePrecision")
    private Boolean hasDatePrecision;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ModelId")
    private Model model;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="dataType")
    private Set<Domain> domains;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="dataType")
    private Set<Enumeration> enumerations;

    // end of region

    // Instance Properties region

    /**
     * The ID of the Data Type
     */
    public Integer getDataTypeId {
        return this.dataTypeId;
    }
    public void setDataTypeId {
        dataTypeId = value;
    }

    /**
     * The ID of the Model
     */
    public Integer getModelId {
        return this.modelId;
    }
    public void setModelId {
        modelId = value;
    }

    /**
     * The name of the Data Type
     */
    public String getDataTypeName {
        return this.dataTypeName;
    }
    public void setDataTypeName {
        dataTypeName = value;
    }

    /**
     * The name of the corresponding SQL Server data type
     */
    public String getSqlServerDataType {
        return this.sqlServerDataType;
    }
    public void setSqlServerDataType {
        sqlServerDataType = value;
    }

    /**
     * The name of the corresponding Oracle data type
     */
    public String getOracleDataType {
        return this.oracleDataType;
    }
    public void setOracleDataType {
        oracleDataType = value;
    }

    /**
     * The name of the corresponding MySql data type
     */
    public String getMySqlDataType {
        return this.mySqlDataType;
    }
    public void setMySqlDataType {
        mySqlDataType = value;
    }

    /**
     * The name of the corresponding Mongo DB data type
     */
    public String getMongoDbDataType {
        return this.mongoDbDataType;
    }
    public void setMongoDbDataType {
        mongoDbDataType = value;
    }

    /**
     * The name of the corresponding .NET data type
     */
    public String getDotNetDataType {
        return this.dotNetDataType;
    }
    public void setDotNetDataType {
        dotNetDataType = value;
    }

    /**
     * The name of the corresponding Java data type
     */
    public String getJavaDataType {
        return this.javaDataType;
    }
    public void setJavaDataType {
        javaDataType = value;
    }

    /**
     * The name of the corresponding XML data type
     */
    public String getXmlDataType {
        return this.xmlDataType;
    }
    public void setXmlDataType {
        xmlDataType = value;
    }

    /**
     * The string representation of an appropriate example value
     */
    public String getExampleValueAsString {
        return this.exampleValueAsString;
    }
    public void setExampleValueAsString {
        exampleValueAsString = value;
    }

    /**
     * The name of the corresponding JSON data type
     */
    public String getJsonDataType {
        return this.jsonDataType;
    }
    public void setJsonDataType {
        jsonDataType = value;
    }

    /**
     * The name of the corresponding JSON format
     */
    public String getJsonFormat {
        return this.jsonFormat;
    }
    public void setJsonFormat {
        jsonFormat = value;
    }

    /**
     * The name of the corresponding OpenAPI data type
     */
    public String getOpenApiDataType {
        return this.openApiDataType;
    }
    public void setOpenApiDataType {
        openApiDataType = value;
    }

    /**
     * The name of the corresponding OpenAPI format
     */
    public String getOpenApiFormat {
        return this.openApiFormat;
    }
    public void setOpenApiFormat {
        openApiFormat = value;
    }

    /**
     * The name of the corresponding ER/Studio data type
     */
    public String getErsDataType {
        return this.ersDataType;
    }
    public void setErsDataType {
        ersDataType = value;
    }

    /**
     * The logical data type
     */
    public String getBasicDataType {
        return this.basicDataType;
    }
    public void setBasicDataType {
        basicDataType = value;
    }

    /**
     * The minimum permissible length of a string value, in characters
     */
    public Integer getMinLength {
        return this.minLength;
    }
    public void setMinLength {
        minLength = value;
    }

    /**
     * The maximum permissible length of a string value, in characters
     */
    public Integer getMaxLength {
        return this.maxLength;
    }
    public void setMaxLength {
        maxLength = value;
    }

    /**
     * The minimum permissible numeric value
     */
    public Double getMinValue {
        return this.minValue;
    }
    public void setMinValue {
        minValue = value;
    }

    /**
     * The maximum permissible numeric value
     */
    public Double getMaxValue {
        return this.maxValue;
    }
    public void setMaxValue {
        maxValue = value;
    }

    /**
     * The maximum number of digits permitted
     */
    public Integer getTotalDigits {
        return this.totalDigits;
    }
    public void setTotalDigits {
        totalDigits = value;
    }

    /**
     * The maximum number of decimal places permitted
     */
    public Integer getDecimalPlaces {
        return this.decimalPlaces;
    }
    public void setDecimalPlaces {
        decimalPlaces = value;
    }

    /**
     * The maximum number of decimal places permitted when representing fractions of a second
     */
    public Integer getDatePrecision {
        return this.datePrecision;
    }
    public void setDatePrecision {
        datePrecision = value;
    }

    /**
     * Reflects whether the data type is one which can have a length limit
     */
    public Boolean getHasLength {
        return this.hasLength;
    }
    public void setHasLength {
        hasLength = value;
    }

    /**
     * Reflects whether the data type is one which can have a limit on the number of digits
     */
    public Boolean getHasTotalDigits {
        return this.hasTotalDigits;
    }
    public void setHasTotalDigits {
        hasTotalDigits = value;
    }

    /**
     * Reflects whether the data type is one which can have a limit on the number of decimal places
     */
    public Boolean getHasDecimalPlaces {
        return this.hasDecimalPlaces;
    }
    public void setHasDecimalPlaces {
        hasDecimalPlaces = value;
    }

    /**
     * Reflects whether the data type is one which can be used as an identity
     */
    public Boolean getHasIdentity {
        return this.hasIdentity;
    }
    public void setHasIdentity {
        hasIdentity = value;
    }

    /**
     * Reflects whether the data type is one which supports a date precision
     */
    public Boolean getHasDatePrecision {
        return this.hasDatePrecision;
    }
    public void setHasDatePrecision {
        hasDatePrecision = value;
    }

    /**
     * the associated Model object
     * that is referenced using the ModelId property
     */
    public Model getModel {
        return this.model;
    }
    public void setModel {
        model = value;
    }

    /**
     * the set of child Domain objects
     */
    public Set<Domain> getDomains {
        return this.domain;
    }
    public void setDomains {
        domain = value;
    }

    /**
     * the set of child Enumeration objects
     */
    public Set<Enumeration> getEnumerations {
        return this.enumeration;
    }
    public void setEnumerations {
        enumeration = value;
    }

    // end of region
}
