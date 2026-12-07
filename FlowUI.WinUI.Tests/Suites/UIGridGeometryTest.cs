using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace FlowUI.WinUI.Tests;

// Black-box geometry tests. Reflection is confined to the internal test boundary;
// no production visibility changes or solver implementation helpers are required.
public static class UIGridGeometryTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;
    private const double Tolerance = 1e-10;
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly Assembly Assembly = typeof(UIFlexGrid).Assembly;
    private static Type TypeOf(string name) => Assembly.GetType("FlowUI.WinUI.Core.Component." + name, true)!;
    private static readonly Type BoundsType = TypeOf("GridSolver.UIGridAllocatedBounds");
    private static readonly Type InputType = TypeOf("GridSolver.UIGridAllocationInput");
    private static readonly Type StructureType = TypeOf("UIGridMemberStructure");
    private static readonly Type PreferencesType = TypeOf("UIGridMemberPreferences");
    private static readonly Type SolverType = TypeOf("GridSolver.UIGridAllocationSolver");
    private static readonly Type EffectiveType = TypeOf("UIGridEffectiveGeometry");

    private readonly record struct R(double L, double T, double Rgt, double B)
    {
        public double W => Rgt - L;
        public double H => B - T;
        public bool Area => W > 0 && H > 0;
    }
    private readonly record struct P(double X = 1, double Y = 1, double OX = 0, double OY = 0, bool GX = false, bool GY = false);
    private readonly record struct S(int Row, int Col, int Rows, int Cols, double X, double Y);

    public static TestResult Run()
    {
        var watch = Stopwatch.StartNew();
        _result = new TestResult("UIGrid Geometry");
        Group("I - Declarations and defaults", Declarations);
        Group("II - Ownership and reconciliation", Ownership);
        Group("III - Structure and preferences", Structure);
        Group("IV - Known allocations", Known);
        Group("V - Adversarial allocation", Adversarial);
        Group("VI - Extent and offset", Transformations);
        Group("VII - Greedy reclamation", Greedy);
        Group("VIII - Conditional participation", Conditions);
        _result.Duration = watch.Elapsed;
        return _result;
    }
    private static void Group(string name, Action action)
    {
        _section = new TestSection(name); _result.Sections.Add(_section);
        try { action(); } catch (Exception ex) { Check(false, $"Unexpected exception: {ex}"); }
    }
    private static void Check(bool ok, string name)
    {
        _section.Assertions.Add(new TestAssertion(name, ok));
        Debug.WriteLine($"[{(ok ? "PASS" : "FAIL")}] {name}");
    }
    private static void Case(string name, Action action)
    { try { action(); } catch (Exception ex) { Check(false, $"{name}: {ex}"); } }
    private static bool Throws<T>(Action action) where T : Exception
    { try { action(); return false; } catch (T) { return true; } }
    private static object Call(MethodInfo method, object? target, params object[] args)
    {
        try { return method.Invoke(target, args)!; }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        { ExceptionDispatchInfo.Capture(ex.InnerException).Throw(); throw; }
    }
    private static object Make(Type type, params object[] args) => Activator.CreateInstance(type, args)!;
    private static object Read(object obj, string name) => obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(obj)!;
    private static R Rect(object obj) => new((double)Read(obj,"Left"), (double)Read(obj,"Top"), (double)Read(obj,"Right"), (double)Read(obj,"Bottom"));
    private static R[] Rects(object obj) => ((IEnumerable)obj).Cast<object>().Select(Rect).ToArray();
    private static Array Pack<T>(Type type, IEnumerable<T> values, Func<T,object> convert)
    { var a = values.Select(convert).ToArray(); var result = Array.CreateInstance(type,a.Length); for(int i=0;i<a.Length;i++) result.SetValue(a[i],i); return result; }
    private static R[] Solve(params S[] s)
    {
        var input = Pack(InputType,s,v=>Make(InputType,Make(StructureType,v.Row,v.Col,v.Rows,v.Cols),v.X,v.Y));
        var result = Call(SolverType.GetMethod("Solve",BindingFlags.Static|BindingFlags.NonPublic)!,null,input);
        return Rects(Read(result,"Bounds"));
    }
    private static R[] Effective(R[] bounds, P[] p, bool[]? eligible = null)
    {
        var members = bounds.Select(_=>new UIElement()).ToArray();
        var b = Pack(BoundsType,bounds,v=>Make(BoundsType,v.L,v.T,v.Rgt,v.B));
        var prefs = Pack(PreferencesType,p,v=>Make(PreferencesType,1d,1d,v.X,v.Y,v.OX,v.OY,v.GX,v.GY));
        return Rects(Call(EffectiveType.GetMethod("Resolve",BindingFlags.Static|BindingFlags.NonPublic)!,null,members,b,prefs,eligible??members.Select(_=>true).ToArray()));
    }
    private static (UIElement[] Members,R[] Allocation,R[] Effective) Geometry(UIFlexGrid grid)
    {
        var result = Call(typeof(UIFlexGrid).GetMethod("ResolveGeometry",Hidden)!,grid);
        var t = result.GetType();
        return ((UIElement[])t.GetField("Item1")!.GetValue(result)!,Rects(Read(t.GetField("Item2")!.GetValue(result)!,"Bounds")),Rects(t.GetField("Item3")!.GetValue(result)!));
    }
    private static bool Near(double a,double b)=>double.IsFinite(a)&&Math.Abs(a-b)<=Tolerance;
    private static bool Near(R a,R b)=>Near(a.L,b.L)&&Near(a.T,b.T)&&Near(a.Rgt,b.Rgt)&&Near(a.B,b.B);
    private static void Expect(R[] actual,string name,params R[] expected)
    { Check(actual.Length==expected.Length,name+" count"); for(int i=0;i<Math.Min(actual.Length,expected.Length);i++) Check(Near(actual[i],expected[i]),$"{name} [{i}] expected {expected[i]}, actual {actual[i]}"); }
    private static bool Overlap(R a,R b)=>a.Area&&b.Area&&Math.Max(a.L,b.L)<Math.Min(a.Rgt,b.Rgt)&&Math.Max(a.T,b.T)<Math.Min(a.B,b.B);
    private static void Invariants(R[] r,string name)
    {
        Check(r.All(a=>double.IsFinite(a.L)&&double.IsFinite(a.T)&&double.IsFinite(a.Rgt)&&double.IsFinite(a.B)&&a.L>=0&&a.T>=0&&a.Rgt<=1&&a.B<=1&&a.W>=0&&a.H>=0),name+" strict containment and finite dimensions");
        Check(!r.SelectMany((a,i)=>r.Skip(i+1).Select(b=>Overlap(a,b))).Any(x=>x),name+" strict nonoverlap");
    }
    private static P Full()=>new(1,1);
    private static void Declarations()
    {
        var a=new UIElement(); var g=new UIFlexGrid(new[,]{{a}}); var m=g.GetGeometry(a);
        Check(m.WeightX==null&&m.WeightY==null&&m.ExtentX==null&&m.ExtentY==null&&m.OffsetX==null&&m.OffsetY==null&&m.GreedyX==null&&m.GreedyY==null,"All member overrides initially null");
        foreach(var v in new[]{-1d,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
        { Check(Throws<ArgumentException>(()=>m.WeightX=v),$"Reject weight {v}"); Check(Throws<ArgumentException>(()=>m.ExtentY=v),$"Reject extent {v}"); }
        foreach(var v in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity}) Check(Throws<ArgumentException>(()=>m.OffsetX=v),$"Reject offset {v}");
        m.OffsetX=-.25; Check(m.OffsetX==-.25,"Signed offset"); m.OffsetX=null;
        g.DefaultGeometry.ExtentX=.5; Expect(Geometry(g).Effective,"Inherited extent",new R(0,0,.5,1));
        m.ExtentX=.75; Expect(Geometry(g).Effective,"Override extent",new R(0,0,.75,1));
        m.ExtentX=null; Expect(Geometry(g).Effective,"Reset override",new R(0,0,.5,1));
    }
    private static void Ownership()
    {
        var a=new UIElement();var b=new UIElement();var g=new UIFlexGrid(new[,]{{a,b}});var m=g.GetGeometry(a);m.WeightX=3;m.GreedyY=true;
        g.SetOccupancy(new[,]{{a,a,b}}); Check(ReferenceEquals(m,g.GetGeometry(a)),"Retained metadata identity across span change");
        Check(m.WeightX==3&&m.GreedyY==true,"Retained declarations");
        Check(Throws<InvalidOperationException>(()=>g.GetGeometry(new UIElement())),"Foreign member rejected");
        var before=g.GetOccupancy();
        Check(Throws<InvalidOperationException>(()=>g.SetOccupancy(new[,]{{a,b},{b,a}})),"Invalid occupancy rejected");
        Check(g.GetOccupancy().Cast<UIElement>().SequenceEqual(before.Cast<UIElement>()),"Rejected occupancy unchanged");
        var clone=(UIFlexGrid)Call(typeof(UIElement).GetMethod("CloneCore",Hidden)!,g);var ca=clone.GetOccupancy()[0,0];
        Check(!ReferenceEquals(ca,a)&&!ReferenceEquals(clone.GetGeometry(ca),m)&&clone.GetGeometry(ca).WeightX==3,"Clone independent metadata");
        g.Remove(a);Check(Throws<InvalidOperationException>(()=>m.WeightX=4),"Detached metadata rejects writes");
        g.SetOccupancy(new[,]{{a,b}});Check(!ReferenceEquals(m,g.GetGeometry(a))&&g.GetGeometry(a).WeightX==null,"Reinsert fresh metadata");
    }
    private static void Structure()
    {
        var a=new UIElement();var b=new UIElement();var g=new UIFlexGrid(new[,]{{a,a,b}});var r=Geometry(g);
        Check(r.Members.SequenceEqual(new[]{a,b}),"Canonical distinct members");
        Expect(r.Allocation,"Span weights",new R(0,0,2d/3,1),new R(2d/3,0,1,1));
        g.DefaultGeometry.WeightX=1;Expect(Geometry(g).Allocation,"Default replaces span",new R(0,0,.5,1),new R(.5,0,1,1));
        g.GetGeometry(a).WeightX=3;Expect(Geometry(g).Allocation,"Member weight override",new R(0,0,.75,1),new R(.75,0,1,1));
    }
    private static void Known()
    {
        Expect(Solve(),"Empty");Expect(Solve(new S(0,0,1,1,1,1)),"Singleton",new R(0,0,1,1));
        Expect(Solve(new S(0,0,1,1,1,1),new S(0,1,1,1,3,1)),"Weighted row",new R(0,0,.25,1),new R(.25,0,1,1));
        Expect(Solve(new S(0,0,1,1,1,3),new S(1,0,1,1,1,1)),"Weighted column",new R(0,0,1,.75),new R(0,.75,1,1));
        Expect(Solve(new S(0,0,1,1,0,1),new S(0,1,1,1,1,1)),"Zero weight",new R(0,0,0,1),new R(0,0,1,1));
        Expect(Solve(new S(0,0,1,2,2,1),new S(1,0,1,1,1,1),new S(1,1,1,1,1,1)),"Spanning T",new R(0,0,1,.5),new R(0,.5,.5,1),new R(.5,.5,1,1));
    }
    private static void Adversarial()
    {
        foreach(var v in new[]{-1d,double.NaN,double.PositiveInfinity}) Check(Throws<ArgumentException>(()=>Solve(new S(0,0,1,1,v,1))),$"Invalid solver weight {v}");
        Check(Throws<ArgumentException>(()=>Solve(new S(0,0,0,1,1,1))),"Invalid span");
        Case("Extreme weights",()=>{var r=Solve(new S(0,0,1,1,double.MaxValue,1),new S(0,1,1,1,double.MaxValue,1));Expect(r,"Overflow-safe equal weights",new R(0,0,.5,1),new R(.5,0,1,1));});
        Case("Underflow",()=>{var r=Solve(new S(0,0,1,1,double.Epsilon,1),new S(0,1,1,1,double.MaxValue,1));Invariants(r,"Extreme ratio");Check(r[1].W>.99,"Dominant weight");});
        var random=new Random(1729);
        for(int k=0;k<40;k++) { int seed=k; Case($"Random {seed}",()=>{
            var s=Enumerable.Range(0,9).Select(i=>new S(i/3,i%3,1,1,random.Next(1,20),random.Next(1,20))).ToArray();
            var r=Solve(s);Invariants(r,$"Random {seed}");Check(r.SequenceEqual(Solve(s)),$"Random {seed} deterministic");
            Check(r.Length==s.Length,$"Random {seed} count");
            if(r.Length!=s.Length)return;
            Check(Enumerable.Range(0,9).All(i=>Enumerable.Range(0,9).All(j=>s[i].Row!=s[j].Row||s[i].Col>=s[j].Col||r[i].Rgt<=r[j].L)),$"Random {seed} row precedence");
            Check(Enumerable.Range(0,9).All(i=>Enumerable.Range(0,9).All(j=>s[i].Col!=s[j].Col||s[i].Row>=s[j].Row||r[i].B<=r[j].T)),$"Random {seed} column precedence");
            Check(Enumerable.Range(0,9).All(i=>Enumerable.Range(i+1,8-i).All(j=>s[i].Row==s[j].Row||s[i].Col==s[j].Col||(r[i].B<=r[j].T)||(s[i].Col<s[j].Col?r[i].Rgt<=r[j].L:r[j].Rgt<=r[i].L))),$"Random {seed} diagonal direction");
        }); }
    }
    private static void Transformations()
    {
        var b=new[]{new R(0,0,1,1)};
        foreach(var (p,r,n) in new[]{(new P(.5,.5,.25,.25),new R(.25,.25,.75,.75),"Centered"),(new P(.8,1,-.3,0),new R(0,0,.5,1),"Negative offset"),(new P(1,1,.8,0),new R(.8,0,1,1),"Positive clipping"),(new P(1,1,2,0),new R(1,0,1,1),"Outside right"),(new P(1,1,-2,0),new R(0,0,0,1),"Outside left"),(new P(double.MaxValue,1,double.MaxValue,0),new R(1,0,1,1),"Overflow clipping"),(new P(0,1,0,0,true,true),new R(0,0,0,1),"Zero extent")})
            Case(n,()=>Expect(Effective(b,new[]{p}),n,r));
        Expect(Effective(new[]{new R(.25,.25,.75,.75)},new[]{new P(.5,.5,.25,.25)}),"Relative allocation",new R(.375,.375,.625,.625));
    }
    private static void Greedy()
    {
        var b=new[]{new R(0,0,.25,1),new R(.25,0,.75,1),new R(.75,0,1,1)};
        var zero=new P(0,1);var greedy=new P(1,1,0,0,true);
        Expect(Effective(b,new[]{greedy,zero,greedy}),"Equal opposing edges",new R(0,0,.5,1),new R(.25,0,.25,1),new R(.5,0,1,1));
        Expect(Effective(b,new[]{greedy,zero,Full()}),"Single claimant",new R(0,0,.75,1),new R(.25,0,.25,1),b[2]);
        Expect(Effective(b,new[]{Full(),zero,Full()}),"No greediness",b[0],new R(.25,0,.25,1),b[2]);
        Expect(Effective(new[]{new R(0,0,.5,1),new R(.5,0,1,1)},new[]{new P(.5,1,0,0,true),zero}),"Cannot cross own relinquishment",new R(0,0,.25,1),new R(.5,0,.5,1));
        Expect(Effective(new[]{new R(0,0,.25,1),new R(.5,0,1,1)},new[]{greedy,zero}),"Cannot cross unallocated gap",new R(0,0,.25,1),new R(.5,0,.5,1));
        var fragments=new[]{new R(0,0,.25,1),new R(.25,0,.75,.5),new R(.25,.5,.75,1)};
        Expect(Effective(fragments,new[]{greedy,zero,zero}),"Union full edge",new R(0,0,.75,1),new R(.25,0,.25,.5),new R(.25,.5,.25,1));
        Expect(Effective(fragments,new[]{greedy,zero,Full()}),"Partial edge blocked",fragments[0],new R(.25,0,.25,.5),fragments[2]);
        var square=new[]{new R(0,0,.5,.5),new R(.5,0,1,.5),new R(0,.5,.5,1),new R(.5,.5,1,1)};
        Expect(Effective(square,new[]{new P(1,1,0,0,true,true),zero,zero,zero}),"Horizontal then vertical",new R(0,0,1,1),new R(.5,0,.5,.5),new R(0,.5,0,1),new R(.5,.5,.5,1));
    }
    private static void Conditions()
    {
        var a=new UIElement();var b=new UIElement();var c=new UIElement();var g=new UIFlexGrid(new[,]{{a,b,c}});
        g.GetGeometry(a).WeightX=1;g.GetGeometry(b).WeightX=2;g.GetGeometry(c).WeightX=1;
        g.GetGeometry(a).GreedyX=true;g.GetGeometry(c).GreedyX=true;
        var initial=Geometry(g);var metadata=g.GetGeometry(b);
        var set=typeof(UIElement).GetMethod("SetEligibility",Hidden)!;
        Call(set,b,false);var off=Geometry(g);
        Check(off.Allocation.SequenceEqual(initial.Allocation),"Eligibility independent allocation");
        Check(off.Members.SequenceEqual(initial.Members)&&ReferenceEquals(metadata,g.GetGeometry(b)),"Eligibility preserves membership and metadata");
        Expect(off.Effective,"Conditional competition",new R(0,0,.5,1),new R(.25,0,.25,0),new R(.5,0,1,1));
        Call(set,b,true);Check(Geometry(g).Effective.SequenceEqual(initial.Effective),"Eligibility restoration exact");
        foreach(var m in initial.Members)Call(set,m,false);
        var all=Geometry(g);Check(all.Effective.All(r=>!r.Area),"All ineligible empty geometry");Check(all.Allocation.SequenceEqual(initial.Allocation),"All ineligible allocation preserved");
        foreach(var m in initial.Members)Call(set,m,true);
        metadata.ExtentX=0;Check(b.IsEligible&&!Geometry(g).Effective[1].Area,"Zero extent independent of eligibility");
    }
}
