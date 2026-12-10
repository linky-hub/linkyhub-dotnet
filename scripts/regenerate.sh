#!/usr/bin/env bash
# Regenerates src/LinkyHub/{Api,Client,Model} and docs/ from the OpenAPI spec.
# Needs Node (npx) and a JDK 11+. LinkyHubClient.cs, RetryHandler.cs and LinkyHub.csproj are hand-written and kept.
set -euo pipefail
cd "$(dirname "$0")/.."
# Fetch the latest spec: the linkyhub-openapi repo first, the live API as a fallback.
curl -fsSL https://raw.githubusercontent.com/linky-hub/linkyhub-openapi/main/openapi.json -o spec/openapi.json \
  || curl -fsSL https://linkyhub.net/api/v3/openapi.json -o spec/openapi.json
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
node scripts/prepare-spec.js spec/openapi.json "$tmp/spec.json"
npx -y @openapitools/openapi-generator-cli generate -i "$tmp/spec.json" -g csharp --library httpclient -o "$tmp/out" \
  --global-property apiTests=false,modelTests=false \
  --additional-properties=packageName=LinkyHub,targetFramework=net8.0,nullableReferenceTypes=true,hideGenerationTimestamp=true
for d in Api Client Model; do rm -rf src/LinkyHub/$d; cp -R "$tmp/out/src/LinkyHub/$d" src/LinkyHub/; done
rm -rf docs && cp -R "$tmp/out/docs" docs
