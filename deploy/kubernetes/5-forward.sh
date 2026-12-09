#!/usr/bin/env bash
# Port-forwards the frontend service to localhost:8080.
# Run from the repository root after 4-deploy.sh.
set -euo pipefail

PORT="${PORT:-8080}"
KUBE_CONTEXT="${KUBE_CONTEXT:-minikube}"

echo "Forwarding http://localhost:$PORT → frontend-service:3000 (Ctrl+C to stop)"
kubectl --context "$KUBE_CONTEXT" port-forward -n cookiejar svc/frontend-service "$PORT:3000"
