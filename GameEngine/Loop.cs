using System;
using System.Diagnostics;
using System.Threading;

namespace TerminalGameEngine;

public static class Loop
{
	private static int       fps       = 60;
	private static double    frameTime = 0;
	private static Stopwatch stopwatch = new();
	private static long      lastFrameTicks;

	public static double DeltaTime => frameTime;

	public static int Fps
	{
		get => fps;
		set => fps = value > 0 ? value : 60;
	}

	public static void Init()
	{
		stopwatch.Restart();
		lastFrameTicks = stopwatch.ElapsedTicks;
	}

	public static void Update()
	{
		long nowTicks = stopwatch.ElapsedTicks;
		frameTime      = (nowTicks - lastFrameTicks) / (double)Stopwatch.Frequency;
		lastFrameTicks = nowTicks;
	}

	public static void SleepUntilNextFrame()
	{
		double targetFrameTime = 1.0 / fps;
		double elapsed         = (stopwatch.ElapsedTicks - lastFrameTicks) / (double)Stopwatch.Frequency;
		double sleepTime       = targetFrameTime - elapsed;

		if (sleepTime > 0)
		{
			int sleepMs = (int)(sleepTime * 1000);
			if (sleepMs > 0)
				Thread.Sleep(sleepMs);

			// Espera ativa (spin) para compensar perda de precisão
			while ((stopwatch.ElapsedTicks - lastFrameTicks) / (double)Stopwatch.Frequency < targetFrameTime)
			{
				Thread.SpinWait(10);
			}
		}
	}

	/// <summary>
	/// FPS atual (calculado)
	/// </summary>
	public static double CurrentFps => frameTime > 0 ? 1.0 / frameTime : 0;

	/// <summary>
	/// Mostra FPS no canto superior direito
	/// </summary>
	public static void DrawFps()
	{
		var fpsText = $" FPS: {CurrentFps:F0} ";
		int x = 0;
		int y = 0;

		Terminal.SetCursorPosition(x, y);
		Terminal.SetForegroundColor(0, 255, 0);
		Terminal.SetBackgroundColor(0, 0, 0);
		Terminal.Write(fpsText);
		Terminal.ResetColors();
	}

	public static void LogPerformance()
	{
		Terminal.Log($"FPS: {CurrentFps:F2} | FrameTime: {frameTime:F4}s | Buffer: {Terminal.GetBufferSize()}");
	}
}