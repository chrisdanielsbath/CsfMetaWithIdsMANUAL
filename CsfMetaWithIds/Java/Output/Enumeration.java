/****************************
 * Enumeration.java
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
 * A constrained vocabulary in which each value conveys a particular meaning
 */
@Entity
@Table(name = "Enumeration", schema = "dbo")
public class Enumeration {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EnumerationId")
    private Integer enumerationId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EnumerationName")
    private String enumerationName;

    @Column(name = "EnumerationDescription")
    private String enumerationDescription;

    @Column(name = "DataTypeId")
    private Integer dataTypeId;

    @Column(name = "DataTypeName")
    private String dataTypeName;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ModelId")
    private Model model;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "DataTypeId")
    private DataType dataType;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="enumeration")
    private Set<EnumerationMember> enumeratedValues;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="enumeration")
    private Set<Domain> derivedDomains;

    // end of region

    // Instance Properties region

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
     * The ID of the Model
     */
    public Integer getModelId {
        return this.modelId;
    }
    public void setModelId {
        modelId = value;
    }

    /**
     * The name of the Enumeration, identifying a set of enumerated values
     */
    public String getEnumerationName {
        return this.enumerationName;
    }
    public void setEnumerationName {
        enumerationName = value;
    }

    /**
     * The description of the Enumeration
     */
    public String getEnumerationDescription {
        return this.enumerationDescription;
    }
    public void setEnumerationDescription {
        enumerationDescription = value;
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
     * the set of child EnumerationMember objects
     */
    public Set<EnumerationMember> getEnumeratedValues {
        return this.enumerationMember;
    }
    public void setEnumeratedValues {
        enumerationMember = value;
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

    // end of region
}
