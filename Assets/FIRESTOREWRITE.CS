using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Extensions;
using Firebase.Firestore;

public class FirestoreButtonWrite : MonoBehaviour
{
    public TMP_InputField inputField;
    public TextMeshProUGUI statusText;

    [Header("Firestore Path")]
    public string collectionName = "Messages";
    public string documentName = "Doc1";
    public string fieldName = "message";

    private FirebaseFirestore db;

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                db = FirebaseFirestore.DefaultInstance;
                Debug.Log("Firestore Ready ✅");
            }
            else
            {
                Debug.LogError("Firebase NOT Ready ❌");
            }
        });
    }

    // 🔘 THIS FUNCTION WILL BE CALLED BY BUTTON
    public void OnClickSend()
    {
        SendData();
    }

    void SendData()
    {
        if (db == null)
        {
            Debug.LogError("Firestore not initialized");
            return;
        }

        string userInput = inputField.text;

        if (string.IsNullOrEmpty(userInput))
        {
            statusText.text = "Enter some text!";
            return;
        }

        var data = new System.Collections.Generic.Dictionary<string, object>()
        {
            { fieldName, userInput }
        };

        Debug.Log($"Writing to: {collectionName}/{documentName}/{fieldName}");

        db.Collection(collectionName)
          .Document(documentName)
          .SetAsync(data, SetOptions.MergeAll)
          .ContinueWithOnMainThread(task =>
          {
              if (task.IsCompleted)
              {
                  Debug.Log("Data Sent ✅");
                  statusText.text = "Sent Successfully!";
                  inputField.text = "";
              }
              else
              {
                  Debug.LogError("Error: " + task.Exception);
                  statusText.text = "Send Failed!";
              }
          });
    }
}