using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using Newtonsoft.Json;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapManager : MonoBehaviour
{
    public Tilemap tm_Ground;
    public Tilemap tm_Grass;
    public Tilemap tm_Forest;

    public TileBase tb_Forest;

    private Map map;

    private FirebaseDatabaseManager databaseManager;
    private FirebaseUser user;

    private DatabaseReference reference;

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        map = new Map();

        user = FirebaseAuth.DefaultInstance.CurrentUser;

        databaseManager = GameObject.Find("DatabaseManager").GetComponent<FirebaseDatabaseManager>();
        //WriteAllTileMapToFirebase();
        FirebaseApp app = FirebaseApp.DefaultInstance;
        reference = FirebaseDatabase.DefaultInstance.RootReference;

        LoadMapForUser();
    }
    public void WriteAllTileMapToFirebase()
    {
        List<TilemapDetail> tilemaps= new List<TilemapDetail>();
        for (int x = tm_Ground.cellBounds.min.x;x< tm_Ground.cellBounds.max.x; x++)
        {
            for(int y= tm_Ground.cellBounds.min.y; y < tm_Ground.cellBounds.max.y; y++)
            {
                TilemapDetail tm_detail= new TilemapDetail(x,y,TilemapState.Grass);
                tilemaps.Add(tm_detail);
            }
        }
        map = new Map(tilemaps);
        Debug.Log(map.ToString());

        databaseManager.WriteDatabase(user.UserId+"/Map", map.ToString());
    }
    public void LoadMapForUser()
    {
        reference.Child(pathString: "User").Child(user.UserId + "/Map").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled) return;
            else if (task.IsFaulted) return;
            else if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                Debug.Log("map"+snapshot.Value.ToString());
                map = JsonConvert.DeserializeObject<Map>(snapshot.Value.ToString());
                Debug.Log("Load map" + map.ToString());
                MapToUI(map);
            }
        });

        
    }
    public void TilemapDetailToTileBase(TilemapDetail tilemapDetail)
    {
        Vector3Int cellPos = new Vector3Int(tilemapDetail.x,tilemapDetail.y,0);

        if (tilemapDetail.tilemapState == TilemapState.Ground) 
        {
            tm_Grass.SetTile(cellPos, null);
            tm_Forest.SetTile(cellPos, null);
        }
        else if(tilemapDetail.tilemapState == TilemapState.Grass)
        {
            tm_Forest.SetTile(cellPos,null);
        }
        else if(tilemapDetail.tilemapState== TilemapState.Forest)
        {
            tm_Grass.SetTile(cellPos, null);
            tm_Forest.SetTile(cellPos, tb_Forest);
        }
    }
    public void MapToUI(Map map)
    {
        Debug.Log("da chay MapToUI");
        for(int i = 0; i < map.GetLength(); i++) 
        {
            TilemapDetailToTileBase(map.lstTilemapDetail[i]);

        }
    }
    public void SetStateForTilemapDetail(int x, int y, TilemapState state)
    {
        for (int i = 0; i < map.GetLength();i++)
        {
            if(map.lstTilemapDetail[i].x == x && map.lstTilemapDetail[i].y == y)
            {
                map.lstTilemapDetail[i].tilemapState = state;
                databaseManager.WriteDatabase(user.UserId + "/Map", map.ToString());
                Debug.Log("save to firebase successful");
            }
        }
    }
}
