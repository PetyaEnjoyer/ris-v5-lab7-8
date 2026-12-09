#!/bin/bash
# Запуск ЛР 7–8: API на http://localhost:5080 (Swagger: http://localhost:5080/swagger)
# При первом запуске генерируется секрет подписи JWT и сохраняется в user-secrets (не в репозитории).
cd "$(dirname "$0")/src/AutoSalon.Api"
if ! dotnet user-secrets list 2>/dev/null | grep -q "Jwt:Key"; then
    dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" >/dev/null && echo "Секрет Jwt:Key сохранён в user-secrets"
fi
exec dotnet run --launch-profile http
