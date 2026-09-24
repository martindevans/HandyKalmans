using System;
using Drawing;
using Shapes;
using Unity.Mathematics;
using UnityEngine;

namespace Scenes.BasicKalmanMotion
{
    public class TrailController
        : ImmediateModeShapeDrawer
    {
        private bool _oracle;
        private readonly PolylinePath _path = new PolylinePath();

        public void SetTrailType(bool oracle)
        {
            _oracle = oracle;
        }

        private void Update()
        {
            _path.AddPoint(transform.position, _oracle ? Color.green : Color.red);

            while (_path.Count > 4096)
                _path.RemovePointAt(0);
        }

        public override void DrawShapes(Camera cam)
        {
            using (Draw.Command(cam))
            {
                Draw.Polyline(_path);
            }
        }
    }
}
