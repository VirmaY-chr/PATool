using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

public class TextTyper : MonoBehaviour
{
    TMP_InputField line, cursor, breaks;
    void Start()
    {
        line = gameObject.FindByPath<TMP_InputField>(".this/input/line");
        cursor = gameObject.FindByPath<TMP_InputField>(".this/input/cursor");
        breaks = gameObject.FindByPath<TMP_InputField>(".this/input/breaks");
        gameObject.FindByPath<Button>(".this/input/begin").onClick.AddListener(() => StartCoroutine(Execute()));

    }

    IEnumerator Execute()
    {
        StringBuilder output = new();
        output.Append($"<line-height={breaks.text}>");
        for (int i = 0; i < line.text.Length; i++)
        {
            output.Append(line.text[..(i + 1)]);
            if (i < line.text.Length - 1)
            {
                if (cursor.text.Length > 0) output.Append(cursor.text);
                output.Append('\n');
            }
        }

        System.Windows.Forms.Clipboard.SetData(System.Windows.Forms.DataFormats.Text, output.ToString());
        yield return null;
    }
    //	new string name = "Made By Text Typer";
    //	int type = 6, depth = 15, objType = 2, layer = 0, cspace  = 1; 
    //	float delay, charDur, posInDur, posOutDur;
    //	float inDur, outDur;
    //	//pos
    //	Vector2 posInSt = Vector2.left, posInEnd = Vector2.zero, posOutSt = Vector2.zero, posOutEnd = Vector2.Right;
    //	Ease posEaseIn = Ease.OutSine, posEaseOut = Ease.InSine;
    //	//scale
    //	Vector2 scInSt = Vector2.zero, scInEnd = Vector2.one, scOutSt = Vector2.one, scOutEnd = Vector2.zero;
    //	Ease scEaseIn = Ease.OutSine, scEaseOut = Ease.InSine;
    //	//rot
    //	float rotInSt = 0, rotInEnd = 0, rotOutSt = 0, rotOutEnd = 0;
    //	Ease rotEaseIn = Ease.OutSine, rotEaseOut = Ease.InSine;
    //	//col
    //	bool fadeIn = true, fadeOut = true;
    //	int alphaColor = 8, opColor = 0;
    //	Ease colEaseIn = Ease.OutSine, colEaseOut = Ease.InSine;
    //
    //	string input = "Test Text Typing... Gosh I'm So Tired";
    //	string prefab;
    //
    //
    //	string RandomSym(){
    //		char[] syms = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789/_-+=*&?$#@%()^Ã▢▣▤▥▦▧▨▩▪▫▬▭▮▯▰▱▲△▴▵▶▷▸▹►▻▼▽▾▿◀◁◂◃◄◅◆◇◈◉◊○◌◍◎●◐◑◒◓◔◕◖◗◘◙◚◛◜◝	◞◟◠◡◢◣◤◥◦◧◨◩◪◫◬◭◮◯◰◱◲◳◴◵◶◷◸◹◺◻◼◽◾◿".ToCharArray();
    //		string output = string.Empty;
    //		for(int i = 0; i < 16; i++) output += syms[Random.Range(0, syms.Length - 1)];
    //		return output;
    //	}
    //
    //	void BuildPrefab(){
    //		string baseId = RandomSym();
    //		
    //		prefab = $"\{";
    //		prefab += $"\"name\":\"{name}\",";
    //		prefab += $"\"type\":\"{type}\",";
    //		prefab += $"\"offset\":\"0\",";
    //		prefab += $"\"objects\":[";
    //		//base object
    //		prefab += $"\{";
    //		prefab += $"\"id\":\"{baseId}\",";
    //		prefab += $"\"pt\":\"111\",";
    //		prefab += $"\"p\":\"\",";
    //		prefab += $"\"d\":\"{depth}\",";
    //		prefab += $"\"ot\":3,";
    //		prefab += $"\"st\":\"0\",";
    //		prefab += $"\"name\":\"{name}_base\",";
    //		prefab += $"\"shape\":\"0\",";
    //		prefab += $"\"akt\":\"0\",";
    //		prefab += $"\"ako\":0,";
    //		prefab += $"\"o\":\{\"x\":\"0\",\"y\":\"0\"\},";
    //		prefab += $"\"ed\":\{";
    //		prefab += $"\"shrink\":\"True\",";
    //		prefab += $"\"bin\":\"0",";
    //		prefab += $"\"layer\":\"{layer}\"\},";
    //		prefab += $"\"events\":\{";
    //		prefab += $"\"pos\":[{";
    //		prefab += $"\"t\":\"0\",";
    //		prefab += $"\"x\":\"0\",";
    //		prefab += $"\"y\":\"0\"}],";
    //		prefab += $"\"sca\":[{";
    //		prefab += $"\"t\":\"0\",";
    //		prefab += $"\"x\":\"1\",";
    //		prefab += $"\"y\":\"1\"}],";
    //		prefab += $"\"rot\":[{";
    //		prefab += $"\"t\":\"0\",";
    //		prefab += $"\"x\":\"0\"}],";
    //		prefab += $"\"col\":[{";
    //		prefab += $"\"t\":\"0\",";
    //		prefab += $"\"x\":\"0\"}]";
    //		prefab += $"}";
    //		prefab += $"},";
    //		//characters
    //		for(int i = 0; i < input.Length; i++)
    //		{
    //			float posx = (-(input.Length / 2) + i) * cspace;
    //			
    //			prefab += $"\{";
    //			prefab += $"\"id\":\"{RandomSym()}\",";
    //			prefab += $"\"pt\":\"111\",";
    //			prefab += $"\"p\":\"{baseId}\",";
    //			prefab += $"\"d\":\"{depth}\",";
    //			prefab += $"\"ot\":2,";
    //			prefab += $"\"st\":\"{i * delay}\",";
    //			prefab += $"\"text\":\"{input[i]}\",";
    //			prefab += $"\"name\":\"{name}_{input[i]}\",";
    //			prefab += $"\"shape\":\"4\",";
    //			prefab += $"\"akt\":\"0\",";
    //			prefab += $"\"ako\":0,";
    //			prefab += $"\"o\":\{\"x\":\"0\",\"y\":\"0\"\},";
    //			prefab += $"\"ed\":\{";
    //			prefab += $"\"shrink\":\"True\",";
    //			prefab += $"\"bin\":\"1\",";
    //			prefab += $"\"layer\":\"{layer}\"\},";
    //			prefab += $"\"events\":\{";
    //			//pos
    //			prefab += $"\"pos\":[";
    //				//zero
    //			prefab += $"\{\"t\":\"0\",";
    //			prefab += $"\"x\":\"{posx + posInSt.x}\",";
    //			prefab += $"\"y\":\"{posInSt.y}\"},";
    //				//in
    //			prefab += $"\{\"t\":\"{inDur}\",";
    //			prefab += $"\"x\":\"{posx + posInEnd.x}\",";
    //			prefab += $"\"y\":\"{posInEnd.y}\",";
    //			prefab += $"\"ct\":\"{posEaseIn}\"},";
    //				//dur
    //			prefab += $"\{\"t\":\"{inDur + charDur}\",";
    //			prefab += $"\"x\":\"{posx + posOutSt.x}\",";
    //			prefab += $"\"y\":\"{posOutSt.y}\",";
    //			prefab += $"\"ct\":\"InOutSine\"},";
    //				//out
    //			prefab += $"\{\"t\":\"{inDur + charDur + outDur}\",";
    //			prefab += $"\"x\":\"{posx + posOutEnd.x}\",";
    //			prefab += $"\"y\":\"{posOutEnd.y}\",";
    //			prefab += $"\"ct\":\"{posEaseOut}\"}";
    //			prefab += "],";
    //			//scale
    //			prefab += $"\"sca\":[";
    //				//zero
    //			prefab += $"\{\"t\":\"0\",";
    //			prefab += $"\"x\":\"{scInSt.x}\",";
    //			prefab += $"\"y\":\"{scInSt.y}\"},";
    //				//in
    //			prefab += $"\{\"t\":\"{inDur}\",";
    //			prefab += $"\"x\":\"{scInEnd.x}\",";
    //			prefab += $"\"y\":\"{scInEnd.y}\",";
    //			prefab += $"\"ct\":\"{scEaseIn}\"},";
    //				//dur
    //			prefab += $"\{\"t\":\"{inDur + charDur}\",";
    //			prefab += $"\"x\":\"{scOutSt.x}\",";
    //			prefab += $"\"y\":\"{scOutSt.y}\",";
    //			prefab += $"\"ct\":\"InOutSine\"},";
    //				//out
    //			prefab += $"\{\"t\":\"{inDur + charDur + outDur}\",";
    //			prefab += $"\"x\":\"{scOutEnd.x}\",";
    //			prefab += $"\"y\":\"{scOutEnd.y}\",";
    //			prefab += $"\"ct\":\"{scEaseOut}\"}";
    //			prefab += "],";
    //			//rotation
    //			prefab += $"\"rot\":[";
    //				//zero
    //			prefab += $"\{\"t\":\"0\",";
    //			prefab += $"\"y\":\"{rotInSt.x}\"},";
    //				//in
    //			prefab += $"\{\"t\":\"{inDur}\",";
    //			prefab += $"\"x\":\"{rotInEnd.x}\",";
    //			prefab += $"\"ct\":\"{rotEaseIn}\"},";
    //				//dur
    //			prefab += $"\{\"t\":\"{inDur + charDur}\",";
    //			prefab += $"\"x\":\"{rotOutSt.x}\",";
    //			prefab += $"\"ct\":\"InOutSine\"},";
    //				//out
    //			prefab += $"\{\"t\":\"{inDur + charDur + outDur}\",";
    //			prefab += $"\"x\":\"{rotOutEnd.x}\",";
    //			prefab += $"\"ct\":\"{rotEaseOut}\"}";
    //			prefab += "],";
    //			//color
    //			prefab += $"\"col\":[";
    //				//zero
    //			prefab += $"\{\"t\":\"0\",";
    //			prefab += $"\"x\":\"{fadeIn? alphaColor : opColor}\"},";
    //				//in
    //			if(fadeIn){
    //				prefab += $"\{\"t\":\"{inDur}\",";
    //				prefab += $"\"x\":\"{opColor}\",";
    //				prefab += $"\"ct\":\"{colEaseIn}\"},";
    //			}			
    //				//dur
    //			if(fadeOut){
    //				prefab += $"\{\"t\":\"{inDur + charDur}\",";
    //				prefab += $"\"x\":\"{opColor}\",";
    //				prefab += $"\"ct\":\"InOutSine\"},";
    //			}
    //				//out
    //			prefab += $"\{\"t\":\"{inDur + charDur + outDur}\",";
    //			prefab += $"\"x\":\"{fadeOut? alphaColor : opColor}\",";
    //			prefab += $"\"ct\":\"{colEaseOut}\"}";
    //			prefab += "]}}";
    //			if(i != input.Length - 1) prefab += ",";
    //		}
    //		prefab += $"]}";
    //	}
}
