using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI 引用")]
    public GameObject loadButton;


    private string savePath;


    public StateManager stateManager;

    public GameObject start_Image;

    // Start is called before the first frame update
    void Start()
    {

        string saveFolder = Path.Combine(Application.dataPath, "Save");
        if (!Directory.Exists(saveFolder))
            Directory.CreateDirectory(saveFolder);
        savePath = Path.Combine(saveFolder, "client_state.json");

        // 获取 StateManager 的存档路径
        //savePath = Path.Combine(Application.persistentDataPath, "client_state.json");


        ShowStartScenes();



    }


    public void OnStartClicked()
    {
        //如果点了 Start 想覆盖旧存档重新开始：
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Deleted old Save file.");
        }


        stateManager.StarNewGame(savePath);

        Debug.Log("加载游戏场景...");
        start_Image.SetActive(false);
    }


    public void OnLoadClicked()
    {

        Debug.Log("加载游戏场景...");
        start_Image.SetActive(false);

        Debug.Log("读取存档，进入游戏...");
        stateManager.LoadState(savePath);
    }


    public void OnExitClicked()
    {
        // 退出游戏
        //Application.Quit();
        Debug.Log("退出游戏！");
    }


    public void SaveGame(ClientState currentState)
    {
        string json = JsonUtility.ToJson(currentState, true);
        File.WriteAllText(savePath, json);
        Debug.Log("State saved to: " + savePath);
    }

    public void ShowStartScenes()
    {
        start_Image.SetActive(true);

        // 检查存档文件是否存在
        if (File.Exists(savePath))
        {
            // 如果有存档，显示 Load 按钮
            loadButton.SetActive(true);
        }
        else
        {
            // 如果没有存档，隐藏 Load 按钮
            loadButton.SetActive(false);
        }
    }

    //// Update is called once per frame
    //void Update()
    //{
        
    //}
}
