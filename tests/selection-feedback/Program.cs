using System.Text.Json;
using Tizen.NUI;
using Tizen.NUI.BaseComponents;

int checks=0;
void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
var frames=new List<object>();
foreach(float goal in new[]{1.035f,1.12f}){
 var view=new View();using var effect=new SelectionFeedback(view);
 effect.SetScale(1,false);effect.SetScale(goal,true);float previous=1;
 for(int ms=1;ms<=200;ms++){
  Animation.Advance(1);float scale=view.CurrentScale.X;
  Check(scale>=previous-1e-6&&scale<=goal+1e-6,"Overshoot or reversal");previous=scale;
  if(ms%8==0||ms==180)frames.Add(new{goal,ms,scale});
 }
 Check(Math.Abs(view.CurrentScale.X-goal)<1e-6,"Did not settle");
 Check(Animation.Live==0,"Completed animation leaked");
}
foreach(float goal in new[]{1.035f,1.12f})foreach(int interrupt in Enumerable.Range(1,179)){
 var view=new View();using var effect=new SelectionFeedback(view);
 effect.SetScale(goal,true);Animation.Advance(interrupt);float visible=view.CurrentScale.X;
 effect.SetScale(1,true);Check(Math.Abs(view.CurrentScale.X-visible)<1e-6,"Retarget jumped");
 Animation.Advance(180);Check(view.CurrentScale.X==1,"Reverse did not settle");
 Check(!view.CachedVectorDisposed,"Disposed View-owned CurrentScale");
}
foreach(int interval in new[]{1,4,8,16,33}){
 var view=new View();using var effect=new SelectionFeedback(view);
 for(int i=0;i<1000;i++){
  float before=view.CurrentScale.X;effect.SetScale(i%2==0?1.12f:1,true);
  Check(Math.Abs(view.CurrentScale.X-before)<1e-6,"Rapid navigation jumped");
  Check(Animation.Live<=1,"More than one animation on a card");Animation.Advance(interval);
 }
 effect.Complete();Check(view.CurrentScale.X==1,"Pause did not settle destination");
 effect.Dispose();effect.Dispose();Check(Animation.Live==0,"Dispose leaked");
}
Animation.DisableAnimation=true;
{
 var view=new View();using var effect=new SelectionFeedback(view);effect.SetScale(1.12f,true);
 Check(view.CurrentScale.X==1.12f&&Animation.Live==0,"Reduced motion ignored");
}
Animation.DisableAnimation=false;
Directory.CreateDirectory(".local");
File.WriteAllText(".local/focus-frame-samples.json",JsonSerializer.Serialize(frames));
Console.WriteLine($"PASS {checks} checks against actual SelectionFeedback.cs with a deterministic NUI test double. Native GPU/frame pacing remains untested.");

namespace Tizen.NUI {
 public class Vector3:IDisposable {
  public float X,Y,Z;public bool Disposed;
  public Vector3(float x,float y,float z){X=x;Y=y;Z=z;}
  public void Dispose(){Disposed=true;}
 }
 public class AlphaFunction:IDisposable {
  public enum BuiltinFunctions{EaseOutSine}
  public AlphaFunction(BuiltinFunctions f){}
  public void Dispose(){}
 }
 public class Animation:IDisposable {
  public enum EndActions{StopFinal}
  public EndActions EndAction;public int Duration;
  static double clock;static List<Animation> active=new();public static bool DisableAnimation;
  public static int Live=>active.Count;double start;Vector3 from,to;View view;
  public event EventHandler Finished;
  public void AnimateTo(View v,string property,Vector3 target,AlphaFunction easing){if(property!="Scale")throw new Exception();view=v;to=target;}
  public void Play(){var c=view.CurrentScale;from=new Vector3(c.X,c.Y,c.Z);start=clock;view.Active=this;active.Add(this);if(DisableAnimation)End();}
  public Vector3 Sample(){float t=(float)Math.Clamp((clock-start)/Duration,0,1);float e=(float)Math.Sin(Math.PI*.5*t);return new Vector3(from.X+(to.X-from.X)*e,from.Y+(to.Y-from.Y)*e,1);}
  public static void Advance(double ms){clock+=ms;foreach(var a in active.ToArray())if(clock-a.start>=a.Duration)a.End();}
  void End(){view.Scale=to;view.Active=null;active.Remove(this);Finished?.Invoke(this,EventArgs.Empty);}
  // Deliberately snap on Stop: production code must preserve the visible snapshot.
  public void Stop(){view.Scale=to;view.Active=null;active.Remove(this);}
  public void Dispose(){active.Remove(this);}
 }
}
namespace Tizen.NUI.BaseComponents {
 public class View {
  Vector3 scale=new Vector3(1,1,1),cached=new Vector3(1,1,1);public Animation Active;
  public bool CachedVectorDisposed=>cached.Disposed;
  public Vector3 Scale {get=>scale;set=>scale=new Vector3(value.X,value.Y,value.Z);}
  public Vector3 CurrentScale {get {if(cached.Disposed)throw new Exception("Owned vector disposed");var v=Active?.Sample()??scale;cached.X=v.X;cached.Y=v.Y;cached.Z=v.Z;return cached;}}
 }
}

public sealed class SelectionReview:IDisposable {public static int Budget;public SelectionReview(View view,float target){}public void Dispose(){}}
