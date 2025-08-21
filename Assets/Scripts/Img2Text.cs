using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SFB;
using System.IO;
using System;
using UnityEngine.Networking;

public class Img2Text : MonoBehaviour
{
    Texture2D tex;
    string output;

    bool convertAsAlphaMask;
    int dangerousTreshold = 20000;

    TMP_Text outTmp, resoTmp;
    Image imgPreview;

    void Start()
    {
        gameObject.FindByPath<Toggle>(".this/input/panel/alphamask").onValueChanged.AddListener(x => convertAsAlphaMask = x);
        outTmp = gameObject.FindByPath<TMP_Text>(".this/output/panel/text");
        gameObject.FindByPath<Button>(".this/input/panel/begin").onClick.AddListener(() => StartCoroutine(Execute()));
        gameObject.FindByPath<Button>(".this/input/panel/image/import").onClick.AddListener(() => StartCoroutine(Browse()));
        imgPreview = gameObject.FindByPath<Image>(".this/input/panel/image/image");
        resoTmp = gameObject.FindByPath<TMP_Text>(".this/input/panel/image/reso");

        tex = imgPreview.sprite.texture;
    }

    IEnumerator Browse()
    {
        string[] path = StandaloneFileBrowser.OpenFilePanel("Select an image...",
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                new ExtensionFilter[] { new ExtensionFilter("Image", "jpg", "png") }, false);
        if (path.IsNullOrEmpty()) yield break;

        Destroy(imgPreview.sprite);
        Destroy(tex);

        UnityWebRequest src = UnityWebRequestTexture.GetTexture("file://" + path[0]);
        yield return src.SendWebRequest();
        tex = DownloadHandlerTexture.GetContent(src);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Point;

        gameObject.FindByPath<TMP_Text>(".this/input/panel/image/path").text = path[0];
        resoTmp.text = $"{tex.width}x{tex.height}";
        resoTmp.color = tex.width * tex.height >= dangerousTreshold ? Color.red : Color.white;
        imgPreview.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f);
    }


    IEnumerator Execute()
    {
        StartCoroutine(ConvertToText());
        outTmp.text = output;
        System.Windows.Forms.Clipboard.SetData(System.Windows.Forms.DataFormats.Text, output);
        yield return null;
    }

    IEnumerator ConvertToText()
    {
        output = string.Empty;
        output = "<cspace=-1><line-height=14.25>";
        for (int v = tex.height - 1; v > -1; v--)
        {
            for (int h = 0; h < tex.width; h++)
            {
                Color32 pixelColor = tex.GetPixel(h, v);
                if (!convertAsAlphaMask)
                {
                    if (pixelColor.a != 0 || h == tex.width - 1) output += $"<color=#{ColorUtility.ToHtmlStringRGBA(pixelColor)}>█";
                    else output += "  ";
                }
                else
                {
                    if (pixelColor.a != 0 || h == tex.width - 1) output += $"<alpha=#{pixelColor.a:x2}>█";
                    else output += "  ";
                }
            }
            if (v != 0) output += "<br>";
        }
        yield return null;
    }


}
