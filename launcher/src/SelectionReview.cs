using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Tizen.NUI.BaseComponents;

// Opt-in, finite diagnostic of this app's render properties, not a display-FPS meter.
public sealed class SelectionReview : IDisposable
{
 public static int Budget;
 static int serial;
 readonly View view;
 readonly float target;
 readonly Stopwatch clock=Stopwatch.StartNew();
 readonly List<object> samples=new List<object>();
 readonly string path;
 Tizen.NUI.Timer timer;
 bool saved;
 public SelectionReview(View view,float target)
 {
  this.view=view;this.target=target;
  path="/tmp/quiet-home-selection-review-"+DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+"-"+(serial++)+".json";
  Sample();timer=new Tizen.NUI.Timer(8);timer.Tick+=(s,e)=>{
   Sample();if(clock.Elapsed.TotalMilliseconds<260)return true;
   Save("settled");return false;
  };timer.Start();
 }
 void Sample()
 {
  var scale=view.CurrentScale;var position=view.Position2D;var size=view.Size2D;
  samples.Add(new{ms=clock.Elapsed.TotalMilliseconds,scale=scale.X,x=position.X,y=position.Y,width=size.Width,height=size.Height});
 }
 void Save(string reason)
 {
  if(saved)return;saved=true;
  var snapshot=new{target,reason,samples=samples.ToArray(),scope="Native render-property samples; not proof of displayed FPS"};
  Task.Run(()=>{try{File.WriteAllText(path,JsonSerializer.Serialize(snapshot));}catch{}});
 }
 public void Dispose(){if(timer==null)return;timer.Stop();timer.Dispose();timer=null;if(!saved){Sample();Save("interrupted");}}
}
