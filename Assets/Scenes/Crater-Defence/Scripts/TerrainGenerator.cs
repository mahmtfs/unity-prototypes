using Unity.Collections;
using UnityEngine;

namespace CraterDefence
{
    public class TerrainGenerator : MonoBehaviour
    {
        public bool squareTerrain = false;
        public float chunkSize = 10f;
        public int chunkRes = 10;
        public int chunksX = 10;
        public int chunksZ = 10;
        public float terrainAmplitude = 10f;
        public float craterDiameter = 5f;
        public float craterDepth = 2f;
        [Range(1f, 15f)]
        public float craterSteepness = 1f;

        public Material terrainMaterial;
        
        private Chunk[] _chunks;
        private float previousCraterDiameter;
        private float previousCraterDepth;
        private float previousCraterSteepness;
        private float previousTerrainAmplitude;

        void Start()
        {
            GenerateChunks();
            previousCraterDiameter = craterDiameter;
            previousCraterDepth = craterDepth;
            previousCraterSteepness = craterSteepness;
        }

        void Update()
        {
            if (previousCraterDepth != craterDepth || 
                previousCraterDiameter != craterDiameter ||
                previousCraterSteepness != craterSteepness ||
                previousTerrainAmplitude != terrainAmplitude)
            {
                GenerateChunks();
                previousCraterDepth = craterDepth;
                previousCraterDiameter = craterDiameter;
                previousCraterSteepness = craterSteepness;
                previousTerrainAmplitude = terrainAmplitude;
            }
        }

        void GenerateChunks()
        {
            ClearChunks();
            int i = 0;
            for (int x = 0; x < chunksX; x += 1)
            {
                for (int z = 0; z < chunksZ; z += 1)
                {
                    GameObject chunkObj = new GameObject("Chunk");
                    Chunk newChunk = chunkObj.AddComponent<Chunk>();
                    newChunk.InitializeChunk(x * chunkSize, z * chunkSize, chunkSize, chunkRes, terrainMaterial);
                    newChunk.CreateChunk();
                    for (int j = 0; j < newChunk.vertices.Length; j += 1)
                    {
                        float xCoord = newChunk.vertices[j].x;
                        float zCoord = newChunk.vertices[j].z;
                        float chunkRatio = chunkSize / chunkRes;
                        newChunk.vertices[j].y = GetHeight(xCoord, zCoord);
                        newChunk.normals[j] = CalculateNormal(xCoord, zCoord, chunkRatio);
                    }
                    newChunk.UpdateChunk();
                    _chunks[i] = newChunk;
                    i += 1;
                }
            }
        }

        void ClearChunks()
        {
            if (_chunks != null){
                foreach (Chunk chunk in _chunks)
                {
                    Destroy(chunk.gameObject);
                }
            }

            _chunks = new Chunk[chunksX * chunksZ];
        }

        private float GetHeight(float xCoord, float zCoord)
        {
            float craterRadius = craterDiameter / 2f;
            float sqrCraterRadius = craterRadius * craterRadius;
            float sizeX = chunksX * chunkSize;
            float sizeZ = chunksZ * chunkSize;
            float adjustedX = xCoord - sizeX / 2;
            float adjustedZ = zCoord - sizeZ / 2;
            float sqrDistance = adjustedX * adjustedX + adjustedZ * adjustedZ;
            float pointRadius = Mathf.Sqrt(sqrDistance);
            float radiusRatio;

            //float radiusRatio = Mathf.Clamp01(craterRadius / pointRadius);
            //return Mathf.Lerp(Mathf.PerlinNoise(xCoord * 0.03f, xCoord * 0.03f) * craterDepth, craterDepth, radiusRatio);
            
            if (sqrDistance <= sqrCraterRadius)
            {
                if (pointRadius <= craterRadius * (1f - 1f / craterSteepness))
                {
                    return 0f;
                }
                radiusRatio = Mathf.Clamp01(pointRadius / craterRadius);
                return Mathf.Clamp01(Mathf.Cos((1f - radiusRatio) * Mathf.PI * craterSteepness)) * craterDepth;
            }
            else
            {
                radiusRatio = Mathf.Clamp01(craterRadius / pointRadius);
                float baseEdgeHeight = Mathf.Lerp(craterDepth + Mathf.PerlinNoise(xCoord * 0.05f, zCoord * 0.05f) * terrainAmplitude, craterDepth, radiusRatio);
                if (pointRadius >= sizeX / 2)
                {
                    float edgeRatio = Mathf.Clamp01((pointRadius - (sizeX / 2)) / chunkSize);
                    return Mathf.Lerp(baseEdgeHeight, craterDepth, edgeRatio);
                }
                return baseEdgeHeight;
            }
        }

        /// <summary>
        /// For square chunks
        /// </summary>
        private Vector3 CalculateNormal(float worldX, float worldZ, float step)
        {
            float hL = GetHeight(worldX - step, worldZ);
            float hR = GetHeight(worldX + step, worldZ);
            float hD = GetHeight(worldX, worldZ - step);
            float hU = GetHeight(worldX, worldZ + step);

            Vector3 normal = new Vector3((hL - hR) / (2f * step), 1f, (hD - hU) / (2f * step));
            return normal.normalized;
        }

        /// <summary>
        /// For rectangular chunks
        /// </summary>
        private Vector3 CalculateNormal(float worldX, float worldZ, float stepX, float stepZ)
        {
            float hL = GetHeight(worldX - stepX, worldZ);
            float hR = GetHeight(worldX + stepX, worldZ);
            float hD = GetHeight(worldX, worldZ - stepZ);
            float hU = GetHeight(worldX, worldZ + stepZ);

            Vector3 normal = new Vector3((hL - hR) / (2f * stepX), 1f, (hD - hU) / (2f * stepZ));
            return normal.normalized;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            float sizeX = chunksX * chunkSize;
            float sizeZ = chunksZ * chunkSize;
            Vector3 center = new Vector3(sizeX / 2, 1f, sizeZ / 2);

            Gizmos.DrawSphere(center, 1f);
            
        }

    }
}
