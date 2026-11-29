using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTranslator : MonoBehaviour
{
    public StateManager stateManager;

    // 根据当前状态生成开场白
    public string GetOpeningLine()
    {
        var s = stateManager.currentState;

        // 上次被评判 + 信任低 → 防御
        //我上次说完之后，感觉你不太理解我……今天我不太确定要不要继续说。
        if (s.wasJudged && s.trust < 0.3f)
            return "After what I said last time, I felt like you didn't really understand me... today I'm not sure if I should keep talking.";

        // 焦虑高 + 信任低 → 犹豫
        //我不知道该不该说……你会不会觉得我太矫情？
        if (s.anxiety > 0.7f && s.trust < 0.3f)
            return "I don't know if I should say this... would you think I'm being too sensitive?";

        // 信任高 + 开放度高 → 主动
        //今天感觉好一点了，我想聊聊之前没说过的事。
        if (s.trust > 0.6f && s.openness > 0.6f)
            return "I'm feeling a bit better today. I'd like to talk about something I haven't mentioned before.";

        // 默认
        //……我不知道该从哪说起。
        return "...I don't know where to start.";
    }

    // 根据咨询师操作 + 当前状态生成回应
    public string GetResponseLine(string action)
    {
        var s = stateManager.currentState;

        switch (action)
        {
            case "empathy":
                if (s.trust > 0.5f)
                    //……你这么说，我好像稍微好受一点。
                    return "...Hearing you say that, I feel a little better.";
                //……谢谢，你愿意听我说。
                return "...Thank you for being willing to listen to me.";

            case "judge":
                //……嗯，也许吧。
                return "...Yeah, maybe.";

            case "advice":
                if (s.trust < 0.4f)
                    //……你是不是觉得我的问题很简单？
                    return "...Do you think my problem is that simple?";
                //我试试看吧。
                return "I'll give it a try.";

            case "question":
                if (s.openness > 0.5f)
                    //我想想……其实最近确实有件事让我很烦。
                    return "Let me think... actually, there is something that's been bothering me lately.";
                //……我不太想说。
                return "...I don't really want to talk about it.";

            default:
                return "...";
        }
    }
}
