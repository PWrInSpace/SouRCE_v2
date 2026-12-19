#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."
protoc -I=proto --csharp_out=backend/Protobuf/Generated proto/frames.proto
