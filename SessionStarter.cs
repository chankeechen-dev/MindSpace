using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SessionStarter : MonoBehaviour
{
    //public DialogueTranslator translator;
    //public DialogueUI dialogueUI;

    public CounselorActions counselorActions;

    void Start()
    {
        //if (translator != null && dialogueUI != null)
        //    dialogueUI.SetText(translator.GetOpeningLine());

        // 一进入场景，触发开场白
        //counselorActions.TriggerOpening();
    }
}
