using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public delegate void TryInvokeCallback();

public static class VirmayToolkit
{
    // RANDOM ===================================================================================================
    static System.Random random = new System.Random();
    public static int RandomInt() => random.Next(int.MinValue, int.MaxValue);
    public static int RandomInt(int length) => random.Next(0, 10 * length - 1);
    public static short RandomShort() => (short)random.Next(short.MinValue, short.MaxValue);
    public static short RandomShort(int length) => (short)random.Next(0, 10 * length - 1);
    public static string RandomString(int length)
    {
        StringBuilder idd = new StringBuilder();
        string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        int lettersLength = letters.Length;
        for (int i = 0; i < length; i++)
            idd.Append(letters[random.Next(0, lettersLength)]);
        return idd.ToString();
    }

    // INVOKABLES ===================================================================================================
    public static bool TryInvoke(this System.Object _, TryInvokeCallback invoke)
    {
        try { invoke(); return true; }
        catch (Exception) { return false; }
    }


    // LIST ===================================================================================================
    public static T AddInFreeSlot<T>(this List<T> list, T newItem)
    {
        for (int i = 0; i < list.Count; i++)
            if (list[i] == (null))
            {
                list[i] = newItem;
                return newItem;
            }
        list.Add(newItem);
        return newItem;
    }
    public static bool TryFind<T>(this List<T> list, Predicate<T> pred, out T output)
    {
        output = list.Find(pred);
        return output != null;
    }

    // ARRAY ===================================================================================================
    //public static void FindNull<T>(this T[] list, T replace)
    //{
    //    for (int i = 0; i < list.Length; i++)
    //        if (list[i].Equals(null))
    //        {
    //            list[i] = replace;
    //            return;
    //        }
    //    list = list.Add(default);
    //    list[list.Length - 1] = replace;
    //    return;
    //}

    public static bool IsNullOrEmpty<T>(this T[] a)
    {
        if (a == null) return true;
        if (a.Length == 0) return true;
        return false;
    }

    public static void ChangeLength<T>(this T[] array, int newLength)
    {
        T[] newArray = new T[newLength];
        for (int i = 0; i < newLength; i++)
            if (i <= array.Length - 1)
                newArray[i] = array[i];
            else return;
        return;
    }

    public static bool Contains<T>(this T[] array, T item)
    {
        for (int i = 0; i < array.Length; i++) if (array[i].Equals(item)) { return true; }
        return false;
    }

    // STRING ===================================================================================================
    public static bool ContainsLetters(this string str)
    {
        for (int i = 0; i < str.Length; i++)
            if (char.IsLetter(str[i])) return true;
        return false;
    }
    public static bool ContainsSymbols(this string str)
    {
        for (int i = 0; i < str.Length; i++)
            if (char.IsSymbol(str[i])) return true;
        return false;
    }
    public static char GetLastChar(this string str) => str[str.Length - 1];


    // PARSE ===================================================================================================
    public static byte ToByte(this bool value) => value ? (byte)1 : (byte)0;
    public static int ToInt(this bool value) => value ? 1 : 0;
    public static float ToFloat(this bool value) => value ? 1f : 0f;
    public static bool ToBool(this float value) => (int)value != 0;
    public static bool ToBool(this int value) => value != 0;

    // MATH ===================================================================================================
    public static float Progress01(float value, float maxValue) => value / maxValue;
    public static float Progress(float value, float maxValue, float maxProgress) => (value / maxValue) * maxProgress;
    public static bool InBetween(float v, float a, float b) => v >= a && v <= b;
    public static bool InBetweenButNotEqual(float v, float a, float b) => v > a && v < b;
    public static float VectorToAngle(Vector2 v) => (Mathf.Atan2(v.y, v.x)) * (180f / Mathf.PI);
    public static (float, string) ConvertBytes(long size)
    {
        double value = size;
        string unit;
        const int inKb = 1024;
        const int inMb = 1048576;
        const int inGb = 1073741824;

        if (value >= inGb)
        {
            value /= inGb;
            unit = "GB";
        }
        else if (value >= inMb)
        {
            value /= inMb;
            unit = "MB";
        }
        else if (value >= inKb)
        {
            value /= inKb;
            unit = "KB";
        }
        else unit = "B";

        return ((float)Math.Round(value, 2), unit);
    }

    //IO ===================================================================
    public static string LevelUpPath(string path)
    {
        var nodes = path.Split('/', System.StringSplitOptions.RemoveEmptyEntries);
        string newPath = string.Empty;
        try
        {
            for (int i = 0; i < nodes.Length - 1; i++) newPath += $"{nodes[i]}/";
        }
        catch (IndexOutOfRangeException) { return string.Empty; }
        return newPath;
    }

    //=================================================================================================================================
    //UNITY  ===============================================================
    //=================================================================================================================================

#if UNITY_2017_1_OR_NEWER
    public static Camera nativeCamera
    {
        get
        {
            if (m_nativecamera == null)
            {
                m_nativecamera = Camera.main;
                return m_nativecamera;
            }
            else return m_nativecamera;
        }
    }
    static Camera m_nativecamera;

    public static bool isInEditor { get { if (SceneManager.GetActiveScene().name == "Editor") return true; return false; } private set { } }

    // COMPONENTS ===================================================================================================
    public static T SafeGetComponent<T>(this Component g) => g.TryGetComponent(out T c) ? c : default;
    public static T SafeGetComponent<T>(this GameObject g) => g.TryGetComponent(out T c) ? c : default;
    public static bool TryGetComponentInChildren<T>(this Component g, out T output)
    {
        foreach (Transform i in g.transform)
            if (i.TryGetComponent(out output)) return true;
        output = default;
        return false;
    }
    public static T SafeGetComponentInChildren<T>(this Component g)
    {
        if (g.transform.TryGetComponentInChildren(out T c)) return c;
        return default;
    }

    // GAMEOBJECT ===================================================================================================
    public static GameObject FindByPath(this UnityEngine.GameObject o, string path)
    {
        string[] splits = path.Split('/');
        Transform obj = null;

        if (splits[0] != ".this")
        {
            foreach (var ii in SceneManager.GetActiveScene().GetRootGameObjects())
                if (ii.name == splits[0]) { obj = ii.transform; break; }
        }
        else obj = o.transform;

        for (int i = 1; i < splits.Length; i++)
        {
            if (!obj)
            {
                Debug.LogException(new InvalidPathException($"GameObject \"{splits[i - 1]}\" does not exist."));
                return null;
            }
            else obj = obj.Find(splits[i]);
        }
        if (!obj)
        {
            Debug.LogException(new InvalidPathException($"GameObject \"{splits[splits.Length - 1]}\" does not exist."));
            return null;
        }
        return obj.gameObject;
    }

    public static T FindByPath<T>(this UnityEngine.GameObject o, string path)
    {
        string[] splits = path.Split('/');
        Transform obj = null;

        if (splits[0] != ".this")
        {
            foreach (var ii in SceneManager.GetActiveScene().GetRootGameObjects())
                if (ii.name == splits[0]) { obj = ii.transform; break; }
        }
        else obj = o.transform;

        for (int i = 1; i < splits.Length; i++)
        {
            if (!obj)
            {
                Debug.LogException(new InvalidPathException($"GameObject \"{splits[i - 1]}\" does not exist."));
                return default;
            }
            else obj = obj.Find(splits[i]);
        }
        if (!obj)
        {
            Debug.LogException(new InvalidPathException($"GameObject \"{splits[splits.Length - 1]}\" does not exist."));
            return default;
        }
        return obj.gameObject.SafeGetComponent<T>();
    }
    class InvalidPathException : Exception { public InvalidPathException(string message) : base(message) { } }

    // TRANSFORM ===================================================================================================
    public static int ChildCountActive(this Transform Transform)
    {
        int c = 0;
        foreach (Transform i in Transform)
            if (i.gameObject.activeSelf)
                c++;
        return c;
    }

    public static Vector2 ScreenToRectLocalPoint(this RectTransform rect, Camera camera, Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, camera, out Vector2 result);
        return result;
    }
    public static Vector3 ScreenToRectWorldPoint(this RectTransform rect, Camera camera, Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, screenPoint, camera, out Vector3 result);
        return result;
    }


    public static Vector2 TransformPointWithMatrix2D(this Transform t, Vector2 point)
    {
        //set this transform to IterTransform
        Transform iterTransform = t;
        Matrix4x4 matrix = TransformMatrix(t);
        //apply result matrix to vertexes
        return matrix.MultiplyPoint3x4(point);
    }
    public static Vector3 TransformPointWithMatrix(this Transform t, Vector3 point)
    {
        //set this transform to IterTransform
        Transform iterTransform = t;
        Matrix4x4 matrix = TransformMatrix(t);
        //apply result matrix to vertexes
        return matrix.MultiplyPoint3x4(point);
    }

    public static Vector2[] TransformPointsWithMatrix2D(this Transform t, params Vector2[] points)
    {
        var tPoints = new Vector2[points.Length];
        //set this transform to IterTransform
        Transform iterTransform = t;
        Matrix4x4 matrix = TransformMatrix(t);
        //apply result matrix to vertexes
        for (int i = 0; i < points.Length; i++)
            tPoints[i] = matrix.MultiplyPoint3x4(points[i]);
        return tPoints;
    }
    public static Vector3[] TransformPointsWithMatrix(this Transform t, params Vector3[] points)
    {
        var tPoints = new Vector3[points.Length];
        //set this transform to IterTransform
        Transform iterTransform = t;
        Matrix4x4 matrix = TransformMatrix(t);
        //apply result matrix to vertexes
        for (int i = 0; i < points.Length; i++)
            tPoints[i] = matrix.MultiplyPoint3x4(points[i]);
        return tPoints;
    }
    public static Vector3[] TransformSquareWithMatrix(this Transform t, Vector3 position, Vector3 scale, bool centerPivot = false)
    {
        Vector2 tPosition = position, tScale = scale;

        return centerPivot ? t.TransformPointsWithMatrix(new Vector3[]
        {
            tPosition + new Vector2(tScale.x, tScale.y),
            tPosition + new Vector2(tScale.x, -tScale.y),
            tPosition + new Vector2(-tScale.x, -tScale.y),
            tPosition + new Vector2(-tScale.x, tScale.y),
            tPosition + new Vector2(tScale.x, tScale.y),
        }) : t.TransformPointsWithMatrix(new Vector3[]
        {
            tPosition,
            tPosition + new Vector2(tScale.x, 0),
            tPosition + new Vector2(tScale.x, -tScale.y),
            tPosition + new Vector2(0, -tScale.y),
            tPosition
        })
        ;
    }

    // public static void DrawPolygon(Color color, params Vector3[] points)
    // {
    //     for (int i = 1; i < points.Length; i++)
    //         UnityEditor.Handles.DrawLine(points[i - 1], points[i], );
    // }

    static Matrix4x4 TransformMatrix(Transform t)
    {
        Transform iterTransform = t;
        Matrix4x4 matrix = Matrix4x4.identity;
        Matrix4x4 matrixToMultiply = Matrix4x4.identity;

        //multiply all parents matrixes
        while (iterTransform)
        {
            matrixToMultiply.SetTRS(iterTransform.localPosition, iterTransform.localRotation, iterTransform.localScale);
            matrix = matrixToMultiply * matrix;

            iterTransform = iterTransform.parent;
        }

        return matrix;
    }



    public static void MoveLocalX(this Transform Transform, float x) => Transform.localPosition = new Vector3(x, Transform.localPosition.y, Transform.localPosition.z);
    public static void MoveLocalY(this Transform Transform, float y) => Transform.localPosition = new Vector3(Transform.localPosition.x, y, Transform.localPosition.z);
    public static void MoveLocalZ(this Transform Transform, float z) => Transform.localPosition = new Vector3(Transform.localPosition.x, Transform.localPosition.y, z);

    // TMP UI ===================================================================================================
    public static void SetValueByString(this TMP_Dropdown dd, string input, bool andNotify = false)
    {
        for (int i = 0; i < dd.options.Count; i++)
        {
            if (dd.options[i].text == input)
            {
                if (!andNotify)
                    dd.SetValueWithoutNotify(i);
                else dd.value = i;
                break;
            }
        }
    }
    public static void SetEnable(this CanvasGroup cg, bool boolean)
    {
        cg.alpha = boolean.ToInt();
        cg.blocksRaycasts = boolean;
    }

    // PARSE ===================================================================================================
    public static Color SetAlpha(this Color c, float a)
    {
        c = new Color(c.r, c.g, c.b, a);
        return c;
    }

    //public static Sprite DrawWaveform(this Sprite sprite, AudioClip clip, int width, int height, Color foreground)
    //{
    //    width = Mathf.Clamp(width, 0, 16384);
    //    int halfheight = height / 2;
    //    float heightscale = (float)height * 0.75f;

    //    Texture2D tex = new Texture2D(width, height, TextureFormat.Alpha8, false, true) { filterMode = FilterMode.Point };
    //    float[] waveform = new float[width];

    //    int sampleSize = clip.samples * clip.channels;
    //    float[] samples = new float[sampleSize];
    //    clip.GetData(samples, 0);

    //    int packSize = (sampleSize / width);
    //    for (int w = 0; w < width; w++)
    //        waveform[w] = Mathf.Abs(samples[w * packSize]);

    //    for (int x = 0; x < width; x++)
    //        for (int y = 0; y < height; y++)
    //            tex.SetPixel(x, y, new Color(0, 0, 0, 0));

    //    for (int x = 0; x < width; x++)
    //        for (int y = 0; y < waveform[x] * heightscale; y++)
    //        {
    //            tex.SetPixel(x, halfheight + y, foreground);
    //            tex.SetPixel(x, halfheight - y, foreground);
    //        }

    //    tex.Apply();

    //    sprite = Sprite.Create(tex, new Rect() { width = tex.width, height = tex.height }, Vector2.zero, 100, 1, SpriteMeshType.Tight, Vector4.zero, false);
    //    return sprite;

    //}

#endif
}

public static class Colors
{
    public static Color orange = new Color(255, 127, 0);
    public static Color transparent = new Color(1, 1, 1, 0);
}