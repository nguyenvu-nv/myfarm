using PolyAndCode.UI;
using System.Collections.Generic;
using UnityEngine;

public class RecyclableInventoryManager : MonoBehaviour, IRecyclableScrollRectDataSource
{
    [SerializeField]
    RecyclableScrollRect _recyclableScrollRect;
    [SerializeField]
    private int _dataLength;
    public GameObject inventoryGameObject;

    //data list
    private List<InvenItems> _InvenItems = new List<InvenItems>();
    
    private void Awake()
    {
        _recyclableScrollRect.DataSource = this;
    }
    
    public int GetItemCount()
    {
        return _InvenItems.Count;
    }
 
    public void SetCell(ICell cell, int index)
    {
      
        var item = cell as CellItemData;
        item.ConfigureCell(_InvenItems[index], index);
    }
    public void Start()
    {
        List<InvenItems> lstItem = new List<InvenItems>();
        for (int i = 0; i < 50; i++)
        {
            InvenItems invenItem = new InvenItems();
            invenItem.name ="Name"+ i.ToString();
            invenItem.description = "Des"+i.ToString();
            lstItem.Add(invenItem);
            
        }
        SetListItem(lstItem);
        _recyclableScrollRect.ReloadData();
    }
    public void SetListItem(List<InvenItems> lst)
    {
        _InvenItems = lst;
    }
    private void Update() 
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            InvenItems invenItemDemo = new InvenItems("Ca","ca");
            _InvenItems.Add(invenItemDemo);
            _recyclableScrollRect.ReloadData();
        }
        if (Input.GetKeyDown(KeyCode.B)) 
        {
            //inventoryGameObject.SetActive(!inventoryGameObject.activeSelf);
            Vector3 crrPosInven = inventoryGameObject.GetComponent<RectTransform>().anchoredPosition;
            inventoryGameObject.GetComponent<RectTransform>().anchoredPosition = crrPosInven.y == 1000 ? Vector3.zero : new Vector3(0, 1000, 0);
        }
    }
    public void AddInventoryItem(InvenItems item)
    {
        _InvenItems.Add(item);
        _recyclableScrollRect.ReloadData() ;
    }
}
