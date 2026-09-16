using Shapes;
using UnityEngine;

namespace Drawing
{
    public static class DrawEx
    {
        // Draws an ellipse ring: a unit circle (radius 1, lying in the local XY plane with
        // normal +Z) placed and shaped with Matrix4x4.TRS. The rotation points local +Z
        // along `normal` and local +Y along `axisY` (which must lie in the ring's plane),
        // leaving local +X along axisY × normal. Scaling by (sigmaX, sigmaY, 1) then turns
        // the unit circle into an ellipse centred at center, with semi-axis sigmaY along
        // axisY and semi-axis sigmaX along axisY × normal. The ring is drawn at zero/+Z so
        // the Draw.Ring overload multiplies the matrix by the identity and Draw.Matrix
        // does all the work.
        public static void DrawEllipseRing(Vector3 center, Vector3 normal, Vector3 axisY, float sigmaY, float sigmaX)
        {
            Draw.PushMatrix();
            Draw.Matrix = Matrix4x4.TRS(center, Quaternion.LookRotation(normal, axisY), new Vector3(sigmaX, sigmaY, 1f));
            Draw.Ring(Vector3.zero, Vector3.forward, 1f);
            Draw.PopMatrix();
        }
    }
}
