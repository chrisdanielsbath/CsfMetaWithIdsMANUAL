/****************************
 * Model.java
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
 * An abstract description of the concepts that are relevant to a subject area, comprising Entities, Fields, Relationships and other components
 */
@Entity
@Table(name = "Model", schema = "dbo")
public class Model {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "ModelPurpose")
    private String modelPurpose;

    @Column(name = "DefaultStringLength")
    private Integer defaultStringLength;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="model")
    private Set<DataType> dataTypes;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="model")
    private Set<Enumeration> enumerations;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="model")
    private Set<Domain> domains;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="model")
    private Set<Entity> entities;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="model")
    private Set<Relationship> relationships;

    // end of region

    // Instance Properties region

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
     * The name of the model
     */
    public String getModelName {
        return this.modelName;
    }
    public void setModelName {
        modelName = value;
    }

    /**
     * The purpose for which the model has been created.  This can be either a) to act as a Blueprint, b) to describe structures used for Persistence, c) to describe a Domain, or d) to describe a Presentation layer
     */
    public String getModelPurpose {
        return this.modelPurpose;
    }
    public void setModelPurpose {
        modelPurpose = value;
    }

    /**
     * The default length of a string
     */
    public Integer getDefaultStringLength {
        return this.defaultStringLength;
    }
    public void setDefaultStringLength {
        defaultStringLength = value;
    }

    /**
     * the set of child DataType objects
     */
    public Set<DataType> getDataTypes {
        return this.dataType;
    }
    public void setDataTypes {
        dataType = value;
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
     * the set of child Entity objects
     */
    public Set<Entity> getEntities {
        return this.entity;
    }
    public void setEntities {
        entity = value;
    }

    /**
     * the set of child Relationship objects
     */
    public Set<Relationship> getRelationships {
        return this.relationship;
    }
    public void setRelationships {
        relationship = value;
    }

    // end of region
}
