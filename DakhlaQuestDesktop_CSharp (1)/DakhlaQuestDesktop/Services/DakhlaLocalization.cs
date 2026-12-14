using DakhlaQuest.Models;

namespace DakhlaQuest.Services;

public static class DakhlaI18n
{
    public static AppLanguage Current { get; set; } = AppLanguage.Fr;
    public static bool IsAr => Current == AppLanguage.Ar;
    public static bool IsEn => Current == AppLanguage.En;

    private static readonly Dictionary<string, (string Fr, string Ar, string En)> Strings = new(StringComparer.Ordinal)
    {
        // Window & Header
        ["app.window_title"] = ("DakhlaQuest (.NET 10) — Accueil Virtuel, Patrimoine Hassani & Lagune", "DakhlaQuest (.NET 10) — الاستقبال الافتراضي، التراث الحساني والبحيرة", "DakhlaQuest (.NET 10) — Virtual Welcome, Hassani Heritage & Lagoon"),
        ["hdr.music_play"] = ("▶ Musique Hassanie", "▶ موسيقى حسانية", "▶ Hassani Music"),
        ["hdr.music_active"] = ("❚❚ Musique Active", "❚❚ الموسيقى شغالة", "❚❚ Music Playing"),
        ["hdr.mode_azawan"] = ("Azawan", "أزاوان", "Azawan"),
        ["hdr.mode_tidinit"] = ("Tidinit", "تيدينيت", "Tidinit"),
        ["hdr.mode_waves"] = ("Vagues", "الأمواج", "Waves"),
        ["hdr.save_json"] = ("Sauver JSON", "حفظ JSON", "Save JSON"),
        ["hdr.saved_toast"] = ("Progression sauvegardée dans Mes Documents.", "تم حفظ التقدم بنجاح في المستندات.", "Progress saved to My Documents."),
        ["hdr.music_on_toast"] = ("Musique Azawan (Tidinit & lagune) activée.", "تم تشغيل موسيقى أزاوان وبحيرة الداخلة.", "Azawan music (Tidinit & lagoon) enabled."),
        ["hdr.music_off_toast"] = ("Musique hassanie en pause.", "تم إيقاف الموسيقى الحسانية مؤقتاً.", "Hassani music paused."),
        ["hdr.lang_toast"] = ("Langue : Français", "اللغة: العربية (ترحيب بالداخلة)", "Language: English"),

        // Page titles
        ["page.overview"] = ("Accueil · Presqu'île de Dakhla", "الرئيسية · شبه جزيرة الداخلة", "Home · Dakhla Peninsula"),
        ["page.profile"] = ("Profil Explorateur & Avatar Sahraoui", "ملف المستكشف والصورة الصحراوية", "Explorer Profile & Sahrawi Avatar"),
        ["page.map"] = ("Carte Interactive 2D de la Presqu'île", "الخريطة التفاعلية ثنائية الأبعاد للداخلة", "Interactive 2D Peninsula Map"),
        ["page.stages"] = ("Quêtes d'Exploration (4 Étapes)", "مهام الاستكشاف (4 مراحل)", "Exploration Quests (4 Stages)"),
        ["page.videos"] = ("Cinémathèque Vivante & Culture Hassanie", "مكتبة الفيديو والثقافة الحسانية", "Living Cinema & Hassani Culture"),
        ["page.games"] = ("Espace Jeux & Atelier Musical", "فضاء الألعاب والورشة الموسيقية", "Games Hub & Music Studio"),
        ["page.instrument"] = ("Atelier Tidinit & Tbal Hassani", "ورشة آلة التيدينيت والطبل الحساني", "Tidinit & Tbal Musical Studio"),
        ["page.souk"] = ("Souk Virtuel & Vocabulaire Hassani", "السوق الافتراضي والمعجم الحساني", "Virtual Souk & Hassani Vocabulary"),
        ["page.planner"] = ("Planificateur de Séjour (1 à 3 jours)", "مخطط الإقامة في الداخلة (1 إلى 3 أيام)", "Stay Planner (1–3 Days)"),
        ["page.badges"] = ("Galerie des 12 Badges Sahraouis", "معرض الشارات الصحراوية (12 شارة)", "12 Sahrawi Badges Gallery"),
        ["page.leaderboard"] = ("Classement Comparatif des Explorateurs", "الترتيب التنافسي للمستكشفين", "Explorers Comparative Leaderboard"),
        ["page.passport"] = ("Passeport Officiel & Carte Postale PNG", "جواز السفر الرسمي والبطاقة البريدية", "Official Passport & PNG Postcard"),

        // Sidebar groups & items
        ["grp.discovery"] = ("DÉCOUVERTE", "الاستكشاف", "DISCOVERY"),
        ["grp.culture"] = ("CULTURE & JEUX", "الثقافة والألعاب", "CULTURE & GAMES"),
        ["grp.collection"] = ("COLLECTION", "المجموعة", "COLLECTION"),
        ["nav.overview"] = ("Accueil", "الرئيسية", "Home"),
        ["nav.profile"] = ("Profil & Avatar", "الملف والأفاتار", "Profile & Avatar"),
        ["nav.map"] = ("Carte 2D", "الخريطة 2D", "2D Map"),
        ["nav.stages"] = ("Quêtes", "المهام", "Quests"),
        ["nav.videos"] = ("Cinémathèque", "الفيديوهات", "Cinema"),
        ["nav.games"] = ("Jeux & Musique", "الألعاب والموسيقى", "Games & Music"),
        ["nav.souk"] = ("Souk & Hassani", "السوق والحسانية", "Souk & Hassani"),
        ["nav.planner"] = ("Séjour 1–3 j", "برنامج 1–3 أيام", "1–3 Day Trip"),
        ["nav.badges"] = ("Badges", "الشارات", "Badges"),
        ["nav.leaderboard"] = ("Classement", "الترتيب", "Leaderboard"),
        ["nav.passport"] = ("Passeport & PNG", "جواز السفر", "Passport & PNG"),
        ["sidebar.visitor"] = ("Visiteur", "زائر", "Visitor"),
        ["sidebar.setup_profile"] = ("Configurer le profil →", "إعداد الملف الشخصي ←", "Set up profile →"),
        ["sidebar.progress"] = ("PROGRESSION DAKHLA", "تقدم الداخلة", "DAKHLA PROGRESS"),
        ["rank.ambassador"] = ("Ambassadeur", "سفير الداخلة", "Ambassador"),
        ["rank.explorer"] = ("Explorateur", "مستكشف", "Explorer"),
        ["rank.traveler"] = ("Voyageur", "مسافر", "Traveler"),
        ["stats.quests"] = ("quêtes", "مهام", "quests"),
        ["stats.badges"] = ("badges", "شارات", "badges"),

        // Overview
        ["ov.eyebrow"] = ("DakhlaQuest · Accueil virtuel, patrimoine hassani et lagune", "DakhlaQuest · الاستقبال الافتراضي، التراث الحساني والبحيرة", "DakhlaQuest · Virtual welcome, Hassani heritage & lagoon"),
        ["ov.title_default"] = ("Découvrez les traditions et la lagune de Dakhla", "اكتشف تقاليد وبحيرة الداخلة الخلابة", "Discover Dakhla's Traditions & Turquoise Lagoon"),
        ["ov.title_user"] = ("Marhaba à Dakhla, {0}", "مرحباً بك في الداخلة، {0}", "Marhaba to Dakhla, {0}"),
        ["ov.sub_user"] = ("Poursuivez vos quêtes sur la presqu’île, jouez du Tidinit & Tbal, regardez les capsules animées et complétez votre Passeport.", "واصل مهامك في شبه الجزيرة، اعزف التيدينيت والطبل، شاهد الأفلام التوثيقية وأكمل جواز سفرك.", "Continue your quests across the peninsula, play Tidinit & Tbal, watch animated films, and complete your Passport."),
        ["ov.sub_default"] = ("Configurez votre profil sahraoui, explorez la carte interactive 2D, regardez les capsules vivantes et jouez aux 3 expériences interactives.", "أعدّ ملفك الصحراوي، استكشف الخريطة التفاعلية، شاهد الفيديوهات التراثية والعب الألعاب الثلاث.", "Set up your Sahrawi profile, explore the interactive 2D map, watch living films, and play 3 interactive experiences."),
        ["ov.cta_resume"] = ("Reprendre ma quête →", "مواصلة مهمتي ←", "Resume my quest →"),
        ["ov.cta_start"] = ("Démarrer mon profil →", "بدء ملفي الشخصي ←", "Start my profile →"),
        ["ov.cta_map"] = ("Carte 2D", "الخريطة 2D", "2D Map"),
        ["ov.cta_games"] = ("Espace Jeux (3)", "فضاء الألعاب (3)", "Games Hub (3)"),
        ["ov.cta_souk"] = ("Souk virtuel", "السوق الافتراضي", "Virtual Souk"),
        ["ov.cta_plan"] = ("Séjour 1–3 j", "برنامج 1–3 أيام", "1–3 Day Stay"),
        ["ov.hero_cap1"] = ("Presqu’île du Rio de Oro", "شبه جزيرة وادي الذهب (الداخلة)", "Rio de Oro Peninsula"),
        ["ov.hero_cap2"] = ("23°43′N 15°56′W · Panorama lagune", "23°43′N 15°56′W · بانوراما البحيرة", "23°43′N 15°56′W · Lagoon Panorama"),
        ["ov.kpi1"] = ("Quêtes validées", "المهام المنجزة", "Completed Quests"),
        ["ov.kpi2"] = ("Badges collectés", "الشارات المحصلة", "Collected Badges"),
        ["ov.kpi3"] = ("Classement actuel", "الترتيب الحالي", "Current Rank"),
        ["ov.kpi4"] = ("Points d’expérience", "نقاط الخبرة (XP)", "Experience Points"),
        ["ov.kpi2_sub"] = ("Ouvrir la galerie →", "فتح معرض الشارات ←", "Open badge gallery →"),
        ["ov.kpi3_sub"] = ("Voir le classement →", "عرض الترتيب ←", "View leaderboard →"),
        ["ov.kpi4_sub"] = ("{0} XP au Souk →", "{0} XP متاحة في السوق ←", "{0} XP in Souk →"),
        ["ov.unranked"] = ("Non classé", "غير مصنف", "Unranked"),
        ["ov.her_eye"] = ("Identité culturelle · Couleurs et traditions du Sahara Atlantique", "الهوية الثقافية · ألوان وتقاليد الصحراء الأطلسية", "Cultural identity · Colors & traditions of Atlantic Sahara"),
        ["ov.her_title"] = ("L’art de l’accueil à Dakhla", "فن الضيافة والاستقبال في الداخلة", "The Art of Hospitality in Dakhla"),
        ["ov.btn_tidinit"] = ("♪ Jouer du Tidinit & Tbal", "♪ اعزف التيدينيت والطبل", "♪ Play Tidinit & Tbal"),
        ["ov.btn_pat"] = ("Explorer le patrimoine", "استكشف التراث", "Explore Heritage"),
        ["ov.trad1_t"] = ("La Deraa & l’Indigo Sahraoui", "الدراعة واللون النيلي الصحراوي", "The Deraa & Sahrawi Indigo"),
        ["ov.trad1_d"] = ("Tunique ample bleu indigo des provinces du Sud, symbole de fraîcheur et d’élégance.", "لباس تقليدي واسع باللون النيلي يرمز للأصالة والأناقة في الأقاليم الجنوبية.", "Flowing indigo tunic of Morocco’s southern provinces, symbol of coolness and elegance."),
        ["ov.trad2_t"] = ("Cérémonial des 3 Verres de Thé", "طقوس الشاي الصحراوي الثلاثة", "Ceremony of 3 Tea Glasses"),
        ["ov.trad2_d"] = ("Accueil sous la khaïma : premier verre amer, deuxième doux et troisième suave.", "استقبال تحت الخيمة: الكأس الأول مر كالحياة، الثاني حلو كالحب، والثالث خفيف ولذيذ.", "Hospitality under the khaïma: first glass bitter, second sweet, third gentle."),
        ["ov.trad3_t"] = ("Tissage & Artisanat du Laiton", "النسيج وصناعة النحاس والفضة", "Weaving & Brass Craftsmanship"),
        ["ov.trad3_d"] = ("Plateaux gravés, nattes tressées et travail traditionnel du cuir et de l’argent.", "صواني منقوشة، حصائر تقليدية، وصياغة متقنة للجلد والفضة.", "Engraved trays, woven mats, and traditional leather and silverwork."),
        ["ov.voc_prompt"] = ("Audio vocal Hassani authentique (cliquez sur un mot pour écouter la voix + Tidinit) :", "النطق الصوتي الحساني الأصيل (اضغط على أي كلمة للاستماع إلى الصوت + التيدينيت):", "Authentic Hassani vocal audio (click any word to hear voice + Tidinit):"),
        ["ov.voc_speak"] = ("🔊 Écouter la voix hassanie", "🔊 استمع للنطق الحساني", "🔊 Hear Hassani Voice"),
        ["ov.vid_eye"] = ("Cinémathèque vivante · Animations HD & musique hassanie", "سينماتيك حية · صور عالية الدقة وموسيقى حسانية", "Living cinema · HD motion & Hassani music"),
        ["ov.vid_title"] = ("Vidéos de Dakhla & Culture Hassanie", "فيديوهات الداخلة والثقافة الحسانية", "Dakhla & Hassani Culture Videos"),
        ["ov.vid_btn"] = ("▶ Ouvrir la cinémathèque", "▶ فتح مكتبة الفيديو", "▶ Open Video Studio"),
        ["ov.quests_hdr"] = ("Quêtes d’exploration à Dakhla (ordonnées selon vos préférences)", "مهام استكشاف الداخلة (مرتبة حسب اهتماماتك)", "Dakhla Exploration Quests (ordered by your preferences)"),
        ["ov.quest_done"] = ("✓ Validée", "✓ مكتملة", "✓ Completed"),
        ["ov.quest_go"] = ("Explorer →", "استكشف ←", "Explore →"),
        ["ov.mis_hdr"] = ("Missions d’accueil actives", "مهام الاستقبال النشطة", "Active Welcome Missions"),
        ["ov.mis_done"] = ("Accomplie", "منجزة", "Done"),
        ["ov.pod_hdr"] = ("Podium du classement", "منصة الترتيب", "Leaderboard Podium"),
        ["ov.pod_all"] = ("Voir tout →", "عرض الكل ←", "View all →"),
        ["ov.quests_eye"] = ("Votre prochaine aventure", "مغامرتك القادمة", "Your next adventure"),
        ["ov.quests_map"] = ("Voir la carte →", "عرض الخريطة ←", "View the map →"),
        ["ov.disclaimer"] = (
            "Note pédagogique : Le guide virtuel Tariq, les missions d’accueil et les profils repères du classement sont des éléments fictifs conçus pour l’apprentissage ; les données sur Dakhla sont documentées par des sources officielles.",
            "ملاحظة تربوية: الدليل الافتراضي طارق ومهام الاستقبال وبعض ملفات الترتيب عناصر محاكاة تعليمية، بينما تستند معطيات الداخلة إلى مصادر رسمية موثوقة.",
            "Learning note: Virtual guide Tariq, welcome missions, and benchmark leaderboard profiles are fictional learning aids; Dakhla facts are sourced from official references."
        ),
        ["ov.road_eye"] = ("Comment ça marche", "كيف تعمل اللعبة", "How it works"),
        ["ov.road_hdr"] = ("Gagnez des points, décrochez vos badges", "اربح النقاط واحصل على شاراتك", "Earn points, unlock your badges"),
        ["ov.road_step_fmt"] = ("ÉTAPE {0}", "المرحلة {0}", "STEP {0}"),
        ["ov.road_next_tag"] = ("★ COMMENCEZ ICI", "★ ابدأ من هنا", "★ START HERE"),
        ["ov.road_got"] = ("✓ OBTENU", "✓ تم", "✓ EARNED"),
        ["ov.road_more"] = ("Plus de XP avec :", "مزيد من النقاط مع:", "More XP with:"),
        ["ov.road_go"] = ("Y aller →", "هيا بنا ←", "Let’s go →"),
        ["ov.road_next"] = ("Prochain objectif : {0} (+{1} XP)", "الهدف التالي: {0} (+{1} نقطة)", "Next goal: {0} (+{1} XP)"),
        ["ov.road_all"] = ("🏆 Bravo ! Parcours d’accueil terminé. Continuez avec les jeux et le souk pour collectionner tous les badges.", "🏆 أحسنت! أنهيت مسار الاستقبال. تابع مع الألعاب والسوق لجمع كل الشارات.", "🏆 Well done! Welcome journey complete. Keep going with the games and the souk to collect every badge."),
        ["ov.road_d1"] = ("Créez votre pseudonyme et choisissez vos thèmes.", "أنشئ اسمك المستعار واختر اهتماماتك.", "Create your nickname and pick your themes."),
        ["ov.road_d2"] = ("Validez une quête liée à l’un de vos thèmes.", "أنجز مهمة مرتبطة بأحد اهتماماتك.", "Complete a quest linked to one of your themes."),
        ["ov.road_d3"] = ("Visez 75 % de bonnes réponses sur 2 quêtes minimum.", "حقق 75٪ من الإجابات الصحيحة في مهمتين على الأقل.", "Reach 75% correct answers on at least 2 quests."),
        ["ov.road_d4"] = ("Terminez les 4 quêtes : le sceau d’Ambassadeur est à vous.", "أنهِ المهام الأربع لتنال ختم سفير الداخلة.", "Finish all 4 quests to earn the Ambassador seal."),
        ["ov.road_x1"] = ("Jeu nautique", "اللعبة البحرية", "Nautical game"),
        ["ov.road_x2"] = ("Tidinit & Tbal", "التيدينيت والطبل", "Tidinit & Tbal"),
        ["ov.road_x3"] = ("Défi chrono", "تحدي الوقت", "Time challenge"),
        ["ov.road_x4"] = ("Souk virtuel", "السوق الافتراضي", "Virtual souk"),
        ["cel.eye"] = ("NOUVEAU BADGE DÉBLOQUÉ", "شارة جديدة مفتوحة", "NEW BADGE UNLOCKED"),
        ["cel.title"] = ("Mabrouk !", "مبروك!", "Mabrouk!"),
        ["cel.count"] = ("{0} / {1} badges collectés", "{0} / {1} شارات تم جمعها", "{0} / {1} badges collected"),
        ["cel.tea"] = ("Trois verres de thé pour célébrer : amer comme la vie, doux comme l’amour, léger comme la brise.", "ثلاث كؤوس من الشاي للاحتفال: مرّ كالحياة، حلو كالحب، خفيف كنسيم البحر.", "Three glasses of tea to celebrate: bitter like life, sweet like love, gentle like the breeze."),
        ["cel.continue"] = ("Continuer l’aventure", "واصل المغامرة", "Continue the adventure"),
        ["cel.view"] = ("Voir mes badges", "عرض شاراتي", "View my badges"),

        // Profile
        ["prof.eye"] = ("PROFIL EXPLORATEUR · ÉTAPE 01", "ملف المستكشف · الخطوة 01", "EXPLORER PROFILE · STEP 01"),
        ["prof.title"] = ("Créez votre carte d’explorateur sahraoui", "أنشئ بطاقة المستكشف الصحراوي الخاصة بك", "Create your Sahrawi explorer card"),
        ["prof.sub"] = ("Choisissez votre tenue traditionnelle et vos préférences en 3 étapes rapides.", "اختر لباسك التقليدي وتفضيلاتك في 3 خطوات بسيطة.", "Choose your traditional outfit and preferences in 3 quick steps."),
        ["prof.status_on"] = ("✓ Profil actif", "✓ الملف مفعل", "✓ Active Profile"),
        ["prof.status_off"] = ("★ Récompense d’accueil", "★ مكافأة الترحيب", "★ Welcome Reward"),
        ["prof.status_on_sub"] = ("Badge DKL-PRF-00 (+50 XP) débloqué", "تم فتح شارة DKL-PRF-00 (+50 XP)", "Badge DKL-PRF-00 (+50 XP) unlocked"),
        ["prof.status_off_sub"] = ("Enregistrez pour gagner +50 XP", "احفظ الملف لربح +50 XP", "Save to earn +50 XP"),
        ["prof.avatar_hdr"] = ("Personnaliser l’avatar", "تخصيص الصورة الرمزية", "Customize Avatar"),
        ["prof.random"] = ("Aléatoire", "عشوائي", "Randomize"),
        ["prof.step1"] = ("1 · Identité du voyageur", "1 · هوية المسافر", "1 · Traveler Identity"),
        ["prof.pseudo"] = ("Pseudonyme *", "الاسم المستعار *", "Nickname *"),
        ["prof.city"] = ("Ville ou pays d’origine", "المدينة أو بلد الإقامة", "City or country of origin"),
        ["prof.step2"] = ("2 · Vos centres d’intérêt (cliquez pour choisir)", "2 · مراكز اهتمامك (اضغط للاختيار)", "2 · Your Interests (click to choose)"),
        ["prof.step3"] = ("3 · Style de voyage", "3 · أسلوب السفر", "3 · Travel Style"),
        ["prof.save_btn"] = ("✓ Enregistrer mon profil & explorer Dakhla", "✓ حفظ ملفي الشخصي واستكشاف الداخلة", "✓ Save Profile & Explore Dakhla"),
        ["prof.save_btn_bonus"] = ("✓ Enregistrer mon profil (+50 XP Badge Accueil)", "✓ حفظ ملفي الشخصي (+50 XP شارة الترحيب)", "✓ Save Profile (+50 XP Welcome Badge)"),
        ["prof.update_btn"] = ("✓ Mettre à jour mon profil explorateur", "✓ تحديث ملف المستكشف الخاص بي", "✓ Update Explorer Profile"),
        ["prof.origin_prefix"] = ("Origine : {0}", "الأصل: {0}", "Origin: {0}"),
        ["prof.default_name"] = ("Explorateur de Dakhla", "مستكشف الداخلة", "Dakhla Explorer"),
        ["prof.saved_toast"] = ("Profil enregistré pour {0} !", "تم حفظ الملف الشخصي لـ {0} بنجاح!", "Profile saved for {0}!"),
        ["prof.tenue"] = ("Tenue", "اللباس", "Outfit"),
        ["prof.tissu"] = ("Tissu", "القماش", "Fabric"),
        ["prof.coiffe"] = ("Coiffe", "غطاء الرأس", "Headwear"),
        ["prof.objet"] = ("Objet", "الإكسسوار", "Accessory"),
        ["prof.teint"] = ("Teint", "البشرة", "Skin"),
        ["prof.decor"] = ("Décor", "الخلفية", "Backdrop"),
        ["prof.opt.deraa"] = ("Deraa", "الدراعة", "Deraa"),
        ["prof.opt.melhfa"] = ("Melhfa", "الملحفة", "Melhfa"),
        ["prof.opt.indigo"] = ("Indigo", "نيلي", "Indigo"),
        ["prof.opt.sable"] = ("Sable", "رملي", "Sand"),
        ["prof.opt.turquoise"] = ("Lagune", "تركواز", "Lagoon"),
        ["prof.opt.bordeaux"] = ("Bordeaux", "خمري", "Burgundy"),
        ["prof.opt.cheche"] = ("Chèche", "الشاش", "Cheche"),
        ["prof.opt.couronne"] = ("Couronne", "تاج صحراوي", "Crown"),
        ["prof.opt.none"] = ("Sans", "بدون", "None"),
        ["prof.opt.theiere"] = ("Atay", "أتاي", "Tea Pot"),
        ["prof.opt.tidinit"] = ("Tidinit", "تيدينيت", "Tidinit"),
        ["prof.opt.kitesurf"] = ("Kite", "كايت", "Kite"),
        ["prof.opt.boussole"] = ("Cap", "بوصلة", "Compass"),
        ["prof.opt.light"] = ("Clair", "فاتح", "Light"),
        ["prof.opt.medium"] = ("Moyen", "متوسط", "Medium"),
        ["prof.opt.warm"] = ("Doré", "ذهبي", "Warm"),
        ["prof.opt.deep"] = ("Foncé", "داكن", "Deep"),
        ["prof.opt.lagune"] = ("Lagune", "البحيرة", "Lagoon"),
        ["prof.opt.dune"] = ("Dunes", "الكثبان", "Dunes"),
        ["prof.opt.nuit"] = ("Nuit", "ليلي", "Night"),
        ["prof.theme.lagune_h"] = ("Kitesurf, vent & eaux turquoise", "ركوب الأمواج والرياح والمياه الفيروزية", "Kitesurf, wind & turquoise waters"),
        ["prof.theme.biodiv_h"] = ("Réserve côtière & faune marine", "المحمية الساحلية والحياة البحرية", "Coastal reserve & marine wildlife"),
        ["prof.theme.patr_h"] = ("Khaïma, thé atay & musique", "الخيمة، الشاي الصحراوي والموسيقى", "Khaïma, mint tea & music"),
        ["prof.theme.litt_h"] = ("Dune Blanche & falaises atlantiques", "الكثيب الأبيض والمنحدرات الأطلسية", "White Dune & Atlantic cliffs"),
        ["prof.style.sport_h"] = ("Spots de vent & marées", "مواقع الرياح والمد والجزر", "Wind spots & tides"),
        ["prof.style.nat_h"] = ("Vasières Ramsar & oiseaux", "محميات رامسار والطيور المهاجرة", "Ramsar wetlands & birds"),
        ["prof.style.cult_h"] = ("Histoire, thé & traditions", "التاريخ، الشاي والتقاليد الحسانية", "History, tea & traditions"),
        ["prof.style.eq_h"] = ("Nature, culture & littoral", "الطبيعة، الثقافة والساحل", "Nature, culture & coast"),

        // Souk & Hassani Storefront
        ["souk.eye"] = ("Souk virtuel de Dakhla · Souvenirs artisanaux authentiques", "السوق الافتراضي بالداخلة · تحف وتذكارات تقليدية", "Dakhla Virtual Souk · Authentic Artisan Keepsakes"),
        ["souk.title"] = ("Échangez vos XP contre des objets sahraouis", "استبدل نقاط الخبرة بتذكارات صحراوية أصيلة", "Exchange XP for authentic Sahrawi crafts"),
        ["souk.sub"] = ("Vos achats au Souk n’enlèvent aucun point au Classement : ils exposent vos souvenirs sur votre Passeport.", "مشترياتك في السوق لا تنقص من ترتيبك، بل تزين جواز سفرك.", "Souk purchases never reduce your Leaderboard rank: they showcase keepsakes on your Passport."),
        ["souk.bal"] = ("Solde Souk", "رصيد السوق", "Souk Balance"),
        ["souk.col"] = ("Collection", "المقتنيات", "Collection"),
        ["souk.tot"] = ("Total XP", "مجموع XP", "Total XP"),
        ["souk.more_xp"] = ("Gagner plus d’XP dans les jeux →", "اربح نقاط XP إضافية في الألعاب ←", "Earn more XP in games →"),
        ["souk.all"] = ("Tous", "الكل", "All"),
        ["souk.owned"] = ("✓ Sur votre Passeport", "✓ في جواز سفرك", "✓ On your Passport"),
        ["souk.buy"] = ("Acquérir ({0} XP)", "اقتناء ({0} XP)", "Acquire ({0} XP)"),
        ["souk.missing"] = ("Manque {0} XP", "ينقص {0} XP", "Need {0} XP"),
        ["souk.voc_hdr"] = ("Carnet vocal · Vocabulaire Hassani authentique (Voix + Tidinit)", "الدفتر الصوتي · المعجم الحساني الأصيل (صوت + تيدينيت)", "Vocal Notebook · Authentic Hassani Phrases (Voice + Tidinit)"),
        ["souk.voc_count"] = ("{0} / {1} mots mémorisés", "{0} / {1} كلمات محفوظة", "{0} / {1} words learned"),
        ["souk.btn_listen"] = ("🔊 Voix & Mémoriser", "🔊 استمع واحفظ", "🔊 Hear & Learn"),
        ["souk.btn_relisten"] = ("🔊 Réécouter (✓ Appris)", "🔊 إعادة الاستماع (✓ محفوظ)", "🔊 Replay Voice (✓ Learned)"),
        ["souk.hero_badge"] = ("Maison d’Artisanat · Sahara Atlantique", "دار الصناعة التقليدية · الصحراء الأطلسية", "Artisan House · Atlantic Sahara"),
        ["souk.spotlight_kicker"] = ("Pièce recommandée pour vous", "تحفة مختارة لك", "Curated piece for you"),
        ["souk.inspect"] = ("Détails", "معاينة", "Inspect"),
        ["souk.filter_affordable"] = ("Accessibles ({0})", "متاح برصيدك ({0})", "Affordable ({0})"),
        ["souk.search_placeholder"] = ("Rechercher une pièce artisanale…", "ابحث عن تحفة تقليدية…", "Search artisan keepsakes…"),
        ["souk.empty_filter"] = ("Aucune pièce ne correspond à ce filtre.", "لا توجد تحف مطابقة لهذا التصفية.", "No keepsakes match this filter."),
        ["souk.reset_filter"] = ("Tout afficher", "عرض الكل", "Show all"),
        ["souk.origin_label"] = ("Savoir-faire & Matière", "الحرفة والمادة الأصيلة", "Craft & Material"),
        ["souk.progress_xp"] = ("Progression vers cette pièce : {0} / {1} XP", "التقدم نحو اقتناء التحفة: {0} / {1} XP", "Progress toward this piece: {0} / {1} XP"),
        ["souk.voc_sub"] = ("Écoutez chaque expression prononcée en hassani accompagnée d’un accord de tidinit pour débloquer votre maîtrise culturelle.", "استمع لكل عبارة حسانية مرفوقة بنغمة تيدينيت لتثبيت النطق الأصيل واكتساب الثقافة المحلية.", "Listen to each Hassani phrase paired with a tidinit chord to master local greetings."),
        ["souk.close"] = ("Fermer", "إغلاق", "Close"),
        ["souk.acquired_toast"] = ("Souvenir « {0} » ajouté au Passeport !", "تمت إضافة تذكار «{0}» إلى جواز السفر!", "Keepsake \"{0}\" added to your Passport!"),

        // Video Studio
        ["vid.eye"] = ("Cinémathèque immersive · Voix hassanie & musique azawan", "سينماتيك غامرة · صوت حساني وموسيقى أزاوان", "Immersive Cinema · Hassani voice & Azawan music"),
        ["vid.title"] = ("Vidéos vivantes de Dakhla & Traditions sahraouies", "فيديوهات الداخلة الحية والتقاليد الصحراوية", "Living Videos of Dakhla & Sahrawi Traditions"),
        ["vid.voice_btn"] = ("🔊 Voix Hassanie", "🔊 نطق العبارة الحسانية", "🔊 Speak Hassani Cue"),
        ["vid.pause"] = ("❚❚ Pause", "❚❚ إيقاف", "❚❚ Pause"),
        ["vid.play"] = ("▶ Lecture", "▶ تشغيل", "▶ Play"),
        ["vid.replay"] = ("↺ Relire", "↺ إعادة", "↺ Replay"),
        ["vid.playlist"] = ("Capsules documentaires ({0} films)", "الكبسولات الوثائقية ({0} أفلام)", "Documentary Films ({0})"),

        // Map + Local Check-in Radar
        ["map.eye"] = ("Espace virtuel 2D · Repérage géographique sur la presqu’île", "الفضاء التفاعلي · تحديد المواقع في شبه الجزيرة", "2D Virtual Space · Peninsula exploration"),
        ["map.title"] = ("Carte interactive de Dakhla (Rio de Oro)", "الخريطة التفاعلية للداخلة (وادي الذهب)", "Interactive Dakhla Peninsula Map"),
        ["map.all"] = ("Tous les espaces", "جميع المواقع", "All Spots"),
        ["map.rec"] = ("Recommandés", "الموصى بها", "Recommended"),
        ["map.pen"] = ("À découvrir", "للاكتشاف", "To Discover"),
        ["map.com"] = ("Validés", "المكتملة", "Completed"),
        ["map.open_stage"] = ("Ouvrir cette étape pédagogique →", "فتح هذه المرحلة التربوية ←", "Open this quest stage →"),
        ["map.review_stage"] = ("Revoir le dossier et l’activité →", "مراجعة الملف والنشاط ←", "Review dossier & activity →"),
        ["map.spot_header"] = ("Espace 0{0} · {1}", "المحطة 0{0} · {1}", "Spot 0{0} · {1}"),
        ["map.pref_yes"] = ("★ Correspond à vos thèmes prioritaires", "★ يتطابق مع اهتماماتك المفضلة", "★ Matches your priority themes"),
        ["map.pref_no"] = ("Découverte complémentaire du territoire", "اكتشاف تكميلي للمنطقة", "Complementary territory discovery"),
        ["map.done_xp"] = ("✓ Étape validée (+{0} XP)", "✓ مرحلة مكتملة (+{0} XP)", "✓ Stage completed (+{0} XP)"),
        ["map.reward_xp"] = ("Récompense : +{0} XP · Badge {1}", "المكافأة: +{0} XP · شارة {1}", "Reward: +{0} XP · Badge {1}"),
        ["map.sim_btn"] = ("Balade virtuelle", "جولة افتراضية", "Walk Simulator"),
        ["map.qr_btn"] = ("Scanner QR (+45 XP)", "مسح QR (+45 XP)", "Scan QR (+45 XP)"),
        ["map.qr_done"] = ("✓ Tampon obtenu", "✓ تم الختم", "✓ Stamped"),
        ["map.stamps_count"] = ("{0} cafés/lieux scannés", "{0} أماكن ممسوحة", "{0} check-ins"),
        ["map.radar_near"] = ("Pause café/thé à proximité : {0} · Scannez le code QR !", "أنت قريب من {0} · امسح رمز QR لربح النقاط!", "Nearby tea/cafe spot: {0} · Scan QR for XP!"),

        // Stages
        ["st.space_hdr"] = ("Espace 0{0} · {1}", "المرحلة 0{0} · {1}", "Stage 0{0} · {1}"),
        ["st.takeaway"] = ("À retenir : {0}", "خلاصة مهمة: {0}", "Key takeaway: {0}"),
        ["st.sources"] = ("Sources : {0}", "المصادر: {0}", "Sources: {0}"),
        ["st.challenge_hdr"] = ("DÉFI PÉDAGOGIQUE · +{0} XP", "التحدي التربوي · +{0} XP", "LEARNING CHALLENGE · +{0} XP"),
        ["st.hint"] = ("Indice : {0}", "تلميح: {0}", "Hint: {0}"),
        ["st.validate"] = ("Valider ma réponse", "تأكيد إجابتي", "Submit Answer"),
        ["st.verify_match"] = ("Vérifier les associations", "التحقق من المطابقات", "Verify Matches"),
        ["st.validate_order"] = ("Valider l’ordre des 3 verres", "تأكيد ترتيب الكؤوس الثلاثة", "Confirm 3-Glass Order"),
        ["st.speak_btn"] = ("🔊 Écouter en Hassani", "🔊 استمع بالحسانية", "🔊 Hear in Hassani"),
        ["st.badge_done"] = ("✓ {0}", "✓ {0}", "✓ {0}"),
        ["st.badge_todo"] = ("Badge : {0}", "الشارة: {0}", "Badge: {0}"),
        ["st.res_ok"] = ("✓ Réussi (+{0} XP) — Badge {1}", "✓ إجابة موفقة (+{0} XP) — شارة {1}", "✓ Passed (+{0} XP) — Badge {1}"),
        ["st.res_done"] = ("• Complété (+{0} XP) — Badge {1}", "• مكتمل (+{0} XP) — شارة {1}", "• Completed (+{0} XP) — Badge {1}"),
        ["st.select_role"] = ("-- Sélectionner le rôle écologique --", "-- اختر الدور البيئي --", "-- Select ecological role --"),
        ["st.match_error"] = (
            "Certaines associations écologiques étaient inversées. Relisez les fiches espèces pour consolider.",
            "بعض المطابقات البيئية كانت معكوسة. راجع الملف المعرفي للتثبيت.",
            "Some ecological matches were swapped. Review the species facts to reinforce."
        ),
        ["st.stage_validated_toast"] = ("Étape validée : {0}", "تمت المصادقة على المرحلة: {0}", "Stage completed: {0}"),

        // Planner
        ["plan.eye"] = ("Planificateur de séjour · Programme personnalisé 1 à 3 jours", "مخطط الإقامة · برنامج مخصص من 1 إلى 3 أيام", "Stay Planner · Custom 1 to 3 day itinerary"),
        ["plan.title"] = ("Votre itinéraire sur mesure à Dakhla", "برنامج رحلتك المخصص في الداخلة", "Your Custom Dakhla Itinerary"),
        ["plan.dl"] = ("↓ Télécharger (.txt)", "↓ تحميل البرنامج (.txt)", "↓ Download (.txt)"),
        ["plan.view_map"] = ("Voir sur la carte", "عرض على الخريطة", "View on Map"),
        ["plan.dur"] = ("Durée du séjour :", "مدة الإقامة:", "Trip Duration:"),
        ["plan.style"] = ("Rythme & affinité touristique :", "أسلوب الرحلة:", "Travel Pace & Style:"),
        ["plan.day_1"] = ("1 jour (Escale)", "يوم واحد", "1 Day"),
        ["plan.days_n"] = ("{0} jours", "{0} أيام", "{0} Days"),
        ["plan.day_hdr"] = ("JOUR 0{0}", "اليوم 0{0}", "DAY 0{0}"),
        ["plan.tip_prefix"] = ("Conseil : {0}", "نصيحة: {0}", "Tip: {0}"),
        ["plan.footer_txt"] = ("Envie de garder un souvenir illustré de votre séjour ? Générez votre Carte Postale PNG depuis le Passeport.", "هل تريد الاحتفاظ بتذكار مصور لرحلتك؟ أنشئ بطاقتك البريدية من جواز السفر.", "Want an illustrated keepsake of your stay? Generate your PNG Postcard in the Passport."),
        ["plan.footer_btn"] = ("Ouvrir Passeport & Carte Postale →", "فتح جواز السفر والبطاقة ←", "Open Passport & Postcard →"),
        ["plan.exported_toast"] = ("Itinéraire exporté en .txt !", "تم تصدير برنامج الرحلة بنجاح!", "Itinerary exported as .txt!"),

        // Passport & Community
        ["pass.tab_pass"] = ("Passeport & Carte Postale PNG", "جواز السفر والبطاقة البريدية", "Passport & PNG Postcard"),
        ["pass.tab_badges"] = ("Galerie des 12 Badges", "معرض الشارات (12)", "12 Badges Gallery"),
        ["pass.tab_board"] = ("Classement Comparatif & Sauvegarde", "الترتيب المقارن والحفظ", "Leaderboard & Save"),
        ["pass.badges_hdr"] = ("Galerie des 12 Distinctions · {0} / {1} médaillons débloqués", "معرض الأوسمة (12) · {0} / {1} ميداليات مفتوحة", "12 Distinctions Gallery · {0} / {1} medallions unlocked"),
        ["pass.badges_sub"] = ("Chaque distinction possède son propre médaillon sahraoui animé (Or, Argent ou Émeraude).", "كل وسام يتميز بميدالية صحراوية متحركة خاصة به (ذهبية، فضية أو زمردية).", "Each distinction features its own animated Sahrawi medallion (Gold, Silver, or Emerald)."),
        ["pass.cond_prefix"] = ("Condition : {0}", "الشرط: {0}", "Unlock rule: {0}"),
        ["pass.board_hdr"] = ("Classement comparatif DakhlaQuest (profils locaux & repères)", "الترتيب المقارن في DakhlaQuest", "DakhlaQuest Leaderboard (local & benchmark profiles)"),
        ["pass.sort_xp"] = ("Trier XP", "ترتيب XP", "Sort XP"),
        ["pass.sort_acc"] = ("Précision", "الدقة", "Accuracy"),
        ["pass.sort_bdg"] = ("Badges", "الشارات", "Badges"),
        ["pass.fix_score"] = ("Fixer mon score", "تثبيت نتيجتي", "Save My Score"),
        ["pass.score_saved"] = ("Score enregistré dans le classement local.", "تم تسجيل نتيجتك في الترتيب المحلي.", "Score saved to local leaderboard."),
        ["pass.col_rank"] = ("RANG", "الرتبة", "RANK"),
        ["pass.col_exp"] = ("EXPLORATEUR", "المستكشف", "EXPLORER"),
        ["pass.col_city"] = ("VILLE", "المدينة", "CITY"),
        ["pass.col_theme"] = ("THÈME", "الاهتمام", "THEME"),
        ["pass.col_bdg"] = ("BADGES", "الشارات", "BADGES"),
        ["pass.col_rate"] = ("RÉUSSITE", "النجاح", "SCORE %"),
        ["pass.you"] = ("(Vous)", "(أنت)", "(You)"),
        ["pass.official_eye"] = ("Passeport Virtuel Officiel · DakhlaQuest", "جواز السفر الافتراضي الرسمي · DakhlaQuest", "Official Virtual Passport · DakhlaQuest"),
        ["pass.unlocked_title"] = ("Sceau « Ambassadeur d’Accueil Dakhla » débloqué !", "تم فتح ختم «سفير استقبال الداخلة» بنجاح!", "“Dakhla Welcome Ambassador” Seal Unlocked!"),
        ["pass.locked_title"] = ("Complétez les 4 étapes pour valider le Passeport ({0}/{1} faites)", "أكمل المراحل الأربع لتصديق جواز السفر ({0}/{1} منجزة)", "Complete all 4 stages to validate Passport ({0}/{1} done)"),
        ["pass.stats_line"] = ("Total : {0} XP  ·  Badges : {1}/{2}  ·  Souvenirs Souk : {3}", "المجموع: {0} XP  ·  الشارات: {1}/{2}  ·  مقتنيات السوق: {3}", "Total: {0} XP  ·  Badges: {1}/{2}  ·  Souk Items: {3}"),
        ["pass.btn_save_json"] = ("Sauvegarder (.json)", "حفظ (.json)", "Save (.json)"),
        ["pass.btn_load_json"] = ("Charger (.json)", "تحميل (.json)", "Load (.json)"),
        ["pass.json_saved"] = ("Progression sauvegardée en JSON.", "تم حفظ التقدم في ملف JSON.", "Progress saved as JSON."),
        ["pass.json_loaded"] = ("Progression chargée avec succès !", "تم تحميل التقدم بنجاح!", "Progress loaded successfully!"),
        ["pass.pc_hdr"] = ("Personnaliser & Exporter votre Carte Postale Souvenir (PNG 1120×690)", "تخصيص وتصدير البطاقة البريدية التذكارية (PNG 1120×690)", "Customize & Export Souvenir Postcard (PNG 1120×690)"),
        ["pass.pc_voice_btn"] = ("🔊 Voix", "🔊 نطق", "🔊 Voice"),
        ["pass.pc_export_png"] = ("↓ Exporter Carte Postale PNG", "↓ تصدير البطاقة البريدية PNG", "↓ Export PNG Postcard"),
        ["pass.png_saved"] = ("Carte postale PNG enregistrée !", "تم حفظ البطاقة البريدية PNG بنجاح!", "PNG postcard saved!")
    };

    public static string T(string key, params object[] args)
    {
        if (!Strings.TryGetValue(key, out var entry)) return key;
        string raw = Current switch
        {
            AppLanguage.Ar => entry.Ar,
            AppLanguage.En => entry.En,
            _ => entry.Fr
        };
        return args.Length > 0 ? string.Format(raw, args) : raw;
    }

    public static string WordMeaning(HassaniWord w) => Current switch
    {
        AppLanguage.Ar => string.IsNullOrWhiteSpace(w.ArabicMeaning) ? w.Arabic : w.ArabicMeaning,
        AppLanguage.En => string.IsNullOrWhiteSpace(w.English) ? w.French : w.English,
        _ => w.French
    };

    public static string WordTip(HassaniWord w) => Current switch
    {
        AppLanguage.Ar => string.IsNullOrWhiteSpace(w.ContextTipAr) ? w.ContextTip : w.ContextTipAr,
        AppLanguage.En => string.IsNullOrWhiteSpace(w.ContextTipEn) ? w.ContextTip : w.ContextTipEn,
        _ => w.ContextTip
    };

    public static string ThemeLabel(InterestTheme theme) => (theme, Current) switch
    {
        (InterestTheme.Lagune, AppLanguage.Ar) => "البحيرة والرياضات المائية",
        (InterestTheme.Lagune, AppLanguage.En) => "Lagoon & Water Sports",
        (InterestTheme.Biodiversite, AppLanguage.Ar) => "التنوع البيولوجي والمحميات",
        (InterestTheme.Biodiversite, AppLanguage.En) => "Biodiversity & Wetlands",
        (InterestTheme.Patrimoine, AppLanguage.Ar) => "التراث والثقافة الحسانية",
        (InterestTheme.Patrimoine, AppLanguage.En) => "Heritage & Hassani Culture",
        (InterestTheme.Littoral, AppLanguage.Ar) => "الساحل والكثبان البيضاء",
        (InterestTheme.Littoral, AppLanguage.En) => "Coastline & White Dunes",
        _ => DakhlaContentCatalog.ThemeMeta[theme].Label
    };

    public static string StyleLabel(TravelStyle style) => (style, Current) switch
    {
        (TravelStyle.Sportif, AppLanguage.Ar) => "رياضي ومغامرة",
        (TravelStyle.Sportif, AppLanguage.En) => "Sport & Adventure",
        (TravelStyle.Naturaliste, AppLanguage.Ar) => "مراقبة الطبيعة والطيور",
        (TravelStyle.Naturaliste, AppLanguage.En) => "Nature & Wildlife",
        (TravelStyle.Culturel, AppLanguage.Ar) => "لقاء وتراث حساني",
        (TravelStyle.Culturel, AppLanguage.En) => "Culture & Heritage",
        (TravelStyle.Equilibre, AppLanguage.Ar) => "اكتشاف متوازن وشامل",
        (TravelStyle.Equilibre, AppLanguage.En) => "Balanced Discovery",
        _ => DakhlaContentCatalog.TravelStyleMeta[style].Label
    };

    public static string StageTitle(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "البحيرة والرياح التجارية",
        ("stage-lagune", AppLanguage.En) => "The Lagoon & Trade Winds",
        ("stage-biodiversite", AppLanguage.Ar) => "محمية التنوع البيولوجي (رامسار)",
        ("stage-biodiversite", AppLanguage.En) => "Biodiversity Sanctuary (Ramsar)",
        ("stage-patrimoine", AppLanguage.Ar) => "التراث وكرم الضيافة الصحراوية",
        ("stage-patrimoine", AppLanguage.En) => "Heritage & Sahrawi Hospitality",
        ("stage-littoral", AppLanguage.Ar) => "الكثبان البيضاء والسياحة البيئية",
        ("stage-littoral", AppLanguage.En) => "White Dune & Ecotourism",
        _ => st.Title
    };

    public static string StageSubtitle(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "فهم جغرافية الخليج والتوجيه الملاحي في البحيرة",
        ("stage-lagune", AppLanguage.En) => "Understanding bay geography and nautical orientation",
        ("stage-biodiversite", AppLanguage.Ar) => "استكشاف منطقة رطبة مصنفة ضمن اتفاقية رامسار",
        ("stage-biodiversite", AppLanguage.En) => "Exploring a wetland listed under the Ramsar Convention",
        ("stage-patrimoine", AppLanguage.Ar) => "اكتشاف القيم الثقافية وطقوس الضيافة الحسانية",
        ("stage-patrimoine", AppLanguage.En) => "Discovering cultural codes and the Hassani hospitality ritual",
        ("stage-littoral", AppLanguage.Ar) => "الحفاظ على ظاهرة جيومورفولوجية هشة أمام حركات المد والجزر",
        ("stage-littoral", AppLanguage.En) => "Protecting a fragile coastal dune shaped by tides and trade winds",
        _ => st.Subtitle
    };

    public static string StageZoneLabel(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "نقطة PK25 ولسان التنين",
        ("stage-lagune", AppLanguage.En) => "PK25 & Dragon Point",
        ("stage-biodiversite", AppLanguage.Ar) => "السبخات الساحلية للخليج (موقع رامسار)",
        ("stage-biodiversite", AppLanguage.En) => "Bay Mudflats (Ramsar Site)",
        ("stage-patrimoine", AppLanguage.Ar) => "المدينة التاريخية وخيمة الاستقبال",
        ("stage-patrimoine", AppLanguage.En) => "Historic Quarter & Welcome Khaïma",
        ("stage-littoral", AppLanguage.Ar) => "الكثيب الأبيض وجزيرة التنين",
        ("stage-littoral", AppLanguage.En) => "White Dune & Dragon Island",
        _ => st.MapPoint.ZoneLabel
    };

    public static string StageSummary(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "تمتد البحيرة على طول حوالي 40 كلم وتتمتع بحماية شبه جزيرة وادي الذهب من أمواج المحيط، مما يوفر مياهاً هادئة ورياحاً تجارية منتظمة مثالية لرياضات الانزلاق.",
        ("stage-lagune", AppLanguage.En) => "Stretching roughly 40 km and sheltered from Atlantic swells by the Rio de Oro peninsula, the lagoon offers flat turquoise water swept by steady thermal trade winds.",
        ("stage-biodiversite", AppLanguage.Ar) => "صُنّف خليج الداخلة ضمن قائمة رامسار للمناطق الرطبة ذات الأهمية الدولية منذ سنة 2005، ويُعد محطة حيوية على مسار هجرة الطيور شرق الأطلسي.",
        ("stage-biodiversite", AppLanguage.En) => "Listed under the Ramsar Convention as a wetland of international importance since 2005, Dakhla Bay is a vital stopover along the East Atlantic flyway.",
        ("stage-patrimoine", AppLanguage.Ar) => "تشكل الداخلة ملتقى تاريخياً بين المحيط وطرق القوافل الصحراوية، وتشتهر بفن الضيافة الحسانية الأصيل وطقوس الشاي الصحراوي تحت الخيمة.",
        ("stage-patrimoine", AppLanguage.En) => "A historic crossroads between the Atlantic Ocean and Saharan caravan routes, Dakhla preserves an art of hospitality rooted in Hassani culture and the tea ceremony.",
        ("stage-littoral", AppLanguage.Ar) => "يتقدم الكثيب الأبيض داخل مياه البحيرة بفعل الرياح السائدة ليشكّل منظراً طبيعياً فريداً يتبدّل إيقاعه مع حركات المد والجزر.",
        ("stage-littoral", AppLanguage.En) => "Inside the bay, the White Dune advances directly into the lagoon under prevailing winds, forming an iconic tidal landscape.",
        _ => st.Summary
    };

    public static string StageEditorial(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "تحتل الداخلة شبه جزيرة ضيقة تمتد من الشمال الشرقي نحو الجنوب الغربي، تفصل المحيط الأطلسي عن خليج داخلي واسع وقليل العمق. تحمي هذه البنية المياه الداخلية من أمواج المحيط العاتية، وتخلق في الوقت نفسه ممراً لتسارع الرياح التجارية لأكثر من 250 يوماً في السنة، مما جعل شمال البحيرة (PK25 وسبيد سبوت) مرجعاً عالمياً لرياضات الانزلاق.",
        ("stage-lagune", AppLanguage.En) => "Dakhla occupies a narrow peninsula oriented northeast to southwest that separates the Atlantic Ocean from a vast, shallow inner bay. This geometry shields the inner lagoon from ocean swells while creating a wind-acceleration corridor exceeding 250 sailing days per year—turning the northern lagoon (PK25 and Speed Spot) into a world-renowned board-sports destination.",
        ("stage-biodiversite", AppLanguage.Ar) => "عند الجزر، تغذي المسطحات الطينية والمروج البحرية بالخليج عشرات الآلاف من الطيور المائية مثل النحام الوردي والكروان وأبو ملعقة. وبفضل صعود المياه الباردة الغنية بالمغذيات على طول الساحل الصحراوي، يأوي النظام البيئي البحري أيضاً ثدييات بحرية ساحلية مثل الدلفين الأحدب الأطلسي والدلفين الكبير.",
        ("stage-biodiversite", AppLanguage.En) => "At low tide, the bay’s intertidal mudflats and seagrass meadows feed tens of thousands of waterbirds including greater flamingos, Eurasian curlews, and spoonbills. Enriched by cold, nutrient-dense coastal upwelling, the marine ecosystem also supports Atlantic humpback dolphins and bottlenose dolphins.",
        ("stage-patrimoine", AppLanguage.Ar) => "تأسست الداخلة الحديثة في نهاية القرن التاسع عشر على شبه الجزيرة، وما زالت تحتفظ بمعالم تراثية ساحلية مثل المنارة القديمة والأحياء البحرية. وفي قلب الضيافة المحلية تحضر الخيمة وطقوس الشاي الأخضر بالنعناع في ثلاثة كؤوس: ممارسة اجتماعية أصيلة تجسد العناية بالضيف وتبادل الحديث والسكينة.",
        ("stage-patrimoine", AppLanguage.En) => "Founded on the peninsula in the late 19th century, Dakhla preserves coastal landmarks such as its historic lighthouse and maritime quarters. At the heart of local welcome stands the khaïma (traditional tent) and the ceremony of three glasses of mint tea—a codified social ritual expressing respect, conversation, and shared time.",
        ("stage-littoral", AppLanguage.Ar) => "يتغير شكل الكثيب الأبيض بمهب الرياح بشكل دقيق عبر الفصول، وتحيط به المياه عند المد العالي ليصنع بحيرة طبيعية مؤقتة. وإلى الجنوب الغربي لا يمكن الوصول سيراً إلى جزيرة التنين (هرني) إلا عند الجزر. يفرض الإقبال المتزايد على هذه المواقع التزامات واضحة: الابتعاد عن مناطق التعشيش ومنع السير بالمركبات على الكثبان.",
        ("stage-littoral", AppLanguage.En) => "Sculpted by wind-blown silica and shell sand, the White Dune subtly shifts silhouette with the seasons and becomes surrounded by water at high tide. Further southwest, Dragon Island (Herné) is reachable on foot only at low tide. Growing visitation requires strict habits: stay outside nesting zones and avoid motorized traffic on dune ridges.",
        _ => st.EditorialText
    };

    public static string StageTakeaway(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "التمييز بين الواجهة الأطلسية المعرضة للأمواج والبحيرة الداخلية الهادئة المثالية للتعلم والتوجيه البحري.",
        ("stage-lagune", AppLanguage.En) => "Distinguishing the wave-exposed Atlantic coastline from the sheltered inner lagoon ideal for beginners and navigation.",
        ("stage-biodiversite", AppLanguage.Ar) => "الدور البيئي للمسطحات الطينية الساحلية وظاهرة صعود المياه الباردة في غنى الطيور والحياة البحرية بخليج الداخلة.",
        ("stage-biodiversite", AppLanguage.En) => "Ecological role of intertidal mudflats and coastal upwelling in sustaining Dakhla Bay’s birds and marine life.",
        ("stage-patrimoine", AppLanguage.Ar) => "الدلالة الثقافية لطقوس الكؤوس الثلاثة من الشاي واحترام تقاليد الضيافة الصحراوية عند استقبال الزوار.",
        ("stage-patrimoine", AppLanguage.En) => "Cultural significance of the three-glass tea ceremony and Sahrawi hospitality codes when welcoming guests.",
        ("stage-littoral", AppLanguage.Ar) => "فهم مخاطر حركات المد والجزر حول جزيرة التنين واعتماد السلوك السياحي البيئي المسؤول على الكثبان.",
        ("stage-littoral", AppLanguage.En) => "Understanding tidal timing around Dragon Island and essential zero-trace habits on coastal dunes.",
        _ => st.LearnedTakeaway
    };

    public static List<string> StageSources(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => new() { "المكتب الوطني المغربي للسياحة (ONMT) — دليل وجهة الداخلة", "المجلس الجهوي للسياحة (CRT) الداخلة وادي الذهب" },
        ("stage-lagune", AppLanguage.En) => new() { "Moroccan National Tourist Office (ONMT) — Dakhla Destination Guide", "Regional Tourism Council (CRT) Dakhla-Oued Eddahab" },
        ("stage-biodiversite", AppLanguage.Ar) => new() { "اتفاقية رامسار — البطاقة الوصفية رقم 1472 (خليج الداخلة)", "منظمة BirdLife الدولية — منطقة الطيور المهمة MA042" },
        ("stage-biodiversite", AppLanguage.En) => new() { "Ramsar Convention — Information Sheet No. 1472 (Dakhla Bay)", "BirdLife International — Important Bird Area MA042" },
        ("stage-patrimoine", AppLanguage.Ar) => new() { "وزارة الشباب والثقافة والتواصل — التراث اللامادي", "المونوغرافيا الثقافية لجهة الداخلة وادي الذهب" },
        ("stage-patrimoine", AppLanguage.En) => new() { "Ministry of Youth, Culture & Communication — Intangible Heritage", "Cultural Monograph of Dakhla-Oued Eddahab" },
        ("stage-littoral", AppLanguage.Ar) => new() { "الميثاق المغربي للسياحة المستدامة — وزارة السياحة", "الوكالة الوطنية للمياه والغابات (ANEF) — حماية الساحل" },
        ("stage-littoral", AppLanguage.En) => new() { "Moroccan Charter for Sustainable Tourism — Ministry of Tourism", "National Agency for Waters & Forests (ANEF) — Coastal Conservation" },
        _ => st.Sources
    };

    public static List<KeyFact> StageKeyFacts(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => new() { new() { Label = "طول الخليج", Value = "40 كلم" }, new() { Label = "أيام الرياح / سنة", Value = "+250 يوماً" }, new() { Label = "الاتجاه", Value = "شمال شرق / جنوب غرب" } },
        ("stage-lagune", AppLanguage.En) => new() { new() { Label = "Bay length", Value = "40 km" }, new() { Label = "Windy days / yr", Value = "250+ days" }, new() { Label = "Orientation", Value = "NE / SW" } },
        ("stage-biodiversite", AppLanguage.Ar) => new() { new() { Label = "تصنيف رامسار", Value = "منذ 2005" }, new() { Label = "المساحة المحمية", Value = "40,000 هكتار" }, new() { Label = "الممر الجوي", Value = "شرق الأطلسي" } },
        ("stage-biodiversite", AppLanguage.En) => new() { new() { Label = "Ramsar listing", Value = "Since 2005" }, new() { Label = "Protected area", Value = "40,000 ha" }, new() { Label = "Flyway", Value = "East Atlantic" } },
        ("stage-patrimoine", AppLanguage.Ar) => new() { new() { Label = "الثقافة المحلية", Value = "الحسانية" }, new() { Label = "طقوس الضيافة", Value = "3 كؤوس شاي" }, new() { Label = "الصناعة التقليدية", Value = "الجلد والفضة" } },
        ("stage-patrimoine", AppLanguage.En) => new() { new() { Label = "Local culture", Value = "Hassani" }, new() { Label = "Tea ritual", Value = "3 glasses" }, new() { Label = "Craftsmanship", Value = "Leather & Silver" } },
        ("stage-littoral", AppLanguage.Ar) => new() { new() { Label = "التكوين", Value = "كثيب هلالي" }, new() { Label = "جزيرة التنين", Value = "عند الجزر" }, new() { Label = "القاعدة الذهبية", Value = "صفر نفايات" } },
        ("stage-littoral", AppLanguage.En) => new() { new() { Label = "Formation", Value = "Barchan dune" }, new() { Label = "Dragon Island", Value = "Low tide" }, new() { Label = "Key rule", Value = "Zero trace" } },
        _ => st.KeyFacts
    };

    public static string StageActivityPrompt(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "مهمة استقبال: يرغب زائر مبتدئ في التوجه نحو منطقة مياه هادئة وقليلة العمق بعيداً عن أمواج المحيط. ما هو التوجيه الصحيح؟",
        ("stage-lagune", AppLanguage.En) => "Welcome mission: A beginner visitor wants flat, shallow water sheltered from Atlantic ocean swells. Which recommendation is accurate?",
        ("stage-biodiversite", AppLanguage.Ar) => "اربط كل نوع رمزي يُرصد في محيط الداخلة بوسطه أو دوره البيئي الرئيسي داخل الخليج:",
        ("stage-biodiversite", AppLanguage.En) => "Match each flagship species observed around Dakhla with its primary habitat or ecological role in the bay:",
        ("stage-patrimoine", AppLanguage.Ar) => "يربط المثل الحساني الكؤوس الثلاثة من الشاي بثلاث مراحل رمزية. رتبها من الكأس الأول إلى الكأس الثالث:",
        ("stage-patrimoine", AppLanguage.En) => "The Hassani proverb links the three glasses of tea to three symbolic stages. Select them in authentic order from first to third:",
        ("stage-littoral", AppLanguage.Ar) => "قرار ميداني: تخطط لمسار صباحي نحو الكثيب الأبيض وجزيرة التنين لمجموعة صغيرة. ما السلوك الذي يضمن السلامة وحماية الموقع؟",
        ("stage-littoral", AppLanguage.En) => "Field decision: You are planning a morning route to the White Dune and Dragon Island for a small group. Which practice ensures safety and conservation?",
        _ => st.Activity.Prompt
    };

    public static string StageActivityHint(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-lagune", AppLanguage.Ar) => "لاحظ موقع شبه الجزيرة بين المحيط الأطلسي غرباً والخليج الداخلي شرقاً.",
        ("stage-lagune", AppLanguage.En) => "Notice how the peninsula sits between the Atlantic Ocean to the west and the inner bay to the east.",
        ("stage-biodiversite", AppLanguage.Ar) => "ميّز بين المسطحات الطينية الضحلة والمياه البحرية الأعمق عند مدخل الخليج.",
        ("stage-biodiversite", AppLanguage.En) => "Contrast shallow intertidal mudflats with deeper marine channels near the bay entrance.",
        ("stage-patrimoine", AppLanguage.Ar) => "يتدرج التحضير من شاي مركز وقوي في البداية إلى كأس ثالث خفيف وحلو.",
        ("stage-patrimoine", AppLanguage.En) => "Brewing progresses from a strong, bracing first infusion to a softer, sweeter third glass.",
        ("stage-littoral", AppLanguage.Ar) => "راعِ حساسية الكثبان الرملية للمركبات ومواقيت المد والجزر.",
        ("stage-littoral", AppLanguage.En) => "Keep in mind dune fragility under vehicles and tidal schedules.",
        _ => st.Activity.Hint
    };

    public static string StageOptionLabel(QuizOption opt) => (opt.Id, Current) switch
    {
        ("opt-ouest", AppLanguage.Ar) => "الساحل الغربي (أم البوير)، المواجه مباشرة لأمواج المحيط الأطلسي.",
        ("opt-ouest", AppLanguage.En) => "The west coast (Oum Lbouer), directly facing Atlantic Ocean swells.",
        ("opt-pk25", AppLanguage.Ar) => "القطاع الشمالي الشرقي من البحيرة الداخلية (PK25) المحمي بشبه الجزيرة.",
        ("opt-pk25", AppLanguage.En) => "The northeastern inner lagoon (PK25), sheltered by the peninsula.",
        ("opt-large", AppLanguage.Ar) => "الممر البحري المفتوح عند المدخل الجنوبي للميناء التجاري.",
        ("opt-large", AppLanguage.En) => "The deep outer channel at the southern commercial port entrance.",
        ("eco-quad", AppLanguage.Ar) => "الصعود مباشرة إلى قمة الكثيب الأبيض بسيارة رباعية الدفع لربح الوقت.",
        ("eco-quad", AppLanguage.En) => "Drive a 4x4 vehicle straight up the crest of the White Dune to save time.",
        ("eco-maree", AppLanguage.Ar) => "الاطلاع على مواقيت المد والجزر قبل زيارة جزيرة التنين، الركن في المنطقة المخصصة والمشي على الأقدام مع جمع النفايات.",
        ("eco-maree", AppLanguage.En) => "Check tide tables before crossing to Dragon Island, park in designated zones, walk on foot, and carry out all waste.",
        ("eco-coquillage", AppLanguage.Ar) => "جمع الأصداف الحية وشظايا الصخور من الساحل كتذكارات.",
        ("eco-coquillage", AppLanguage.En) => "Collect live seashells and rock fragments along the foreshore as keepsakes.",
        _ => opt.Label
    };

    public static string StageOptionExplanation(QuizOption opt) => (opt.Id, Current) switch
    {
        ("opt-ouest", AppLanguage.Ar) => "تطل الواجهة الغربية مباشرة على المحيط الأطلسي وتستقبل أمواجاً قوية تناسب ركوب الأمواج للمحترفين وليس المبتدئين.",
        ("opt-ouest", AppLanguage.En) => "The western shore faces the open Atlantic with powerful surf suited to experienced surfers, not flat-water learners.",
        ("opt-pk25", AppLanguage.Ar) => "صحيح! تحجب شبه الجزيرة أمواج المحيط بينما تهب الرياح التجارية بانتظام فوق مياه هادئة وآمنة.",
        ("opt-pk25", AppLanguage.En) => "Spot on. The peninsula blocks Atlantic swell while steady trade winds glide across calm, shallow waters.",
        ("opt-large", AppLanguage.Ar) => "يعرف المدخل الجنوبي تيارات مد وجزر قوية وحركة ملاحية تجارية لا تناسب الأنشطة الترفيهية.",
        ("opt-large", AppLanguage.En) => "The southern entrance carries strong tidal currents and port vessel traffic unsuitable for beginners.",
        ("eco-quad", AppLanguage.Ar) => "السير بالمركبات فوق منحدرات الكثيب يفكك بنيته الرملية ويضر بالكائنات الدقيقة الساحلية.",
        ("eco-quad", AppLanguage.En) => "Driving directly on dune slopes destabilizes the sand ridge and destroys fragile coastal microfauna.",
        ("eco-maree", AppLanguage.Ar) => "اختيار ممتاز! مراجعة المد والجزر تمنع الانحصار بارتفاع المياه، والمشي يحافظ على سلامة الكثيب.",
        ("eco-maree", AppLanguage.En) => "Excellent choice. Checking tides prevents getting cut off by rising water while walking preserves the dune.",
        ("eco-coquillage", AppLanguage.Ar) => "أخذ الكائنات من الشاطئ يُضعف السلسلة الغذائية لطيور الساحل في محمية رامسار.",
        ("eco-coquillage", AppLanguage.En) => "Removing intertidal organisms depletes the food chain for migratory shorebirds in the Ramsar site.",
        _ => opt.Explanation
    };

    public static (string LeftItem, string RightItem, string Explanation) StageMatchingPair(MatchingPair pair) => (pair.Id, Current) switch
    {
        ("pair-flamant", AppLanguage.Ar) => (
            "النحام الوردي (Phoenicopterus roseus)",
            "يرشح الكائنات الدقيقة والقشريات في المياه الضحلة للبحيرة",
            "منقاره المقوس المزود بصفائح دقيقة يرشح الطمي والمياه الضحلة لالتقاط القشريات والطحالب."
        ),
        ("pair-flamant", AppLanguage.En) => (
            "Greater Flamingo (Phoenicopterus roseus)",
            "Filters microorganisms and small crustaceans in shallow lagoon waters",
            "Its curved, lamellae-lined bill strains shallow brackish water and mud for brine shrimp and microalgae."
        ),
        ("pair-courlis", AppLanguage.Ar) => (
            "الكروان الأوراسي (Numenius arquata)",
            "يسبر المسطحات الطينية عند الجزر خلال هجرته الشتوية",
            "يشكل خليج الداخلة منطقة إشتاء رئيسية للطيور الخواضة المهاجرة من شمال أوروبا."
        ),
        ("pair-courlis", AppLanguage.En) => (
            "Eurasian Curlew (Numenius arquata)",
            "Probes intertidal mudflats at low tide during winter migration",
            "Dakhla Bay serves as a major wintering ground for migratory shorebirds arriving from Northern Europe."
        ),
        ("pair-dauphin", AppLanguage.Ar) => (
            "الدلفين الأحدب الأطلسي",
            "يتحرك في الممرات البحرية الغنية بالأسماك بفضل صعود المياه الباردة",
            "يرتاد هذا النوع الساحلي المياه المغذية عند مدخل الخليج وجنوب شبه الجزيرة."
        ),
        ("pair-dauphin", AppLanguage.En) => (
            "Atlantic Humpback Dolphin",
            "Hunts inside marine channels enriched with fish by coastal upwelling",
            "This vulnerable coastal cetacean frequents nutrient-rich passes near the bay mouth and southern tip."
        ),
        _ => (pair.LeftItem, pair.RightItem, pair.Explanation)
    };

    public static string StageSequenceStepText(SequenceStep step) => (step.Id, Current) switch
    {
        ("verre-1", AppLanguage.Ar) => "الكأس الأول: «مرّ كالحياة» (نقيع مركز وقوي ينشط الجلسة)",
        ("verre-1", AppLanguage.En) => "1st glass: “Bitter as life” (bold, invigorating first brew)",
        ("verre-2", AppLanguage.Ar) => "الكأس الثاني: «حلو كالحب» (توازن متناغم بين الشاي والسكر)",
        ("verre-2", AppLanguage.En) => "2nd glass: “Sweet as love” (balanced harmony of tea and sugar)",
        ("verre-3", AppLanguage.Ar) => "الكأس الثالث: «خفيف ولذيذ» (ناعم ومهدئ وحلو المذاق)",
        ("verre-3", AppLanguage.En) => "3rd glass: “Gentle as peace” (light, soothing, and warmly sweet)",
        _ => step.Text
    };

    public static string StageSequenceExplanation(PedagogicalStage st) => (st.Id, Current) switch
    {
        ("stage-patrimoine", AppLanguage.Ar) => "في التقاليد الحسانية لا يُغادر المجلس قبل الكأس الثالث: فالتدرج من القوة إلى اللطف يجسد توطيد أواصر الضيافة مع الزائر.",
        ("stage-patrimoine", AppLanguage.En) => "In Hassani tradition, guests stay through the third glass: progressing from bold to gentle embodies the deepening bond of hospitality.",
        _ => st.Activity.SequenceExplanation
    };

    public static string BadgeTitle(BadgeDefinition b) => (b.Code, Current) switch
    {
        ("DKL-PRF-00", AppLanguage.Ar) => "مرحباً في الداخلة",
        ("DKL-LAG-01", AppLanguage.Ar) => "ملاح الرياح التجارية",
        ("DKL-BIO-02", AppLanguage.Ar) => "حارس الخليج",
        ("DKL-PAT-03", AppLanguage.Ar) => "مضيف الخيمة",
        ("DKL-LIT-04", AppLanguage.Ar) => "المستكشف البيئي للساحل",
        ("DKL-PRE-05", AppLanguage.Ar) => "الوجهة ذات الأولوية",
        ("DKL-ACC-06", AppLanguage.Ar) => "توجيه متقن",
        ("DKL-P01-MASTER", AppLanguage.Ar) => "سفير استقبال الداخلة",
        ("DKL-EXP-09", AppLanguage.Ar) => "ربان البحيرة",
        ("DKL-MUS-10", AppLanguage.Ar) => "معلم أزاوان",
        ("DKL-CHR-11", AppLanguage.Ar) => "برق الصحراء",
        ("DKL-SOU-12", AppLanguage.Ar) => "مقتني السوق التراثي",
        ("DKL-PRF-00", AppLanguage.En) => "Welcome to Dakhla",
        ("DKL-LAG-01", AppLanguage.En) => "Trade-Wind Navigator",
        ("DKL-BIO-02", AppLanguage.En) => "Guardian of the Bay",
        ("DKL-PAT-03", AppLanguage.En) => "Host of the Khaïma",
        ("DKL-LIT-04", AppLanguage.En) => "Coastal Eco-Explorer",
        ("DKL-PRE-05", AppLanguage.En) => "Priority Heading",
        ("DKL-ACC-06", AppLanguage.En) => "Precision Guide",
        ("DKL-P01-MASTER", AppLanguage.En) => "Dakhla Welcome Ambassador",
        ("DKL-EXP-09", AppLanguage.En) => "Lagoon Captain",
        ("DKL-MUS-10", AppLanguage.En) => "Master of Azawan",
        ("DKL-CHR-11", AppLanguage.En) => "Sahara Lightning",
        ("DKL-SOU-12", AppLanguage.En) => "Souk Collector",
        _ => b.Title
    };

    public static string BadgeDesc(BadgeDefinition b) => (b.Code, Current) switch
    {
        ("DKL-PRF-00", AppLanguage.Ar) => "تأكيد التسجيل في مكتب الاستقبال الافتراضي واختيار اهتماماتك.",
        ("DKL-LAG-01", AppLanguage.Ar) => "إتقان جغرافية الخليج والتوجيه الملاحي في قطاع PK25.",
        ("DKL-BIO-02", AppLanguage.Ar) => "التعرف على الطيور المهاجرة ودور محمية رامسار.",
        ("DKL-PAT-03", AppLanguage.Ar) => "معرفة طقوس الشاي الحساني ذي الكؤوس الثلاثة للضيافة.",
        ("DKL-LIT-04", AppLanguage.Ar) => "تطبيق قواعد السلامة والسياحة البيئية على الكثبان الساحلية.",
        ("DKL-PRE-05", AppLanguage.Ar) => "إنجاز مرحلة تطابق مباشرة أحد اهتماماتك المختارة.",
        ("DKL-ACC-06", AppLanguage.Ar) => "تحقيق دقة معرفية تعادل أو تفوق 75% في التحديات.",
        ("DKL-P01-MASTER", AppLanguage.Ar) => "الختم الرسمي لجواز السفر الافتراضي الذي يشهد بإتمام اكتشاف الداخلة.",
        ("DKL-EXP-09", AppLanguage.Ar) => "استكشاف كامل للمعالم الخمسة بالخليج في لعبة مستكشف الداخلة ثنائية الأبعاد.",
        ("DKL-MUS-10", AppLanguage.Ar) => "أداء جملة موسيقية حسانية بنجاح على آلتي التيدينيت والطبل.",
        ("DKL-CHR-11", AppLanguage.Ar) => "سرعة البديهة في التاريخ والطبيعة والثقافة الحسانية خلال 30 ثانية.",
        ("DKL-SOU-12", AppLanguage.Ar) => "مجموعة تحف تقليدية مقتناة بنقاط الخبرة من السوق الافتراضي.",
        ("DKL-PRF-00", AppLanguage.En) => "Checked in at the virtual welcome desk with selected interests.",
        ("DKL-LAG-01", AppLanguage.En) => "Mastered bay geography and nautical orientation around PK25.",
        ("DKL-BIO-02", AppLanguage.En) => "Identified migratory species and the ecological role of the Ramsar site.",
        ("DKL-PAT-03", AppLanguage.En) => "Mastered the Hassani three-glass tea hospitality ceremony.",
        ("DKL-LIT-04", AppLanguage.En) => "Applied coastal safety and zero-trace ecotourism practices on the dunes.",
        ("DKL-PRE-05", AppLanguage.En) => "Completed a stage directly aligned with your chosen priority themes.",
        ("DKL-ACC-06", AppLanguage.En) => "Achieved >= 75% challenge accuracy across completed stages.",
        ("DKL-P01-MASTER", AppLanguage.En) => "Official virtual passport seal certifying complete discovery of Dakhla.",
        ("DKL-EXP-09", AppLanguage.En) => "Explored all 5 bay landmarks in the 2D Dakhla Explorer lagoon game.",
        ("DKL-MUS-10", AppLanguage.En) => "Performed a Hassani melody accurately on the Tidinit lute & Tbal drum.",
        ("DKL-CHR-11", AppLanguage.En) => "Fast reflexes on Dakhla history, wildlife, and Hassani culture in under 30s.",
        ("DKL-SOU-12", AppLanguage.En) => "Curated Sahrawi keepsakes acquired with XP in the Virtual Souk.",
        _ => b.Description
    };

    public static string BadgeRule(BadgeDefinition b) => (b.Code, Current) switch
    {
        ("DKL-PRF-00", AppLanguage.Ar) => "أنشئ ملفك الشخصي",
        ("DKL-LAG-01", AppLanguage.Ar) => "أكمل مرحلة البحيرة والرياح",
        ("DKL-BIO-02", AppLanguage.Ar) => "أكمل مرحلة محمية التنوع البيولوجي",
        ("DKL-PAT-03", AppLanguage.Ar) => "أكمل مرحلة التراث والضيافة",
        ("DKL-LIT-04", AppLanguage.Ar) => "أكمل مرحلة الكثيب الأبيض والسياحة البيئية",
        ("DKL-PRE-05", AppLanguage.Ar) => "أنجز مرحلة من اهتمامك المفضل",
        ("DKL-ACC-06", AppLanguage.Ar) => "حقق نسبة نجاح >= 75% (مرحلتان على الأقل)",
        ("DKL-P01-MASTER", AppLanguage.Ar) => "أكمل المراحل الأربع للمسار",
        ("DKL-EXP-09", AppLanguage.Ar) => "أكمل لعبة الاستكشاف البحرية (5/5 معالم)",
        ("DKL-MUS-10", AppLanguage.Ar) => "أنجز تحدياً في ورشة التيدينيت والطبل",
        ("DKL-CHR-11", AppLanguage.Ar) => "أجب على 5 أسئلة صحيحة في تحدي السرعة 30 ثانية",
        ("DKL-SOU-12", AppLanguage.Ar) => "اقتنِ تحفتين على الأقل من السوق الافتراضي",
        ("DKL-PRF-00", AppLanguage.En) => "Create your explorer profile",
        ("DKL-LAG-01", AppLanguage.En) => "Complete The Lagoon & Trade Winds",
        ("DKL-BIO-02", AppLanguage.En) => "Complete Biodiversity Sanctuary",
        ("DKL-PAT-03", AppLanguage.En) => "Complete Heritage & Hospitality",
        ("DKL-LIT-04", AppLanguage.En) => "Complete White Dune & Ecotourism",
        ("DKL-PRE-05", AppLanguage.En) => "Complete 1 stage in your priority theme",
        ("DKL-ACC-06", AppLanguage.En) => "Reach >= 75% accuracy (min. 2 stages)",
        ("DKL-P01-MASTER", AppLanguage.En) => "Validate all 4 journey stages",
        ("DKL-EXP-09", AppLanguage.En) => "Finish the 2D sailing game (5/5 landmarks)",
        ("DKL-MUS-10", AppLanguage.En) => "Complete a challenge in the Tidinit & Tbal studio",
        ("DKL-CHR-11", AppLanguage.En) => "Score 5 correct answers in the 30s Sprint",
        ("DKL-SOU-12", AppLanguage.En) => "Acquire at least 2 keepsakes in the Virtual Souk",
        _ => b.UnlockRule
    };

    public static string BadgeCategory(BadgeDefinition b) => (b.Category, Current) switch
    {
        ("Accueil", AppLanguage.Ar) => "الاستقبال",
        ("Accueil", AppLanguage.En) => "Welcome",
        ("Espace", AppLanguage.Ar) => "مرحلة",
        ("Espace", AppLanguage.En) => "Stage",
        ("Mission", AppLanguage.Ar) => "مهمة",
        ("Mission", AppLanguage.En) => "Mission",
        ("Excellence", AppLanguage.Ar) => "تميز",
        ("Excellence", AppLanguage.En) => "Excellence",
        ("Passeport", AppLanguage.Ar) => "الجواز",
        ("Passeport", AppLanguage.En) => "Passport",
        _ => b.Category
    };

    public static string BadgeTier(BadgeDefinition b) => (b.Tier, Current) switch
    {
        ("Standard", AppLanguage.Ar) => "أساسي",
        ("Argent", AppLanguage.Ar) => "فضي",
        ("Argent", AppLanguage.En) => "Silver",
        ("Or", AppLanguage.Ar) => "ذهبي",
        ("Or", AppLanguage.En) => "Gold",
        _ => b.Tier
    };

    public static string SoukItemTitle(SoukItem item) => (item.Id, Current) switch
    {
        ("souk-bared", AppLanguage.Ar) => "براد الشاي الصحراوي المنقوش",
        ("souk-perles", AppLanguage.Ar) => "علبة اللؤلؤ وصدف الخليج",
        ("souk-plateau", AppLanguage.Ar) => "صينية النحاس المزخرفة",
        ("souk-bracelet", AppLanguage.Ar) => "سوار الفضة والعنبر الأصيل",
        ("souk-barque", AppLanguage.Ar) => "مجسم قارب الصيد بالداخلة",
        ("souk-tidinit", AppLanguage.Ar) => "آلة تيدينيت مصغرة للعرض",
        ("souk-zarbia", AppLanguage.Ar) => "زربية الخيمة الصحراوية المنسوجة",
        ("souk-deraa", AppLanguage.Ar) => "الدراعة النيلية الفاخرة",
        ("souk-bared", AppLanguage.En) => "Hammered Sahrawi Tea Pot",
        ("souk-perles", AppLanguage.En) => "Bay Pearl & Mother-of-Pearl Box",
        ("souk-plateau", AppLanguage.En) => "Engraved Brass Siniya Tray",
        ("souk-bracelet", AppLanguage.En) => "Handcrafted Silver & Amber Cuff",
        ("souk-barque", AppLanguage.En) => "Dakhla Lagoon Wooden Boat Model",
        ("souk-tidinit", AppLanguage.En) => "Collector Mini Tidinit Lute",
        ("souk-zarbia", AppLanguage.En) => "Handwoven Khaïma Zarbia Rug",
        ("souk-deraa", AppLanguage.En) => "Honor Indigo Deraa Tunic",
        _ => item.Title
    };

    public static string SoukItemDesc(SoukItem item) => (item.Id, Current) switch
    {
        ("souk-bared", AppLanguage.Ar) => "إبريق معدني مطروق بإتقان لصب الشاي الصحراوي من الأعلى وتكوين الرغوة الذهبية.",
        ("souk-perles", AppLanguage.Ar) => "تذكار يجمع أصداف ولآلئ خليج الداخلة التي ترمز لثروات المحيط الأطلسي.",
        ("souk-plateau", AppLanguage.Ar) => "صينية دائرية منقوشة يدوياً بزخارف النجوم الهندسية وتموجات الساحل.",
        ("souk-bracelet", AppLanguage.Ar) => "حُلي تقليدية من الفضة المصقولة يدوياً والمرصعة بحجر العنبر الصحراوي الدافئ.",
        ("souk-barque", AppLanguage.Ar) => "نسخة مصغرة من خشب مطلي بالأزرق والمغرة لقوارب الصيد التقليدية في البحيرة.",
        ("souk-tidinit", AppLanguage.Ar) => "تحفة موسيقية مستوحاة من العود الصحراوي ذي الأربعة أوتار في مجالس الخيمة.",
        ("souk-zarbia", AppLanguage.Ar) => "منسوج يدوي بخطوط النيلي والزعفران والطين الدافئ لتزيين مجلس الضيافة.",
        ("souk-deraa", AppLanguage.Ar) => "رداء صحراوي نيلي مطرز بخيوط ذهبية يرمز لمرتبة سفير الداخلة الافتراضي.",
        ("souk-bared", AppLanguage.En) => "Slender hammered metal teapot crafted to pour Sahrawi mint tea from height and crown the foam.",
        ("souk-perles", AppLanguage.En) => "Keepsake chest inspired by lagoon mother-of-pearl and coastal shells from Dakhla Bay.",
        ("souk-plateau", AppLanguage.En) => "Circular brass tray hand-engraved with Saharan geometric stars and Atlantic wave motifs.",
        ("souk-bracelet", AppLanguage.En) => "Traditional southern jewellery uniting hand-forged silver with warm desert amber stone.",
        ("souk-barque", AppLanguage.En) => "Hand-painted wooden miniature in lagoon blue and ochre honoring Dakhla traditional boats.",
        ("souk-tidinit", AppLanguage.En) => "Artisan collector miniature inspired by the four-string lute played beneath the khaïma.",
        ("souk-zarbia", AppLanguage.En) => "Handwoven rug patterned in indigo, saffron, and terracotta bands for welcoming guests.",
        ("souk-deraa", AppLanguage.En) => "Ceremonial indigo tunic embroidered in gold thread symbolizing the Dakhla Ambassador rank.",
        _ => item.Description
    };

    public static string SoukItemOrigin(SoukItem item) => (item.Id, Current) switch
    {
        ("souk-bared", AppLanguage.Ar) => "معدن مطروق يدوياً · طقوس الشاي الصحراوي",
        ("souk-perles", AppLanguage.Ar) => "خشب الأرز وعرق اللؤلؤ · خليج الداخلة",
        ("souk-plateau", AppLanguage.Ar) => "نحاس أصفر منقوش بالإزميل · صناعة تقليدية",
        ("souk-bracelet", AppLanguage.Ar) => "فضة عيار تقليدي وعنبر طبيعي · أقاليم الجنوب",
        ("souk-barque", AppLanguage.Ar) => "خشب مرسوم يدوياً · مرسى البحيرة",
        ("souk-tidinit", AppLanguage.Ar) => "خشب منحوت وأوتار تقليدية · فن أزاوان",
        ("souk-zarbia", AppLanguage.Ar) => "صوف منسوج بالنول اليدوي · الخيمة الحسانية",
        ("souk-deraa", AppLanguage.Ar) => "قطن نيلي خفيف وتطريز ذهبي · زي تراثي",
        ("souk-bared", AppLanguage.En) => "Hand-hammered metal · Tea ceremony heirloom",
        ("souk-perles", AppLanguage.En) => "Cedarwood & lagoon nacre · Dakhla Bay",
        ("souk-plateau", AppLanguage.En) => "Chiseled solid brass · Southern metalwork",
        ("souk-bracelet", AppLanguage.En) => "Forged silver & desert amber · Artisan guild",
        ("souk-barque", AppLanguage.En) => "Hand-painted timber · Lagoon fishing heritage",
        ("souk-tidinit", AppLanguage.En) => "Carved wood & 4 strings · Azawan music craft",
        ("souk-zarbia", AppLanguage.En) => "Hand-loomed wool · Khaïma textile tradition",
        ("souk-deraa", AppLanguage.En) => "Breathable indigo cotton & gold embroidery",
        ("souk-bared", AppLanguage.Fr) => "Métal martelé à la main · Rituel du thé atay",
        ("souk-perles", AppLanguage.Fr) => "Bois de cèdre & nacre · Baie de Dakhla",
        ("souk-plateau", AppLanguage.Fr) => "Laiton ciselé au burin · Dinanderie du Sud",
        ("souk-bracelet", AppLanguage.Fr) => "Argent forgé & ambre du désert · Maître bijoutier",
        ("souk-barque", AppLanguage.Fr) => "Bois peint bleu lagune & ocre · Tradition maritime",
        ("souk-tidinit", AppLanguage.Fr) => "Bois sculpté & 4 cordes · Lutherie Azawan",
        ("souk-zarbia", AppLanguage.Fr) => "Laine tissée sur métier · Tapis de Khaïma",
        ("souk-deraa", AppLanguage.Fr) => "Coton indigo léger & broderie fil d’or",
        _ => item.HassaniSubtitle
    };

    public static string VideoTitle(DakhlaDocumentaryVideo v) => (v.Id, Current) switch
    {
        ("video-hassani-soul", AppLanguage.Ar) => "الروح الحسانية: الخيمة، التيدينيت والشاي",
        ("video-hassani-soul", AppLanguage.En) => "The Hassani Soul: Khaïma, Tidinit & Tea",
        ("video-dakhla-panorama", AppLanguage.Ar) => "الداخلة، لؤلؤة الصحراء الأطلسية",
        ("video-dakhla-panorama", AppLanguage.En) => "Dakhla, Pearl of the Atlantic Sahara",
        ("video-lagune-alizes", AppLanguage.Ar) => "على أمواج الرياح التجارية (PK25)",
        ("video-lagune-alizes", AppLanguage.En) => "Riding the Trade Winds (PK25)",
        ("video-sanctuaire-ramsar", AppLanguage.Ar) => "محمية رامسار وطيور النحام الوردي",
        ("video-sanctuaire-ramsar", AppLanguage.En) => "Ramsar Sanctuary & Pink Flamingos",
        _ => v.Title
    };

    public static string VideoCategory(DakhlaDocumentaryVideo v) => (v.Id, Current) switch
    {
        ("video-hassani-soul", AppLanguage.Ar) => "الثقافة الحسانية",
        ("video-hassani-soul", AppLanguage.En) => "Hassani Culture",
        ("video-dakhla-panorama", AppLanguage.Ar) => "اكتشاف الداخلة",
        ("video-dakhla-panorama", AppLanguage.En) => "Discover Dakhla",
        ("video-lagune-alizes", AppLanguage.Ar) => "البحيرة والانزلاق",
        ("video-lagune-alizes", AppLanguage.En) => "Lagoon & Kite",
        ("video-sanctuaire-ramsar", AppLanguage.Ar) => "التنوع البيولوجي",
        ("video-sanctuaire-ramsar", AppLanguage.En) => "Biodiversity",
        _ => v.Category
    };

    public static string MissionTitle(WelcomeMission m) => (m.Id, Current) switch
    {
        ("mission-profil", AppLanguage.Ar) => "التسجيل في مكتب الاستقبال الافتراضي",
        ("mission-profil", AppLanguage.En) => "Virtual welcome desk check-in",
        ("mission-prefere", AppLanguage.Ar) => "إنجاز مرحلة من اهتماماتك المختارة",
        ("mission-prefere", AppLanguage.En) => "Complete a preferred theme stage",
        ("mission-precision", AppLanguage.Ar) => "نسبة نجاح ≥ 75% في التحديات",
        ("mission-precision", AppLanguage.En) => "Achieve ≥ 75% accuracy rate",
        ("mission-passeport", AppLanguage.Ar) => "الختم الرسمي لجواز السفر (4/4 مراحل)",
        ("mission-passeport", AppLanguage.En) => "Official passport stamp (4/4 stages)",
        _ => m.Title
    };

    public static string SoukCategoryLabel(string cat) => (cat, Current) switch
    {
        ("Tous", AppLanguage.Ar) => "الكل",
        ("Tous", AppLanguage.En) => "All",
        ("Hospitalité", AppLanguage.Ar) => "الضيافة",
        ("Hospitalité", AppLanguage.En) => "Hospitality",
        ("Artisanat", AppLanguage.Ar) => "الصناعة التقليدية",
        ("Artisanat", AppLanguage.En) => "Crafts",
        ("Nautique", AppLanguage.Ar) => "البحر والبحيرة",
        ("Nautique", AppLanguage.En) => "Nautical",
        _ => cat
    };

    public static string LocalizeDayTitle(TripDayPlan day) => (day.DayNumber, Current) switch
    {
        (1, AppLanguage.Ar) => "برنامج اليوم الأول · البحيرة والثقافة الحسانية",
        (2, AppLanguage.Ar) => "الصحراء، منابع أسماء والكثيب الأبيض",
        (3, AppLanguage.Ar) => "الساحل الأطلسي، المنارة والصناعة التقليدية",
        (1, AppLanguage.En) => "Day 1 · Turquoise Lagoon & Hassani Hospitality",
        (2, AppLanguage.En) => "Desert, Asmaa Thermal Springs & White Dune",
        (3, AppLanguage.En) => "Atlantic Coast, Lighthouse & Artisan Crafts",
        _ => day.Title
    };

    public static string LocalizeDayMeaning(TripDayPlan day) => (day.DayNumber, Current) switch
    {
        (1, AppLanguage.Ar) => "عبارة ترحيب وضيافة حسانية أصيلة",
        (2, AppLanguage.Ar) => "تعبير عن الإعجاب بجمال الصحراء",
        (3, AppLanguage.Ar) => "تمنيات الصحة والسلامة وحسن العودة",
        (1, AppLanguage.En) => "Warm Hassani welcome & mint tea sharing",
        (2, AppLanguage.En) => "Wonder before the Atlantic Sahara desert",
        (3, AppLanguage.En) => "Health and peace — a warm farewell wish",
        _ => day.HassaniMeaning
    };

    public static string LocalizeSlotMoment(string moment) => (moment, Current) switch
    {
        ("Matin", AppLanguage.Ar) => "الصباح",
        ("Déjeuner", AppLanguage.Ar) => "الغذاء",
        ("Après-midi", AppLanguage.Ar) => "بعد الظهر",
        ("Soirée", AppLanguage.Ar) => "المساء",
        ("Matin", AppLanguage.En) => "Morning",
        ("Déjeuner", AppLanguage.En) => "Lunch",
        ("Après-midi", AppLanguage.En) => "Afternoon",
        ("Soirée", AppLanguage.En) => "Evening",
        _ => moment
    };
}
