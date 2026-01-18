#!/bin/bash
#
# Train the AlphaZero RL Model for Aadu Puli Attam
# This script runs self-play training to improve the model
#

set -e

# Configuration
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(dirname "${SCRIPT_DIR}")"
ML_DIR="${PROJECT_DIR}/ml"
BEST_MODEL="${ML_DIR}/models/best.pt"

# Training parameters (can be overridden via environment variables)
ITERATIONS="${ITERATIONS:-1000}"
GAMES="${GAMES:-100}"
SIMULATIONS="${SIMULATIONS:-800}"
WORKERS="${WORKERS:-4}"
DEVICE="${DEVICE:-}"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

print_usage() {
    echo -e "${CYAN}========================================${NC}"
    echo -e "${CYAN}  Aadu Puli Attam - Model Training${NC}"
    echo -e "${CYAN}========================================${NC}"
    echo ""
    echo "Usage: $0 [OPTIONS]"
    echo ""
    echo "Options:"
    echo "  --quick         Quick training (10 iterations, 25 games, 100 sims)"
    echo "  --medium        Medium training (25 iterations, 50 games, 400 sims)"
    echo "  --full          Full training (100 iterations, 100 games, 800 sims)"
    echo "  --resume        Resume from best model checkpoint"
    echo "  --fresh         Start training from scratch (new model)"
    echo "  --help          Show this help message"
    echo ""
    echo "Environment variables:"
    echo "  ITERATIONS=N    Number of training iterations (default: 50)"
    echo "  GAMES=N         Self-play games per iteration (default: 100)"
    echo "  SIMULATIONS=N   MCTS simulations per move (default: 800)"
    echo "  WORKERS=N       Parallel workers for self-play (default: 4)"
    echo "  DEVICE=X        Training device: cpu, cuda, mps (default: auto)"
    echo ""
    echo "Examples:"
    echo "  $0 --quick                    # Fast test run"
    echo "  $0 --medium --resume          # Medium training, continue from best"
    echo "  $0 --full                     # Full training session"
    echo "  ITERATIONS=200 GAMES=150 $0   # Custom parameters"
    echo ""
}

# Parse arguments
RESUME_FLAG=""
PRESET=""

while [[ $# -gt 0 ]]; do
    case $1 in
        --quick)
            PRESET="quick"
            ITERATIONS=10
            GAMES=25
            SIMULATIONS=100
            shift
            ;;
        --medium)
            PRESET="medium"
            ITERATIONS=25
            GAMES=50
            SIMULATIONS=400
            shift
            ;;
        --full)
            PRESET="full"
            ITERATIONS=1000
            GAMES=100
            SIMULATIONS=800
            shift
            ;;
        --resume)
            if [ -f "$BEST_MODEL" ]; then
                RESUME_FLAG="--resume ${BEST_MODEL}"
                echo -e "${GREEN}Will resume from: ${BEST_MODEL}${NC}"
            else
                echo -e "${YELLOW}Warning: No best model found at ${BEST_MODEL}${NC}"
                echo -e "${YELLOW}Starting fresh training instead${NC}"
            fi
            shift
            ;;
        --fresh)
            RESUME_FLAG=""
            echo -e "${YELLOW}Starting fresh training (not resuming from checkpoint)${NC}"
            shift
            ;;
        --help|-h)
            print_usage
            exit 0
            ;;
        *)
            echo -e "${RED}Unknown option: $1${NC}"
            print_usage
            exit 1
            ;;
    esac
done

# Display configuration
echo -e "${GREEN}========================================${NC}"
echo -e "${GREEN}  Aadu Puli Attam - Model Training${NC}"
echo -e "${GREEN}========================================${NC}"
echo ""
if [ -n "$PRESET" ]; then
    echo -e "${CYAN}Preset:${NC} ${PRESET}"
fi
echo -e "${YELLOW}Training Configuration:${NC}"
echo -e "  Iterations:    ${ITERATIONS}"
echo -e "  Games/iter:    ${GAMES}"
echo -e "  MCTS sims:     ${SIMULATIONS}"
echo -e "  Workers:       ${WORKERS}"
if [ -n "$DEVICE" ]; then
    echo -e "  Device:        ${DEVICE}"
else
    echo -e "  Device:        auto-detect"
fi
if [ -n "$RESUME_FLAG" ]; then
    echo -e "  Resume from:   ${BEST_MODEL}"
else
    echo -e "  Starting:      fresh"
fi
echo ""

# Estimate training scope
TOTAL_GAMES=$((ITERATIONS * GAMES))
echo -e "${CYAN}Total self-play games: ${TOTAL_GAMES}${NC}"
echo ""

# Confirm before starting
read -p "Start training? (y/n) " -n 1 -r
echo
if [[ ! $REPLY =~ ^[Yy]$ ]]; then
    echo "Training cancelled."
    exit 0
fi

echo ""
echo -e "${GREEN}Starting training...${NC}"
echo ""

# Change to ml directory
cd "${ML_DIR}"

# Build device flag
DEVICE_FLAG=""
if [ -n "$DEVICE" ]; then
    DEVICE_FLAG="--device ${DEVICE}"
fi

# Run training
if command -v uv &> /dev/null; then
    uv run python scripts/train.py \
        --iterations "${ITERATIONS}" \
        --games "${GAMES}" \
        --simulations "${SIMULATIONS}" \
        --workers "${WORKERS}" \
        ${DEVICE_FLAG} \
        ${RESUME_FLAG}
elif [ -d ".venv" ]; then
    source .venv/bin/activate
    python scripts/train.py \
        --iterations "${ITERATIONS}" \
        --games "${GAMES}" \
        --simulations "${SIMULATIONS}" \
        --workers "${WORKERS}" \
        ${DEVICE_FLAG} \
        ${RESUME_FLAG}
else
    python3 scripts/train.py \
        --iterations "${ITERATIONS}" \
        --games "${GAMES}" \
        --simulations "${SIMULATIONS}" \
        --workers "${WORKERS}" \
        ${DEVICE_FLAG} \
        ${RESUME_FLAG}
fi

echo ""
echo -e "${GREEN}========================================${NC}"
echo -e "${GREEN}  Training Complete!${NC}"
echo -e "${GREEN}========================================${NC}"
echo ""
echo -e "Models saved to: ${ML_DIR}/models/"
echo -e "  - best.pt    : Best performing model"
echo -e "  - final.pt   : Final model after training"
echo ""
echo -e "To use the new model, restart the ML server:"
echo -e "  ${CYAN}./scripts/start-ml-server.sh${NC}"
echo ""
