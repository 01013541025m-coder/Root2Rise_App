using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Root2Rise.Api.Data;

namespace Root2Rise.Api.Services;

public sealed class DevelopmentMailOutbox
{
    private readonly List<object> _items = [];
    public IReadOnlyList<object> Items => _items;
    public void Add(string subject, string link) => _items.Add(new { subject, link, createdAt = DateTime.UtcNow, label = "LOCAL DEVELOPMENT ONLY" });
}

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        if (!await db.CatalogPlants.AnyAsync())
        {
            db.CatalogPlants.AddRange(
                Plant("Basil", "Ocimum basilicum", "Herbs", "A fragrant culinary herb for a sunny windowsill or patio.", "basil.jpg", "6+ hours", "Keep soil lightly moist", "Rich, well-draining mix", "20–25 cm", "Spring to early summer", "Downy mildew", "Aphids", "Airflow and avoid wet leaves", "Isolate affected leaves; seek local extension advice."),
                Plant("Tomato", "Solanum lycopersicum", "Vegetables", "A productive container crop that needs support and sun.", "tomato.jpg", "6–8 hours", "Deep watering when top soil dries", "Compost-rich, well-draining mix", "30+ L", "Spring", "Leaf spot", "Whiteflies", "Rotate crops and water at soil level", "Remove affected foliage and consult local guidance."),
                Plant("Mint", "Mentha", "Herbs", "A vigorous herb best grown in its own container.", "herbs.jpg", "4–6 hours", "Moist, not waterlogged", "Moisture-retaining mix", "20 cm", "Spring", "Rust", "Aphids", "Good airflow", "Remove affected leaves; verify any treatment label."),
                Plant("Rosemary", "Salvia rosmarinus", "Herbs", "A drought-tolerant Mediterranean herb.", "rosemary.jpg", "6+ hours", "Allow top soil to dry", "Sandy, sharply draining mix", "25 cm", "Spring", "Root rot", "Spider mites", "Avoid overwatering", "Improve drainage and seek local guidance."),
                Plant("Sweet Pepper", "Capsicum annuum", "Vegetables", "Warm-season container pepper.", "pepper.jpg", "6+ hours", "Water consistently", "Fertile, draining mix", "25–30 L", "Warm spring", "Blossom end rot", "Aphids", "Steady watering and inspect leaves", "Correct care conditions and use verified local guidance."));
            await db.SaveChangesAsync();
        }
        await EnsureKnowledgeEntriesAsync(db);
        if (!await db.CalendarEntries.AnyAsync())
        {
            db.CalendarEntries.AddRange(
                new CalendarEntry { Title = "Prepare containers and sow warm-season herbs", Season = "Spring", Month = 3, Description = "General seasonal reminder. Adjust to your local climate." },
                new CalendarEntry { Title = "Review watering as temperatures rise", Season = "Summer", Month = 6, Description = "Check soil moisture and local forecast." },
                new CalendarEntry { Title = "Plan cool-season crops", Season = "Autumn", Month = 9, Description = "Use locally appropriate planting dates." });
            await db.SaveChangesAsync();
        }

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync("Admin")) await roles.CreateAsync(new IdentityRole("Admin"));
        var email = Environment.GetEnvironmentVariable("ROOT2RISE_ADMIN_EMAIL");
        var password = Environment.GetEnvironmentVariable("ROOT2RISE_ADMIN_PASSWORD");
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            var users = services.GetRequiredService<UserManager<AppUser>>();
            var admin = await users.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new AppUser { UserName = email, Email = email, EmailConfirmed = true, DisplayName = "Garden Curator", PreferredLanguage = "en" };
                var created = await users.CreateAsync(admin, password);
                if (created.Succeeded) await users.AddToRoleAsync(admin, "Admin");
            }
            else if (!await users.IsInRoleAsync(admin, "Admin")) await users.AddToRoleAsync(admin, "Admin");
        }
    }

    private static async Task EnsureKnowledgeEntriesAsync(AppDbContext db)
    {
        KnowledgeEntry[] referenceEntries =
        [
            new() { Title = "Water at the soil line", Category = "Care", Content = "Check soil moisture before watering. Plant and weather needs vary; water near the soil line so roots receive moisture while leaves stay relatively dry. Use the plant profile as a guide.", ArabicTitle = "اسقِ عند سطح التربة", ArabicContent = "تحقق من رطوبة التربة قبل الري. تختلف احتياجات النبات والطقس؛ اسقِ قرب سطح التربة لتصل الرطوبة إلى الجذور مع بقاء الأوراق جافة قدر الإمكان. ارجع إلى إرشادات النبات." },
            new() { Title = "Mulch helps conserve moisture", Category = "Care", Content = "A thin layer of clean organic mulch can reduce evaporation and soil splash. Keep mulch a little away from stems, and check soil moisture under it before watering.", ArabicTitle = "الغطاء العضوي يحافظ على الرطوبة", ArabicContent = "قد تساعد طبقة رقيقة من الغطاء العضوي النظيف على تقليل تبخر الماء وتناثر التربة. اترك مسافة حول السيقان، وافحص رطوبة التربة أسفل الغطاء قبل الري." },
            new() { Title = "Inspect before treating", Category = "Plant health", Content = "Record symptoms and check the underside of leaves. Diagnosis demo content is not a confirmed diagnosis; follow pesticide labels and local guidance.", ArabicTitle = "افحص قبل العلاج", ArabicContent = "سجل الأعراض وافحص أسفل الأوراق. محتوى التشخيص التجريبي ليس تشخيصاً مؤكداً؛ اتبع ملصقات المبيدات والإرشادات المحلية." },
            new() { Title = "Track yellowing, spots, and wilting", Category = "Plant health", Content = "Note when yellowing, leaf spots, or wilting first appear and whether they spread. Compare older and newer leaves, soil moisture, light, and recent care changes; similar symptoms can have different causes.", ArabicTitle = "تابع الاصفرار والبقع والذبول", ArabicContent = "سجل وقت ظهور اصفرار الأوراق أو البقع أو الذبول وما إذا كانت تنتشر. قارن الأوراق القديمة والجديدة ورطوبة التربة والإضاءة وتغييرات العناية؛ فقد تنتج الأعراض المتشابهة عن أسباب مختلفة." },
            new() { Title = "Check leaves for aphids and mites", Category = "Pest", Content = "Inspect leaf undersides and tender shoots for aphids, shed skins, sticky honeydew, mite stippling, or fine webbing. Confirm the pest before choosing a response; a gentle water rinse may dislodge some small pests.", ArabicTitle = "افحص الأوراق بحثاً عن المن والعث", ArabicContent = "افحص أسفل الأوراق والنموات الغضة بحثاً عن المن أو القشور المتساقطة أو الندوة العسلية اللزجة أو آثار العث أو خيوطه الدقيقة. تأكد من نوع الآفة قبل اختيار الإجراء؛ فقد يساعد شطف لطيف بالماء على إزالة بعض الآفات الصغيرة." },
            new() { Title = "Use integrated pest management", Category = "Pest", Content = "Start integrated pest management by identifying the pest and checking how much damage it is causing. For a small outbreak, consider hand removal, pruning badly affected parts, or isolating the plant; protect beneficial insects and avoid unnecessary pesticide use.", ArabicTitle = "استخدم الإدارة المتكاملة للآفات", ArabicContent = "ابدأ الإدارة المتكاملة للآفات بتحديد الآفة وتقدير الضرر. عند الإصابة المحدودة، يمكن إزالة الآفات يدوياً أو تقليم الأجزاء المتضررة بشدة أو عزل النبات؛ واحمِ الحشرات النافعة وتجنب المبيدات غير الضرورية." },
            new() { Title = "Adjust care as seasons change", Category = "Seasonal", Content = "Seasonal changes in temperature, daylight, and wind affect plant growth and water use. Recheck soil moisture and light when spring or autumn conditions shift, and move containers gradually to avoid sudden exposure.", ArabicTitle = "عدّل العناية مع تغير الفصول", ArabicContent = "تؤثر تغيرات الحرارة وضوء النهار والرياح بين الفصول في نمو النبات واستهلاكه للماء. أعد فحص رطوبة التربة والإضاءة عند تغير أجواء الربيع أو الخريف، وانقل الأصص تدريجياً لتجنب التعرض المفاجئ." },
            new() { Title = "Time sowing for your local climate", Category = "Seasonal", Content = "Use local frost dates, current seasonal guidance, and the seed packet's sowing or transplant instructions to time planting. Calendar months are only a starting point because climate and growing conditions differ by location.", ArabicTitle = "حدد موعد الزراعة وفق مناخ منطقتك", ArabicContent = "استعن بمواعيد الصقيع المحلية والإرشادات الموسمية الحالية وتعليمات البذر أو نقل الشتلات على عبوة البذور. الأشهر في التقويم نقطة بداية فقط لأن المناخ وظروف الزراعة تختلف من مكان إلى آخر." },
            new() { Title = "Read pesticide labels before use", Category = "Safety", Content = "Before using any pesticide, read and follow its full label, including approved plants, protective equipment, application limits, pollinator precautions, and harvest interval. Never mix products or use them contrary to local rules.", ArabicTitle = "اقرأ ملصق المبيد قبل الاستخدام", ArabicContent = "قبل استخدام أي مبيد، اقرأ الملصق كاملاً واتبع تعليماته، بما في ذلك النباتات المسموح بها ومعدات الوقاية وحدود الاستخدام واحتياطات الملقحات وفترة ما قبل الحصاد. لا تخلط المنتجات ولا تستخدمها بما يخالف القواعد المحلية." },
            new() { Title = "Store garden products safely", Category = "Safety", Content = "Keep fertilizers, pesticides, and other garden products in their original labeled containers, closed and secured away from children, pets, food, and water. Follow label directions and local guidance for spills and disposal.", ArabicTitle = "خزّن مستلزمات الحديقة بأمان", ArabicContent = "احتفظ بالأسمدة والمبيدات وسائر مستلزمات الحديقة في عبواتها الأصلية ذات الملصقات، مغلقة وبعيدة عن الأطفال والحيوانات الأليفة والطعام والماء. اتبع تعليمات الملصق والإرشادات المحلية عند الانسكاب أو التخلص منها." },
            new() { Title = "Check drainage in containers", Category = "Care", Content = "Make sure containers have open drainage holes and empty standing water from saucers. Poor drainage can leave roots oxygen-starved; water according to soil moisture rather than a fixed calendar.", ArabicTitle = "تحقق من تصريف الأصص", ArabicContent = "تأكد من انفتاح فتحات التصريف وأفرغ الماء الراكد من الصحون. قد يؤدي ضعف التصريف إلى نقص الأكسجين حول الجذور؛ اسقِ وفق رطوبة التربة بدلاً من جدول ثابت." },
            new() { Title = "Compare plant symptoms over time", Category = "Plant health", Content = "Photograph or note changes in leaf color, growth, and new spots over several days. Check watering, light, and recent weather; a symptom record helps you notice patterns but does not confirm a disease.", ArabicTitle = "قارن أعراض النبات مع الوقت", ArabicContent = "صوّر أو دوّن تغير لون الأوراق والنمو وظهور البقع الجديدة على مدى عدة أيام. راجع الري والإضاءة والطقس؛ يساعد سجل الأعراض على ملاحظة الأنماط لكنه لا يؤكد وجود مرض." },
            new() { Title = "Inspect new plants before grouping", Category = "Pest", Content = "Check new plants, leaf undersides, stems, and pot rims for eggs or insects before placing them beside other plants. Keep a suspect plant separate while you monitor it and confirm any pest identification.", ArabicTitle = "افحص النباتات الجديدة قبل جمعها", ArabicContent = "افحص النباتات الجديدة وأسفل الأوراق والسيقان وحواف الأصيص بحثاً عن البيوض أو الحشرات قبل وضعها قرب النباتات الأخرى. اعزل النبات المشتبه به مؤقتاً وراقبه وتأكد من تحديد الآفة." },
            new() { Title = "Protect plants from sudden cold", Category = "Seasonal", Content = "Check the local forecast for a sudden cold spell or frost. Move vulnerable containers to a sheltered place when appropriate and follow crop-specific local advice; a calendar date alone cannot predict safe outdoor conditions.", ArabicTitle = "احمِ النباتات من البرد المفاجئ", ArabicContent = "تابع التوقعات المحلية لموجات البرد أو الصقيع المفاجئة. انقل الأصص الحساسة إلى مكان محمي عند الحاجة واتبع الإرشادات المحلية للمحصول؛ فالتاريخ وحده لا يحدد ملاءمة الظروف الخارجية." },
            new() { Title = "Wash hands and tools after garden work", Category = "Safety", Content = "Wash hands after handling soil, compost, or garden treatments, and clean tools between plants when disease spread is a concern. Wear task-appropriate gloves and keep tools and products away from children and pets.", ArabicTitle = "اغسل اليدين والأدوات بعد العمل", ArabicContent = "اغسل يديك بعد التعامل مع التربة أو السماد العضوي أو مواد المعالجة، ونظف الأدوات بين النباتات عند احتمال انتقال المرض. استخدم قفازات مناسبة للمهمة وأبعد الأدوات والمواد عن الأطفال والحيوانات الأليفة." }
        ];

        var existing = await db.KnowledgeEntries.ToListAsync();
        var existingKeys = existing.Select(KnowledgeKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var counts = existing
            .Where(entry => entry.IsPublished)
            .GroupBy(entry => entry.Category)
            .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        var additions = new List<KnowledgeEntry>();

        foreach (var entry in referenceEntries)
        {
            counts.TryGetValue(entry.Category, out var count);
            if (count >= 2 || !existingKeys.Add(KnowledgeKey(entry))) continue;
            additions.Add(entry);
            counts[entry.Category] = count + 1;
        }

        if (additions.Count == 0) return;
        db.KnowledgeEntries.AddRange(additions);
        await db.SaveChangesAsync();
    }

    private static string KnowledgeKey(KnowledgeEntry entry) => $"{entry.Category.Trim()}|{entry.Title.Trim()}";

    private static CatalogPlant Plant(string name, string scientific, string category, string description, string image, string sun, string water, string mix, string pot, string season, string diseases, string pests, string prevention, string treatment) => new()
    {
        Name = name, ScientificName = scientific, Category = category, Description = description, Image = image,
        Sunlight = sun, Watering = water, SoilMix = mix, PotSize = pot, PlantingSeason = season,
        Difficulty = "Beginner friendly", Diseases = diseases, Pests = pests, Prevention = prevention, Treatment = treatment
    };
}
