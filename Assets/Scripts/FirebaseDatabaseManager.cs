using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

public class FirebaseDatabaseManager : MonoBehaviour
{
    private DatabaseReference reference;

    private void Awake()
    {
        FirebaseApp app = FirebaseApp.DefaultInstance;
        reference = FirebaseDatabase.DefaultInstance.RootReference;
    }
    private void Start()
    {
    }
    public void WriteDatabase(string id, string message)
    {
        reference.Child(pathString: "User").Child(id).SetValueAsync(message).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log(message: "ghi du lieu thanh cong");
            }
            else
            {
                Debug.Log(message: "ghi du lieu that bai"+ task.Exception);
            }
        });
    }
    public void ReadDatabase(string id)
    {
        reference.Child(pathString: "User").Child(id).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                Debug.Log("doc du lieu thanh cong" + snapshot.Value.ToString());
            }
            else {
                Debug.Log("doc du lieu that bai"+task.Exception);
            }
        });
    }
}
