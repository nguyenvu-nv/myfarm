using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerFarmController : MonoBehaviour
{
    public Tilemap tm_Ground;
    public Tilemap tm_Grass;
    public Tilemap tm_Forest;

    public TileBase tb_Ground;
    public TileBase tb_Grass;
    public TileBase tb_Forest;

    private RecyclableInventoryManager recyclableInventoryManager;
    public TilemapManager tilemapManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        recyclableInventoryManager = GameObject.Find("InventoryManager").GetComponent<RecyclableInventoryManager>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleFarmAction();
    }

    public void HandleFarmAction()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            Vector3Int cellPos = tm_Ground.WorldToCell(transform.position);
            Debug.Log("Cell pos:" + cellPos);

            TileBase crrTileBase = tm_Grass.GetTile(cellPos);

            if (crrTileBase == tb_Grass)
            {
                Debug.Log(message: "Dao");
                tm_Grass.SetTile(cellPos,tile:null);
                tilemapManager.SetStateForTilemapDetail(cellPos.x,cellPos.y,TilemapState.Ground);
            }
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            Vector3Int cellPos = tm_Ground.WorldToCell(transform.position);
            Debug.Log("Cell pos:" + cellPos);

            TileBase crrTileBase = tm_Grass.GetTile(cellPos);
            if(crrTileBase == null)
            {
                tm_Forest.SetTile(cellPos,tb_Forest);
                tilemapManager.SetStateForTilemapDetail(cellPos.x, cellPos.y, TilemapState.Forest);
                Debug.Log(message: "Trong hoa");
            }
            
        }

        if (Input.GetKeyDown(KeyCode.M)) 
        {
            Vector3Int cellPos = tm_Ground.WorldToCell(transform.position);
            Debug.Log("Cell pos:" + cellPos);
            TileBase crrTileBase = tm_Forest.GetTile(cellPos);
            if(crrTileBase != null)
            {
                tm_Forest.SetTile(cellPos, null);
                tm_Grass.SetTile(cellPos,tb_Grass);

                // lay item vao tui do
                InvenItems itemFlower = new InvenItems();
                itemFlower.name = "hoa 1h";
                itemFlower.description = "hoa no vao 1h. dung de trang tri";
                Debug.Log(itemFlower.ToString());

                recyclableInventoryManager.AddInventoryItem(itemFlower);
            }
        }
    }
    

}
