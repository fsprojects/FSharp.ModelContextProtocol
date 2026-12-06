/// <summary>
/// The default serializer options of the library and the functions that derive other options from them.
/// </summary>
/// <remarks>
/// <para>
/// The options bind the arguments of a tool and write its result. They are strict where a lenient setting would let
/// a wrong argument through: a number is never read from a string, an enum is never read from an integer and a union
/// tag is exact.
/// </para>
/// <para>
/// An <see cref="T:Microsoft.FSharp.Core.FSharpOption`1"/> or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1"/>
/// record field may be absent or null and is omitted on write. A <see cref="T:System.Text.Json.Serialization.Skippable`1"/>
/// field may be absent; null is an error unless its type argument is an option. JSON null in any other record field is
/// an error, also for fields of type <see cref="T:System.Nullable`1"/>, <c>'T | null</c>,
/// <see cref="T:System.Text.Json.JsonElement"/>, <see cref="T:System.Text.Json.Nodes.JsonNode"/> and
/// <see cref="T:System.Object"/>, because FSharp.SystemTextJson ignores nullness annotations. Use an option in a
/// record for a value that may be null.
/// </para>
/// <para>
/// Every <see cref="T:Microsoft.FSharp.Collections.FSharpMap`2"/> whose key can be a property name binds from and
/// serializes to a JSON object. Lenient union tags are a property of the options: a case-insensitive comparison, a
/// secondary <see cref="T:System.Text.Json.Serialization.JsonNameAttribute"/> name or <see cref="withUnionTagAliases"/>.
/// The default is exact.
/// </para>
/// </remarks>
[<RequireQualifiedAccess>]
module FSharp.ModelContextProtocol.McpJsonOptions

open System
open System.Collections.Generic
open System.Linq
open System.Text.Json
open System.Text.Json.Serialization
open System.Text.Json.Serialization.Metadata
open FSharp.Reflection
open ModelContextProtocol

/// <summary>
/// The F# options of <see cref="defaults"/>.
/// </summary>
/// <remarks>
/// <para>
/// They are <see cref="M:System.Text.Json.Serialization.JsonFSharpOptions.Default"/> (adjacent tags, unordered tags
/// allowed, unwrapped options and single-case unions) with unwrapped fieldless tags, maps as JSON objects and
/// <see cref="F:System.Text.Json.Serialization.SkippableOptionFields.Always"/>, where JSON null in such a field reads as
/// <see cref="P:Microsoft.FSharp.Core.FSharpOption`1.None"/> or <see cref="P:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </para>
/// <para>
/// <see cref="P:System.Text.Json.Serialization.JsonFSharpOptions.AllowNullFields"/>,
/// <see cref="P:System.Text.Json.Serialization.JsonFSharpOptions.UnionTagCaseInsensitive"/> and
/// <see cref="P:System.Text.Json.Serialization.JsonFSharpOptions.AllowOverride"/> stay off. With null fields allowed,
/// FSharp.SystemTextJson binds a null as <c>0</c>, <see cref="F:System.Guid.Empty"/>, the first enum member or a wrapper
/// of these.
/// </para>
/// </remarks>
let defaultFSharpOptions : JsonFSharpOptions =
    // The first two calls repeat flags of Default (): the intent stays visible when that default changes.
    // Without deserializeNullAsNone a JSON null in an optional field reads as Some null instead of None.
    JsonFSharpOptions
        .Default()
        .WithUnwrapOption()
        .WithUnionUnwrapSingleCaseUnions()
        .WithUnionUnwrapFieldlessTags()
        .WithMapFormat(MapFormat.Object)
        .WithSkippableOptionFields(SkippableOptionFields.Always, deserializeNullAsNone = true)

/// <summary>
/// Creates frozen serializer options from user converters and F# options.
/// </summary>
/// <remarks>
/// <para>
/// The options are built from an empty <see cref="T:System.Text.Json.JsonSerializerOptions"/>, neither from
/// <see cref="F:System.Text.Json.JsonSerializerDefaults.Web"/> nor from a copy of
/// <see cref="P:ModelContextProtocol.McpJsonUtilities.DefaultOptions"/>: the numbers are strict and nothing is ignored
/// on write, so a result never loses a property and a number is never read from a string. The property names are
/// camel case and are read without regard to case.
/// </para>
/// <para>
/// The converters are tried in this order: <paramref name="converters"/>, a
/// <see cref="T:System.Text.Json.Serialization.JsonStringEnumConverter"/> that writes the member names and rejects
/// integers, then <see cref="T:System.Text.Json.Serialization.JsonFSharpConverter"/> with
/// <paramref name="fsharpOptions"/>. A converter of the user therefore wins over the F# converter for its type. The type
/// info resolver knows the protocol types of the SDK first and then reflects over the types of the application.
/// </para>
/// <para>
/// The options are read-only. To change a setting, copy them: <c>JsonSerializerOptions (McpJsonOptions.defaults)</c>.
/// </para>
/// </remarks>
/// <param name="converters">The converters that precede the enum and F# converters.</param>
/// <param name="fsharpOptions">The options of the F# converter.</param>
let create (converters : JsonConverter seq) (fsharpOptions : JsonFSharpOptions) : JsonSerializerOptions =
    // The combined resolver is the reason for not copying the options of the SDK: they would bring along the lenient
    // number handling and the ignore condition of the protocol.
    let options =
        JsonSerializerOptions (
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            TypeInfoResolver =
                JsonTypeInfoResolver.Combine (McpJsonUtilities.DefaultOptions.TypeInfoResolver, DefaultJsonTypeInfoResolver ())
        )

    for converter in converters do
        options.Converters.Add converter

    options.Converters.Add (JsonStringEnumConverter (namingPolicy = null, allowIntegerValues = false))
    options.Converters.Add (JsonFSharpConverter fsharpOptions)
    options.MakeReadOnly (populateMissingResolver = true)
    options

/// <summary>
/// The serializer options that bind the arguments and write the results of the tools unless the application passes
/// other options: <see cref="create"/> without converters and with <see cref="defaultFSharpOptions"/>.
/// </summary>
let defaults : JsonSerializerOptions = create [] defaultFSharpOptions

/// <summary>
/// Returns a frozen copy of <paramref name="options"/> whose
/// <see cref="T:System.Text.Json.Serialization.JsonFSharpConverter"/> is built from the F# options that
/// <paramref name="mapping"/> returns for the current ones.
/// </summary>
/// <remarks>
/// <paramref name="options"/> stays as it is. Everything but the F# converter is copied, so the converters of the user,
/// the naming policies and the type info resolver are unchanged.
/// </remarks>
/// <param name="mapping">Changes the F# options of the converter.</param>
/// <param name="options">The serializer options with an F# converter.</param>
/// <exception cref="T:System.ArgumentException"><paramref name="options"/> hold no F# converter.</exception>
let mapFSharpOptions
    (mapping : JsonFSharpOptions -> JsonFSharpOptions)
    (options : JsonSerializerOptions)
    : JsonSerializerOptions =
    // Frozen options cannot be changed, and the caller keeps using its own instance
    let copy = JsonSerializerOptions options

    // The first F# converter is the one that the serializer asks first, so it is the effective one
    let index =
        copy.Converters
        |> Seq.tryFindIndex (fun converter -> converter :? JsonFSharpConverter)
        |> Option.defaultWith (fun () ->
            invalidArg (nameof options) "The serializer options hold no JsonFSharpConverter, so there are no F# options to map."
        )

    let converter = copy.Converters[index] :?> JsonFSharpConverter
    copy.Converters[index] <- JsonFSharpConverter (mapping converter.Options)
    copy.MakeReadOnly (populateMissingResolver = true)
    copy

// The Field property is set only on an attribute that names a field of a case and not the case itself.
let private namesField (attribute : JsonNameAttribute) : bool = not (isNull (withNull attribute.Field))

let private jsonNameAttributes (unionCase : UnionCaseInfo) : seq<JsonNameAttribute> =
    unionCase.GetCustomAttributes typeof<JsonNameAttribute>
    |> Seq.cast<JsonNameAttribute>

// The names that FSharp.SystemTextJson reads for a union case; the first one is the tag that it writes. They are the
// names of the JsonName attribute that has no field, else the JsonPropertyName, else the case name converted by the
// naming policy of the tags.
let private caseNames (namingPolicy : JsonNamingPolicy | null) (unionCase : UnionCaseInfo) : JsonName[] =
    let jsonNames =
        jsonNameAttributes unionCase
        |> Seq.filter (namesField >> not)
        |> Seq.toArray

    match jsonNames with
    | [| attribute |] -> attribute.AllNames
    | [||] ->
        match unionCase.GetCustomAttributes typeof<JsonPropertyNameAttribute> with
        | [| :? JsonPropertyNameAttribute as attribute |] -> [| JsonName.String attribute.Name |]
        | _ ->
            match namingPolicy with
            | null -> [| JsonName.String unionCase.Name |]
            | policy -> [| JsonName.String (policy.ConvertName unionCase.Name) |]
    | _ ->
        // FSharp.SystemTextJson rejects this too, but only on the first use, and an override would hide it for good
        invalidArg
            "aliases"
            $"The case '{unionCase.Name}' of the union '{unionCase.DeclaringType.Name}' has several JsonName attributes; give one attribute several names instead."

// An override of a case replaces all of its attributes, so the ones that name its fields are carried over.
let private caseAttributes
    (namingPolicy : JsonNamingPolicy | null)
    (unionCase : UnionCaseInfo)
    (aliases : string[])
    : seq<Attribute> =
    let names =
        seq {
            yield! caseNames namingPolicy unionCase
            yield! aliases |> Seq.map JsonName.String
        }
        |> Seq.distinct
        |> Seq.toArray

    let fieldNames =
        jsonNameAttributes unionCase
        |> Seq.filter namesField
        |> Seq.cast<Attribute>

    [| yield JsonNameAttribute (names[0], names[1..]) :> Attribute; yield! fieldNames |]

/// <summary>
/// Adds tags that <typeparamref name="Union"/> accepts for its cases, in every position of a value: as an argument,
/// as the field of a record and as the element of a collection.
/// </summary>
/// <remarks>
/// <para>
/// The primary tag of a case stays the one that is written, listed in the schema and named in error lines. It is the
/// first name of its <see cref="T:System.Text.Json.Serialization.JsonNameAttribute"/>, else the case name converted by
/// the tag naming policy, else the case name. The other names of the attribute stay valid.
/// </para>
/// <para>
/// The aliases are an override of the F# options for the union, so the overrides of other types are kept. The member
/// overrides of the union itself are replaced, because <see cref="T:System.Text.Json.Serialization.JsonFSharpOptions"/>
/// does not expose them: pass all aliases of a union in one call.
/// </para>
/// </remarks>
/// <typeparam name="Union">The union type.</typeparam>
/// <param name="aliases">The name of a case and the extra tags that it accepts, for each case.</param>
/// <param name="fsharpOptions">The F# options to extend.</param>
/// <exception cref="T:System.ArgumentException">
/// <typeparamref name="Union"/> is not a union, a name is not the name of a case, an alias is blank, or an alias equals,
/// ignoring case, a tag or an alias of another case.
/// </exception>
[<RequiresExplicitTypeArguments>]
let withUnionTagAliases<'Union>
    (aliases : list<struct (string * string list)>)
    (fsharpOptions : JsonFSharpOptions)
    : JsonFSharpOptions =
    let unionType = typeof<'Union>

    if not (FSharpType.IsUnion (unionType, allowAccessToPrivateRepresentation = true)) then
        let requestedNames =
            aliases
            |> Seq.map (fun struct (name, _) -> name)
            |> String.concat ", "

        invalidArg
            (nameof aliases)
            $"The type '{unionType.FullName}' is not an F# union, so it has no cases to add tags to (requested: {requestedNames})."

    let requested = aliases.ToLookup ((fun struct (name, _) -> name), StringComparer.Ordinal)

    // The tags are read for every case, so that a case that cannot be read fails here and not on the first serialization
    let cases =
        FSharpType.GetUnionCases (unionType, allowAccessToPrivateRepresentation = true)
        |> Array.map (fun unionCase -> struct {|
            Case = unionCase
            Tags =
                caseNames fsharpOptions.UnionTagNamingPolicy unionCase
                |> Array.map _.AsString()
            Aliases =
                requested[unionCase.Name]
                |> Seq.collect (fun struct (_, caseAliases) -> caseAliases)
                |> Seq.toArray
        |})

    let knownNames = HashSet<string>(cases |> Seq.map _.Case.Name, StringComparer.Ordinal)

    requested
    |> Seq.map _.Key
    |> Seq.tryFind (fun name -> not (knownNames.Contains name))
    |> Option.iter (fun name ->
        let known = cases |> Seq.map _.Case.Name |> String.concat ", "

        invalidArg (nameof aliases) $"The union '{unionType.Name}' has no case '{name}'. Its cases are: {known}."
    )

    // Every tag and alias together with the case that owns it
    let claims = [|
        for entry in cases do
            for tag in entry.Tags do
                struct (entry.Case, tag)

            for alias in entry.Aliases do
                struct (entry.Case, alias)
    |]

    // The first problem decides the message. An alias that equals a tag or an alias of another case is ambiguous as soon
    // as the comparison ignores case, so the comparison here does.
    seq {
        for entry in cases do
            for alias in entry.Aliases do
                if String.IsNullOrWhiteSpace alias then
                    yield $"An alias of the case '{entry.Case.Name}' is blank."

                for struct (owner, claimed) in claims do
                    if
                        owner.Tag <> entry.Case.Tag
                        && String.Equals (claimed, alias, StringComparison.OrdinalIgnoreCase)
                    then
                        yield
                            $"The alias '{alias}' of the case '{entry.Case.Name}' equals, ignoring case, the tag or alias '{claimed}' of the case '{owner.Name}'."
    }
    |> Seq.tryHead
    |> Option.iter (fun problem ->
        invalidArg (nameof aliases) $"The union '{unionType.Name}' cannot take these aliases: {problem}"
    )

    let aliasedCases =
        cases
        |> Array.filter (fun entry -> entry.Aliases.Length > 0)

    if aliasedCases.Length = 0 then
        fsharpOptions
    else
        // The override is computed with the options that the converter finally uses, so that a naming policy set after
        // this call still decides the primary tags
        fsharpOptions.WithOverrides (fun finalOptions ->
            let overrides = Dictionary<Type, JsonFSharpOptions>()

            match withNull (fsharpOptions.Overrides finalOptions) with
            | null -> ()
            | existing ->
                for entry in existing do
                    overrides[entry.Key] <- entry.Value

            let unionOptions =
                match overrides.TryGetValue unionType with
                | true, existing -> existing
                | false, _ -> finalOptions

            let memberOverrides =
                aliasedCases
                |> Seq.map (fun entry ->
                    entry.Case.Name, caseAttributes unionOptions.UnionTagNamingPolicy entry.Case entry.Aliases
                )
                |> dict

            overrides[unionType] <- unionOptions.WithOverrideMembers memberOverrides
            overrides :> IDictionary<Type, JsonFSharpOptions>
        )
