using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class StateManager : MonoBehaviour
{
    public ClientState currentState;
    //private string savePath;

    public StateUI stateUI;

    public CounselorActions counselorActions;


    public CounselorAI counselorAI;


    public MainMenuManager mainMenu;

    //void Awake()
    //{
    //    //savePath = Path.Combine(Application.persistentDataPath, "client_state.json");

    //    string saveFolder = Path.Combine(Application.dataPath, "Save");
    //    if (!Directory.Exists(saveFolder))
    //        Directory.CreateDirectory(saveFolder);
    //    savePath = Path.Combine(saveFolder, "client_state.json");

    //    LoadState();

    //    if (!File.Exists(savePath))
    //    {
    //        Debug.Log("No save file found. Creating new one...");
    //        SaveState();
    //    }

    //    Debug.Log("Save path: " + savePath);
    //    Debug.Log("Current state: " + currentState.ToString());



    //    UpdateUI();

    //}


    public void StarNewGame(string savePath)
    {
        //LoadState();

        //if (!File.Exists(savePath))
        //{
        //    Debug.Log("No save file found. Creating new one...");
        //    SaveState();
        //}

        //Debug.Log("Save path: " + savePath);
        //Debug.Log("Current state: " + currentState.ToString());

        currentState = new ClientState();

        UpdateUI();

        counselorActions.TriggerOpening();
    }


    public void LoadState(string savePath)
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            currentState = JsonUtility.FromJson<ClientState>(json);
        }
        else
        {
            currentState = new ClientState();
            Debug.Log("No save file found, created new state.");
        }

        UpdateUI();

        counselorActions.TriggerOpening();


    }


    public void ExitScenes()
    {
        SaveState();
        mainMenu.ShowStartScenes();

    }

    private void SaveState()
    {
        mainMenu.SaveGame(currentState);

    }

    public void UpdateState(float anxietyDelta, float trustDelta, float opennessDelta)
    {
        currentState.anxiety = Mathf.Clamp01(currentState.anxiety + anxietyDelta);
        currentState.trust = Mathf.Clamp01(currentState.trust + trustDelta);
        currentState.openness = Mathf.Clamp01(currentState.openness + opennessDelta);


        UpdateUI();
    }

    public void StartNewSession()
    {
        currentState.sessionCount += 1;
        UpdateUI();
        //SaveState();
    }

    //// 测试用：清空存档
    //[ContextMenu("Reset Save File")]


    //public void NewGame()
    //{
    //    ResetSave();

    //    UpdateUI();

    //    counselorActions.TriggerOpening();

    //}

    //private void ResetSave()
    //{
    //    if (File.Exists(savePath))
    //    {
    //        File.Delete(savePath);
    //        Debug.Log("Save file deleted.");
    //    }
    //    currentState = new ClientState();
    //}


    //// 测试用：更新更新State
    ////[ContextMenu("Test UpdateState")]
    //public void TestUpdateState()
    //{

    //    UpdateState(-0.2f,0.2f,0.1f);

    //    //if (File.Exists(savePath))
    //    //{
    //    //    File.Delete(savePath);
    //    //    Debug.Log("Save file deleted.");
    //    //}
    //    //currentState = new ClientState();

    //    SaveState();
    //}

    private void UpdateUI(bool isSave=false)
    {
        stateUI.UpdateStateUI(currentState);

        counselorAI.UpdateExpression(currentState);

        if (isSave)
        {
            SaveState();
        }

    }

}
