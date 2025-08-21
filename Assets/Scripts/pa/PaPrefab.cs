using System;
using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using UnityEngine;

public sealed class PaPrefab
{
    public string name = "new prefab"; //n
    public string preview = string.Empty;
    public int offset;
    public List<PaObject> objects = new(200);
    public int type = 0;

    public JSONObject ToJSON()
    {
        JSONObject prefab = new();
        prefab.Add("n", name);
        prefab.Add("preview", preview);
        prefab.Add("o", offset);
        JSONArray objs = new();
        foreach (var i in objects) objs.Add(i.ToJSON());
        prefab.Add("objs", objs);
        prefab.Add("t", type);
        return prefab;
    }
}
