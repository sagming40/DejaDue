// 개발 환경 한 번에 ─ DB · MAIL CONTAINER → MIGRATION → SERVER + WEB. Ctrl+C로 둘 다 끈다 (0007)
// 실행: 저장소 안 어디서든 dotnet scripts/dev.cs
using System.Diagnostics;

var root = FindRoot(Directory.GetCurrentDirectory());
if (root is null)
{
    Console.Error.WriteLine("[dev] 저장소 안에서 실행해 주세요 (global.json을 찾지 못함)");
    return 1;
}
if (!Directory.Exists(Path.Combine(root, "web", "node_modules")))
{
    Console.Error.WriteLine("[dev] web/에서 npm ci를 먼저 실행해 주세요");
    return 1;
}

// 1. DB · MAIL ─ --wait: healthcheck가 통과할 때까지 기다린다
Console.WriteLine("[dev] DB · 메일 띄우는 중…");
var compose = Process.Start(new ProcessStartInfo("docker", "compose up -d --wait") { WorkingDirectory = root })!;
await compose.WaitForExitAsync();
if (compose.ExitCode != 0)
{
    Console.Error.WriteLine("[dev] docker compose 실패 ─ Docker Desktop이 켜져 있는지 확인하세요");
    return 1;
}

// 2. MIGRATION ─ 다른 기기에서 pull한 것까지 DB에 적용 (이미 최신이면 그냥 넘어간다)
//    ef가 SERVER를 BUILD 하므로 아래 SERVER 실행은 --no-build로 그 결과를 쓴다
Console.WriteLine("[dev] MIGRATION 적용 중…");
var migrate = Process.Start(new ProcessStartInfo("dotnet", "ef database update --project server/src/DejaDue.Api")
{
    WorkingDirectory = root,
    RedirectStandardOutput = true, // 화면 대신 문자열로 받는다
    RedirectStandardError = true,
})!;
// 두 출력을 동시에 읽어야 한다 — 하나만 기다리면 다른 쪽이 가득 차서 멈출 수 있다
var outText = migrate.StandardOutput.ReadToEndAsync();
var errText = migrate.StandardError.ReadToEndAsync();
await migrate.WaitForExitAsync();
var log = await outText + await errText;

if (migrate.ExitCode != 0)
{
    Console.Error.WriteLine(log); // 실패할 때만 전체 로그
    Console.Error.WriteLine("[dev] MIGRATION 실패 ─ dotnet tool restore로 복원했는지, 위 오류(BUILD · 연결 문자열)를 확인하세요");
    return 1;
}
// 성공하면 새로 적용한 것만 한 줄씩 (없으면 "최신")
var applied = log.Split('\n').Where(l => l.Contains("Applying migration")).Select(l => l.Trim()).Distinct().ToList();
Console.WriteLine(applied.Count == 0 ? "[dev] MIGRATION 최신" : "[dev] " + string.Join("\n[dev] ", applied));

// 3. SERVER + WEB ─ ng는 npm을 거치지 않고 직접 (Windows에서 npm 껍데기가 끄기를 막는다)
var children = new[]
{
    Start("api", "dotnet", "run --no-build --project server/src/DejaDue.Api", root),
    Start("web", "node", "node_modules/@angular/cli/bin/ng.js serve", Path.Combine(root, "web")),
};
Console.WriteLine("[dev] 웹 http://localhost:4200 · API 문서 http://localhost:5210/scalar · 메일 http://localhost:8025");

// 4. Ctrl+C를 누르거나 둘 중 하나가 끝나면 나머지도 끈다
var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;  // 이 SCRIPT는 바로 죽지 않고 아래 정리까지 간다
    stop.Cancel();
};
try
{
    await Task.WhenAny(children.Select(p => p.WaitForExitAsync(stop.Token)));
}
catch (OperationCanceledException) { }

Console.WriteLine("[dev] 끄는 중…");
foreach (var p in children)
    if (!p.HasExited) p.Kill(entireProcessTree: true);  // 자식의 자식(BUILD · SERVER exe)까지
foreach (var p in children)
    await p.WaitForExitAsync();
Console.WriteLine("[dev] 끝 (DB · MAIL CONTAINER는 그대로 ─ 종료: docker compose stop)");
return 0;

// 출력 줄마다 [api] · [web]을 붙여 섞여도 구분되도록
static Process Start(string tag, string file, string args, string dir)
{
    var p = new Process
    {
        StartInfo = new ProcessStartInfo(file, args)
        {
            WorkingDirectory = dir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        },
    };
    p.OutputDataReceived += (_, e) => { if (e.Data is not null) Console.WriteLine($"[{tag}] {e.Data}"); };
    p.ErrorDataReceived += (_, e) => { if (e.Data is not null) Console.WriteLine($"[{tag}] {e.Data}"); };
    p.Start();
    p.BeginOutputReadLine();  // 출력을 이벤트로 받기 시작
    p.BeginErrorReadLine();
    return p;
}

// global.json이 있는 폴더 = 저장소 루트
static string? FindRoot(string dir)
{
    for (var d = new DirectoryInfo(dir); d is not null; d = d.Parent)
        if (File.Exists(Path.Combine(d.FullName, "global.json"))) return d.FullName;
    return null;
}
