/****************************
 * EntityIncludePath.java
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
 * A Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity
 */
@Entity
@Table(name = "EntityIncludePath", schema = "dbo")
public class EntityIncludePath {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EntityIncludePathId")
    private Integer entityIncludePathId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "IncludePath")
    private String includePath;

    @Column(name = "SeqNo")
    private Integer seqNo;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "EntityId")
    private Entity entity;

    // end of region

    // Instance Properties region

    /**
     * The ID of the Include Path
     */
    public Integer getEntityIncludePathId {
        return this.entityIncludePathId;
    }
    public void setEntityIncludePathId {
        entityIncludePathId = value;
    }

    /**
     * The ID of the Entity
     */
    public Integer getEntityId {
        return this.entityId;
    }
    public void setEntityId {
        entityId = value;
    }

    /**
     * The Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity, starting with the string {x.} as a placeholder for the current entity
     */
    public String getIncludePath {
        return this.includePath;
    }
    public void setIncludePath {
        includePath = value;
    }

    /**
     * The sequence number that determines the sort order of the current item within lists or collections
     */
    public Integer getSeqNo {
        return this.seqNo;
    }
    public void setSeqNo {
        seqNo = value;
    }

    /**
     * the associated Entity object
     * that is referenced using the EntityId property
     */
    public Entity getEntity {
        return this.entity;
    }
    public void setEntity {
        entity = value;
    }

    // end of region
}
