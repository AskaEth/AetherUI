// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Small triangle/quad accumulator shared by the data and content components that draw
    /// chart geometry, placeholder icons and folded-prism covers with generateVisualContent.
    /// </summary>
    internal sealed class AetherMeshAccumulator
    {
        private readonly List<Vertex> _vertices = new List<Vertex>();
        private readonly List<ushort> _indices = new List<ushort>();

        public bool IsEmpty
        {
            get { return _vertices.Count == 0 || _indices.Count == 0; }
        }

        public int VertexCount
        {
            get { return _vertices.Count; }
        }

        public int IndexCount
        {
            get { return _indices.Count; }
        }

        private static Vertex MakeVertex(Vector2 position, Color color)
        {
            Vertex vertex = new Vertex();
            vertex.position = new Vector3(position.x, position.y, Vertex.nearZ);
            vertex.tint = AetherColor.ToColor32(color);
            vertex.uv = Vector2.zero;
            return vertex;
        }

        public void AddTriangle(Vector2 p0, Color c0, Vector2 p1, Color c1, Vector2 p2, Color c2)
        {
            if (_vertices.Count + 3 > 65535)
            {
                return;
            }
            int b = _vertices.Count;
            _vertices.Add(MakeVertex(p0, c0));
            _vertices.Add(MakeVertex(p1, c1));
            _vertices.Add(MakeVertex(p2, c2));
            _indices.Add((ushort)b);
            _indices.Add((ushort)(b + 1));
            _indices.Add((ushort)(b + 2));
        }

        public void AddQuad(Vector2 p0, Color c0, Vector2 p1, Color c1, Vector2 p2, Color c2, Vector2 p3, Color c3)
        {
            if (_vertices.Count + 4 > 65535)
            {
                return;
            }
            int b = _vertices.Count;
            _vertices.Add(MakeVertex(p0, c0));
            _vertices.Add(MakeVertex(p1, c1));
            _vertices.Add(MakeVertex(p2, c2));
            _vertices.Add(MakeVertex(p3, c3));
            _indices.Add((ushort)b);
            _indices.Add((ushort)(b + 1));
            _indices.Add((ushort)(b + 2));
            _indices.Add((ushort)(b + 2));
            _indices.Add((ushort)(b + 3));
            _indices.Add((ushort)b);
        }

        public void AddRect(Rect rect, Color color)
        {
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }
            Vector2 tl = new Vector2(rect.x, rect.y);
            Vector2 tr = new Vector2(rect.x + rect.width, rect.y);
            Vector2 br = new Vector2(rect.x + rect.width, rect.y + rect.height);
            Vector2 bl = new Vector2(rect.x, rect.y + rect.height);
            AddQuad(tl, color, tr, color, br, color, bl, color);
        }

        public void AddLine(Vector2 a, Vector2 b, float width, Color color)
        {
            Vector2 delta = b - a;
            float length = delta.magnitude;
            if (length < 1e-5f || width <= 0f || color.a <= 0f)
            {
                return;
            }
            Vector2 normal = new Vector2(-delta.y, delta.x) / length * (width * 0.5f);
            AddQuad(a - normal, color, a + normal, color, b + normal, color, b - normal, color);
        }

        public void AddPolyline(IList<Vector2> points, float width, Color color)
        {
            if (points == null || points.Count < 2)
            {
                return;
            }
            for (int i = 0; i < points.Count - 1; i++)
            {
                AddLine(points[i], points[i + 1], width, color);
            }
        }

        public AetherMeshData ToMesh()
        {
            AetherMeshData data = new AetherMeshData();
            data.Vertices = _vertices.ToArray();
            data.Indices = _indices.ToArray();
            return data;
        }
    }
}
