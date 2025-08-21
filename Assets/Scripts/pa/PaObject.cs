using System;
using System.Collections.Generic;
using System.Numerics;
using SimpleJSON;

public sealed class PaObject
{
    public readonly int id = new Random().Next();             //id
    public PaObject parent;           //parent
    public int autokillType = 1;      //ak_t
    public int autokillOffset = 5;    //ak_o
    public int objectType = 4;        //ot
    public string name = "new object";               //n
    public int gradientRadius;        //gr   no need
    public int gradientScale;         //gs   no need
    public Vector2 origin = Vector2.Zero;
    public int bin = 0;
    //EVENTS
    public List<Keyframe>[] keyframes = new List<Keyframe>[4] //e
    {
        new() {new Keyframe(0, 0, 0), },  //k
        new() {new Keyframe(0, 0.5f, 0.5f), },
        new() {new Keyframe(0, 0, 0), },
        new() {new Keyframe(0, 0, 100), },
    };
    public bool parentPos = true, parentSc = true, parentRot = true; //p_t
    public float startTime; //st
    public int depth;       //d

    public JSONObject ToJSON()
    {
        JSONObject obj = new();
        obj.Add("id", id.ToString());
        if (parent != null) obj.Add("p_id", parent.id.ToString());
        obj.Add("ak_t", autokillType);
        obj.Add("ak_o", autokillOffset);
        obj.Add("ot", objectType);
        obj.Add("n", name);
        var og = new JSONObject();
        og.Add("x", origin.X);
        og.Add("y", origin.Y);
        if (origin == Vector2.Zero) obj.Add("o", og);
        obj.Add("gr", gradientRadius);
        obj.Add("gs", gradientScale);
        var editor = new JSONObject();
        if (bin > 0) editor.Add("b", bin);
        obj.Add("e", editor);
        JSONArray e = new();
        for (int i = 0; i < keyframes.Length; i++)
        {
            var eEmp = new JSONObject();
            var k = new JSONArray();
            foreach (var keyframe in keyframes[i])
            {
                var kfObj = new JSONObject();
                if (keyframe.time > 0)
                    kfObj.Add("t", keyframe.time);
                JSONArray ev = new();
                ev.Add(keyframe.valueX);
                if (i == 0 || i == 1 || (i == 3 && keyframe.valueY > 100))
                    ev.Add(keyframe.valueY);
                kfObj.Add("ev", ev);
                k.Add(kfObj);
            }
            eEmp.Add("k", k);
            e.Add(eEmp);
        }
        obj.Add("e", e);
        obj.Add("p_t", $"{(parentPos ? 1 : 0)}{(parentSc ? 1 : 0)}{(parentRot ? 1 : 0)}");
        obj.Add("st", startTime);
        obj.Add("StartTimeLimited", startTime);
        if (depth != 20) obj.Add("d", depth);
        return obj;
    }
}

public struct Keyframe
{
    public float time;
    public float valueX;
    public float valueY;

    public Keyframe(float time, float valueX, float valueY)
    {
        this.time = time;
        this.valueX = valueX;
        this.valueY = valueY;
    }


}