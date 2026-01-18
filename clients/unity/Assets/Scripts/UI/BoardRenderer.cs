using UnityEngine;
using System.Collections.Generic;

namespace AaduPuliAttam.UI
{
    /// <summary>
    /// Renders the game board and pieces
    /// </summary>
    public class BoardRenderer : MonoBehaviour
    {
        [SerializeField] private GameObject nodePrefab;
        [SerializeField] private GameObject tigerPiecePrefab;
        [SerializeField] private GameObject goatPiecePrefab;
        [SerializeField] private LineRenderer lineRendererPrefab;
        [SerializeField] private Color lineColor = Color.black;
        [SerializeField] private float lineWidth = 0.08f;  // Uniform thickness
        [SerializeField] private Color boardColor = new Color(0.8f, 0.8f, 0.8f); // Light grey

        private readonly Dictionary<int, GameObject> pieceObjects = new Dictionary<int, GameObject>();
        private readonly List<LineRenderer> lines = new List<LineRenderer>();

        private void Awake()
        {
            CreateBoardVisualization();
        }

        private void CreateBoardVisualization()
        {
            // Create light grey board background
            CreateBoardBackground();
            DrawBoardLines();
            DrawBoardNodes();
        }

        private void CreateBoardBackground()
        {
            // Create a subtle background panel behind the board (not at bottom)
            var backgroundObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
            backgroundObj.name = "BoardBackground";
            backgroundObj.transform.parent = transform;
            backgroundObj.transform.position = new Vector3(0f, 0.5f, 2f); // Behind board, centered
            backgroundObj.transform.localScale = new Vector3(10f, 7f, 1f); // Cover board area
            
            var renderer = backgroundObj.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0.9f, 0.9f, 0.9f, 0.3f); // Very light grey, semi-transparent
            }
        }

        private void DrawBoardNodes()
        {
            if (nodePrefab == null)
            {
                // Create default node visualization
                nodePrefab = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                nodePrefab.transform.localScale = Vector3.one * 0.15f;
                var renderer = nodePrefab.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = Color.black;
                }
            }

            for (int i = 0; i < Board.TotalPositions; i++)
            {
                var pos = new BoardPosition(i);
                var worldPos = BoardVisualizer.GetWorldPosition(pos);
                var node = Instantiate(nodePrefab, new Vector3(worldPos.x, worldPos.y, 0), Quaternion.identity, transform);
                node.name = $"Node_{i}";
                
                // Add position number label using 3D Text with natural colors
                var labelObj = new GameObject($"Label_{i}");
                labelObj.transform.parent = transform;
                labelObj.transform.position = new Vector3(worldPos.x + 0.25f, worldPos.y + 0.15f, -0.5f);
                
                var textMesh = labelObj.AddComponent<TextMesh>();
                textMesh.text = i.ToString();
                textMesh.fontSize = 30;
                textMesh.characterSize = 0.05f;
                
                // Cycle through shades of brown
                Color labelColor;
                int colorIndex = i % 3;
                switch (colorIndex)
                {
                    case 0: labelColor = new Color(0.4f, 0.3f, 0.2f); break;  // Dark Brown
                    case 1: labelColor = new Color(0.5f, 0.4f, 0.25f); break; // Medium Brown
                    case 2: labelColor = new Color(0.6f, 0.5f, 0.35f); break; // Light Brown
                    default: labelColor = new Color(0.4f, 0.3f, 0.2f); break;
                }
                textMesh.color = labelColor;
                textMesh.anchor = TextAnchor.MiddleCenter;
            }
        }

        private void DrawBoardLines()
        {
            var board = new Board();
            var processedPairs = new HashSet<(int, int)>();

            for (int i = 0; i < Board.TotalPositions; i++)
            {
                var pos = new BoardPosition(i);
                var adjacents = board.GetAdjacentPositions(pos);

                foreach (var adjacent in adjacents)
                {
                    var pair = i < adjacent.Index ? (i, adjacent.Index) : (adjacent.Index, i);
                    if (!processedPairs.Contains(pair))
                    {
                        processedPairs.Add(pair);
                        DrawLine(pos, adjacent);
                    }
                }
            }
        }

        private void DrawLine(BoardPosition from, BoardPosition to)
        {
            LineRenderer line;
            if (lineRendererPrefab != null)
            {
                line = Instantiate(lineRendererPrefab, transform);
            }
            else
            {
                var lineObj = new GameObject($"Line_{from.Index}_{to.Index}");
                lineObj.transform.parent = transform;
                line = lineObj.AddComponent<LineRenderer>();
                line.material = new Material(Shader.Find("Sprites/Default"));
            }

            line.startColor = lineColor;
            line.endColor = lineColor;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
            line.positionCount = 2;
            line.sortingOrder = -1;

            var fromPos = BoardVisualizer.GetWorldPosition(from);
            var toPos = BoardVisualizer.GetWorldPosition(to);
            line.SetPosition(0, new Vector3(fromPos.x, fromPos.y, 0.1f));
            line.SetPosition(1, new Vector3(toPos.x, toPos.y, 0.1f));

            lines.Add(line);
        }

        public void RenderGameState(GameState game)
        {
            ClearPieces();

            for (int i = 0; i < Board.TotalPositions; i++)
            {
                var pos = new BoardPosition(i);
                var piece = game.Board.GetPieceAt(pos);

                if (piece != PieceType.None)
                {
                    CreatePiece(pos, piece);
                }
            }
        }

        private void CreatePiece(BoardPosition pos, PieceType pieceType)
        {
            GameObject pieceObj;
            
            if (pieceType == PieceType.Tiger)
            {
                // Create TIGER: Orange/Red striped triangle pointing down (predator)
                if (tigerPiecePrefab != null)
                {
                    var worldPos = BoardVisualizer.GetWorldPosition(pos);
                    pieceObj = Instantiate(tigerPiecePrefab, new Vector3(worldPos.x, worldPos.y, -0.5f), Quaternion.identity, transform);
                }
                else
                {
                    pieceObj = CreateTigerShape(pos);
                }
            }
            else // Goat
            {
                // Create GOAT: White/cream circle (prey)
                if (goatPiecePrefab != null)
                {
                    var worldPos = BoardVisualizer.GetWorldPosition(pos);
                    pieceObj = Instantiate(goatPiecePrefab, new Vector3(worldPos.x, worldPos.y, -0.5f), Quaternion.identity, transform);
                }
                else
                {
                    pieceObj = CreateGoatShape(pos);
                }
            }

            pieceObj.name = $"{pieceType}_{pos.Index}";
            pieceObjects[pos.Index] = pieceObj;
        }

        private GameObject CreateTigerShape(BoardPosition pos)
        {
            // Create a chess knight-like piece for TIGER (predator/attacker)
            var worldPos = BoardVisualizer.GetWorldPosition(pos);
            
            var tigerObj = new GameObject("Tiger");
            tigerObj.transform.position = new Vector3(worldPos.x, worldPos.y, -0.5f);
            
            // Base - wider chess piece base
            var base1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            base1.transform.parent = tigerObj.transform;
            base1.transform.localPosition = new Vector3(0, -0.15f, 0);
            base1.transform.localScale = new Vector3(0.4f, 0.03f, 0.4f);
            var baseRenderer = base1.GetComponent<Renderer>();
            if (baseRenderer != null)
            {
                baseRenderer.material.color = new Color(0.4f, 0.2f, 0.0f); // Dark brown base
            }
            
            // Stem - chess piece column
            var stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.transform.parent = tigerObj.transform;
            stem.transform.localPosition = Vector3.zero;
            stem.transform.localScale = new Vector3(0.25f, 0.12f, 0.25f);
            var stemRenderer = stem.GetComponent<Renderer>();
            if (stemRenderer != null)
            {
                stemRenderer.material.color = new Color(0.9f, 0.5f, 0.1f); // Orange body
            }
            
            // Middle bulge - knight-like shape
            var bulge = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulge.transform.parent = tigerObj.transform;
            bulge.transform.localPosition = new Vector3(0, 0.08f, 0);
            bulge.transform.localScale = new Vector3(0.32f, 0.18f, 0.32f);
            var bulgeRenderer = bulge.GetComponent<Renderer>();
            if (bulgeRenderer != null)
            {
                bulgeRenderer.material.color = new Color(1.0f, 0.6f, 0.2f); // Bright orange
            }
            
            // Head - pointed top (predator) - using tapered cylinder
            var head = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            head.transform.parent = tigerObj.transform;
            head.transform.localPosition = new Vector3(0, 0.25f, 0);
            head.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f); // Smaller top for pointed look
            var headRenderer = head.GetComponent<Renderer>();
            if (headRenderer != null)
            {
                headRenderer.material.color = new Color(0.8f, 0.4f, 0.0f); // Dark orange head
            }
            
            // Add small sphere on top for pointed effect
            var tip = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tip.transform.parent = tigerObj.transform;
            tip.transform.localPosition = new Vector3(0, 0.35f, 0);
            tip.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);
            var tipRenderer = tip.GetComponent<Renderer>();
            if (tipRenderer != null)
            {
                tipRenderer.material.color = new Color(0.7f, 0.3f, 0.0f); // Dark tip
            }
            
            // Tiger stripes (small black marks)
            for (int i = 0; i < 3; i++)
            {
                var stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stripe.transform.parent = tigerObj.transform;
                float angle = i * 120f;
                float rad = angle * Mathf.Deg2Rad;
                stripe.transform.localPosition = new Vector3(Mathf.Cos(rad) * 0.13f, 0.08f, Mathf.Sin(rad) * 0.13f);
                stripe.transform.localScale = new Vector3(0.04f, 0.12f, 0.02f);
                stripe.transform.rotation = Quaternion.Euler(0, angle, 0);
                var stripeRenderer = stripe.GetComponent<Renderer>();
                if (stripeRenderer != null)
                {
                    stripeRenderer.material.color = new Color(0.2f, 0.1f, 0.0f); // Black stripes
                }
            }
            
            return tigerObj;
        }

        private GameObject CreateGoatShape(BoardPosition pos)
        {
            // Create a chess pawn-like piece for GOAT (defender/simple)
            var worldPos = BoardVisualizer.GetWorldPosition(pos);
            
            var goatObj = new GameObject("Goat");
            goatObj.transform.position = new Vector3(worldPos.x, worldPos.y, -0.5f);
            
            // Base - chess piece base
            var base1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            base1.transform.parent = goatObj.transform;
            base1.transform.localPosition = new Vector3(0, -0.15f, 0);
            base1.transform.localScale = new Vector3(0.35f, 0.03f, 0.35f);
            var baseRenderer = base1.GetComponent<Renderer>();
            if (baseRenderer != null)
            {
                baseRenderer.material.color = new Color(0.35f, 0.25f, 0.15f); // Dark brown base
            }
            
            // Stem - pawn column
            var stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.transform.parent = goatObj.transform;
            stem.transform.localPosition = Vector3.zero;
            stem.transform.localScale = new Vector3(0.2f, 0.15f, 0.2f);
            var stemRenderer = stem.GetComponent<Renderer>();
            if (stemRenderer != null)
            {
                stemRenderer.material.color = new Color(0.55f, 0.4f, 0.25f); // Medium brown body
            }
            
            // Top sphere - pawn head
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.parent = goatObj.transform;
            head.transform.localPosition = new Vector3(0, 0.18f, 0);
            head.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            var headRenderer = head.GetComponent<Renderer>();
            if (headRenderer != null)
            {
                headRenderer.material.color = new Color(0.65f, 0.5f, 0.35f); // Light brown head
            }
            
            // Small horns (goat features) - using small cubes/cylinders angled outward
            var horn1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            horn1.transform.parent = goatObj.transform;
            horn1.transform.localPosition = new Vector3(-0.08f, 0.28f, 0);
            horn1.transform.localScale = new Vector3(0.04f, 0.08f, 0.04f);
            horn1.transform.rotation = Quaternion.Euler(0, 0, -25); // Angle outward
            var h1Renderer = horn1.GetComponent<Renderer>();
            if (h1Renderer != null)
            {
                h1Renderer.material.color = new Color(0.45f, 0.35f, 0.2f); // Dark brown horn
            }
            
            var horn2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            horn2.transform.parent = goatObj.transform;
            horn2.transform.localPosition = new Vector3(0.08f, 0.28f, 0);
            horn2.transform.localScale = new Vector3(0.04f, 0.08f, 0.04f);
            horn2.transform.rotation = Quaternion.Euler(0, 0, 25); // Angle outward
            var h2Renderer = horn2.GetComponent<Renderer>();
            if (h2Renderer != null)
            {
                h2Renderer.material.color = new Color(0.45f, 0.35f, 0.2f); // Dark brown horn
            }
            
            return goatObj;
        }

        private void ClearPieces()
        {
            foreach (var piece in pieceObjects.Values)
            {
                if (piece != null)
                {
                    Destroy(piece);
                }
            }
            pieceObjects.Clear();
        }

        public void HighlightPosition(BoardPosition pos, bool highlight)
        {
            if (pieceObjects.TryGetValue(pos.Index, out GameObject piece))
            {
                // Highlight all renderers in the piece (including child objects)
                var renderers = piece.GetComponentsInChildren<Renderer>();
                foreach (var renderer in renderers)
                {
                    if (highlight)
                    {
                        // Brighten/highlight with yellow tint
                        Color highlightColor = renderer.material.color;
                        highlightColor = Color.Lerp(highlightColor, Color.yellow, 0.5f);
                        renderer.material.color = highlightColor;
                    }
                    else
                    {
                        // Reset to original colors based on piece type
                        if (piece.name.StartsWith("Tiger"))
                        {
                            // Reset tiger colors (this is approximate - ideally we'd store originals)
                            if (renderer.transform.parent == piece.transform) // Main body
                            {
                                renderer.material.color = new Color(1.0f, 0.5f, 0.0f); // Orange
                            }
                        }
                        else // Goat - reset to brown colors
                        {
                            // Reset goat colors to brown shades
                            string objName = renderer.gameObject.name;
                            if (objName.Contains("Cylinder") && renderer.transform.localPosition.y < -0.1f)
                            {
                                renderer.material.color = new Color(0.35f, 0.25f, 0.15f); // Dark brown base
                            }
                            else if (objName.Contains("Cylinder") && renderer.transform.localPosition.y > 0.2f)
                            {
                                renderer.material.color = new Color(0.45f, 0.35f, 0.2f); // Dark brown horn
                            }
                            else if (objName.Contains("Cylinder"))
                            {
                                renderer.material.color = new Color(0.55f, 0.4f, 0.25f); // Medium brown stem
                            }
                            else if (objName.Contains("Sphere"))
                            {
                                renderer.material.color = new Color(0.65f, 0.5f, 0.35f); // Light brown head
                            }
                        }
                    }
                }
            }
        }

        public void ShowLegalMoves(List<BoardPosition> positions)
        {
            // Visual feedback for legal move destinations
            foreach (var pos in positions)
            {
                var worldPos = BoardVisualizer.GetWorldPosition(pos);
                var indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                indicator.transform.position = new Vector3(worldPos.x, worldPos.y, -0.3f);
                indicator.transform.localScale = Vector3.one * 0.3f;
                var renderer = indicator.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = new Color(0, 1, 0, 0.5f);
                }
                indicator.name = "LegalMoveIndicator";
                
                Destroy(indicator, 0.1f); // Quick visual feedback
            }
        }

        public void ClearLegalMoveIndicators()
        {
            foreach (var obj in GameObject.FindGameObjectsWithTag("LegalMoveIndicator"))
            {
                Destroy(obj);
            }
        }
    }
}

