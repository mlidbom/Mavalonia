using Mavalonia.Markdown.Controls.Rendered.CodeColours;

namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>The languages that the controls do something with: Mermaid, which is drawn as diagrams, and those that a <see cref="Colourer"/> knows the colours of.</summary>
///<remarks>
/// They are written here, rather than read from TextMateSharp, as it takes long to load. A specification tells when it knows another.<br/>
/// The word of each is the one that people usually write after a fence, which GitHub knows too, as far as there is one that a <see cref="Colourer"/> knows.
///</remarks>
static class KnownCodeLanguages
{
   ///<summary>Those that are used most, by our guess, in that order.</summary>
   internal static readonly IReadOnlyList<CodeLanguage> UsedMost =
   [
      new("Mermaid", "mermaid", fileExtensions: "mmd"),
      new("C#", "csharp", fileExtensions: "cs csx cake"),
      new("PowerShell", "powershell", otherNames: ["ps"], fileExtensions: "ps1 psm1 psd1 pssc psrc"),
      new("Bash", "bash", otherNames: ["shellscript", "Shell Script"], fileExtensions: "sh bashrc bash_aliases bash_profile bash_login ebuild profile bash_logout xprofile xsession xsessionrc zsh zshrc zprofile zlogin zlogout zshenv zsh-theme ksh csh cshrc tcshrc yashrc yash_profile"),
      new("JSON", "json", fileExtensions: "bowerrc jscsrc webmanifest js.map css.map ts.map har jslintrc jsonld geojson ipynb"),
      new("XML", "xml", fileExtensions: "xsd ascx atom axml axaml bpmn cpt csl csproj csproj.user dita ditamap dtd ent mod dtml fsproj fxml iml isml jmx launch menu mxml nuspec opml owl proj props pt publishsettings pubxml pubxml.user rbxlx rbxmx rdf rng rss shproj storyboard svg targets tld tmx vbproj vbproj.user vcxproj vcxproj.filters wsdl wxi wxl wxs xaml xbl xib xlf xliff xpdl xul xoml"),
      new("YAML", "yaml", fileExtensions: "yml eyaml eyml"),
      new("Markdown", "markdown", fileExtensions: "md mkd mdwn mdown markdn mdtxt mdtext workbook"),
      new("Python", "python", fileExtensions: "py rpy pyw cpy gyp gypi pyi ipy pyt"),
      new("JavaScript", "javascript", fileExtensions: "js es6 mjs cjs pac"),
      new("TypeScript", "typescript", fileExtensions: "ts"),
      new("HTML", "html", fileExtensions: "htm shtml xhtml xht mdoc jsp asp aspx jshtm volt ejs rhtml"),
      new("CSS", "css"),
      new("SQL", "sql", fileExtensions: "dsql")
   ];

   internal static readonly IReadOnlyList<CodeLanguage> Others =
   [
      new("AsciiDoc", "asciidoc", otherNames: ["Asciidoctor"], fileExtensions: "adoc"),
      new("Batch", "bat", fileExtensions: "cmd"),
      new("BibTeX", "bibtex", fileExtensions: "bib"),
      new("C", "c", fileExtensions: "i"),
      new("C++", "cpp", fileExtensions: "cc cxx hpp hh hxx h++ h ii ino inl ipp ixx tpp txx hpp.in h.in"),
      new("Clojure", "clojure", fileExtensions: "clj cljs cljc cljx edn"),
      new("CoffeeScript", "coffeescript", fileExtensions: "coffee cson iced"),
      new("CUDA C++", "cuda-cpp", fileExtensions: "cu cuh"),
      new("Dart", "dart"),
      new("Diff", "diff", fileExtensions: "patch rej"),
      new("Docker", "dockerfile", fileExtensions: "containerfile"),
      new("Docker Compose", "dockercompose", otherNames: ["Compose"]),
      new("F#", "fsharp", fileExtensions: "fs fsi fsx fsscript"),
      new("Go", "go"),
      new("Groovy", "groovy", fileExtensions: "gvy gradle jenkinsfile nf"),
      new("Handlebars", "handlebars", fileExtensions: "hbs hjs"),
      new("HLSL", "hlsl", fileExtensions: "hlsli fx fxh vsh psh cginc compute"),
      new("Ignore", "gitignore", fileExtensions: "gitignore_global"),
      new("Ini", "ini"),
      new("Java", "java", fileExtensions: "jav"),
      new("JavaScript React", "jsx", otherNames: ["javascriptreact"]),
      new("JSON with Comments", "jsonc", fileExtensions: "eslintrc eslintrc.json jsfmtrc jshintrc swcrc hintrc babelrc"),
      new("Julia", "julia", fileExtensions: "jl"),
      new("LaTeX", "latex", fileExtensions: "ltx ctx"),
      new("Less", "less"),
      new("Log", "log"),
      new("Lua", "lua"),
      new("Makefile", "makefile", fileExtensions: "mak mk"),
      new("Objective-C", "objective-c", fileExtensions: "m"),
      new("Objective-C++", "objective-c++", otherNames: ["objective-cpp"], fileExtensions: "mm"),
      new("Pascal", "pascal", fileExtensions: "pas pp"),
      new("Perl", "perl", fileExtensions: "pl pm pod t psgi"),
      new("Perl 6", "perl6", fileExtensions: "p6 pl6 pm6 nqp"),
      new("PHP", "php", fileExtensions: "php4 php5 phtml ctp"),
      new("Properties", "properties", fileExtensions: "cfg conf directory gitattributes gitconfig gitmodules editorconfig"),
      new("Pug", "pug", fileExtensions: "jade"),
      new("R", "r", fileExtensions: "rhistory rprofile rt"),
      new("Razor", "razor", fileExtensions: "cshtml"),
      new("Ruby", "ruby", fileExtensions: "rb rbx rjs gemspec rake ru erb podspec rbi"),
      new("Rust", "rust", fileExtensions: "rs"),
      new("SCSS", "scss"),
      new("ShaderLab", "shaderlab", fileExtensions: "shader"),
      new("Swift", "swift"),
      new("TeX", "tex", fileExtensions: "sty cls bbx cbx"),
      new("TypeScript React", "tsx", otherNames: ["typescriptreact"]),
      new("Typst", "typst", fileExtensions: "typ"),
      new("Typst (Code Mode)", "typc", otherNames: ["typst-code"]),
      new("Visual Basic", "vb", fileExtensions: "brs vbs bas"),
      new("x86 Assembly", "asm", otherNames: ["x86asm", "x86", "Assembly"]),
      new("XSL", "xsl", fileExtensions: "xslt")
   ];

   ///<summary>Whether <paramref name="word"/> is what one of them is called.</summary>
   internal static bool Has(string word) => UsedMost.Concat(Others).Any(it => it.IsCalled(word));
}
