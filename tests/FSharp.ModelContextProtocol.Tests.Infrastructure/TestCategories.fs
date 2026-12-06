namespace FSharp.ModelContextProtocol.Tests

open System.Collections.Generic
open Microsoft.VisualStudio.TestTools.UnitTesting

// Each attribute gives one category: its type name without the `TestCategoryAttribute` suffix, written as separate words.
// The attributes are sorted by type name (ordinal); a new attribute goes to its sorted position.
// The attributes go on the test classes only, for the kind of test and the area that a class examines; test methods
// carry no categories.

/// The assertions that extend `Assert` (`Assert.fs`).
type AssertExtensionsTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Assert extensions" |]
    override _.TestCategories = categories

/// The comparison of schemas with the baseline files.
type BaselineTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Baseline" |]
    override _.TestCategories = categories

/// The binding of arguments to values.
type BinderTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Binder" |]
    override _.TestCategories = categories

/// The parameters that come from the request, the services or the transport instead of the arguments.
type ContextParameterTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Context parameter" |]
    override _.TestCategories = categories

/// The conventions of the test projects themselves.
type ConventionTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Convention" |]
    override _.TestCategories = categories

/// The text of the error result for wrong arguments.
type ErrorReportTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Error report" |]
    override _.TestCategories = categories

/// The shapes of the tool hosts and the result helpers.
type HostingTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Hosting" |]
    override _.TestCategories = categories

/// The tests that run a server and a client in one process.
type InProcessServerTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "In process server" |]
    override _.TestCategories = categories

/// The creation and the disposal of the target of a tool.
type LifecycleTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Lifecycle" |]
    override _.TestCategories = categories

/// The behaviour for the negotiated protocol versions.
type ProtocolVersionTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Protocol version" |]
    override _.TestCategories = categories

/// The creation of tools and the start-up checks.
type RegistrationTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Registration" |]
    override _.TestCategories = categories

/// The conversion of return values to results.
type ReturnShapeTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Return shape" |]
    override _.TestCategories = categories

/// The JSON schema of arguments and results.
type SchemaTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Schema" |]
    override _.TestCategories = categories

/// The facts of the SDK, of Microsoft.Extensions.AI and of the serializer that the design depends on.
type SdkPinTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "SDK pin" |]
    override _.TestCategories = categories

/// The default serializer options and the options of the user.
type SerializerOptionsTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Serializer options" |]
    override _.TestCategories = categories

/// The test infrastructure itself.
type TestInfrastructureTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Test infrastructure" |]
    override _.TestCategories = categories

/// The binding of unions.
type UnionTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Union" |]
    override _.TestCategories = categories

/// Every test class: a unit test needs no external service.
type UnitTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Unit" |]
    override _.TestCategories = categories

/// The validator registry.
type ValidatorTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Validator" |]
    override _.TestCategories = categories

/// The Validus adapter.
type ValidusTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Validus" |]
    override _.TestCategories = categories

/// The binding of value objects.
type ValueObjectTestCategoryAttribute () =
    inherit TestCategoryBaseAttribute ()
    static let categories : IList<string> = [| "Value object" |]
    override _.TestCategories = categories
