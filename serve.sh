#!/bin/bash
CORTEX_DIR="$(cd "$(dirname "$0")" && pwd)"

docker start neo4j 2>/dev/null || true

dotnet run --project "$CORTEX_DIR" -- serve
