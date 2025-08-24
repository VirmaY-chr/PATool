using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SFB;
using System;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.IO;

public class EQBar : MonoBehaviour
{
    public FFTWindow fFTWindow;
    int count, align;
    float interval, smoothness, start, end;
    public float minheight;
    readonly List<Image> bins = new(64);
    Image bin;

    public int sampleRate = 1024;
    float[] samples, prevSamples;
    readonly List<float> finalheights = new(), prevheights = new();
    float et;


    AudioSource source;
    Slider slider;
    TMP_Text timer;
    TMP_InputField startInput, endInput;

    void Start()
    {
        samples = new float[512];
        prevSamples = new float[512];

        bin = gameObject.FindByPath<Image>(".this/preview/base/bin");
        source = gameObject.FindByPath<AudioSource>("Canvas");

        gameObject.FindByPath<Button>(".this/begin").onClick.AddListener(() => StartCoroutine(GeneratePrefab()));
        gameObject.FindByPath<Button>(".this/audio/audio/import").onClick.AddListener(() => StartCoroutine(Browse()));
        gameObject.FindByPath<Button>(".this/audio/play").onClick.AddListener(() => { source.UnPause(); et = 0; });
        gameObject.FindByPath<Button>(".this/audio/pause").onClick.AddListener(() => source.Pause());

        timer = gameObject.FindByPath<TMP_Text>(".this/audio/timer");
        slider = gameObject.FindByPath<Slider>(".this/audio/slider");
        slider.onValueChanged.AddListener((x) => source.time = start + x * (source.clip.length - start - (source.clip.length - end)));

        smoothness = float.Parse(gameObject.FindByPath<TMP_InputField>(".this/input/smoothness").text);
        gameObject.FindByPath<TMP_InputField>(".this/input/smoothness").onEndEdit.AddListener((x) =>
            smoothness = float.Parse(x) > 0 ? float.Parse(x) : 0.0167f);

        count = int.Parse(gameObject.FindByPath<TMP_InputField>(".this/input/count").text);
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

        align = gameObject.FindByPath<TMP_Dropdown>(".this/input/align").value;
        gameObject.FindByPath<TMP_Dropdown>(".this/input/align").onValueChanged.AddListener((x) => { align = x; UpdateBinsProperties(); });

        interval = float.Parse(gameObject.FindByPath<TMP_InputField>(".this/input/interval").text);
        gameObject.FindByPath<TMP_InputField>(".this/input/interval").onValueChanged.AddListener((x) =>
        {
            interval = float.Parse(x);
            UpdateBinsProperties();
        });

        startInput = gameObject.FindByPath<TMP_InputField>(".this/audio/start");
        startInput.onValueChanged.AddListener((x) =>
        {
            start = float.Parse(x);
            if (source.time < start) source.time = start;
        });
        gameObject.FindByPath<Button>(".this/audio/start/current").onClick.AddListener(() => startInput.text = source.time.ToString());
        gameObject.FindByPath<Button>(".this/audio/start/to").onClick.AddListener(() => startInput.text = "0");

        endInput = gameObject.FindByPath<TMP_InputField>(".this/audio/end");
        endInput.onValueChanged.AddListener((x) =>
        {
            end = float.Parse(x);
            if (source.time > end) source.time = end;
        });
        gameObject.FindByPath<Button>(".this/audio/end/current").onClick.AddListener(() => endInput.text = source.time.ToString());
        gameObject.FindByPath<Button>(".this/audio/end/to").onClick.AddListener(() => endInput.text = source.clip.length.ToString());

        UpdateBinsAmount();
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
            finalheights[i] = (Mathf.Log(finalheights[i] + 0.0005f, 2) + minheight) * 1.5f;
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
            //if (finalheights[i] != float.NaN || prevheights[i] != float.NaN)
            bins[i].transform.localScale = Vector2.up * Mathf.Lerp(prevheights[i], finalheights[i], et / smoothness) + Vector2.right;
        }
        et += Time.deltaTime;
    }

    void UpdateBinsProperties()
    {
        float startX = 0;
        switch (align)
        {
            case 1:
                startX = (count + (count - 1) * interval) / -2 + 0.5f;
                break;
            case 2:
                startX = -(count + (count - 1) * interval) + 1f;
                break;
        }
        for (int i = 0; i < count; i++)
        {
            bins[i].rectTransform.anchoredPosition = Vector2.right * (startX + (i + (i * interval)));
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
        if (!source.clip)
        {
            Debug.LogError("Select audio!");
            yield break;
        }
        string path = StandaloneFileBrowser.SaveFilePanel("Save prefab...",
            "D:/SteamGames/steamapps/common/Project Arrhythmia/beatmaps/prefabs", "EQ", "vgp");
        if (path == string.Empty) yield break;

        gameObject.FindByPath<GraphicRaycaster>("Canvas").enabled = false;


        PaPrefab prefab = new()
        {
            name = "EQ"
        };

        PaObject baseObj = new()
        {
            objectType = 6,
            name = "BASE"
        };
        prefab.objects.Add(baseObj);

        for (int i = 0; i < count; i++)
        {
            PaObject bin = new()
            {
                objectType = 5,
                name = $"BIN{i}",
                parent = baseObj,
            };
            bin.keyframes[1][0] = new(0, 1, 0);
            bin.keyframes[0][0] = new(0, bins[i].transform.localPosition.x, 0);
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
        File.WriteAllText(path, prefab.ToJSON().ToString());
        gameObject.FindByPath<GraphicRaycaster>("Canvas").enabled = true;

        yield break;
    }
}
