using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Firestore;
using Firebase.Extensions;
using System.Collections.Generic;

public class FirestoreReader : MonoBehaviour
{
    [Header("Firestore Config")]
    public string collectionName = "testCollection";
    public string documentName = "testDocument";
    public string fieldName = "value";

    [Header("UI")]
    public TextMeshProUGUI outputText;

    private FirebaseFirestore db;

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                Debug.Log("Firebase Ready");

                db = FirebaseFirestore.DefaultInstance;

                GetFirestoreData();
            }
            else
            {
                Debug.LogError("Firebase Error: " + task.Result);
            }
        });
    }

    void GetFirestoreData()
    {
        DocumentReference docRef = db.Collection(collectionName).Document(documentName);

        docRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                DocumentSnapshot snapshot = task.Result;

                if (snapshot.Exists)
                {
                    Dictionary<string, object> data = snapshot.ToDictionary();

                    if (data.ContainsKey(fieldName))
                    {
                        string value = data[fieldName].ToString();

                        Debug.Log("Firestore Value: " + value);

                        if (outputText != null)
                            outputText.text = value;
                    }
                    else
                    {
                        Debug.LogWarning("Field not found");
                        outputText.text = "Field Missing";
                    }
                }
                else
                {
                    Debug.LogWarning("Document not found");
                    outputText.text = "No Document";
                }
            }
            else
            {
                Debug.LogError("Failed to fetch Firestore data");
                outputText.text = "Error";
            }
        });
    }
}