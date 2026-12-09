# Deploying the prototype

The API runs on the Hetzner server as three containers: Postgres, the API image from Docker Hub, and Caddy, which serves HTTPS. The frontend (`justdoit-web`) runs on Vercel. It proxies `/api/*` to the server, so the browser never talks to the API directly.

## 1. Build and push the image (from this repo's root, `prototype` branch)

```bash
docker build -f JustDoItAPI/Dockerfile -t mmirvaliyev/justdoit-api:prototype .
docker push mmirvaliyev/justdoit-api:prototype
```

The image is `linux/amd64`, which matches Hetzner CX/CPX servers. For an arm64 CAX server, build with
`docker buildx build --platform linux/arm64 ... --push` instead.

## 2. Check the server first

```bash
ssh <user>@<server-ip>
uname -m                       # x86_64 = amd64 image is fine
docker --version && docker compose version
docker ps                      # what is already running?
sudo ss -tlnp | grep -E ':80 |:443 '   # is anything already using 80/443?
```

- If ports 80 and 443 are free, use the Caddy setup below.
- If another proxy (nginx, Traefik, another Caddy) already holds them, remove the `caddy` service from `compose.prod.yaml`, publish the API with `ports: ["127.0.0.1:8080:8080"]`, and point that proxy at `127.0.0.1:8080`.

## 3. Copy the files and configure

```bash
# from this machine
ssh <user>@<server-ip> 'mkdir -p ~/justdoit'
scp compose.prod.yaml Caddyfile .env.example <user>@<server-ip>:~/justdoit/
```

On the server, run `cd ~/justdoit && cp .env.example .env`, then fill in `.env`:

| Variable | Value |
|---|---|
| `POSTGRES_USER` / `POSTGRES_DB` | `postgres` / `just_do_it_db` |
| `POSTGRES_PASSWORD` | A strong password: `openssl rand -hex 24` (no `;`) |
| `JWT_SECRET` | `openssl rand -base64 48` |
| `API_IMAGE` | `mmirvaliyev/justdoit-api:prototype` |
| `API_HOST` | `<ip-with-dashes>.sslip.io`, e.g. `203-0-113-10.sslip.io` |
| `FRONTEND_ORIGIN` | The Vercel URL, e.g. `https://justdoit-web.vercel.app` |
| `ADMIN_PASSWORD` | Optional, creates an `Admin` user |

`DB_PASSWORD` is only used for local development and can stay empty on the server.

## 4. Start it

```bash
docker compose -f compose.prod.yaml up -d
docker compose -f compose.prod.yaml logs -f api     # wait for "Now listening on"
curl https://<API_HOST>/health                       # {"status":"ok"}
```

Caddy requests the TLS certificate on the first HTTPS request. Ports 80 and 443 must be open in the Hetzner firewall, if you use one.

## 5. Point the frontend at it

From the `justdoit-web` folder:

```bash
vercel env add API_URL production     # https://<API_HOST>
vercel --prod
```

`API_URL` is read when the app is built, so redeploy after changing it.

## Updating

```bash
# locally
docker build -f JustDoItAPI/Dockerfile -t mmirvaliyev/justdoit-api:prototype . && docker push mmirvaliyev/justdoit-api:prototype
# on the server
docker compose -f compose.prod.yaml pull api && docker compose -f compose.prod.yaml up -d api
```

Database migrations run automatically when the API starts.
