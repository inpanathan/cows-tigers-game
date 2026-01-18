#!/bin/bash
#
# Start the ML/RL Server for Aadu Puli Attam
# This script starts the FastAPI server that serves the trained RL model
#

set -e

# Configuration
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(dirname "${SCRIPT_DIR}")"
ML_DIR="${PROJECT_DIR}/ml"
MODEL_PATH="${ML_DIR}/models/best.pt"
PORT="${PORT:-5001}"
HOST="${HOST:-0.0.0.0}"
SIMULATIONS="${SIMULATIONS:-800}"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}========================================${NC}"
echo -e "${GREEN}  Aadu Puli Attam - ML Server Startup${NC}"
echo -e "${GREEN}========================================${NC}"
echo ""

# Check if model exists
if [ ! -f "$MODEL_PATH" ]; then
    echo -e "${RED}Error: Model file not found at ${MODEL_PATH}${NC}"
    echo ""
    echo "Available models:"
    ls -la "${ML_DIR}/models/" 2>/dev/null || echo "  No models directory found"
    exit 1
fi

echo -e "${YELLOW}Model:${NC} ${MODEL_PATH}"
echo -e "${YELLOW}Port:${NC} ${PORT}"
echo -e "${YELLOW}MCTS Simulations:${NC} ${SIMULATIONS}"
echo ""

# Change to ml directory
cd "${ML_DIR}"

# Check for Python environment
if command -v uv &> /dev/null; then
    echo -e "${GREEN}Using uv to run the server...${NC}"
    echo ""
    uv run python scripts/serve.py \
        --model "${MODEL_PATH}" \
        --port "${PORT}" \
        --host "${HOST}" \
        --simulations "${SIMULATIONS}"
elif [ -d ".venv" ]; then
    echo -e "${GREEN}Activating virtual environment...${NC}"
    source .venv/bin/activate
    python scripts/serve.py \
        --model "${MODEL_PATH}" \
        --port "${PORT}" \
        --host "${HOST}" \
        --simulations "${SIMULATIONS}"
elif [ -d "venv" ]; then
    echo -e "${GREEN}Activating virtual environment...${NC}"
    source venv/bin/activate
    python scripts/serve.py \
        --model "${MODEL_PATH}" \
        --port "${PORT}" \
        --host "${HOST}" \
        --simulations "${SIMULATIONS}"
else
    echo -e "${YELLOW}No virtual environment found. Using system Python...${NC}"
    echo -e "${YELLOW}Tip: Run 'cd ml && pip install -r requirements.txt' first${NC}"
    echo ""
    python3 scripts/serve.py \
        --model "${MODEL_PATH}" \
        --port "${PORT}" \
        --host "${HOST}" \
        --simulations "${SIMULATIONS}"
fi
