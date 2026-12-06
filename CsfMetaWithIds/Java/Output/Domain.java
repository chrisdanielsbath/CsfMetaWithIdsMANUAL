/****************************
 * Domain.java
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
 * A specialised data type that determines the type of values a scalar variable may take
 */
@Entity
@Table(name = "Domain", schema = "dbo")
public class Domain {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "DomainId")
    private Integer domainId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "DomainName")
    private String domainName;

    @Column(name = "DomainType")
    private String domainType;

    @Column(name = "DomainDescription")
    private String domainDescription;

    @Column(name = "DataTypeId")
    private Integer dataTypeId;

    @Column(name = "DataTypeName")
    private String dataTypeName;

    @Column(name = "EnumerationId")
    private Integer enumerationId;

    @Column(name = "EnumerationName")
    private String enumerationName;

    @Column(name = "BasedOnDomainId")
    private Integer basedOnDomainId;

    @Column(name = "BasedOnDomainName")
    private String basedOnDomainName;

    @Column(name = "ExampleValueAsString")
    private String exampleValueAsString;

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

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ModelId")
    private Model model;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "DataTypeId")
    private DataType dataType;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "EnumerationId")
    private Enumeration enumeration;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "BasedOnDomainId")
    private Domain basedOnDomain;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="domain")
    private Set<Domain> derivedDomains;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="domain")
    private Set<Field> derivedFields;

    // end of region

    // Instance Properties region

    /**
     * The ID of the Domain
     */
    public Integer getDomainId {
        return this.domainId;
    }
    public void setDomainId {
        domainId = value;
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
     * The name of the Domain
     */
    public String getDomainName {
        return this.domainName;
    }
    public void setDomainName {
        domainName = value;
    }

    /**
     * The type of domain.  This can be a) a Basic domain, b) a domain corresponding to an Enumeration or, c) a domain that is based on another domain, placing Restrictions upon the allowable values
     */
    public String getDomainType {
        return this.domainType;
    }
    public void setDomainType {
        domainType = value;
    }

    /**
     * The default description to be assigned to fields within this domain
     */
    public String getDomainDescription {
        return this.domainDescription;
    }
    public void setDomainDescription {
        domainDescription = value;
    }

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
     * The ID of the Enumeration
     */
    public Integer getEnumerationId {
        return this.enumerationId;
    }
    public void setEnumerationId {
        enumerationId = value;
    }

    /**
     * The ID of the Domain on which the present Domain is based
     */
    public Integer getBasedOnDomainId {
        return this.basedOnDomainId;
    }
    public void setBasedOnDomainId {
        basedOnDomainId = value;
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
     * the associated DataType object
     * that is referenced using the DataTypeId property
     */
    public DataType getDataType {
        return this.dataType;
    }
    public void setDataType {
        dataType = value;
    }

    /**
     * the associated Enumeration object
     * that is referenced using the EnumerationId property
     */
    public Enumeration getEnumeration {
        return this.enumeration;
    }
    public void setEnumeration {
        enumeration = value;
    }

    /**
     * the BasedOn Domain object
     * that is referenced using the BasedOnDomainId property
     */
    public Domain getBasedOnDomain {
        return this.basedOnDomain;
    }
    public void setBasedOnDomain {
        basedOnDomain = value;
    }

    /**
     * the set of Derived Domain objects
     */
    public Set<Domain> getDerivedDomains {
        return this.domain;
    }
    public void setDerivedDomains {
        domain = value;
    }

    /**
     * the set of Derived Field objects
     */
    public Set<Field> getDerivedFields {
        return this.field;
    }
    public void setDerivedFields {
        field = value;
    }

    // end of region
}
