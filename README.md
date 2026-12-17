# Railway smoke test

This ASP.NET Core .NET 10 app listens on all interfaces using `PORT` (default `8080`).
Run `dotnet run` with the .NET 10 SDK, or use Docker:

```sh
docker build -t railway-smoke .
docker run --rm -p 8080:8080 railway-smoke
```

Open `http://localhost:8080/` to see the service name.
`GET /health` returns 200 independently of PostgreSQL. Use `GET /ready` as
the Railway health check:

| PostgreSQL | HTTP | `postgres` field |
| --- | --- | --- |
| Not configured | 200 | `unconfigured` |
| `SELECT 1` succeeds | 200 | `connected` |
| Configuration, connection or query fails | 503 | `failed` |

Railway can build the root Dockerfile and supply `PORT`. To enable the optional
check, set `ConnectionStrings__Postgres` in the app service to an Npgsql
connection string. For a Railway database service named `Postgres`, use:

```text
Host=${{Postgres.PGHOST}};Port=${{Postgres.PGPORT}};Database=${{Postgres.PGDATABASE}};Username=${{Postgres.PGUSER}};Password=${{Postgres.PGPASSWORD}}
```

The check has a five-second timeout and requires no tables. Leave the variable
unset to run without a database.
