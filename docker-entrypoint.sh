#!/bin/sh
set -e

# With SQLite the database lives on a volume mounted at /data, often owned by root.
# Hand it to the unprivileged "app" user that ships with the .NET images, then drop root.
chown -R app:app /data

export ASPNETCORE_HTTP_PORTS="${PORT:-8080}"
exec setpriv --reuid=app --regid=app --init-groups dotnet /app/Newsletter.Host.dll
