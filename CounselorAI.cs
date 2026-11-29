using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CounselorAI : MonoBehaviour
{
    //public StateManager stateManager;
    public Image faceImage;

    [Header("表情图片")]
    public Sprite defensiveSprite; // 防备
    public Sprite neutralSprite;   // 缓和
    public Sprite openSprite;      // 开放

    public void UpdateExpression(ClientState s)
    {

        // 逻辑判断：谁的优先级最高？
        // 1. 如果焦虑很高 且 信任很低 -> 防备
        if (s.anxiety > 0.6f || s.trust < 0.4f)
        {
            faceImage.sprite = defensiveSprite;
        }
        // 2. 如果信任很高 且 开放度很高 -> 开放
        else if (s.trust > 0.65f && s.openness > 0.6f)
        {
            faceImage.sprite = openSprite;
        }
        // 3. 其他情况（比如信任中等，焦虑下降了） -> 缓和
        else
        {
            faceImage.sprite = neutralSprite;
        }
    }

}
