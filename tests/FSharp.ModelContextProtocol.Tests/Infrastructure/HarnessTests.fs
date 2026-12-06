namespace FSharp.ModelContextProtocol.Tests

open System
open Hedgehog
open Hedgehog.FSharp
open Hedgehog.MSTest
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The harness of the tests: the pieces that the other tests rely on.
[<TestClass; TestInfrastructureTestCategory; UnitTestCategory>]
type HarnessTests () =

    /// HAR-06. Hedgehog.MSTest is built against MSTest.TestFramework 4.2.3; the repository runs it on 4.5.3.
    [<Property>]
    member _.``Hedgehog MSTest runs a property with generated text`` ([<AlphaNumString>] text : string) : unit =
        Assert.IsTrue (text |> Seq.forall Char.IsLetterOrDigit, "Every generated character must be a letter or a digit")
