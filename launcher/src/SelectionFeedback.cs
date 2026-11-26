using System;
using Tizen.NUI;
using Tizen.NUI.BaseComponents;

// Animate only the render transform. Layout and the attached outline stay together.
public sealed class SelectionFeedback : IDisposable
{
 public const int DurationMs=180;
 readonly View view;
 Animation motion;
 float destination=1f;
 SelectionReview review;
 EventHandler finished;
 public SelectionFeedback(View target){view=target;}
 public void SetScale(float target,bool animate)
 {
  StopAtVisibleScale();destination=target;
  if(!animate){view.Scale=new Vector3(target,target,1);return;}
  var animation=new Animation{Duration=DurationMs,EndAction=Animation.EndActions.StopFinal};
  using(var easing=new AlphaFunction(AlphaFunction.BuiltinFunctions.EaseOutSine))
   animation.AnimateTo(view,"Scale",new Vector3(target,target,1),easing);
  motion=animation;
  finished=(sender,args)=>{
   if(motion!=animation)return;
   animation.Finished-=finished;motion=null;finished=null;animation.Dispose();
  };
  animation.Finished+=finished;
  // NUI's Play also respects its system-wide DisableAnimation setting.
  animation.Play();
  if(target>1f&&SelectionReview.Budget>0){SelectionReview.Budget--;review=new SelectionReview(view,target);}
 }
 void StopAtVisibleScale()
 {
  review?.Dispose();review=null;
  if(motion==null)return;
  // CurrentScale is a cached vector owned by View: copy its values; never dispose it.
  var visible=view.CurrentScale;float x=visible.X,y=visible.Y,z=visible.Z;
  motion.Finished-=finished;motion.Stop();motion.Dispose();motion=null;finished=null;
  view.Scale=new Vector3(x,y,z);
 }
 public void Complete(){StopAtVisibleScale();view.Scale=new Vector3(destination,destination,1);}
 public void Dispose(){StopAtVisibleScale();}
}
