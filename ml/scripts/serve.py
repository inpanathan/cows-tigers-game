#!/usr/bin/env python3
"""Server script for serving the RL model via HTTP API."""

import argparse
import os
import sys

# Add project root to path
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def main():
    parser = argparse.ArgumentParser(description="Serve Aadu Puli Attam RL model via HTTP")

    parser.add_argument(
        "--model",
        type=str,
        required=True,
        help="Path to trained model (.pt file)"
    )
    parser.add_argument(
        "--port",
        type=int,
        default=5001,
        help="Port to run server on"
    )
    parser.add_argument(
        "--host",
        type=str,
        default="0.0.0.0",
        help="Host to bind to"
    )
    parser.add_argument(
        "--simulations",
        type=int,
        default=800,
        help="MCTS simulations per move"
    )
    parser.add_argument(
        "--reload",
        action="store_true",
        help="Enable auto-reload for development"
    )

    args = parser.parse_args()

    # Verify model file exists
    if not os.path.exists(args.model):
        print(f"Error: Model file not found: {args.model}")
        sys.exit(1)

    # Import and configure the API
    from src.server.api import app, load_model

    # Load the model
    print(f"Loading model from {args.model}...")
    load_model(args.model, num_simulations=args.simulations)
    print(f"Model loaded successfully!")

    # Start the server
    import uvicorn

    print(f"\nStarting server on http://{args.host}:{args.port}")
    print(f"API docs available at http://{args.host}:{args.port}/docs")
    print("\nEndpoints:")
    print(f"  POST /predict      - Get best move using MCTS")
    print(f"  POST /predict/fast - Get move using neural network only")
    print(f"  GET  /health       - Health check")
    print(f"  GET  /model/info   - Model information")
    print("\nPress Ctrl+C to stop the server")

    uvicorn.run(
        "src.server.api:app",
        host=args.host,
        port=args.port,
        reload=args.reload,
        log_level="info"
    )


if __name__ == "__main__":
    main()
