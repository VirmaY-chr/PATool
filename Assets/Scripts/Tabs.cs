using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;

[Serializable]
public class TabPair
{
    public Button button;
    public GameObject panel;
}
public class Tabs : MonoBehaviour
{
    public int defaultTab;
    public Color disabled;
    public new Color enabled;
    public List<TabPair> tabs;



    void Start()
    {
        for (int i = 0; i < tabs.Count; i++)
            AddListener(i);
        Switch(defaultTab);

        void AddListener(int index) => tabs[index].button.onClick.AddListener(() => Switch(index));
    }

    public void Switch(int to)
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            tabs[i].button.image.color = i == to ? enabled : disabled;
            tabs[i].button.SafeGetComponentInChildren<TMP_Text>().color = i == to ? disabled : enabled;
            tabs[i].panel.SetActive(i == to);
        }
    }
}