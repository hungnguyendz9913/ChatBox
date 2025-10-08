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
            {
                return;
            }

            try
            {
                // Ensure WebView2 is initialized
                await MarkdownWebView.EnsureCoreWebView2Async();

                // Convert markdown to HTML
                var html = Markdig.Markdown.ToHtml(markdown, Pipeline);

                // Create styled HTML
                var styledHtml = $@"
<!DOCTYPE html>
<html style='height: auto;'>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1'>
    
    <!-- MathJax Configuration -->
    <script>
        window.MathJax = {{
            tex: {{
                inlineMath: [['$', '$'], ['\\(', '\\)']],
                displayMath: [['$$', '$$'], ['\\[', '\\]']],
                processEscapes: true,
                processEnvironments: true,
                packages: {{'[+]': ['ams']}},
                tags: 'ams',
                macros: {{
                    RR: '{{\\mathbb{{R}}}}',
                    bold: ['{{\\mathbf{{#1}}}}', 1]
                }}
            }},
            options: {{
                skipHtmlTags: ['script', 'noscript', 'style', 'textarea', 'pre'],
                ignoreHtmlClass: 'tex2jax_ignore',
                processHtmlClass: 'tex2jax_process'
            }},
            startup: {{
                ready: () => {{
                    MathJax.startup.defaultReady();
                    MathJax.startup.promise.then(() => {{
                        console.log('MathJax initial typesetting complete');
                    }});
                }}
            }}
        }};
    </script>
    <script src=""https://cdn.jsdelivr.net/npm/mathjax@3/es5/tex-chtml-full.js"" async></script>
    
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            font-size: 14px;
            line-height: 1.6;
            color: #ffffff;
            background-color: transparent;
            margin: 0;
            padding: 8px;
        }}
        h1, h2, h3, h4, h5, h6 {{
            margin-top: 12px;
            margin-bottom: 6px;
            font-weight: 600;
        }}
        h1 {{ font-size: 24px; }}
        h2 {{ font-size: 20px; }}
        h3 {{ font-size: 18px; }}
        h4 {{ font-size: 16px; }}
        code {{
            background-color: rgba(127, 127, 127, 0.15);
            padding: 2px 6px;
            border-radius: 3px;
            font-family: 'Consolas', 'Courier New', monospace;
            font-size: 13px;
            color: #e96900;
        }}
        pre {{
            background-color: rgba(127, 127, 127, 0.1);
            border: 1px solid rgba(127, 127, 127, 0.2);
            border-radius: 6px;
            padding: 12px;
            overflow-x: auto;
            margin: 8px 0;
        }}
        pre code {{
            background-color: transparent;
            padding: 0;
            color: #e0e0e0;
        }}
        blockquote {{
            border-left: 3px solid #0078d4;
            margin: 8px 0;
            padding-left: 12px;
            opacity: 0.8;
        }}
        ul, ol {{
            margin: 6px 0;
            padding-left: 24px;
        }}
        li {{
            margin: 2px 0;
        }}
        a {{
            color: #4a9eff;
            text-decoration: none;
        }}
        a:hover {{
            text-decoration: underline;
        }}
        table {{
            border-collapse: collapse;
            width: 100%;
            margin: 8px 0;
        }}
        th, td {{
            border: 1px solid rgba(127, 127, 127, 0.3);
            padding: 8px;
            text-align: left;
        }}
        th {{
            background-color: rgba(127, 127, 127, 0.15);
            font-weight: 600;
        }}
        img {{
            max-width: 100%;
            height: auto;
        }}
        p {{
            margin: 6px 0;
        }}
        hr {{
            border: none;
            border-top: 1px solid rgba(127, 127, 127, 0.3);
            margin: 12px 0;
        }}
        /* Math styling */
        .math {{
            overflow-x: auto;
            overflow-y: hidden;
        }}
        mjx-container {{
            display: inline-block;
            margin: 0.5em 0;
        }}
    </style>
    <script>
        // Auto-resize WebView2 to fit content precisely
        function resizeToFitContent() {{
            if (window.chrome && window.chrome.webview) {{
                requestAnimationFrame(() => {{
                    // Get actual content height
                    const body = document.body;
                    const html = document.documentElement;
                    
                    // Force reflow
                    body.style.height = 'auto';
                    
                    const height = Math.ceil(Math.max(
                        body.scrollHeight,
                        body.offsetHeight,
                        body.clientHeight
                    ));
                    
                    window.chrome.webview.postMessage({{ 
                        type: 'resize', 
                        height: height 
                    }});
                }});
            }}
        }}
        
        // Retry resize with increasing delays
        function resizeWithRetry(maxAttempts = 6) {{
            let attempt = 0;
            const delays = [50, 100, 150, 200, 300, 500];
            
            function tryResize() {{
                resizeToFitContent();
                attempt++;
                if (attempt < maxAttempts) {{
                    setTimeout(tryResize, delays[attempt]);
                }}
            }}
            
            tryResize();
        }}
        
        // Observe DOM changes
        const observer = new MutationObserver(() => {{
            resizeToFitContent();
        }});
        
        // Initialize
        window.addEventListener('load', function() {{
            observer.observe(document.body, {{
                childList: true,
                subtree: true
            }});
            resizeWithRetry();
        }});
        
        // Handle MathJax
        if (window.MathJax) {{
            MathJax.startup.promise.then(() => {{
                setTimeout(() => resizeWithRetry(8), 100);
            }});
        }}
    </script>
</head>
<body>
    {html}
</body>
</html>";

                MarkdownWebView.NavigateToString(styledHtml);
            }
            catch (Exception)
            {
                // Fallback to plain text if WebView2 fails
            }
        }
    }
}

