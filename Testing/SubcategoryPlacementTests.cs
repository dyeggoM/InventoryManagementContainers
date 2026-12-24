using IMCAPI.Services;

namespace Testing;

[TestFixture]
public sealed class SubcategoryPlacementTests
{
    private static SubcategoryPlacement.CategoryMap Map()
    {
        static string Key(string label) =>
            new string(label.ToUpperInvariant().Select(ch => char.IsLetterOrDigit(ch) || ch == ' ' ? ch : ' ')
                .ToArray())
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Aggregate("", (left, word) => left.Length == 0 ? word : left + " " + word);

        var subs = new Dictionary<string, SubcategoryPlacement.CategoryValue>(StringComparer.Ordinal);
        void Add(string category, string label)
        {
            var key = Key(label);
            subs[key] = new SubcategoryPlacement.CategoryValue(category, label, key);
        }

        Add("Hardware", "BASE TECLADO SENCILLA");
        Add("Hardware", "BASE TIPO BOOM");
        Add("Hardware", "BASE TECLADO SENCILLA EN Z");
        Add("Hardware", "BASE CONGA DOBLE");
        Add("Hardware", "BASE CONGA SENCILLA");
        Add("Hardware", "BASE HIHAT");
        Add("Hardware", "MESA PERCUSION");
        Add("Hardware", "BASE GUITARRA SENCILLA");
        Add("Hardware", "BASE GUITARRA SENCILLA BAJA");
        Add("Sonido", "MICROFONOS");
        Add("Sonido", "CONSOLAS");
        Add("Amplifiers", "GTR-COMBO");
        Add("Cymbals", "HIHAT");
        Add("Other", "UPS");

        var byLabel = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["HARDWARE"] = "Hardware", ["SONIDO"] = "Sonido", ["AMPLIFIERS"] = "Amplifiers",
            ["CYMBALS"] = "Cymbals", ["CASES"] = "Cases", ["OTHER"] = "Other",
        };
        return new SubcategoryPlacement.CategoryMap(subs, byLabel, "Other");
    }

    private static SubcategoryPlacement.Placement Resolve(string? subcategory, out SortedSet<string> notes)
    {
        notes = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        return SubcategoryPlacement.Resolve(subcategory, "BACKLINE", Map(), notes);
    }

    [Test]
    public void AnExactNameIsPlacedWithoutADoubt()
    {
        var placement = Resolve("BASE TECLADO SENCILLA", out var notes);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Hardware"));
            Assert.That(placement.Group, Is.EqualTo("BASE TECLADO SENCILLA"));
            Assert.That(placement.Certain, Is.True, "the configuration spells it exactly like the file");
            Assert.That(placement.Note, Is.Null);
            Assert.That(notes, Is.Empty, "nothing had to be corrected");
        });
    }

    [Test]
    public void PunctuationAndSpacingDoNotDistinguishTwoNames()
    {
        var placement = Resolve("gtr combo", out _);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Amplifiers"));
            Assert.That(placement.Group, Is.EqualTo("GTR-COMBO"),
                "the label written is the configuration's, punctuation included");
            Assert.That(placement.Certain, Is.True);
        });
    }

    [Test]
    public void AccentsDoNotDistinguishTwoNames()
    {
        var subs = new Dictionary<string, SubcategoryPlacement.CategoryValue>(StringComparer.Ordinal)
        {
            ["SILLA BATERIA"] = new("Hardware", "SILLA BATERIA", "SILLA BATERIA"),
        };
        var byLabel = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["HARDWARE"] = "Hardware", ["OTHER"] = "Other",
        };
        var map = new SubcategoryPlacement.CategoryMap(subs, byLabel, "Other");

        var notes = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var placement = SubcategoryPlacement.Resolve("SILLA BATERÍA", "BACKLINE", map, notes);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Hardware"));
            Assert.That(placement.Group, Is.EqualTo("SILLA BATERIA"),
                "the label written is the configuration's, without the accent");
            Assert.That(placement.Certain, Is.True);
        });
    }

    [Test]
    public void AnAliasPointsAtALabelTheConfigurationHas()
    {
        var notes = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var placement = SubcategoryPlacement.Resolve("TECALDO SENCILLA", "OTROS", Map(), notes);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Hardware"));
            Assert.That(placement.Group, Is.EqualTo("BASE TECLADO SENCILLA"));
            Assert.That(placement.Certain, Is.True, "a known misspelling is corrected, not guessed");
            Assert.That(notes, Has.Some.Contains("BASE TECLADO SENCILLA"));
        });
    }

    [Test]
    public void TheWorkshopsOtherNameForTheBoomStandIsCertain()
    {
        var notes = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var placement = SubcategoryPlacement.Resolve("BASE DE BRAZO", "BACKLINE", Map(), notes);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Hardware"));
            Assert.That(placement.Group, Is.EqualTo("BASE TIPO BOOM"));
            Assert.That(placement.Certain, Is.True, "the workshop's other name is a known alias");
            Assert.That(placement.Suggestion, Is.Null);
            Assert.That(placement.Note, Does.Contain("BASE TIPO BOOM"));
            Assert.That(notes, Has.Some.Contains("BASE TIPO BOOM"));
        });
    }

    [Test]
    public void ANameTheFileShortensIsCompletedAndSaysSo()
    {
        var placement = Resolve("CONGA DOBLE", out var notes);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Hardware"));
            Assert.That(placement.Group, Is.EqualTo("BASE CONGA DOBLE"),
                "the shortest configured name that still contains the row, not CONGA");
            Assert.That(placement.Certain, Is.False, "a rule placed it, so it is worth a look");
            Assert.That(placement.Note, Does.Contain("BASE CONGA DOBLE"));
            Assert.That(notes, Has.Some.Contains("BASE CONGA DOBLE"));
        });
    }

    [Test]
    public void TheShortestNameThatContainsTheRowWins()
    {
        var placement = Resolve("GUITARRA SENCILLA", out _);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Group, Is.EqualTo("BASE GUITARRA SENCILLA"));
            Assert.That(placement.Certain, Is.False);
        });
    }

    [Test]
    public void ATieBetweenEquallyShortCandidatesKeepsTheFilesOwnWords()
    {
        var subs = new Dictionary<string, SubcategoryPlacement.CategoryValue>(StringComparer.Ordinal)
        {
            ["BASE DJEMBE"] = new("Hardware", "BASE DJEMBE", "BASE DJEMBE"),
            ["BASE TIMBAL"] = new("Hardware", "BASE TIMBAL", "BASE TIMBAL"),
            ["BASE CONGA DOBLE"] = new("Hardware", "BASE CONGA DOBLE", "BASE CONGA DOBLE"),
        };
        var byLabel = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["HARDWARE"] = "Hardware", ["OTHER"] = "Other",
        };
        var map = new SubcategoryPlacement.CategoryMap(subs, byLabel, "Other");

        var notes = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var placement = SubcategoryPlacement.Resolve("BASE", "BACKLINE", map, notes);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Hardware"),
                "every candidate lives under Hardware, so the category is not in doubt");
            Assert.That(placement.Group, Is.EqualTo("BASE"), "the label is not guessed");
            Assert.That(placement.Certain, Is.False);
            Assert.That(placement.Note, Does.Contain("varias subcategorías"));
        });
    }

    [Test]
    public void ASingularFindsItsPlural()
    {
        var placement = Resolve("MICROFONO", out _);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Sonido"));
            Assert.That(placement.Group, Is.EqualTo("MICROFONOS"));
            Assert.That(placement.Certain, Is.False);
        });
    }

    [Test]
    public void ANameTheFileExtendsFallsBackToTheShorterOne()
    {
        var placement = Resolve("UPS 750 AMP", out _);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Other"));
            Assert.That(placement.Group, Is.EqualTo("UPS"));
        });
    }

    [Test]
    public void AValueThatIsItselfACategoryHangsOffTheRoot()
    {
        var placement = Resolve("CASES", out _);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Cases"));
            Assert.That(placement.Group, Is.EqualTo("Cases"), "the record hangs off the category itself");
            Assert.That(placement.Note, Does.Contain("es una categoría"));
        });
    }

    [Test]
    public void AnExactMatchWinsOverACloserLookingOne()
    {
        var placement = Resolve("HIHAT", out _);
        Assert.That(placement.Category, Is.EqualTo("Cymbals"));

        var baseHihat = Resolve("BASE HIHAT", out _);
        Assert.That(baseHihat.Category, Is.EqualTo("Hardware"));
    }

    [Test]
    public void SomethingTheConfigurationDoesNotKnowLandsInTheCatchAll_AndSaysWhy()
    {
        var placement = Resolve("INVENTO NUEVO", out _);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Other"));
            Assert.That(placement.Group, Is.EqualTo("INVENTO NUEVO"), "named as it came, not renamed");
            Assert.That(placement.Certain, Is.False);
            Assert.That(placement.Note, Does.Contain("no está en la configuración"));
        });
    }

    [Test]
    public void ARowWithoutASubcategoryIsGroupedByItsSheet()
    {
        var placement = Resolve(null, out _);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Other"));
            Assert.That(placement.Group, Is.EqualTo("BACKLINE"));
            Assert.That(placement.Note, Does.Contain("BACKLINE"));
        });
    }

    [Test]
    public void ACandidateSpanningTwoCategoriesIsNotGuessed()
    {
        var subs = new Dictionary<string, SubcategoryPlacement.CategoryValue>(StringComparer.Ordinal)
        {
            ["CONGA"] = new("Percusion", "CONGA", "CONGA"),
            ["BASE CONGA DOBLE"] = new("Hardware", "BASE CONGA DOBLE", "BASE CONGA DOBLE"),
        };
        var byLabel = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["HARDWARE"] = "Hardware", ["PERCUSION"] = "Percusion", ["OTHER"] = "Other",
        };
        var map = new SubcategoryPlacement.CategoryMap(subs, byLabel, "Other");

        var notes = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var placement = SubcategoryPlacement.Resolve("CONGA DOBLE", "BACKLINE", map, notes);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Hardware"),
                "CONGA is a truncation of the row, BASE CONGA DOBLE is the row completed: completes win");
            Assert.That(placement.Group, Is.EqualTo("BASE CONGA DOBLE"));
        });
    }

    [TestCase("CONGA03", "CONGA", "Percusion")]
    [TestCase("TUMBADORA03", "TUMBADORA", "Percusion")]
    [TestCase("TRIGER", "TRIGGER", "Instruments")]
    [TestCase("BAJO ELECTROACUSTICO", "BAJO ELECTRO-ACUSTICO", "Instruments")]
    public void SimilarityPlacesTheProposedConfiguredNameForReview(string source, string label, string category)
    {
        var subs = new Dictionary<string, SubcategoryPlacement.CategoryValue>(StringComparer.Ordinal)
        {
            ["CONGA"] = new("Percusion", "CONGA", "CONGA"),
            ["TUMBADORA"] = new("Percusion", "TUMBADORA", "TUMBADORA"),
            ["TRIGGER"] = new("Instruments", "TRIGGER", "TRIGGER"),
            ["BAJO ELECTRO ACUSTICO"] = new("Instruments", "BAJO ELECTRO-ACUSTICO", "BAJO ELECTRO ACUSTICO"),
        };
        var map = new SubcategoryPlacement.CategoryMap(subs, Map().CategoryByLabel, "Other");
        var placement = SubcategoryPlacement.Resolve(source, "BACKLINE", map, new());
        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo(category));
            Assert.That(placement.Group, Is.EqualTo(label));
            Assert.That(placement.Certain, Is.False);
            Assert.That(placement.Suggestion?.Label, Is.EqualTo(label));
            Assert.That(placement.Suggestion?.Category, Is.EqualTo(category));
            Assert.That(placement.Suggestion?.Percent, Is.InRange(80, 100));
            Assert.That(placement.Note, Does.Contain($"({placement.Suggestion?.Percent}%)"));
        });
    }

    [TestCase("LUZ")]
    [TestCase("SET")]
    [TestCase("BODEGA")]
    [TestCase("STAGEBOX")]
    [TestCase("INTERFAZ MADI")]
    [TestCase("SERVER")]
    [TestCase("SOFTWARE")]
    [TestCase("CASE PARA CONGAS")]
    [TestCase("CASE PARA SPD SX")]
    [TestCase("ATRIL CONGA")]
    public void ADifferentWordIsNotATypo_EvenWhenTheLettersAgree(string source)
    {
        var placement = SubcategoryPlacement.Resolve(source, "BACKLINE", Map(), new());
        Assert.Multiple(() =>
        {
            Assert.That(placement.Category, Is.EqualTo("Other"));
            Assert.That(placement.Group, Is.EqualTo(source));
            Assert.That(placement.Suggestion, Is.Null);
            Assert.That(placement.Note, Does.Contain("para revisarla"));
        });
    }

    [Test]
    public void EquallyPlausibleNamesDoNotGetAProposal()
    {
        var subs = new Dictionary<string, SubcategoryPlacement.CategoryValue>(StringComparer.Ordinal)
        {
            ["TRIGGERA"] = new("Instruments", "TRIGGERA", "TRIGGERA"),
            ["TRIGGERB"] = new("Instruments", "TRIGGERB", "TRIGGERB"),
        };
        var map = new SubcategoryPlacement.CategoryMap(subs, Map().CategoryByLabel, "Other");
        var placement = SubcategoryPlacement.Resolve("TRIGER", "BACKLINE", map, new());
        Assert.That(placement.Suggestion, Is.Null);
    }

    [TestCase("BODEGA")]
    [TestCase("CASE")]
    [TestCase("GUITARRA FENDER")]
    public void SharedLettersWithoutTheSameObjectDoNotGetAProposal(string source)
    {
        var subs = new Dictionary<string, SubcategoryPlacement.CategoryValue>(StringComparer.Ordinal)
        {
            ["BODYPACK"] = new("Sonido", "BODYPACK", "BODYPACK"),
            ["CRASH"] = new("Cymbals", "CRASH", "CRASH"),
            ["GUITARRA ELECTRICA"] = new("Instruments", "GUITARRA ELECTRICA", "GUITARRA ELECTRICA"),
        };
        var placement = SubcategoryPlacement.Resolve(source, "BACKLINE",
            new(subs, Map().CategoryByLabel, "Other"), new());
        Assert.That(placement.Suggestion, Is.Null);
    }

    [Test]
    public void ExactAndAliasAreStillCertainAndNeverSuggested()
    {
        foreach (var source in new[] { "BASE TECLADO SENCILLA", "TECALDO SENCILLA" })
        {
            var placement = Resolve(source, out _);
            Assert.Multiple(() =>
            {
                Assert.That(placement.Certain, Is.True);
                Assert.That(placement.Suggestion, Is.Null);
            });
        }
    }
}
