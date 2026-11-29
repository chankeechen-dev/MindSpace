using System.Collections;
using System.Collections.Generic;
using UnityEditor.iOS;
using UnityEngine;
using UnityEngine.UI;

public class CounselorActions : MonoBehaviour
{
    //// Start is called before the first frame update
    //void Start()
    //{

    //}

    //// Update is called once per frame
    //void Update()
    //{

    //}

    public StateManager stateManager;
    //public DialogueTranslator translator;
    //public StateUI stateUI;
    public BaselineNPC baselineNPC;


    public GeminiCognitiveNPC geminiNPC; // 拖 GameManager 进去
    //public BaselineNPC baselineNPC;      // 拖 GameManager 进去

    public GameObject newSessionAnimation;



    bool isCognitiveMode = true;


    public MyLogger logger;

    // 共情：降低焦虑，提升信任和开放度
    public void Empathy()
    {
        stateManager.UpdateState(-0.15f, +0.2f, +0.15f);
        stateManager.currentState.feltUnderstood = true;
        stateManager.currentState.wasJudged = false;
        stateManager.currentState.progress += 0.1f;
        //stateManager.SaveState();
        //ShowResponse("empathy");

        TriggerResponse("empathy");
    }

    // 评判：提升焦虑，降低信任和开放度
    public void Judge()
    {
        stateManager.UpdateState(+0.1f, -0.2f, -0.15f);
        stateManager.currentState.wasJudged = true;
        stateManager.currentState.feltUnderstood = false;
        //stateManager.SaveState();
        //ShowResponse("judge");
        TriggerResponse("judge");
    }

    // 给建议：信任低时适得其反，信任高时有效
    public void GiveAdvice()
    {
        if (stateManager.currentState.trust < 0.4f)
        {
            stateManager.UpdateState(+0.05f, -0.1f, -0.05f);
            stateManager.currentState.feltUnderstood = false;
        }
        else
        {
            stateManager.UpdateState(-0.05f, +0.05f, +0.05f);
        }
        //stateManager.SaveState();
        //ShowResponse("advice");
        TriggerResponse("advice");
    }

    // 提问：提升开放度
    public void AskQuestion()
    {
        stateManager.UpdateState(0f, +0.05f, +0.1f);
        //stateManager.SaveState();
        //ShowResponse("question");
        TriggerResponse("question");
    }

    private void ShowResponse(string action)
    {
        string line = baselineNPC.GetResponseLine(action);
        var dialogueUI = FindObjectOfType<DialogueUI>();
        if (dialogueUI != null)
            dialogueUI.SetText(line);
    }


    public void EndSession()
    {
        stateManager.StartNewSession();
        //var dialogueUI = FindObjectOfType<DialogueUI>();
        //if (dialogueUI != null)
        //    dialogueUI.SetText(translator.GetOpeningLine());
        TriggerOpening();

        //newSessionAnimation.SetActive(true);
        StartCoroutine(FadeOutImage(newSessionAnimation, 5.5f));
    }


    // 新增的淡出动画协程
    private IEnumerator FadeOutImage(GameObject targetImage, float duration)
    {
        // 1. 尝试获取 CanvasGroup，如果没有就自动加一个
        CanvasGroup cg = targetImage.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = targetImage.AddComponent<CanvasGroup>();
        }

        // 2. 确保一开始是完全不透明的 (Alpha = 1)
        cg.alpha = 1f;

        // 3. 确保图片处于激活状态
        targetImage.SetActive(true);

        float currentTime = 0f;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            // 使用 Mathf.Lerp 平滑插值，从 1 慢慢变到 0
            cg.alpha = Mathf.Lerp(1f, 0f, currentTime / duration);
            yield return null; // 等待下一帧
        }

        // 4. 动画结束后，把透明度彻底设为 0，并隐藏物体
        cg.alpha = 0f;
        targetImage.SetActive(false);
    }



    public void TriggerOpening()
    {
        if (!isCognitiveMode)
        {
            // 基线模式走传统死板对话
            //FindObjectOfType<DialogueUI>().SetText(baselineNPC.GetOpeningLine());

            var dialogueUI = FindObjectOfType<DialogueUI>();
            if (dialogueUI != null)
                dialogueUI.SetText(baselineNPC.GetOpeningLine());
        }
        else
        {
            // 认知模式走 Gemini 大模型
            geminiNPC.GenerateResponse(stateManager.currentState, "", true);
        }
    }


    private void TriggerResponse(string action)
    {
        
        if (!isCognitiveMode)
        {
            // 基线模式
            ShowResponse(action);
            //FindObjectOfType<DialogueUI>().SetText(baselineNPC.GetResponseLine(action));
        }
        else
        {
            // 认知模式走 Gemini 大模型
            geminiNPC.GenerateResponse(stateManager.currentState, action, false);
        }


        LogAction(action);

    }



    private void LogAction(string action)
    {
        if (logger == null) return;

        string mode = isCognitiveMode ? "cognitive" : "baseline";
        logger.Log(mode, stateManager.currentState.sessionCount, action, stateManager.currentState);
    }


}
