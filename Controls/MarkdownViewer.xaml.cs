using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Markdig;
using System;

namespace ChatBox.Controls
{
    public sealed partial class MarkdownViewer : UserControl
    {
        private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseMathematics()
            .Build();

        public static readonly DependencyProperty MarkdownProperty =
            DependencyProperty.Register(
                nameof(Markdown),
                typeof(string),
                typeof(MarkdownViewer),
                new PropertyMetadata(string.Empty, OnMarkdownChanged));

        public string Markdown
        {
            get => (string)GetValue(MarkdownProperty);
            set => SetValue(MarkdownProperty, value);
        }

        public MarkdownViewer()
        {
            InitializeComponent();
            MarkdownWebView.NavigationCompleted += MarkdownWebView_NavigationCompleted;
            Loaded += MarkdownViewer_Loaded;
        }

        private async void MarkdownViewer_Loaded(object sender, RoutedEventArgs e)
        {
            await MarkdownWebView.EnsureCoreWebView2Async();
            if (MarkdownWebView.CoreWebView2 != null)
            {
                MarkdownWebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
            }
        }

        private void CoreWebView2_WebMessageReceived(Microsoft.Web.WebView2.Core.CoreWebView2 sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs args)
        {
            try
            {
                var json = args.WebMessageAsJson;
                var message = System.Text.Json.JsonDocument.Parse(json);
                
                if (message.RootElement.TryGetProperty("type", out var type) && 
                    type.GetString() == "resize" &&
                    message.RootElement.TryGetProperty("height", out var height))
                {
                    var contentHeight = height.GetDouble();
                    // Set height precisely to content (min 20, max 2000)
                    DispatcherQueue.TryEnqueue(() =>
                    {
                        MarkdownWebView.Height = Math.Max(20, Math.Min(2000, contentHeight));
                    });
                }
            }
            catch { }
        }

        private void MarkdownWebView_NavigationCompleted(Microsoft.UI.Xaml.Controls.WebView2 sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs args)
        {
            // Navigation completed
        }

        private static void OnMarkdownChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MarkdownViewer viewer && e.NewValue is string markdown)
            {
                viewer.RenderMarkdown(markdown);
            }
        }

        private async void RenderMarkdown(string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return;

            await MarkdownWebView.EnsureCoreWebView2Async();

            var htmlBody = Markdig.Markdown.ToHtml(markdown, Pipeline);

            // detect theme
            bool isDark =
                this.ActualTheme == ElementTheme.Dark ||
                (this.ActualTheme == ElementTheme.Default &&
                 Application.Current?.RequestedTheme == ApplicationTheme.Dark);

            // palette by theme
            var fg = isDark ? "#F3F3F3" : "#202020";  // primary text
            var fgHi = isDark ? "#FFFFFF" : "#111111";  // headings/strong
            var link = isDark ? "#62A8FF" : "#0F6CBD";
            var codeBg = isDark ? "#2E2E2E" : "#F4F4F4";
            var codeIn = isDark ? "#3A3A3A" : "#EEEEEE";
            var border = isDark ? "rgba(255,255,255,0.18)" : "rgba(0,0,0,0.18)";

            string css = $@"
body {{
  margin:0; padding:8px 12px; background:transparent;
  color:{fg}; font:14px/1.6 'Segoe UI', Arial, sans-serif;
}}
h1,h2,h3,h4,h5,h6 {{ margin:12px 0 6px; font-weight:600; color:{fgHi}; }}
h1{{font-size:24px;}} h2{{font-size:20px;}} h3{{font-size:18px;}} h4{{font-size:16px;}}
strong,b {{ color:{fgHi}; }}
p {{ margin:6px 0; }}
ul,ol {{ margin:6px 0; padding-left:22px; }}
a {{ color:{link}; text-decoration:none; }} a:hover {{ text-decoration:underline; }}

table {{ width:100%; border-collapse:collapse; margin:8px 0; color:{fg}; }}
th,td {{ border:1px solid {border}; padding:8px; text-align:left; }}
th {{ background:{codeIn}; font-weight:600; }}

code {{
  background:{codeIn}; padding:0 6px; border-radius:4px;
  font:13px Consolas, 'Courier New', monospace; color:{fg};
}}
pre {{
  background:{codeBg}; border:1px solid {border}; border-radius:6px;
  padding:12px; margin:8px 0; overflow-x:auto;
}}
pre code {{ background:transparent; padding:0; color:{fg}; }}

blockquote {{
  border-left:3px solid {link}; margin:8px 0; padding-left:12px; opacity:.95;
}}

img {{ max-width:100%; height:auto; }}
hr {{ border:none; border-top:1px solid {border}; margin:12px 0; }}
";

            string styledHtml = $@"
<!DOCTYPE html>
<html style='height:auto;'>
<head>
<meta charset='utf-8'/>
<meta name='viewport' content='width=device-width, initial-scale=1'/>

<script>
  window.MathJax = {{
    tex: {{
      inlineMath: [['$', '$'], ['\\(', '\\)']],
      displayMath: [['$$', '$$'], ['\\[', '\\]']],
      processEscapes: true, processEnvironments: true,
      packages: {{'[+]': ['ams']}}, tags: 'ams',
      macros: {{ RR: '{{\\mathbb{{R}}}}', bold: ['{{\\mathbf{{#1}}}}', 1] }}
    }},
    options: {{
      skipHtmlTags: ['script','noscript','style','textarea','pre'],
      ignoreHtmlClass: 'tex2jax_ignore',
      processHtmlClass: 'tex2jax_process'
    }},
    startup: {{
      ready: () => {{
        MathJax.startup.defaultReady();
        MathJax.startup.promise.then(() => {{
          if (window.chrome && window.chrome.webview) {{
            window.chrome.webview.postMessage({{ type: 'resize', height: document.body.scrollHeight }});
          }}
        }});
      }}
    }}
  }};
</script>
<script src=""https://cdn.jsdelivr.net/npm/mathjax@3/es5/tex-chtml-full.js"" async></script>

<style>{css}</style>

<script>
  function resize() {{
    if (!(window.chrome && window.chrome.webview)) return;
    const h = Math.ceil(Math.max(
      document.body.scrollHeight, document.documentElement.scrollHeight,
      document.body.offsetHeight, document.documentElement.offsetHeight));
    window.chrome.webview.postMessage({{ type:'resize', height:h }});
  }}
  const obs = new MutationObserver(resize);
  window.addEventListener('load', () => {{ obs.observe(document.body, {{ childList:true, subtree:true }}); resize(); }});
</script>
</head>
<body>
{htmlBody}
</body>
</html>";

            MarkdownWebView.NavigateToString(styledHtml);
        }


    }
}

