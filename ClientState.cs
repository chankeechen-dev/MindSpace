using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ClientState
{
    public float anxiety;       // 焦虑 0-1
    public float trust;         // 信任 0-1
    public float openness;      // 开放度 0-1
    public bool wasJudged;      // 上次是否被评判
    public bool feltUnderstood; // 上次是否被理解
    public float progress;      // 进展 0-1
    public int sessionCount;    // 第几次咨询

    public ClientState()
    {
        anxiety = 0.8f;
        trust = 0.2f;
        openness = 0.3f;
        wasJudged = false;
        feltUnderstood = false;
        progress = 0f;
        sessionCount = 1;
    }

    public override string ToString()
    {
        return $"Session {sessionCount} | Anxiety: {anxiety:F2} | Trust: {trust:F2} | Openness: {openness:F2} | Judged: {wasJudged} | Understood: {feltUnderstood}";
    }


}
