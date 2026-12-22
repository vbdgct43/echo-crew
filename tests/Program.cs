using System;
using System.Numerics;
using EchoCrew.Core;

static void Check(bool ok, string name)
{
    if (!ok) throw new Exception("FAIL " + name);
    Console.WriteLine("ok " + name);
}

var loop = new EchoLoop();
loop.Add(0f, Vector3.Zero);
loop.Add(2f, new Vector3(2, 0, 0));
Check(loop.Sample(1f).X == 1f, "interpolates");
Check(loop.Sample(3f).X == 1f, "loops");

var pads = new[] { Vector3.Zero, Vector3.UnitX };
Check(PadPuzzle.IsSolved(pads, new[] { Vector3.Zero, Vector3.UnitX }, 0.1f), "two hands solve");
Check(!PadPuzzle.IsSolved(pads, new[] { Vector3.Zero }, 2f), "one hand cannot hold two pads");
