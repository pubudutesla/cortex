#!/bin/bash
# Usage: ./analyze.sh /path/to/YourProject.sln

SOLUTION=$1
CORTEX_DIR="$(cd "$(dirname "$0")" && pwd)"

if [ -z "$SOLUTION" ]; then
  echo "Usage: ./analyze.sh /path/to/YourProject.sln"
  exit 1
fi

docker start neo4j 2>/dev/null || true

dotnet run --project "$CORTEX_DIR" -- analyze \
  -s "$SOLUTION" \
  --clear \
  -e "$CORTEX_DIR/cortex-out"
