using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class CellItemData : MonoBehaviour, ICell
{
    //UI
    public Text nameLabel;
    public Text desLabel;
    //Model
    private InvenItems _contactInfo;
    private int _cellIndex;
    //This is called from the SetCell method in DataSource
    public void ConfigureCell(InvenItems InvenItems, int cellIndex)
    {
        _cellIndex = cellIndex;
        _contactInfo = InvenItems;
        nameLabel.text = InvenItems.name;
        desLabel.text = InvenItems.description;
    }
}
