# Jackpots.Authentication — Cypher Query Handbook
> Paste any block directly into Neo4j Browser (`localhost:7474`).  
> Switch the result panel to **Graph** view for relationship queries.

## 1. Architecture Overview — layers, roles, class counts
```cypher
MATCH (c:Class) WHERE c.isSystem = false
RETURN c.layer AS Layer, c.role AS Role, count(c) AS Count
ORDER BY Layer, Role
```

## 2. All project classes (flat list)
```cypher
MATCH (c:Class) WHERE c.isSystem = false
RETURN c.name, c.layer, c.role, c.namespace
ORDER BY c.layer, c.role, c.name
```

## 3. API entry points (endpoints)
```cypher
MATCH (m:Method) WHERE m.isEndpoint = true
RETURN m.httpMethod AS Method, m.name AS Action, m.classFullName AS Controller, m.route AS Route
ORDER BY m.httpMethod, m.name
```

## 4. Full request flow — visual graph (switch to Graph view)
```cypher
MATCH path = (c:Class {role: 'Controller'})-[:INJECTS|DECLARES*1..6]->(end)
WHERE c.isSystem = false
RETURN path LIMIT 150
```

## 5. Trace a specific controller: AuthenticationsController
```cypher
MATCH path = (c:Class {name: 'AuthenticationsController'})-[:INJECTS|DECLARES*1..5]->(end)
RETURN path
```

## 6. What does a class depend on? (its injected services)
```cypher
// Replace 'MailService' with any class name
MATCH (c:Class {name: 'MailService'})-[:INJECTS]->(dep:Class)
RETURN dep.name AS Dependency, dep.layer AS Layer, dep.role AS Role, dep.isSystem AS IsSystem
```

## 7. Blast radius — what breaks if I change a class?
```cypher
// Replace 'MailService' with the class you plan to change
MATCH (dep:Class {name: 'MailService'})<-[:INJECTS|IMPLEMENTS*1..4]-(affected:Class)
RETURN DISTINCT affected.name AS AffectedClass, affected.layer AS Layer, affected.role AS Role
ORDER BY Layer
```

## 8. Interfaces and their implementations
```cypher
MATCH (impl:Class)-[:IMPLEMENTS]->(iface:Class)
WHERE iface.isSystem = false
RETURN iface.name AS Interface, collect(impl.name) AS ImplementedBy
```

## 9. Dependency hotspots (most injected classes — highest risk to change)
```cypher
MATCH (dep:Class)<-[:INJECTS]-(c:Class)
WHERE dep.isSystem = false
RETURN dep.name AS Class, dep.layer AS Layer, count(c) AS InjectedBy
ORDER BY InjectedBy DESC LIMIT 15
```

## 10. God classes (5+ dependencies — refactoring candidates)
```cypher
MATCH (c:Class)-[:INJECTS]->(dep)
WHERE c.isSystem = false
WITH c, count(dep) AS deps WHERE deps >= 5
RETURN c.name AS Class, c.layer AS Layer, deps AS Dependencies
ORDER BY deps DESC
```

## 11. Classes with no test coverage
```cypher
MATCH (c:Class) WHERE c.isSystem = false AND c.layer <> 'Tests'
AND NOT EXISTS {
    MATCH (t:Class {layer: 'Tests'})-[:INJECTS|CALLS*1..4]->(c)
}
RETURN c.name, c.layer, c.role ORDER BY c.layer
```

## 12. Method call chain — how deep does a method call?
```cypher
// Replace 'GetJackpotReportAsync' with any method name
MATCH path = (m:Method)-[:CALLS*1..6]->(called:Method)
WHERE m.name CONTAINS 'Get' AND NOT m.classFullName CONTAINS 'System'
RETURN path LIMIT 50
```

## 13. All classes in a specific layer
```cypher
// Change 'Application' to: API | Domain | Infrastructure | Tests
MATCH (c:Class {layer: 'Application'}) WHERE c.isSystem = false
RETURN c.name, c.role, c.namespace ORDER BY c.role, c.name
```

## 14. Detected architectural patterns
```cypher
MATCH (s:Solution)-[:USES]->(p:Pattern)
RETURN s.name AS Solution, p.name AS Pattern, p.description AS Description, p.evidence AS Evidence
```

## 15. Full graph — everything (best in Graph view, small codebases)
```cypher
MATCH (n) WHERE NOT n:Folder
RETURN n LIMIT 200
```

