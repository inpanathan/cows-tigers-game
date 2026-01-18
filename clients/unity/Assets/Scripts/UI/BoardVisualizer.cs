using UnityEngine;

namespace AaduPuliAttam.UI
{
    /// <summary>
    /// Traditional Aadu Puli Attam board - positions calculated for straight diagonal lines
    /// 4 horizontal lines + 6 slanted straight lines
    /// </summary>
    public static class BoardVisualizer
    {
        // TRUE GOPURAM SHAPE - ALL diagonal lines PERFECTLY STRAIGHT using linear interpolation
        // Each set of points calculated to be exactly collinear from apex to bottom
        
        public static readonly Vector3[] PositionCoordinates = new Vector3[]
        {
            // Row 0 - Apex (position 0) - High point of gopuram
            new Vector3(0f, 3.5f, 0f),                // 0: Apex
            
            // Row 1 (positions 1-6) - Y = 1.7 (ΔY from apex = -1.8)
            // Inner points (2-5) calculated for collinearity from apex using t = 1.8/5.5 = 0.3273
            // Edge points: Both left and right moved to create symmetric spacing (0.758 units from inner lines)
            new Vector3(-1.55f, 1.7f, 0f),            // 1: Left edge, distance 0.758 from line 2
            new Vector3(-0.792f, 1.7f, 0f),           // 2: On line 0-19: X = -2.42 * (1.8/5.5) = -0.792
            new Vector3(-0.265f, 1.7f, 0f),           // 3: On line 0-20: X = -0.81 * (1.8/5.5) = -0.265
            new Vector3(0.265f, 1.7f, 0f),            // 4: On line 0-21: X = 0.81 * (1.8/5.5) = 0.265
            new Vector3(0.792f, 1.7f, 0f),            // 5: On line 0-22: X = 2.42 * (1.8/5.5) = 0.792
            new Vector3(1.55f, 1.7f, 0f),             // 6: Right edge, distance 0.758 from line 5 (was 1.27)
            
            // Row 2 (positions 7-12) - Y = 0.6 (ΔY from apex = -2.9)
            // Inner points (8-11) calculated for collinearity from apex using t = 2.9/5.5 = 0.5273
            // Edge points: Both recalculated to maintain parallelism with slope -0.44
            new Vector3(-2.034f, 0.6f, 0f),           // 7: Left edge, parallel to line 2 (X = -1.55 - 0.484)
            new Vector3(-1.276f, 0.6f, 0f),           // 8: On line 0-19: X = -2.42 * (2.9/5.5) = -1.276
            new Vector3(-0.427f, 0.6f, 0f),           // 9: On line 0-20: X = -0.81 * (2.9/5.5) = -0.427
            new Vector3(0.427f, 0.6f, 0f),            // 10: On line 0-21: X = 0.81 * (2.9/5.5) = 0.427
            new Vector3(1.276f, 0.6f, 0f),            // 11: On line 0-22: X = 2.42 * (2.9/5.5) = 1.276
            new Vector3(2.034f, 0.6f, 0f),            // 12: Right edge, parallel to line 5 (X = 1.55 + 0.484, was 1.754)
            
            // Row 3 (positions 13-18) - Y = -0.6 (ΔY from apex = -4.1)
            // Inner points (14-17) calculated for collinearity from apex using t = 4.1/5.5 = 0.7455
            // Edge points: Both recalculated to maintain parallelism with slope -0.44
            new Vector3(-2.562f, -0.6f, 0f),          // 13: Left edge, parallel to line 2 (X = -2.034 - 0.528)
            new Vector3(-1.804f, -0.6f, 0f),          // 14: On line 0-19: X = -2.42 * (4.1/5.5) = -1.804
            new Vector3(-0.604f, -0.6f, 0f),          // 15: On line 0-20: X = -0.81 * (4.1/5.5) = -0.604
            new Vector3(0.604f, -0.6f, 0f),           // 16: On line 0-21: X = 0.81 * (4.1/5.5) = 0.604
            new Vector3(1.804f, -0.6f, 0f),           // 17: On line 0-22: X = 2.42 * (4.1/5.5) = 1.804
            new Vector3(2.562f, -0.6f, 0f),           // 18: Right edge, parallel to line 5 (X = 2.034 + 0.528, was 2.282)
            
            // Row 4 (positions 19-22) - Y = -2.0 (UNCHANGED, ΔY from apex = -5.5)
            // t = 5.5/5.5 = 1.0 (endpoints)
            new Vector3(-2.42f, -2.0f, 0f),           // 19: End of line 0-19
            new Vector3(-0.81f, -2.0f, 0f),           // 20: End of line 0-20
            new Vector3(0.81f, -2.0f, 0f),            // 21: End of line 0-21
            new Vector3(2.42f, -2.0f, 0f)             // 22: End of line 0-22
        };

        public static Vector3 GetWorldPosition(BoardPosition position)
        {
            if (position.Index < 0 || position.Index >= PositionCoordinates.Length)
            {
                Debug.LogError($"Invalid board position: {position.Index}");
                return Vector3.zero;
            }
            return PositionCoordinates[position.Index];
        }

        public static BoardPosition? GetClosestPosition(Vector3 worldPoint, float maxDistance = 0.5f)
        {
            int closestIndex = -1;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < PositionCoordinates.Length; i++)
            {
                float distance = Vector3.Distance(worldPoint, PositionCoordinates[i]);
                if (distance < closestDistance && distance <= maxDistance)
                {
                    closestDistance = distance;
                    closestIndex = i;
                }
            }

            if (closestIndex >= 0)
            {
                return new BoardPosition(closestIndex);
            }
            return null;
        }
    }
}
