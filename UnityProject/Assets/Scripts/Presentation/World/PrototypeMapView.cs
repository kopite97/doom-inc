using UnityEngine;
using UnityEngine.Tilemaps;
namespace DoomInc.Prototype
{
    public sealed class PrototypeMapView : MonoBehaviour
    {
        [SerializeField] private Tilemap ground;
        [SerializeField] private TileBase grass, bare;
        private long terrainVersion = -1;
        public void Build(MapSpatialState map, PrototypeMapDefinition definition)
        {
            ground.ClearAllTiles(); var tiles = new TileBase[map.Width * map.Height];
            for (int y = 0; y < map.Height; y++) for (int x = 0; x < map.Width; x++)
                tiles[y * map.Width + x] = definition.Clearing.Contains(new Vector2Int(x, y)) ? bare : grass;
            ground.SetTilesBlock(new BoundsInt(0, 0, 0, map.Width, map.Height, 1), tiles); ground.CompressBounds(); terrainVersion = -1; RefreshTerrain(map);
        }
        public void RefreshTerrain(MapSpatialState map)
        {
            if (terrainVersion == map.TerrainVersion) return;
            for (int i = 0; i < map.Width * map.Height; i++)
            {
                var cell = map.CellAt(i); var position = new Vector3Int(cell.X, cell.Y, 0);
                var color = map.IsTerrainBlocked(cell) ? new Color(.35f, .35f, .35f) : Color.white;
                if (ground.GetColor(position) == color) continue;
                ground.SetTileFlags(position, TileFlags.None); ground.SetColor(position, color);
            }
            terrainVersion = map.TerrainVersion;
        }
    }
}
