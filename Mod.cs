using System.IO;
using UnityEngine;
using Game;
using Game.Modding;
using ModCommon;

namespace FpsMeter {
  [System.Serializable] public class Settings { public bool showOnStart=false; public int samples=120; public float winX=940f, winY=80f; }
  static class P { public static string Dir => Path.Combine(Application.persistentDataPath,"Mods","FpsMeter");
                   public static string Json => Path.Combine(Dir,"settings.json"); }

  public class Mod : IMod {
    GameObject go;
    public void OnLoad(UpdateSystem us){ if(go==null){ go=new GameObject("FpsMeterUI"); Object.DontDestroyOnLoad(go); go.AddComponent<UI>(); } }
    public void OnDispose(){ if(go!=null){ Object.Destroy(go); go=null; } }
  }

  public class UI : MonoBehaviour {
    static UI inst; static bool latchedSet=false, latched=false;
    public static bool Visible{ get=> inst?inst._vis:(latchedSet?latched:false);
                                set{ if(inst) inst._vis=value; else { latched=value; latchedSet=true; } } }

    Settings s = new Settings();
    Rect win = new Rect(940,80,300,150);
    float[] buf; int idx; bool _vis=false;

    void Awake(){ inst=this; Directory.CreateDirectory(P.Dir); s=Load();
      _vis = latchedSet? latched : s.showOnStart; win.x=s.winX; win.y=s.winY; buf=new float[Mathf.Clamp(s.samples,30,300)]; }
    void OnDestroy(){ if(inst==this) inst=null; }

    void Update(){ if (Input.GetKeyDown(KeyCode.F8)) _vis=!_vis; buf[idx++%buf.Length]=Time.unscaledDeltaTime; }

    void OnGUI(){
      if(!_vis){ /* hosted-inline */ /* ClickBlocker.SetZone("FpsMeter", Rect.zero, false); */ return; }
// [hosted] ClickBlocker.SetZone("FpsMeter", win, true);

      win = GUI.Window(58001, win, id=>{
        float sum=0f; int n=0; foreach(var dt in buf){ if(dt>0){ sum+=dt; n++; } }
        float avg=(n>0?sum/n:0.0167f);
ModCommon.ImGuiBlockerShim.Mark("FpsMeter", win); float fps=(avg>0?1f/avg:0f); float ms=avg*1000f;

        GUILayout.Label($"FPS: {fps:0.0}   ({ms:0.0} ms)");
        GUILayout.Label($"Samples: {buf.Length}");
        GUILayout.BeginHorizontal(); if(GUILayout.Button("30")) ReBuf(30); if(GUILayout.Button("120")) ReBuf(120); if(GUILayout.Button("240")) ReBuf(240); GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        s.showOnStart = GUILayout.Toggle(s.showOnStart, " Show on start");
        if(GUILayout.Button("Save")) Save(s);
        if(GUILayout.Button("Close (F8)")) _vis=false;
        GUILayout.EndHorizontal();

        GUI.DragWindow();
      }, "FpsMeter (F8)");

      s.winX = win.x; s.winY = win.y;
    }

    void ReBuf(int sz){ var nb=new float[sz]; for(int i=0;i<nb.Length && i<buf.Length;i++) nb[i]=buf[i]; buf=nb; idx=0; s.samples=sz; }
    Settings Load(){ try{ if(File.Exists(P.Json)) return JsonUtility.FromJson<Settings>(File.ReadAllText(P.Json)) ?? new Settings(); }catch{} return new Settings(); }
    void Save(Settings t){ try{ Directory.CreateDirectory(P.Dir); File.WriteAllText(P.Json, JsonUtility.ToJson(t,true)); }catch{} }
  }
}


