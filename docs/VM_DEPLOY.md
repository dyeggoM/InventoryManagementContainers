# The live VM (`192.168.0.173`, user `ims`)

A Debian 13 box on the LAN that runs `main` of this repository as a service. It is reached with
`ssh ims@192.168.0.173` (key auth only). Everything below was installed by hand and lives outside the
repository; this file is the record.

## What runs

- `/opt/inventory` — clone of this repository, reset to `origin/main` on every deploy.
- `imcapi.service` (systemd, user `ims`): `dotnet /opt/imcapi-app/IMCAPI.dll`, published from
  `IMCAPI/IMCAPI.csproj -c Release -o /opt/imcapi-app`, listening on `http://127.0.0.1:5173` only.
- `nginx` on port 80: serves the built SPA from `/opt/inventory/imcui/dist/spa` and proxies `/api/` to
  Kestrel on `127.0.0.1:5173` (site in `/etc/nginx/sites-available/imcapi`, `client_max_body_size 30m`).
- `/etc/imcapi/imcapi.env` (root:ims 640) — `ASPNETCORE_ENVIRONMENT=Production`,
  `ASPNETCORE_URLS`, `AUTH_JWT_KEY` (own key, never the development one), `AUTH_JWT_ISSUER`,
  `AUTH_BOOTSTRAP_EMAIL`/`AUTH_BOOTSTRAP_PASSWORD` (first superadmin, stored in
  `/home/ims/imcapi-credentials.txt`, 600), `ConnectionStrings__DefaultConnection` (SQLite at
  `/var/lib/imcapi/imc.db`), `Media__Root=/var/lib/imcapi/media`,
  `CORS__AllowedCors=http://192.168.0.173`, `AUTH_ALLOW_PLAIN_HTTP=true` (no TLS on the LAN; cookies are
  not `Secure` and the API warns about it on every boot).
- Toolchain: .NET SDK 9.0.321 in `/opt/dotnet` and Node 22.23.2 in `/opt/node`, both symlinked into
  `/usr/local/bin`.

## Deploy

`/home/ims/deploy.sh` fetches `origin main`; if HEAD differs it resets hard to it, runs
`dotnet publish` and `npm ci && QCLI_API_URL=/api npm run build`, restarts `imcapi.service` and waits
until the API answers. `imc-deploy.timer` runs it every minute (output in `journalctl -u imc-deploy`).
To force it now: `ssh ims@192.168.0.173 /home/ims/deploy.sh --force`.

The SPA is built with `QCLI_API_URL=/api`, so its calls are same-origin through nginx (no CORS needed for
the app's own requests; `CORS__AllowedCors` is still set because Production refuses to boot without an
origin).

## First superadmin

`admin@imc.local`, password in `/home/ims/imcapi-credentials.txt`. The boot seeder only reads
`AUTH_BOOTSTRAP_EMAIL`/`AUTH_BOOTSTRAP_PASSWORD` when no superadmin exists; once the account exists those
variables are not checked, so the password can be changed from the UI. If the role ever ends up empty the
seeder recreates it from the env pair.
