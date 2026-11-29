using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MyLogger : MonoBehaviour
{

    private string logPath;

    void Awake()
    {

        string logFolder = Path.Combine(Application.dataPath, "Log");
        if (!Directory.Exists(logFolder))
            Directory.CreateDirectory(logFolder);
        logPath = Path.Combine(logFolder, "session_log.csv");

        if (!File.Exists(logPath))
        {
            File.WriteAllText(logPath, "mode,session,action,anxiety,trust,openness,wasJudged,feltUnderstood\n");
        }
        Debug.Log("Log file: " + logPath);
    }


    public void Log(string mode, int session, string action, ClientState s)
    {
        string line = $"{mode},{session},{action},{s.anxiety:F2},{s.trust:F2},{s.openness:F2},{s.wasJudged},{s.feltUnderstood}\n";
        File.AppendAllText(logPath, line);
    }


    public void OpenLogFolder()
    {
        Debug.Log("Log path: " + logPath);
    }


}
