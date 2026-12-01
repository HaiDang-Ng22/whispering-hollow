using UnityEngine;

namespace BenVang.World
{
    public sealed class WaterSurface : MonoBehaviour
    {
        private Mesh mesh;
        private Vector3[] baseVertices;
        private Vector3[] vertices;

        private void Start()
        {
            var mf = GetComponent<MeshFilter>();
            if (mf == null) return;
            mesh = mf.mesh;
            baseVertices = mesh.vertices;
            vertices = new Vector3[baseVertices.Length];
        }

        private void Update()
        {
            if (mesh == null || baseVertices == null) return;
            float t = Time.time;
            for (int i = 0; i < vertices.Length; i++)
            {
                var p = baseVertices[i];
                p.y = baseVertices[i].y
                    + Mathf.Sin(baseVertices[i].x * 1.4f + t * 1.15f) * 0.024f
                    + Mathf.Sin(baseVertices[i].z * 0.75f - t * 0.72f) * 0.018f
                    + Mathf.Sin((baseVertices[i].x + baseVertices[i].z) * 0.42f + t * 0.55f) * 0.014f;
                vertices[i] = p;
            }
            mesh.vertices = vertices;
            mesh.RecalculateNormals();
        }
    }

    public sealed class CloudDrift : MonoBehaviour
    {
        private Vector3 startPos;

        private void Start()
        {
            startPos = transform.position;
        }

        private void Update()
        {
            transform.position = startPos + new Vector3(
                Mathf.Sin(Time.time * 0.018f) * 2.2f,
                Mathf.Sin(Time.time * 0.025f) * 0.14f,
                0f);
        }
    }
}
