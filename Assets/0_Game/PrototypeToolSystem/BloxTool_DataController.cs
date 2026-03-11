using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloxTool_DataController : MonoBehaviour
{
    public static BloxTool_DataController Instance;
    private Dictionary<ToolType, int> _toolMainUsing = new();
    private Dictionary<ToolType, int> _userTools = new();
    private Dictionary<ToolType, int> _toolAds = new Dictionary<ToolType, int>();
    public static Dictionary<ToolType, int> GetToolMainUsing()// la tool main dang co data
    {
        return Instance._toolMainUsing;
    }
    private static void SetToolMainUsing(ToolType toolType, int lv)
    {
        if (lv > 0)
        {
            if (Instance._toolMainUsing.ContainsKey(toolType))
            {
                Instance._toolMainUsing[toolType] = lv;
            }
            else
            {
                Instance._toolMainUsing.Add(toolType, lv);
            }
        }
    }

    public static void RemoveToolMainUsing(ToolType toolType)
    {
        Instance._toolMainUsing.Remove(toolType);
        SetUserTool(toolType, -1);
    }

    public static Dictionary<ToolType, int> GetUserTool()// la tat ca tool
    {
        return Instance._userTools;
    }

    public static int GetUserTool(ToolType toolType)
    {
        return Instance._userTools[toolType];
    }
    public static void SetUserTool(ToolType toolType, int lv)
    {
        if (toolType == ToolType.None)
        {
            return;
        }
        if (Instance._userTools.ContainsKey(toolType))
        {
            Instance._userTools[toolType] = lv;
        }
        else
        {
            Instance._userTools.Add(toolType, lv);
        }
        if ((int)toolType is < Nine_Consts.MaxToolCanIns and > Nine_Consts.MinToolCanIns)
        {
            SetToolMainUsing(toolType, lv);
        }
        //Nine_PrefData.SetUserTool(toolType, lv);
    }

    public static int GetAdsTool(ToolType toolType) =>
        Instance._toolAds.TryGetValue(toolType, out int value) ? value : 0;

    public static void SetAdsTool(ToolType toolType, int value) =>
        Instance._toolAds[toolType] = value;

}
