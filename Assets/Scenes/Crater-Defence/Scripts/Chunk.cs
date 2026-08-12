using UnityEditor.SceneManagement;
using UnityEngine;

namespace CraterDefence
{
    public class Chunk: MonoBehaviour
    {
        private float _originX;
        private float _originZ;
        private float _sizeX;
        private float _sizeZ;
        private int _resX;
        private int _resZ;
        public Mesh mesh;
        public Vector3[] vertices;
        public int[] triangles;
        public Vector3[] normals;

        /// <summary>
        /// For square chunks
        /// </summary>
        /// <param name="size"></param>
        /// <param name="res"></param>
        public void InitializeChunk(float x, float z, float size, int res, Material material)
        {  
            _originX = x;
            _originZ = z;
            _sizeX = _sizeZ = size;
            _resX = _resZ = res;
            mesh = new Mesh();
            gameObject.AddComponent<MeshRenderer>().material = material;
            gameObject.AddComponent<MeshFilter>().mesh = mesh;
            vertices = new Vector3[(_resX + 1) * (_resZ + 1)];
            normals = new Vector3[vertices.Length];
        }

        /// <summary>
        /// For rectangular chunks
        /// </summary>
        /// <param name="sizeX"></param>
        /// <param name="sizeZ"></param>
        /// <param name="resX"></param>
        /// <param name="resZ"></param>
        public void InitializeChunk(float x, float z, float sizeX, float sizeZ, int resX, int resZ, Material material)
        {
            _originX = x;
            _originZ = z;
            _sizeX = sizeX;
            _sizeZ = sizeZ;
            _resX = resX;
            _resZ = resZ;
            mesh = new Mesh();
            gameObject.AddComponent<MeshRenderer>().material = material;
            gameObject.AddComponent<MeshFilter>().mesh = mesh;
            vertices = new Vector3[(_resX + 1) * (_resZ + 1)];
            normals = new Vector3[vertices.Length];
        }

        public void CreateChunk()
        {
            vertices = new Vector3[(_resX + 1) * (_resZ + 1)];
            //normals = new Vector3[vertices.Length];

            int i = 0;
            float ratioX = _sizeX / _resX;
            float ratioZ = _sizeZ / _resZ;
            for (int z = 0; z <= _resZ; z += 1)
            {
                for (int x = 0; x <= _resX; x += 1)
                {
                    float xCoord = x * ratioX + _originX;
                    float zCoord = z * ratioZ + _originZ;
                    vertices[i] = new Vector3(xCoord, 0f, zCoord);
                    i += 1;
                }
            }

            int vert = 0;
            int tris = 0;

            triangles = new int[_resX * _resZ * 6];

            for (int z = 0; z < _resZ; z += 1)
            {
                for (int x = 0; x < _resX; x += 1)
                {
                    
                    triangles[tris] = vert;
                    triangles[tris + 1] = vert + _resX + 1;
                    triangles[tris + 2] = vert + 1;
                    triangles[tris + 3] = vert + 1;
                    triangles[tris + 4] = vert + _resX + 1;
                    triangles[tris + 5] = vert + _resX + 2;

                    vert += 1;
                    tris += 6;
                }
                vert += 1;
            }
            UpdateChunk();
        }

        public void UpdateChunk()
        {
            mesh.Clear();
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.normals = normals;
            mesh.RecalculateBounds();
        }
    }
}

