using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StateUI : MonoBehaviour
{
    //public StateManager stateManager;


    [Header("Anxiety UI")]
    public Slider anxietySlider; // 如果你用的是 Slider
    public TextMeshProUGUI anxietyText;

    [Header("Trust UI")]
    public Slider trustSlider;
    public TextMeshProUGUI trustText;


    [Header("Openness UI")]
    public Slider opennessSlider;
    public TextMeshProUGUI opennessText;

    public TextMeshProUGUI sessionText;

    //// Start is called before the first frame update
    //void Start()
    //{

    //}

    // Update is called once per frame
    //void Update()
    //{
    //    if (stateManager == null || stateManager.currentState == null) return;

    //    var s = stateManager.currentState;
    //    stateText.text =
    //        $"Session: {s.sessionCount}\n" +
    //        $"Anxiety: {s.anxiety:F2}\n" +
    //        $"Trust: {s.trust:F2}\n" +
    //        $"Openness: {s.openness:F2}\n" +
    //        $"Judged: {s.wasJudged}\n" +
    //        $"Understood: {s.feltUnderstood}";
    //}


    // 统一处理进度条更新和百分比文字
    private void UpdateUIElement(float value, Slider slider, TextMeshProUGUI text)
    {
        // 更新进度条 (Slider 或 Image 二选一，看你当初怎么建的)
        if (slider != null) slider.value = value;

        // 更新右侧的百分比文字
        if (text != null) text.text = $"{Mathf.RoundToInt(value * 100)}%";
    }


    public void UpdateStateUI(ClientState currentState)
    {
        if (currentState == null) return;

        var s = currentState;



        // 1. 更新 Anxiety
        UpdateUIElement(s.anxiety, anxietySlider, anxietyText);

        // 2. 更新 Trust
        UpdateUIElement(s.trust, trustSlider, trustText);

        // 3. 更新 Openness
        UpdateUIElement(s.openness, opennessSlider, opennessText);

        sessionText.text = $"Session: {s.sessionCount}";

        //stateText.text =
        //    $"Session: {s.sessionCount}\n" +
        //    $"Anxiety: {s.anxiety:F2}\n" +
        //    $"Trust: {s.trust:F2}\n" +
        //    $"Openness: {s.openness:F2}\n"+
        //    $"Judged: {s.wasJudged}\n" +
        //    $"Understood: {s.feltUnderstood}";
    }


}
