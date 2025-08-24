using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;
using SFB;
using System.IO;

public class TextTyper : MonoBehaviour
{
    int lineheight;
    string font, cursor, line, align;
    float interval;
    TMP_Dropdown fontDd, alignDd;

    void Start()
    {
        line = gameObject.FindByPath<TMP_InputField>(".this/input/line").text;
        gameObject.FindByPath<TMP_InputField>(".this/input/line").onValueChanged.AddListener((x) => line = x);

        cursor = gameObject.FindByPath<TMP_InputField>(".this/input/cursor").text;
        gameObject.FindByPath<TMP_InputField>(".this/input/cursor").onValueChanged.AddListener((x) => cursor = x);

        lineheight = int.Parse(gameObject.FindByPath<TMP_InputField>(".this/input/height").text);
        gameObject.FindByPath<TMP_InputField>(".this/input/height").onValueChanged.AddListener((x) => lineheight = int.Parse(x));

        interval = float.Parse(gameObject.FindByPath<TMP_InputField>(".this/input/interval").text);
        gameObject.FindByPath<TMP_InputField>(".this/input/interval").onValueChanged.AddListener((x) => interval = float.Parse(x));

        fontDd = gameObject.FindByPath<TMP_Dropdown>(".this/input/font");
        font = fontDd.options[fontDd.value].text;
        fontDd.onValueChanged.AddListener((x) => font = fontDd.options[x].text);

        alignDd = gameObject.FindByPath<TMP_Dropdown>(".this/input/align");
        align = alignDd.options[alignDd.value].text;
        alignDd.onValueChanged.AddListener((x) => align = alignDd.options[x].text);

        gameObject.FindByPath<Button>(".this/input/begin").onClick.AddListener(() => StartCoroutine(Execute()));
    }

    IEnumerator Execute()
    {
        string path = StandaloneFileBrowser.SaveFilePanel("Save prefab...",
            "D:/SteamGames/steamapps/common/Project Arrhythmia/beatmaps/prefabs", "TextTyper", "vgp");
        if (path == string.Empty) yield break;

        //block interaction
        gameObject.FindByPath<GraphicRaycaster>("Canvas").enabled = false;

        //build text
        StringBuilder output = new();
        //line height
        output.Append($"<line-height={lineheight}>");
        //align
        if (alignDd.value != 1) output.Append($"<align={align.ToLower()}>");
        //font
        if (fontDd.value > 0) output.Append($"<font=\"{font}\">");
        //lines
        for (int i = 0; i < line.Length; i++)
        {
            output.Append(line[..(i + 1)]);
            if (i < line.Length - 1)
            {
                if (cursor.Length > 0) output.Append(cursor);
                output.Append('\n');
            }
        }

        //build prefab
        PaPrefab prefab = new()
        {
            name = "TextTyper"
        };

        PaObject baseObj = new()
        {
            objectType = 6,
            name = "BASE"
        };
        prefab.objects.Add(baseObj);
        PaObject textObj = new()
        {
            objectType = 5,
            name = "TEXT",
            parent = baseObj,
            autokillType = 2,
            shape = 4,
            bin = 1,
            text = output.ToString()
        };
        float yDelta = lineheight * 0.1f;
        //animate
        textObj.keyframes[0][0] = new(0, 0, line.Length % 2 != 0 ? Mathf.Floor(line.Length / 2) * -yDelta : (line.Length / 2 - 0.5f) * -yDelta);
        for (int i = 1; i < line.Length; i++)
            textObj.keyframes[0].Add(new(textObj.keyframes[0][i - 1].time + interval, 0, textObj.keyframes[0][i - 1].valueY + yDelta, "Instant"));
        //add textobj to prefab
        prefab.objects.Add(textObj);

        //write prefab to file
        File.WriteAllText(path, prefab.ToJSON().ToString());
        //unlock interaction
        gameObject.FindByPath<GraphicRaycaster>("Canvas").enabled = true;
        yield return null;
    }
}
