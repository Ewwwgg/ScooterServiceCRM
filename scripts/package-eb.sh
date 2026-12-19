#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p artifacts
bundle=$(mktemp -d)
trap 'rm -r -- "$bundle"' EXIT
dotnet publish src/ScooterServiceCRM -c Release -o "$bundle"
printf 'web: dotnet ScooterServiceCRM.dll --urls http://127.0.0.1:5000\n' > "$bundle/Procfile"
if [[ -n "${RDS_CA_CERT:-}" ]]; then
    openssl x509 -in "$RDS_CA_CERT" -noout -checkend 0
    mkdir -p "$bundle"/{.platform/hooks/predeploy,deploy}
    cp "$RDS_CA_CERT" "$bundle/deploy/rds-root.crt"
    cat > "$bundle/.platform/hooks/predeploy/10-trust-rds.sh" <<'HOOK'
#!/usr/bin/env bash
set -euo pipefail
install -m 0644 deploy/rds-root.crt /etc/pki/ca-trust/source/anchors/scooter-rds-root.crt
update-ca-trust
HOOK
    chmod +x "$bundle/.platform/hooks/predeploy/10-trust-rds.sh"
fi
dest="$PWD/artifacts/ScooterServiceCRM-eb.zip"
rm -f -- "$dest"
(cd "$bundle" && zip -qr "$dest" .)
echo "$dest"
