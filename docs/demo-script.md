# Demo script - IT-Tage 2026

All commands run from the repository root. Slides with a demo carry a "▶ Demo" badge.

## Before the talk

```sh
# Tools
aspire update --self --yes --channel stable
aspire --version                     # 17.0.1
podman machine start
dotnet user-secrets set "Parameters:rabbitmq-password" "<password>" --project src/CookieJar.AppHost
dotnet build src/CookieJar.sln

# First start: creates the Postgres volume (EF error badge on the very first start only)
(cd src && aspire start && aspire stop)

# Slide 16: local registry and images (Podman must allow the insecure registry)
grep -q 'localhost:5001' ~/.config/containers/registries.conf || \
  printf '\n[[registry]]\nlocation = "localhost:5001"\ninsecure = true\n' >> ~/.config/containers/registries.conf
podman machine ssh 'grep -q localhost:5001 /etc/containers/registries.conf || { printf "\n[[registry]]\nlocation = \"localhost:5001\"\ninsecure = true\n" | sudo tee -a /etc/containers/registries.conf; sudo systemctl restart podman.socket; }'
docker run -d -p 5001:5000 --name local-registry --restart=always registry:2
dotnet publish src/CookieJar.Server/CookieJar.Server.csproj /t:PublishContainer \
  -p ContainerRegistry=localhost:5001 -p ContainerRepository=cookiejar-server -p ContainerImageTag=latest
docker build -t localhost:5001/cookiejar-cookie-sensor:latest src/cookie-sensor
docker push localhost:5001/cookiejar-cookie-sensor:latest
docker build -t localhost:5001/cookiejar-frontend:latest src/frontend
docker push localhost:5001/cookiejar-frontend:latest
lsof -i :3000                        # must be empty

# Slide 17: Kubernetes (scripts use the minikube context explicitly)
minikube start                       # stale profile ("no such container"): minikube delete, then again
kubectl config use-context <your-context>   # minikube start switches the current context
./deploy/kubernetes/1-publish.sh
./deploy/kubernetes/2-fix.sh
./deploy/kubernetes/3-build.sh

# Slide 18: Kamal (no commit between 3-build-push.sh and the talk: 5-deploy.sh deploys the current commit)
brew install --cask multipass
gem install kamal ed25519 bcrypt_pbkdf
./deploy/kamal/1-setup-vm.sh         # first VM boot can take > 10 min: multipass start kamal-demo, then run it again
./deploy/kamal/2-publish.sh
./deploy/kamal/3-build-push.sh
./deploy/kamal/4-setup.sh

# Slide 20: Aspire MCP for Claude Code (skip if configured globally)
aspire agent init --agents claude --mcp
```

## Slide 6 — One AppHost for three languages

```sh
cd src && aspire run                 # terminal 1, keep running until slide 20
```

Dashboard login link → **Overview** → **Graph** (top right)

## Slide 7 — Logs, traces and metrics

```sh
open https://localhost:17205/traces
```

`deliver cookie-taken` alternates between the two `server-…` replicas · optional: **Overview** → **Summary**

## Slide 12 — Two replicas show a bug

```sh
dotnet run --project src/CookieJar.Tests -- -explicit only      # terminal 2, ~1 min
```

Expected: `[100, 99, 98, 97, 96]` · Actual: `[100, 99, 97]` (only the events of that replica)

## Slide 13 — The fix

```sh
code src/CookieJar.Server/Services/LevelChangeListener.cs
CookieJar__LevelChanges=postgres dotnet run --project src/CookieJar.Tests -- -explicit only   # ~30 s
```

Expected: `Failed: 0`.

The switch is an environment variable of the test run, not a change in `AppHost.cs`: the AppHost reads `CookieJar:LevelChanges` from its configuration and passes it to the server only if it is set. Without the variable the bug stays — `aspire run` keeps it for slide 20. (`CookieJar__LevelChanges=postgres aspire run` would start the app with the fix.)

## Slide 16 — Docker Compose

```sh
./deploy/docker-compose/1-publish.sh
./deploy/docker-compose/2-fix.sh
code deploy/output/docker-compose/docker-compose.yaml
./deploy/docker-compose/3-deploy.sh -d
open http://localhost:3000
```

## Slide 17 — Kubernetes

```sh
./deploy/kubernetes/1-publish.sh
./deploy/kubernetes/2-fix.sh
code deploy/output/helm/templates/server/deployment.yaml
./deploy/kubernetes/4-deploy.sh
kubectl --context minikube wait --for=condition=Ready pods --all -n cookiejar --timeout=300s
kubectl --context minikube get pods -n cookiejar
./deploy/kubernetes/5-forward.sh     # terminal 3, keep running
open http://localhost:8080
```

## Slide 18 — Kamal

```sh
./deploy/kamal/2-publish.sh
code deploy/output/kamal/config/deploy.yml
./deploy/kamal/5-deploy.sh
open "http://frontend.$(multipass info kamal-demo | awk '/IPv4/ { print $2 }').nip.io"
```

nip.io needs DNS: the first request can time out — reload once.

## Slide 20 — Aspire MCP

```sh
curl -X POST http://localhost:5448/api/cookiejar/refill     # an empty jar streams no changes
claude "Why does replica 2 not stream the new level? Use the Aspire MCP tools on the running AppHost." --allowedTools "mcp__aspire__*"
```

Fallback: the screenshot on the slide.

## After the talk

```sh
(cd src && aspire stop)
./deploy/docker-compose/4-teardown.sh
echo n | ./deploy/kubernetes/6-teardown.sh   # n = keep minikube
./deploy/kamal/6-teardown.sh
```
