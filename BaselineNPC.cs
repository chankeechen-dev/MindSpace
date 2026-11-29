using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaselineNPC : MonoBehaviour
{
    // 基线 NPC：固定台词，不随状态变化
    public string GetOpeningLine()
    {
        //……我不知道该从哪说起。
        return "...I don't know where to start.";
    }

    public string GetResponseLine(string action)
    {
        switch (action)
        {
            case "empathy": return "Thanks.";
            case "judge": return "Mm.";
            case "advice": return "Okay.";
            case "question": return "I'm fine.";
            default: return "...";
        }
    }
}
