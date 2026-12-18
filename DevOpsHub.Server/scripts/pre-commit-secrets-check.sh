#!/bin/bash
# =============================================================================
# DevOpsHub — Hook pre-commit para detección de secretos
# =============================================================================
# Instalar: cp scripts/pre-commit-secrets-check.sh .git/hooks/pre-commit
# =============================================================================

set -euo pipefail

RED='\033[0;31m'
GREEN='\033[0;32m'
NC='\033[0m'

echo "🔍 Verificando secretos en archivos staged..."

# Patrones que indican secretos expuestos
PATTERNS=(
    'password\s*[:=]\s*["\x27][^"\x27]+'
    'secret\s*[:=]\s*["\x27][^"\x27]+'
    'api[_-]?key\s*[:=]\s*["\x27][^"\x27]+'
    'token\s*[:=]\s*["\x27][^"\x27]+'
    'connection[_-]?string\s*[:=]\s*["\x27][^"\x27]+'
    'AKIA[0-9A-Z]{16}'          # AWS Access Key
    'ghp_[a-zA-Z0-9]{36}'       # GitHub Personal Token
    'sk-[a-zA-Z0-9]{48}'        # OpenAI API Key
)

# Archivos que nunca deben subirse
FORBIDDEN_FILES=(
    '.env'
    '.env.local'
    '.env.production'
    'secrets.json'
    '*.pem'
    '*.key'
    '*.pfx'
)

FOUND_SECRETS=false

# Verificar archivos prohibidos
for pattern in "${FORBIDDEN_FILES[@]}"; do
    files=$(git diff --cached --name-only | grep -E "^.*${pattern}$" || true)
    if [[ -n "$files" ]]; then
        echo -e "${RED}✗ Archivo prohibido detectado: ${files}${NC}"
        FOUND_SECRETS=true
    fi
done

# Verificar patrones de secretos en el diff
for pattern in "${PATTERNS[@]}"; do
    matches=$(git diff --cached -U0 | grep -iE "^\+.*${pattern}" || true)
    if [[ -n "$matches" ]]; then
        echo -e "${RED}✗ Posible secreto detectado:${NC}"
        echo "$matches" | head -3
        FOUND_SECRETS=true
    fi
done

if [[ "$FOUND_SECRETS" == true ]]; then
    echo ""
    echo -e "${RED}╔══════════════════════════════════════════════════════╗${NC}"
    echo -e "${RED}║  COMMIT BLOQUEADO: Secretos detectados               ║${NC}"
    echo -e "${RED}║  Mueva los secretos a variables de entorno (.env)    ║${NC}"
    echo -e "${RED}║  o use: git commit --no-verify (bajo su riesgo)     ║${NC}"
    echo -e "${RED}╚══════════════════════════════════════════════════════╝${NC}"
    exit 1
fi

echo -e "${GREEN}✓ No se detectaron secretos. Commit permitido.${NC}"
exit 0
