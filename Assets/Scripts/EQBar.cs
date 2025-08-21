using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SFB;
using System;
using UnityEngine.UI;
using TMPro;
using System.Globalization;
using System.Linq;
using System.IO;

public class EQBar : MonoBehaviour
{
    public FFTWindow fFTWindow;
    int count = 15, align = 1;
    float interval = 0, minheight = 0, maxheight = 2, smoothness = 0.05f, start, end;
    List<Image> bins = new(64);
    Image bin;

    int sampleRate = 1024;
    float[] samples, prevSamples;
    readonly List<float> finalheights = new(), prevheights = new();
    float et;


    AudioSource source;
    Slider slider;
    TMP_Text timer;
    TMP_InputField startInput, endInput;

    void Start()
    {
        samples = new float[sampleRate];
        prevSamples = new float[sampleRate];

        CultureInfo.CurrentCulture = new CultureInfo("en-US");
        bin = gameObject.FindByPath<Image>(".this/preview/base/bin");
        source = gameObject.FindByPath<AudioSource>("Canvas");
        UpdateBinsAmount();

        gameObject.FindByPath<Button>(".this/begin").onClick.AddListener(() => StartCoroutine(GeneratePrefab()));
        gameObject.FindByPath<Button>(".this/audio/audio/import").onClick.AddListener(() => StartCoroutine(Browse()));
        gameObject.FindByPath<Button>(".this/audio/play").onClick.AddListener(() => { source.UnPause(); et = 0; });
        gameObject.FindByPath<Button>(".this/audio/pause").onClick.AddListener(() => source.Pause());
        timer = gameObject.FindByPath<TMP_Text>(".this/audio/timer");
        slider = gameObject.FindByPath<Slider>(".this/audio/slider");
        slider.onValueChanged.AddListener((x) => source.time = start + x * (source.clip.length - start - (source.clip.length - end)));
        gameObject.FindByPath<TMP_InputField>(".this/input/smoothness").onEndEdit.AddListener((x) =>
            smoothness = float.Parse(x) > 0 ? float.Parse(x) : 0.0167f);
        gameObject.FindByPath<TMP_InputField>(".this/input/count").onValueChanged.AddListener((x) =>
        {
            int xx = int.Parse(x);
            if (xx < 1)
            {
                count = 1;
                gameObject.FindByPath<TMP_InputField>(".this/input/count").SetTextWithoutNotify("1");
            }
            else count = xx;
            UpdateBinsAmount();
        });
        gameObject.FindByPath<TMP_Dropdown>(".this/input/align").onValueChanged.AddListener((x) => align = x);
        gameObject.FindByPath<TMP_InputField>(".this/input/interval").onValueChanged.AddListener((x) =>
        {
            interval = float.Parse(x);
            UpdateBinsProperties();
        });
        gameObject.FindByPath<TMP_InputField>(".this/input/minheight").onValueChanged.AddListener((x) => minheight = float.Parse(x));
        gameObject.FindByPath<TMP_InputField>(".this/input/maxheight").onValueChanged.AddListener((x) => maxheight = float.Parse(x));
        startInput = gameObject.FindByPath<TMP_InputField>(".this/audio/start");
        startInput.onValueChanged.AddListener((x) =>
        {
            start = float.Parse(x);
            if (source.time < start) source.time = start;
        });
        endInput = gameObject.FindByPath<TMP_InputField>(".this/audio/end");
        endInput.onValueChanged.AddListener((x) =>
        {
            end = float.Parse(x);
            if (source.time > end) source.time = end;
        });
    }

    // Update is called once per frame
    void Update()
    {
        if (!source.clip) return;

        timer.text = $"{Math.Round(source.time, 3)}s";
        if (source.time >= end || source.time <= start) source.time = start;

        if (source.isPlaying)
        {
            slider.SetValueWithoutNotify((source.time - start) / (source.clip.length - start - (source.clip.length - end)));
            UpdateBins();
        }
    }

    void LateUpdate()
    {
        if (Input.GetKeyUp(KeyCode.Space))
            if (source.isPlaying) source.Pause();
            else source.UnPause();
    }

    void UpdateSpectrum()
    {
        Array.Copy(samples, prevSamples, sampleRate);
        source.GetSpectrumData(samples, 0, fFTWindow);
        for (int i = 0; i < count; i++) prevheights[i] = finalheights[i];

        for (int i = 0; i < count; i++)
        {
            finalheights[i] = samples.Skip(sampleRate / count * i).Take(sampleRate / count * i + 1).Average(a => a);
            finalheights[i] = (Mathf.Log(finalheights[i] + 0.00005f, 2) + 14.5f) * 1.5f - minheight;
        }
    }

    void UpdateBins()
    {
        if (et >= smoothness)
        {
            et = 0;
            UpdateSpectrum();
        }

        for (int i = 0; i < count; i++)
        {
            bins[i].transform.localScale = Vector2.up * Mathf.Lerp(prevheights[i], finalheights[i], et / smoothness) + Vector2.right;
            //this.TryInvoke(() => bins[i].transform.localScale = Vector2.up * finalheights[i] + Vector2.right);
        }
        et += Time.deltaTime;
    }

    void UpdateBinsProperties()
    {
        for (int i = 0; i < count; i++)
        {
            bins[i].rectTransform.anchoredPosition = Vector2.right * (i * bins[i].transform.localScale.x + (i * interval));
        }
    }

    void UpdateBinsAmount()
    {
        //update bins
        while (bins.Count != count)
        {
            //delete
            if (bins.Count > count)
            {
                Destroy(bins[^1].gameObject);
                bins.RemoveAt(bins.Count - 1);

                finalheights.RemoveAt(finalheights.Count - 1);
                prevheights.RemoveAt(prevheights.Count - 1);
            }
            //add
            if (bins.Count < count)
            {
                var binn = Instantiate(bin, bin.transform.parent, false);
                binn.gameObject.SetActive(true);
                bins.Add(binn);

                finalheights.Add(0);
                prevheights.Add(0);
            }
        }
        UpdateBinsProperties();
    }

    IEnumerator Browse()
    {
        string path = StandaloneFileBrowser.OpenFilePanel("Select audio...",
            "D:/Документы/Project Arrhythmia/Music",
                new ExtensionFilter[] { new("Audio", "ogg", "mp3", "wav") }, false)[0];
        if (path == string.Empty) yield break;

        string url = string.Format("file://{0}", path);
        WWW www = new(url);
        yield return www;
        source.clip = www.GetAudioClip(false, false);

        gameObject.FindByPath<TMP_Text>(".this/audio/audio/path").text = path;
        startInput.text = "0";
        endInput.text = source.clip.length.ToString();

        if (bins.Count == 0) UpdateBinsAmount();
        source.Play();
    }

    public IEnumerator GeneratePrefab()
    {
        System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
        if (!source.clip)
        {
            Debug.LogError("Select audio!");
            yield break;
        }
        string path = StandaloneFileBrowser.OpenFolderPanel("Select folder...",
            "D:/SteamGames/steamapps/common/Project Arrhythmia/beatmaps/prefabs", false)[0];


        gameObject.FindByPath<GraphicRaycaster>("Canvas/block").enabled = false;


        PaPrefab prefab = new()
        {
            name = "EQ"
        };

        PaObject baseObj = new()
        {
            objectType = 5,
            name = "BASE"
        };
        prefab.objects.Add(baseObj);

        for (int i = 0; i < count; i++)
        {
            PaObject bin = new()
            {
                objectType = 4,
                name = $"BIN{i}",
                parent = baseObj,
            };
            bin.keyframes[1][0] = new(0, 1, 0);
            bin.keyframes[0][0] = new(0, i + i * interval, 0);
            prefab.objects.Add(bin);
        }

        float position;
        position = source.time = start + smoothness;
        source.UnPause();
        while (source.time < end)
        {
            position += smoothness;
            source.time = position;
            et = 0;
            UpdateSpectrum();
            for (int i = 0; i < count; i++)
            {
                prefab.objects[i + 1].keyframes[1].Add(new((float)Math.Round(position - start, 3), 1, finalheights[i]));
            }
            if (source.time < end - Time.deltaTime) yield return new WaitForSeconds(smoothness);
        }

        source.Pause();
        File.WriteAllText(path + "/EQ.vgp", prefab.ToJSON().ToString(2));
        stopwatch.Stop();
        Debug.Log($"Prefab is generated in {stopwatch.ElapsedMilliseconds}ms.");

        gameObject.FindByPath<GraphicRaycaster>("Canvas/block").enabled = true;

        yield break;
    }
}
