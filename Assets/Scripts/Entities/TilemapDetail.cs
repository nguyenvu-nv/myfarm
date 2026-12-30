using Newtonsoft.Json;
using UnityEngine;

public enum TilemapState
{
    Ground,
    Grass,
    Forest,
}
public class TilemapDetail
{
    public int x {  get; set; }
    public int y { get; set; }
    public TilemapState tilemapState { get; set; }

    public TilemapDetail()
    {

    }

    public TilemapDetail(int x,int y,TilemapState tilemapstate)
    {
        this.x = x;
        this.y = y;
        this.tilemapState = tilemapstate;
    }
    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}
