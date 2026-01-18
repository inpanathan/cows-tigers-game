using UnityEngine;

namespace AaduPuliAttam.AI
{
    /// <summary>
    /// AI implementation using Unity ML-Agents with ONNX model.
    ///
    /// Requires:
    /// - Unity ML-Agents package (com.unity.ml-agents)
    /// - Exported ONNX model from Python training
    ///
    /// To enable:
    /// 1. Install ML-Agents: Window > Package Manager > ML Agents
    /// 2. Export model: python ml/scripts/export_onnx.py --model models/best.pt
    /// 3. Import .onnx file into Unity Assets
    /// 4. Set model path in AIFactory.SetMLAgentsModelPath()
    /// </summary>
    public class MLAgentsAI : IAIPlayer
    {
        private readonly string modelPath;
        private bool isReady = false;

        // Uncomment when ML-Agents is installed:
        // private NNModel model;
        // private IWorker worker;

        public MLAgentsAI(string onnxModelPath)
        {
            modelPath = onnxModelPath;
            Initialize();
        }

        public Move GetBestMove(GameState state)
        {
            // TODO: Implement when ML-Agents is available
            //
            // Steps:
            // 1. Convert GameState to tensor input
            // 2. Run inference with Barracuda
            // 3. Get policy output and select best action
            // 4. Convert action index to Move
            //
            // Example (pseudo-code):
            // var input = StateToTensor(state);
            // var output = worker.Execute(input).PeekOutput();
            // var actionIndex = GetBestAction(output, state.GetValidActionMask());
            // return ActionToMove(actionIndex, state);

            Debug.LogWarning("MLAgentsAI not implemented, returning first legal move");
            var moves = state.GetLegalMoves();
            return moves.Count > 0 ? moves[0] : Move.Regular(new BoardPosition(0), new BoardPosition(0));
        }

        public bool IsReady => isReady;

        public string Name => "ML-Agents (ONNX)";

        public void Initialize()
        {
            // TODO: Load ONNX model using Barracuda
            //
            // Example:
            // model = Resources.Load<NNModel>(modelPath);
            // if (model != null)
            // {
            //     var runtimeModel = ModelLoader.Load(model);
            //     worker = WorkerFactory.CreateWorker(WorkerFactory.Type.ComputePrecompiled, runtimeModel);
            //     isReady = true;
            // }

            if (string.IsNullOrEmpty(modelPath))
            {
                Debug.LogWarning("MLAgentsAI: No model path specified");
                isReady = false;
                return;
            }

            Debug.Log($"MLAgentsAI: Model path set to {modelPath}");
            Debug.LogWarning("MLAgentsAI: ONNX inference not yet implemented. Install ML-Agents package and uncomment code.");
            isReady = false;
        }

        public void Shutdown()
        {
            // TODO: Dispose worker
            // worker?.Dispose();
        }

        #region Tensor Conversion (for future implementation)

        /// <summary>
        /// Convert game state to tensor input for the neural network.
        /// </summary>
        private float[] StateToTensor(GameState state)
        {
            // 7 channels x 23 positions = 161 values
            float[] tensor = new float[7 * 23];

            for (int i = 0; i < Board.TotalPositions; i++)
            {
                var pos = new BoardPosition(i);
                var piece = state.Board.GetPieceAt(pos);

                // Channel 0: Tiger positions
                tensor[0 * 23 + i] = piece == PieceType.Tiger ? 1f : 0f;

                // Channel 1: Goat positions
                tensor[1 * 23 + i] = piece == PieceType.Goat ? 1f : 0f;

                // Channel 2: Empty positions
                tensor[2 * 23 + i] = piece == PieceType.None ? 1f : 0f;

                // Channel 3: Current player
                tensor[3 * 23 + i] = state.CurrentPlayer == Player.Tiger ? 1f : 0f;

                // Channel 4: Game phase
                tensor[4 * 23 + i] = state.Phase == GamePhase.PlacingGoats ? 1f : 0f;

                // Channel 5: Tigers placed (normalized)
                tensor[5 * 23 + i] = state.TigersPlaced / 3f;

                // Channel 6: Goats captured (normalized)
                tensor[6 * 23 + i] = state.GoatsCaptured / 5f;
            }

            return tensor;
        }

        /// <summary>
        /// Convert action index to Move.
        /// </summary>
        private Move ActionToMove(int actionIndex, GameState state)
        {
            // Action space:
            // 0-22: Placement moves
            // 23-551: Movement/capture moves (from * 23 + to + 23)

            if (actionIndex < 23)
            {
                return Move.Placement(new BoardPosition(actionIndex));
            }
            else
            {
                int adjusted = actionIndex - 23;
                int fromPos = adjusted / 23;
                int toPos = adjusted % 23;

                // Check if it's a capture
                var from = new BoardPosition(fromPos);
                var to = new BoardPosition(toPos);
                var middle = state.Board.GetMiddlePosition(from, to);

                if (middle.HasValue && state.Board.GetPieceAt(middle.Value) == PieceType.Goat)
                {
                    return Move.Capture(from, to);
                }
                else
                {
                    return Move.Regular(from, to);
                }
            }
        }

        #endregion
    }
}
