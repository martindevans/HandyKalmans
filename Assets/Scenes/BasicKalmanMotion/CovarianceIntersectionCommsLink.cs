using Shapes;
    using UnityEngine;

    namespace Scenes.BasicKalmanMotion
    {
        public class CovarianceIntersectionCommsLink
            : ImmediateModeShapeDrawer
        {
            public SensorPlatform Source;
            public SensorPlatform Destination;

            [Header("Visualisation")] public Color Color = Color.yellow;

            private void LateUpdate()
            {
                if (!Source || !Destination)
                    return;

                Destination.CovarianceIntersection(Source.State, Source.Covariance);
            }

            public override void DrawShapes(Camera cam)
            {
                using (Draw.Command(cam))
                {
                    Draw.LineGeometry = LineGeometry.Volumetric3D;
                    Draw.ThicknessSpace = ThicknessSpace.Pixels;
                    Draw.Thickness = 3;
                    Draw.ScaleMode = Shapes.ScaleMode.Coordinate;
                    Draw.Color = Color;

                    if (Source)
                        DrawArrow(Source.transform.position, transform.position);
                    if (Destination)
                        DrawArrow(transform.position, Destination.transform.position);

                    Draw.RadiusSpace = ThicknessSpace.Noots;
                    Draw.Sphere(transform.position, 1);
                }
            }

            private static void DrawArrow(Vector3 start, Vector3 end)
            {
                var toEnd = end - start;
                var length = toEnd.magnitude;
                if (length < 0.001f)
                    return;

                var dir = toEnd / length;

                const float inset = 0.5f; // gap at each end so the shaft doesn't poke through
                const float tipLength = 1.5f; // length of the cone tip
                const float tipRadius = 0.5f; // radius of the cone tip

                // Inset both ends slightly. The shaft runs from just after the source to the
                // base of the cone, whose tip lands just before the destination.
                var shaftStart = start + dir * inset;
                var coneBase = end - dir * (inset + tipLength);

                Draw.Line(shaftStart, coneBase);
                Draw.Cone(coneBase, dir, tipRadius, tipLength);
            }
        }
    }
