# FSharp.ModelContextProtocol

F#-friendly model binding, validation, JSON schema and result helpers for the official [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk).

**FSharp.ModelContextProtocol** binds the arguments of MCP tools to F# types, reports every wrong argument in one error result that the model can act on, and advertises a JSON schema that agrees with the binder.

## Key Features

| Package | Contents |
|---|---|
| `FSharp.ModelContextProtocol.Core` | binder, validation, JSON schema, result helpers and tool factory; works with `McpServerOptions.ToolCollection` and needs no dependency injection |
| `FSharp.ModelContextProtocol` | `IServiceCollection` and `IMcpServerBuilder` extensions, start-up validation |
| `FSharp.ModelContextProtocol.Validus` | adapter from Validus validators to the validator registry |

---

<div class="row">
  <div class="span1"></div>
  <div class="span6">
    <div class="well well-small" id="nuget">
      The libraries can be installed from NuGet:
      <pre>dotnet add package <a href="https://nuget.org/packages/FSharp.ModelContextProtocol.Core">FSharp.ModelContextProtocol.Core</a>
dotnet add package <a href="https://nuget.org/packages/FSharp.ModelContextProtocol">FSharp.ModelContextProtocol</a>
dotnet add package <a href="https://nuget.org/packages/FSharp.ModelContextProtocol.Validus">FSharp.ModelContextProtocol.Validus</a></pre>
    </div>
  </div>
  <div class="span1"></div>
</div>

---

<div class="row row-cols-1 row-cols-md-2">
  <div class="col mb-4">
    <div class="card h-100">
      <div class="card-body">
        <h5 class="card-title">Tutorials</h5>
        <p class="card-text">Step-by-step guide to get started with FSharp.ModelContextProtocol.</p>
      </div>
      <div class="card-footer text-right border-top-0">
        <a href="{{root}}Tutorials/Getting_Started.html" class="btn btn-primary">Get Started</a>
      </div>
    </div>
  </div>
  <div class="col mb-4">
    <div class="card h-100">
      <div class="card-body">
        <h5 class="card-title">How-To Guides</h5>
        <p class="card-text">Guides you through the steps involved in addressing key problems and use-cases. </p>
      </div>
      <div class="card-footer text-right   border-top-0">
        <a href="{{root}}How_Tos/Bind_Value_Objects_With_Validators.html" class="btn btn-primary">Learn Usecases</a>
      </div>
    </div>
  </div>
  <div class="col mb-4 mb-md-0">
    <div class="card h-100">
      <div class="card-body">
        <h5 class="card-title">Explanations</h5>
        <p class="card-text">Discusses key topics and concepts at a fairly high level and provide useful background information and explanation.</p>
      </div>
      <div class="card-footer text-right   border-top-0">
        <a href="{{root}}Explanations/The_Binding_Pipeline.html" class="btn btn-primary">Dive Deeper</a>
      </div>
    </div>
  </div>
  <div class="col">
    <div class="card h-100">
      <div class="card-body">
        <h5 class="card-title">Api Reference</h5>
        <p class="card-text">Contain technical reference for APIs.</p>
      </div>
      <div class="card-footer text-right   border-top-0">
        <a href="{{root}}reference/index.html" class="btn btn-primary">Read Api Docs</a>
      </div>
    </div>
  </div>
</div>
