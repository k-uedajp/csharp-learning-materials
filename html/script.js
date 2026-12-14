// コードブロックの色付けとコピーボタン（外部ライブラリなし・オフラインで動作）
(function () {
  var KEYWORDS = {
    csharp: "abstract as async await base break case catch class const continue default delegate do else enum event explicit extern false finally for foreach get goto if implicit in init interface internal is lock namespace new null operator out override params private protected public readonly record ref required return sealed set static struct switch this throw true try typeof using value var virtual void volatile when where while yield",
    java: "abstract boolean break case catch class continue default do else enum extends final finally for if implements import instanceof interface new null package private protected public record return static super switch this throw throws true false try void while var",
    sql: "select from where insert into values update set delete create table primary key not null integer text real and or order by asc desc join on as begin commit rollback"
  };
  var TYPES = "bool byte char decimal double float int long object sbyte short string uint ulong ushort String Console List Dictionary Task HttpClient DateTime DateTimeOffset TimeSpan DayOfWeek Math Exception ObservableCollection MessageBox";

  function escapeHtml(s) {
    return s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
  }

  // XAML（xml）：コメント、タグ名、属性名、文字列を色分けする
  function highlightXml(code) {
    var re = /(<!--[\s\S]*?-->)|("[^"]*")|(<\/?)([A-Za-z_][\w.:]*)|([A-Za-z_][\w.:]*)(?==)/g;
    var out = "", last = 0, m;
    while ((m = re.exec(code)) !== null) {
      out += escapeHtml(code.slice(last, m.index));
      if (m[1]) out += '<span class="tok-com">' + escapeHtml(m[1]) + "</span>";
      else if (m[2]) out += '<span class="tok-str">' + escapeHtml(m[2]) + "</span>";
      else if (m[4]) out += escapeHtml(m[3]) + '<span class="tok-kw">' + escapeHtml(m[4]) + "</span>";
      else if (m[5]) out += '<span class="tok-type">' + escapeHtml(m[5]) + "</span>";
      last = re.lastIndex;
    }
    return out + escapeHtml(code.slice(last));
  }

  function highlight(code, lang) {
    if (lang === "xml" || lang === "xaml") return highlightXml(code);
    var kw = KEYWORDS[lang];
    if (!kw) return null;
    var kwSet = {}, typeSet = {};
    kw.split(" ").forEach(function (w) { kwSet[w] = true; });
    TYPES.split(" ").forEach(function (w) { typeSet[w] = true; });
    var ci = lang === "sql";
    var comment = ci ? "--[^\\n]*" : "\\/\\/[^\\n]*|\\/\\*[\\s\\S]*?\\*\\/";
    var re = new RegExp("(" + comment + ")|(\\$?@?\"(?:[^\"\\\\\\n]|\\\\.)*\"|'(?:[^'\\\\\\n]|\\\\.)*')|(\\b\\d+(?:\\.\\d+)?[mMdDfFL]?\\b)|([A-Za-z_][A-Za-z0-9_]*)", "g");
    var out = "", last = 0, m;
    while ((m = re.exec(code)) !== null) {
      out += escapeHtml(code.slice(last, m.index));
      var t = m[0], cls = null;
      if (m[1]) cls = "tok-com";
      else if (m[2]) cls = "tok-str";
      else if (m[3]) cls = "tok-num";
      else if (m[4]) {
        var w = ci ? t.toLowerCase() : t;
        if (kwSet[w]) cls = "tok-kw";
        else if (typeSet[t]) cls = "tok-type";
      }
      out += cls ? '<span class="' + cls + '">' + escapeHtml(t) + "</span>" : escapeHtml(t);
      last = re.lastIndex;
    }
    return out + escapeHtml(code.slice(last));
  }

  function copyText(text, done) {
    if (navigator.clipboard && window.isSecureContext) {
      navigator.clipboard.writeText(text).then(done, function () { fallback(text, done); });
    } else {
      fallback(text, done);
    }
  }

  function fallback(text, done) {
    var ta = document.createElement("textarea");
    ta.value = text;
    ta.style.position = "fixed";
    ta.style.opacity = "0";
    document.body.appendChild(ta);
    ta.select();
    try { document.execCommand("copy"); done(); } catch (e) { alert("コピーできませんでした。手動で選択してコピーしてください。"); }
    document.body.removeChild(ta);
  }

  document.querySelectorAll(".code").forEach(function (block) {
    var codeEl = block.querySelector("pre code");
    var raw = codeEl.textContent;
    var lang = (codeEl.className.match(/lang-([\w#+-]+)/) || [])[1];
    if (lang === "cs") lang = "csharp";
    var colored = highlight(raw, lang);
    if (colored !== null) codeEl.innerHTML = colored;

    var btn = block.querySelector("button.copy");
    btn.addEventListener("click", function () {
      copyText(raw, function () {
        btn.textContent = "コピーしました";
        btn.classList.add("done");
        setTimeout(function () { btn.textContent = "コピー"; btn.classList.remove("done"); }, 1500);
      });
    });
  });
})();
