#!/bin/bash
# =============================================================================
# DevOpsHub — Script de Rotación de Credenciales
# =============================================================================
# Este script realiza la rotación completa de todos los secretos del proyecto.
# Ejecutar periódicamente (recomendado: cada 90 días) o ante sospecha de fuga.
#
# Uso: ./scripts/rotate-secrets.sh [--production]
# =============================================================================

set -euo pipefail

RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${YELLOW}╔══════════════════════════════════════════════╗${NC}"
echo -e "${YELLOW}║   DevOpsHub — Rotación de Credenciales       ║${NC}"
echo -e "${YELLOW}╚══════════════════════════════════════════════╝${NC}"
echo ""

PRODUCTION=false
if [[ "${1:-}" == "--production" ]]; then
    PRODUCTION=true
    echo -e "${RED}⚠ Modo PRODUCCIÓN activado${NC}"
fi

# -----------------------------------------------
# 1. Generar nuevo JWT Secret
# -----------------------------------------------
echo -e "\n${GREEN}[1/5]${NC} Generando nuevo JWT Secret..."
NEW_JWT_SECRET=$(openssl rand -base64 64 | tr -d '\n')
echo "  ✓ Nuevo JWT Secret generado (${#NEW_JWT_SECRET} caracteres)"

# -----------------------------------------------
# 2. Generar nuevo Webhook Secret
# -----------------------------------------------
echo -e "\n${GREEN}[2/5]${NC} Generando nuevo Webhook Secret..."
NEW_WEBHOOK_SECRET=$(openssl rand -hex 32)
echo "  ✓ Nuevo Webhook Secret generado"

# -----------------------------------------------
# 3. Actualizar archivo .env local
# -----------------------------------------------
ENV_FILE="DevOpsHub.Server/.env"
if [[ -f "$ENV_FILE" ]]; then
    echo -e "\n${GREEN}[3/5]${NC} Actualizando archivo .env..."

    # Respaldar antes de modificar
    cp "$ENV_FILE" "${ENV_FILE}.bak.$(date +%Y%m%d_%H%M%S)"

    sed -i "s|^DEVOPSHUB_JWT_SECRET=.*|DEVOPSHUB_JWT_SECRET=${NEW_JWT_SECRET}|" "$ENV_FILE"
    sed -i "s|^DEVOPSHUB_WEBHOOK_SECRET=.*|DEVOPSHUB_WEBHOOK_SECRET=${NEW_WEBHOOK_SECRET}|" "$ENV_FILE"
    echo "  ✓ Archivo .env actualizado"
else
    echo -e "\n${YELLOW}[3/5]${NC} Archivo .env no encontrado (omitido)"
fi

# -----------------------------------------------
# 4. Rotar secretos en Azure Key Vault (producción)
# -----------------------------------------------
if [[ "$PRODUCTION" == true ]]; then
    echo -e "\n${GREEN}[4/5]${NC} Rotando secretos en Azure Key Vault..."

    VAULT_NAME="${AZURE_KEYVAULT_NAME:-devopshub-vault}"

    az keyvault secret set --vault-name "$VAULT_NAME" \
        --name "JwtSecret" --value "$NEW_JWT_SECRET" > /dev/null 2>&1 && \
        echo "  ✓ JwtSecret actualizado en Key Vault" || \
        echo -e "  ${RED}✗ Error actualizando JwtSecret en Key Vault${NC}"

    az keyvault secret set --vault-name "$VAULT_NAME" \
        --name "WebhookSecret" --value "$NEW_WEBHOOK_SECRET" > /dev/null 2>&1 && \
        echo "  ✓ WebhookSecret actualizado en Key Vault" || \
        echo -e "  ${RED}✗ Error actualizando WebhookSecret en Key Vault${NC}"
else
    echo -e "\n${YELLOW}[4/5]${NC} Rotación de Key Vault omitida (modo desarrollo)"
fi

# -----------------------------------------------
# 5. Invalidar tokens de GitHub (si configurado)
# -----------------------------------------------
echo -e "\n${GREEN}[5/5]${NC} Verificando tokens de GitHub..."
if [[ -n "${DEVOPSHUB_GITHUB_TOKEN:-}" ]]; then
    echo -e "  ${YELLOW}⚠ Rote el token de GitHub manualmente en:${NC}"
    echo "    https://github.com/settings/tokens"
    echo "    Luego actualice DEVOPSHUB_GITHUB_TOKEN en .env o Key Vault"
else
    echo "  ✓ No hay token de GitHub configurado"
fi

# -----------------------------------------------
# Resumen
# -----------------------------------------------
echo -e "\n${GREEN}══════════════════════════════════════════════${NC}"
echo -e "${GREEN}Rotación completada exitosamente.${NC}"
echo ""
echo "Próximos pasos:"
echo "  1. Reinicie la aplicación para aplicar los nuevos secretos"
echo "  2. Verifique que todos los servicios funcionen correctamente"
echo "  3. Elimine los respaldos .env.bak.* después de confirmar"
echo "  4. Rote manualmente los tokens de terceros (GitHub, etc.)"
echo -e "${GREEN}══════════════════════════════════════════════${NC}"
