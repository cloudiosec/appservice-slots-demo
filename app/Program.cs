using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var host = Environment.GetEnvironmentVariable("WEBSITE_HOSTNAME") ?? "local";
var info = typeof(Program).Assembly
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "unknown";
var parts = info.Split('+');
var version = parts.Length > 1
    ? $"{parts[0]} ({parts[1][..Math.Min(7, parts[1].Length)]})"
    : parts[0];

// The host name belongs to the slot, so the label stays correct after a swap.
var slot =
    host.Contains("-qa-") ? "QA" :
    host.Contains("-dev-") ? "DEV" :
    host == "local" ? "LOCAL" : "PRODUCTION";

const string MuktarUrl = "https://www.linkedin.com/in/muktar-mo/";
const string AbasUrl = "https://www.linkedin.com/in/abasnur/";

string Link(string name, string url) =>
    $"<a href=\"{url}\" target=\"_blank\" rel=\"noopener\">{name}</a>";
var muktar = Link("Muktar Mohamed", MuktarUrl);
var abas = Link("Abas Nur", AbasUrl);

string Page(string title, string active, string body) => $$"""
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{title}} &bull; CloudSec</title>
<style>
  :root { --bg:#fff; --text:#262626; --muted:#737373; --line:#dbdbdb; --blue:#0095f6; --hover:#f2f2f2;
          --grad:linear-gradient(45deg,#f09433,#e6683c,#dc2743,#cc2366,#bc1888); }
  * { box-sizing:border-box; }
  body { margin:0; background:var(--bg); color:var(--text); font-family:-apple-system,"Segoe UI",Roboto,Helvetica,Arial,sans-serif; font-size:14px; }
  a { color:inherit; text-decoration:none; }
  a:hover { text-decoration:underline; }
  .shell { display:grid; grid-template-columns:245px minmax(0,630px) 320px; justify-content:center; gap:0; }
  .left { position:sticky; top:0; height:100vh; border-right:1px solid var(--line); padding:24px 12px; }
  .logo { display:block; font-family:"Brush Script MT","Segoe Script","Snell Roundhand",cursive; font-size:34px; padding:0 12px 22px; }
  .logo:hover { text-decoration:none; }
  .nav a { display:flex; align-items:center; gap:16px; padding:12px; border-radius:10px; font-size:16px; margin-bottom:4px; }
  .nav a:hover { background:var(--hover); text-decoration:none; }
  .nav a.on { font-weight:700; }
  .nav i { font-style:normal; font-size:22px; width:26px; text-align:center; }
  .mid { padding:24px 16px; }
  .feed { max-width:470px; margin:0 auto; }
  .stories { display:flex; gap:16px; overflow-x:auto; padding-bottom:18px; }
  .story { text-align:center; font-size:12px; flex:none; width:66px; }
  .ring { width:66px; height:66px; border-radius:50%; background:var(--grad); padding:3px; display:grid; place-items:center; }
  .ring .in { width:100%; height:100%; border-radius:50%; background:#fff; padding:2px; }
  .ring .pic { width:100%; height:100%; border-radius:50%; display:grid; place-items:center; color:#fff; font-weight:700; background:linear-gradient(135deg,#405de6,#833ab4); }
  .story span { display:block; margin-top:4px; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }
  .post { border-bottom:1px solid var(--line); padding-bottom:14px; margin-bottom:20px; }
  .ph { display:flex; align-items:center; gap:10px; padding:8px 0; }
  .sm { width:34px; height:34px; border-radius:50%; background:var(--grad); padding:2px; flex:none; }
  .sm div { width:100%; height:100%; border-radius:50%; background:linear-gradient(135deg,#405de6,#833ab4); color:#fff; font-size:12px; font-weight:700; display:grid; place-items:center; border:2px solid #fff; }
  .ph b { font-size:14px; }
  .ph small { color:var(--muted); }
  .photo { aspect-ratio:1/1; border-radius:4px; display:grid; place-items:center; color:#fff; text-align:center; padding:24px; }
  .photo .big { font-size:64px; }
  .photo .cap { font-size:22px; font-weight:700; margin-top:8px; text-shadow:0 1px 6px rgba(0,0,0,.3); }
  .icons { display:flex; gap:16px; font-size:24px; padding:10px 0 4px; }
  .icons .save { margin-left:auto; }
  .likes { font-weight:700; margin:2px 0 4px; }
  .caption b { margin-right:6px; }
  .muted { color:var(--muted); }
  .right { padding:32px 24px; }
  .me { display:flex; align-items:center; gap:12px; margin-bottom:18px; }
  .me .sm { width:56px; height:56px; }
  .me .sm div { font-size:18px; }
  .sugg h4 { margin:0 0 10px; color:var(--muted); font-size:14px; }
  .row { display:flex; align-items:center; gap:12px; padding:8px 0; }
  .row .grow { flex:1; min-width:0; }
  .row b { display:block; font-size:14px; }
  .row small { color:var(--muted); }
  .follow { color:var(--blue) !important; font-weight:700; font-size:12px; }
  .badge { display:inline-block; background:var(--grad); color:#fff; font-weight:700; font-size:12px; padding:3px 10px; border-radius:999px; }
  .meta { color:var(--muted); font-size:12px; word-break:break-all; margin-top:8px; }
  footer { color:#c7c7c7; font-size:12px; margin-top:22px; line-height:1.6; }
  footer a { color:#8e8e8e; }
  .card { border:1px solid var(--line); border-radius:8px; padding:20px; margin-bottom:20px; }
  .card h2 { margin:0 0 10px; font-size:22px; }
  .profilehead { display:flex; gap:28px; align-items:center; margin-bottom:22px; }
  .profilehead .ring { width:110px; height:110px; flex:none; }
  .profilehead .pic { font-size:32px; }
  .stats { display:flex; gap:28px; margin:10px 0; }
  @media (max-width:1050px) { .shell { grid-template-columns:72px minmax(0,630px); } .right { display:none; }
     .nav a { font-size:0; gap:0; justify-content:center; } .logo { font-size:0; padding:0 0 18px; } .logo::after { content:"CS"; font-size:22px; font-family:sans-serif; font-weight:700; } }
  @media (max-width:700px) { .shell { grid-template-columns:minmax(0,1fr); } .left { display:none; } }
</style>
</head>
<body>
<div class="shell">
  <div class="left">
    <a class="logo" href="/">CloudSec</a>
    <div class="nav">
      <a href="/" class="{{(active == "home" ? "on" : "")}}"><i>&#127968;</i> Home</a>
      <a href="/about" class="{{(active == "about" ? "on" : "")}}"><i>&#128100;</i> About</a>
      <a href="/contact" class="{{(active == "contact" ? "on" : "")}}"><i>&#9993;</i> Contact</a>
      <a href="/health"><i>&#10084;</i> Health</a>
    </div>
  </div>
  <main class="mid">
{{body}}
  </main>
  <div class="right">
    <div class="me"><div class="sm"><div>CS</div></div>
      <div><b>cloudsec</b><br><span class="badge">{{slot}} SLOT</span></div></div>
    <div class="sugg">
      <h4>Contributors</h4>
      <div class="row"><div class="sm"><div>MM</div></div><div class="grow"><b>{{muktar}}</b><small>Contributor</small></div><a class="follow" href="{{MuktarUrl}}" target="_blank" rel="noopener">View</a></div>
      <div class="row"><div class="sm"><div>AN</div></div><div class="grow"><b>{{abas}}</b><small>Contributor</small></div><a class="follow" href="{{AbasUrl}}" target="_blank" rel="noopener">View</a></div>
    </div>
    <div class="meta">Host: {{host}}</div>
    <div class="meta">Version: {{version}}</div>
    <footer>&copy; 2026 CloudSec &middot; Contributors: {{muktar}} &amp; {{abas}}</footer>
  </div>
</div>
</body>
</html>
""";

string Story(string initials, string label) => $"""
<div class="story"><div class="ring"><div class="in"><div class="pic">{initials}</div></div></div><span>{label}</span></div>
""";

string Post(string initials, string author, string when, string bg, string emoji, string caption, string text, string likes) => $"""
<article class="post">
  <div class="ph"><div class="sm"><div>{initials}</div></div><div><b>{author}</b> <small>&bull; {when}</small></div></div>
  <div class="photo" style="background:{bg}"><div><div class="big">{emoji}</div><div class="cap">{caption}</div></div></div>
  <div class="icons"><span>&#9825;</span><span>&#128172;</span><span>&#10148;</span><span class="save">&#128278;</span></div>
  <div class="likes">{likes} likes</div>
  <div class="caption"><b>{author}</b>{text}</div>
  <div class="muted" style="margin-top:4px">View all 6 comments</div>
</article>
""";

app.MapGet("/", () => Results.Content(Page("Home", "home", $"""
<div class="feed">
  <div class="stories">
    {Story("CS", "cloudsec")}{Story("DEV", "dev")}{Story("QA", "qa")}{Story("PRD", "production")}{Story("MM", "muktar")}{Story("AN", "abas")}
  </div>
  {Post("MM", "Muktar Mohamed", "now", "linear-gradient(135deg,#f09433,#dc2743,#bc1888)", "&#128640;", "Pipeline deploy",
        " Pushed to the dev branch and the pipeline built and deployed the app to the dev slot.", "1,204")}
  {Post("AN", "Abas Nur", "1h", "linear-gradient(135deg,#405de6,#833ab4,#c13584)", "&#128256;", "Slot swap",
        " Slots let dev, qa and production run the same app. A swap promotes a tested build to production.", "987")}
  {Post("CS", "CloudSec", "1d", "linear-gradient(135deg,#0095f6,#00c6ff)", "&#128274;", "Secure by design",
        " Secure cloud delivery on Azure, built and released by a GitHub Actions pipeline.", "2,310")}
  {Post("CS", "CloudSec", "2d", "linear-gradient(135deg,#11998e,#38ef7d)", "&#9729;", "Azure App Service",
        " Hosted on Azure App Service, with sign-in to Azure handled by a managed identity.", "1,576")}
</div>
"""), "text/html"));

app.MapGet("/about", () => Results.Content(Page("About", "about", $"""
<div class="feed">
  <div class="profilehead">
    <div class="ring"><div class="in"><div class="pic">CS</div></div></div>
    <div>
      <h2 style="margin:0">cloudsec</h2>
      <div class="stats"><span><b>4</b> posts</span><span><b>2</b> contributors</span><span><b>3</b> slots</span></div>
      <div>Secure cloud delivery on Azure</div>
    </div>
  </div>
  <div class="card">
    <p>CloudSec is a demo project showing a GitHub Actions pipeline that deploys one app to three Azure App Service slots.</p>
    <h2>Contributions</h2>
    <div class="row"><div class="sm"><div>MM</div></div><b>{muktar}</b></div>
    <div class="row"><div class="sm"><div>AN</div></div><b>{abas}</b></div>
  </div>
</div>
"""), "text/html"));

app.MapGet("/contact", () => Results.Content(Page("Contact", "contact", $"""
<div class="feed">
  <div class="card">
    <h2>Contact</h2>
    <p>Reach the CloudSec team on LinkedIn:</p>
    <div class="row"><div class="sm"><div>MM</div></div><b>{muktar}</b></div>
    <div class="row"><div class="sm"><div>AN</div></div><b>{abas}</b></div>
  </div>
</div>
"""), "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", slot, host, version }));

app.Run();