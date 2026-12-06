namespace FSharp.ModelContextProtocol.Tests

open System
open System.Reflection
open Microsoft.VisualStudio.TestTools.UnitTesting

/// Enforces the category rules of `.github/instructions/test-categories.instructions.md`. Every test project compiles
/// this file: the test classes are those of the assembly that runs it, and the category attributes are those of the
/// infrastructure library.
[<TestClass; ConventionTestCategory; UnitTestCategory>]
type TestCategoriesTests () =

    static let suffix = "TestCategoryAttribute"

    /// The assembly of the infrastructure library, which declares the category attributes in `TestCategories.fs`.
    static let categoryAssembly = typeof<UnitTestCategoryAttribute>.Assembly

    static let categoryAttributeTypes =
        categoryAssembly.GetTypes ()
        |> Array.filter (fun candidate ->
            candidate.IsSubclassOf typeof<TestCategoryBaseAttribute>
            && not candidate.IsAbstract
        )

    static let testClasses =
        typeof<TestCategoriesTests>.Assembly.GetTypes()
        |> Array.filter (fun candidate -> candidate.IsDefined (typeof<TestClassAttribute>, false))

    /// A category attribute of this repository, as opposed to the `TestCategory` attribute of MSTest.
    static let isProjectCategory (attribute : TestCategoryBaseAttribute) = attribute.GetType().Assembly = categoryAssembly

    [<TestMethod>]
    member _.``Every category attribute gives one category named after its type`` () =
        Assert.IsNotEmpty (categoryAttributeTypes, "TestCategories.fs must define category attributes")

        for attributeType in categoryAttributeTypes do
            let name = attributeType.Name
            StringAssert.EndsWith (
                name,
                suffix,
                StringComparison.Ordinal,
                "A category attribute must end with the TestCategoryAttribute suffix"
            )

            let attribute = nonNull (Activator.CreateInstance attributeType) :?> TestCategoryBaseAttribute
            let category =
                Assert.ContainsSingle (attribute.TestCategories, $"%s{name} must give exactly one category")
            let expected = name.Substring (0, name.Length - suffix.Length)

            Assert.AreEqual<string>(
                expected.ToUpperInvariant (),
                category.Replace(" ", "").ToUpperInvariant(),
                $"The category of %s{name} must be its type name without the suffix, written as separate words"
            )

            Assert.IsTrue (Char.IsUpper category[0], $"The category of %s{name} must start with a capital letter")

    [<TestMethod>]
    member _.``Category attributes are sorted by type name`` () =
        let names = categoryAttributeTypes |> Array.map _.Name
        let sorted =
            names
            |> Array.sortWith (fun left right -> String.CompareOrdinal (left, right))
        CollectionAssert.AreEqual (sorted, names, "TestCategories.fs must keep its attributes sorted by type name")

    [<TestMethod>]
    member _.``Every test class has the unit category and the category of what it examines`` () =
        Assert.IsNotEmpty (testClasses, "The assembly must contain test classes")

        for testClass in testClasses do
            let categories =
                testClass.GetCustomAttributes<TestCategoryBaseAttribute>(true)
                |> Seq.filter isProjectCategory
                |> Seq.toArray
            let unitCategories =
                categories
                |> Array.filter (fun category -> category :? UnitTestCategoryAttribute)
            let areaCategories =
                categories
                |> Array.filter (fun category -> not (category :? UnitTestCategoryAttribute))

            Assert.IsNotEmpty (unitCategories, $"%s{testClass.Name} must carry UnitTestCategory")
            Assert.IsNotEmpty (areaCategories, $"%s{testClass.Name} must carry the category attribute of what it examines")

    [<TestMethod>]
    member _.``No test class has a category written as a string`` () =
        for testClass in testClasses do
            Assert.IsFalse (
                testClass.IsDefined (typeof<TestCategoryAttribute>, true),
                $"%s{testClass.Name} must take its categories from the attributes of TestCategories.fs, not from TestCategory"
            )

    [<TestMethod>]
    member _.``Test methods carry no categories`` () =
        // The categories belong to the test classes, so every test of a class shares them
        for testClass in testClasses do
            let testMethods =
                testClass.GetMethods (BindingFlags.Public ||| BindingFlags.Instance)
                |> Array.filter (fun testMethod -> testMethod.IsDefined (typeof<TestMethodAttribute>, true))

            for testMethod in testMethods do
                let categories = testMethod.GetCustomAttributes<TestCategoryBaseAttribute>(true)
                Assert.IsEmpty (categories, $"%s{testClass.Name}.%s{testMethod.Name} must not carry a category")
