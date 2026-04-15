namespace App.Domain;

// [Keyless] // maybe use this for testing
public class LangStr : Dictionary<string, string>
{
    // for ef inMemory testing (or use keyless?)
    public Guid Id { get; set; } = Guid.NewGuid();
    
    // look at appsettings.json LangStrDefaultCulture value
    public static string DefaultCulture { get; set; } = "en";

    // Delegate to get current request culture - set by middleware
    public static Func<string?>? CurrentCultureProvider { get; set; }

    // Get current request culture if available, otherwise fall back to DefaultCulture
    private string GetCurrentCulture()
    {
        try
        {
            var culture = CurrentCultureProvider?.Invoke();
            
            // Debug: If we're in development, log what we're getting
#if DEBUG
            if (!string.IsNullOrWhiteSpace(culture))
            {
                System.Diagnostics.Debug.WriteLine($"[LangStr] GetCurrentCulture returning: {culture}");
            }
#endif
            
            if (!string.IsNullOrWhiteSpace(culture))
            {
                return culture;
            }
        }
        catch
        {
            // Ignore - fallback to DefaultCulture
        }
        return DefaultCulture;
    }

    // s["en"] = "foo";
    // var bar = s["en"];
    public new string this[string key]
    {
        get => base[key];
        set => base[key] = value;
    }

    public LangStr()
    {
        if (!ContainsKey(DefaultCulture))
        {
            this[DefaultCulture] = "";
        }
    }

    public LangStr(string value) : this(value, DefaultCulture)
    {
    }

    public LangStr(string value, string culture)
    {
        if (string.IsNullOrWhiteSpace(culture))
        {
            culture = DefaultCulture;
        }

        var neutralCulture = culture.Split('-')[0];
        this[neutralCulture] = value;
        
        // check for default culture also. if not set - do so
        if (!ContainsKey(DefaultCulture))
        {
            this[DefaultCulture] = value;
        }
    }

    public string? Translate(string? culture = null)
    {
        if (Count == 0) return null;
        
        // If no explicit culture provided, use current request culture (dynamic)
        // Otherwise use the provided culture or fall back to DefaultCulture
        var targetCulture = string.IsNullOrWhiteSpace(culture) ? GetCurrentCulture() : culture.Trim();

        if (ContainsKey(targetCulture))
        {
            return this[targetCulture];
        }

        var neutralCulture = targetCulture.Split('-')[0];
        if (ContainsKey(neutralCulture))
        {
            return this[neutralCulture];
        }

        if (ContainsKey(DefaultCulture))
        {
            return this[DefaultCulture];
        }

        return null;
    }

    public void SetTranslation(string value, string? culture = null)
    {
        culture = string.IsNullOrWhiteSpace(culture) ? DefaultCulture : culture.Trim();
        var neutralCulture = culture.Split('-')[0];
        this[neutralCulture] = value;
    }

    public override string ToString()
    {
        // Use current request culture for ToString() as well
        return Translate(GetCurrentCulture()) ?? "????";
    }

    // string xxx = new LangStr("foo","et-EE"); xxx == "foo";
    public static implicit operator string(LangStr? langStr) => langStr?.ToString() ?? "null";

    // LangStr xxx = "foobar";
    public static implicit operator LangStr(string value) => new LangStr(value);
}
