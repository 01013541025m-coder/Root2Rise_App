using Root2Rise.Api.Data;

namespace Root2Rise.Api.Services;

public static class GardenGuidance
{
    public static string Suitability(CatalogPlant plant, int sunlightHours, string spaceType)
    {
        if (sunlightHours < 3) return "Not suitable: this plant needs more direct light. Consider a lower-light plant from the catalog.";
        if (sunlightHours < 6 || spaceType.Equals("Indoor", StringComparison.OrdinalIgnoreCase))
            return "Suitable with adjustments: choose the sunniest position and monitor light; requirements vary by season.";
        return "Suitable: the supplied sunlight and space appear compatible with this catalog profile.";
    }

    public static string AssistantReply(string question, IEnumerable<Plant> plants, bool arabic = false)
    {
        var topic = question.ToLowerInvariant();
        var names = plants.Select(p => p.Nickname).Where(n => !string.IsNullOrWhiteSpace(n)).Take(3).ToArray();
        var plantList = names.Length == 0 ? (arabic ? "حديقتك" : "your garden") : string.Join(arabic ? "، " : ", ", names);
        if (ContainsAny(topic, "water", "watering", "irrigat", "ري", "ماء", "أروي", "ارواء"))
            return arabic ? $"لـ {plantList}: افحص رطوبة التربة بإصبعك قبل الري، وتأكد من تصريف الماء. راجع سجل العناية والطقس المحلي." : $"For {plantList}, check the top soil before watering and make sure the pot drains. Compare with your care log; a forecast is only general context.";
        if (ContainsAny(topic, "disease", "pest", "symptom", "yellow", "spot", "مرض", "آفة", "أعراض"))
            return arabic ? "سجل التغيرات وافحص أسفل الأوراق واعزل النبات عند الحاجة. محتوى التشخيص في Root2Rise توضيحي فقط؛ لا تستخدم مبيداً بناءً عليه، واتبع الملصق والإرشادات المحلية." : "Record the changes and inspect leaf undersides; consider isolating the plant. Root2Rise diagnosis content is demonstration-only. Do not choose a pesticide from it; follow product labels and trusted local guidance.";
        if (ContainsAny(topic, "harvest", "pick", "crop", "حصاد", "قطف"))
            return arabic ? "سجل تاريخ الحصاد والكمية من صفحة الحصاد والتقارير؛ ستعكس تقارير الموسم السجلات التي أدخلتها." : "Record the harvest date and amount in Harvest & Reports. Your seasonal summary reflects the entries you have saved.";
        if (ContainsAny(topic, "weather", "rain", "forecast", "طقس", "مطر"))
            return arabic ? "راجع توقعات الطقس المحلية ثم افحص التربة في حديقتك. الأمطار المتوقعة لا تعني دائماً أن كل الأصص تلقت ماءً كافياً." : "Check your local forecast, then inspect soil in your own garden. Forecast rain does not guarantee every pot received enough water.";
        if (ContainsAny(topic, "plant", "garden", "نبات", "حديقة"))
            return arabic ? $"النباتات المسجلة لديك: {plantList}. افتح ملف النبات لمراجعة مرحلة النمو وسجل العناية والصحة." : $"Plants currently in your records: {plantList}. Open a plant profile to review its growth stage and care and health history.";
        return arabic ? "أنا مرشد Root2Rise المحلي. يمكنني مساعدتك في مراجعة الري والطقس والنباتات المسجلة والحصاد. أضف سؤالاً محدداً أو سجّل ملاحظة في ملف النبات." : "I’m the local Root2Rise gardening guide. I can help you review watering, weather, plants in your records, and harvest logging. Ask a specific question or add an observation to a plant profile.";
    }

    private static bool ContainsAny(string value, params string[] terms) => terms.Any(value.Contains);
}
