using DakhlaQuest.Models;

namespace DakhlaQuest.Services;

public static class DakhlaContentCatalog
{
    public const string FictionalDisclaimer =
        "Note pédagogique : Le guide virtuel Tariq, les missions d’accueil et les profils repères du classement sont des éléments fictifs conçus pour l’apprentissage ; les données sur Dakhla sont documentées par des sources officielles.";

    public static readonly Dictionary<InterestTheme, (string Label, string ShortLabel, string Description, string NextProject)> ThemeMeta = new()
    {
        [InterestTheme.Lagune] = (
            "Lagune & Sports nautiques",
            "Lagune",
            "Alizés réguliers, glisse douce et repérage hydrographique de la baie.",
            "Projet 2 : Explorateur de la lagune"
        ),
        [InterestTheme.Biodiversite] = (
            "Biodiversité & Zones humides",
            "Biodiversité",
            "Site Ramsar, oiseaux migrateurs de la voie Est-Atlantique et faune marine.",
            "Projet 3 : Mission biodiversité de Dakhla"
        ),
        [InterestTheme.Patrimoine] = (
            "Patrimoine & Culture sahraouie",
            "Patrimoine",
            "Hospitalité hassanie, cérémonial du thé et mémoire de la presqu’île.",
            "Pavillon Culturel du Métavers Dakhla"
        ),
        [InterestTheme.Littoral] = (
            "Littoral, Dunes & Écotourisme",
            "Littoral",
            "Dune Blanche, Île du Dragon et chartes de préservation côtière.",
            "Projet 13 : Chasse au trésor du littoral"
        ),
    };

    public static readonly Dictionary<TravelStyle, (string Label, string Summary)> TravelStyleMeta = new()
    {
        [TravelStyle.Sportif] = ("Sportif & Aventure", "Priorité aux spots de vent, marées et orientation nautique."),
        [TravelStyle.Naturaliste] = ("Observation & Nature", "Priorité aux vasières Ramsar, faune migratrice et géomorphologie."),
        [TravelStyle.Culturel] = ("Rencontre & Patrimoine", "Priorité à l’histoire locale, aux savoir-faire et à l’hospitalité."),
        [TravelStyle.Equilibre] = ("Découverte complète", "Parcours panoramique équilibrant nature, culture et littoral."),
    };

    public static readonly List<PedagogicalStage> Stages = new()
    {
        new PedagogicalStage
        {
            Id = "stage-lagune",
            Order = 1,
            Theme = InterestTheme.Lagune,
            Title = "La Lagune & Les Alizés",
            Subtitle = "Comprendre la géographie de la baie et l’orientation nautique",
            MapPoint = new MapCoordinate
            {
                XPercent = 56f,
                YPercent = 34f,
                ZoneLabel = "PK25 & Pointe du Dragon",
                Gps = "23°47′N 15°55′W"
            },
            Summary = "Longue d’environ 40 km et protégée de la houle océanique par la presqu’île du Rio de Oro, la lagune offre un plan d’eau plat balayé par des alizés thermiques constants.",
            EditorialText = "Dakhla occupe une péninsule étroite orientée nord-est / sud-ouest qui sépare l’océan Atlantique d’une vaste baie intérieure peu profonde. Cette configuration protège les eaux intérieures des vagues du large tout en créant un couloir d’accélération des vents alizés dépassant 250 jours de navigation par an. C’est cette combinaison rare qui a transformé l’extrémité nord de la lagune (secteurs PK25 et Speed Spot) en référence mondiale pour les sports de glisse.",
            KeyFacts = new()
            {
                new KeyFact { Label = "Longueur de la baie", Value = "40 km" },
                new KeyFact { Label = "Jours de vent / an", Value = "250+ jours" },
                new KeyFact { Label = "Orientation", Value = "N-E / S-O" }
            },
            LearnedTakeaway = "Distinction entre la façade atlantique exposée aux vagues et la lagune intérieure abritée, idéale pour l’apprentissage et le repérage nautique.",
            Sources = new()
            {
                "Office National Marocain du Tourisme (ONMT) — Guide destination Dakhla",
                "Conseil Régional du Tourisme (CRT) Dakhla-Oued Eddahab"
            },
            Activity = new StageActivity
            {
                Kind = ActivityKind.ScenarioQuiz,
                Prompt = "Mission d’accueil : Un visiteur novice souhaite s’orienter vers une zone d’eau plate et peu profonde, à l’abri des vagues océaniques. Quelle recommandation est exacte ?",
                Hint = "Observez la position de la presqu’île entre l’Atlantique à l’ouest et la baie intérieure à l’est.",
                Options = new()
                {
                    new QuizOption
                    {
                        Id = "opt-ouest",
                        Label = "La côte ouest (Oum Lbouer), directement face à la houle de l’Atlantique.",
                        IsCorrect = false,
                        Explanation = "La façade ouest donne directement sur l’océan Atlantique et reçoit des vagues puissantes adaptées au surf confirmé, non aux débutants en eau plate."
                    },
                    new QuizOption
                    {
                        Id = "opt-pk25",
                        Label = "Le secteur nord-est de la lagune intérieure (PK25), protégé par la presqu’île.",
                        IsCorrect = true,
                        Explanation = "Exact. La presqu’île bloque la houle atlantique tandis que les alizés soufflent régulièrement sur des hauts-fonds calmes et sécurisés."
                    },
                    new QuizOption
                    {
                        Id = "opt-large",
                        Label = "Le chenal du large à l’entrée sud du port commercial.",
                        IsCorrect = false,
                        Explanation = "L’entrée sud est une zone de courants de marée marqués et de trafic maritime, inadaptée à l’accueil touristique nautique."
                    }
                }
            },
            XpReward = 100,
            BadgeTitle = "Navigateur des Alizés",
            BadgeCode = "DKL-LAG-01"
        },
        new PedagogicalStage
        {
            Id = "stage-biodiversite",
            Order = 2,
            Theme = InterestTheme.Biodiversite,
            Title = "Sanctuaire de Biodiversité",
            Subtitle = "Explorer une zone humide inscrite à la Convention de Ramsar",
            MapPoint = new MapCoordinate
            {
                XPercent = 49f,
                YPercent = 66f,
                ZoneLabel = "Vasières de la Baie (Site Ramsar)",
                Gps = "23°41′N 15°54′W"
            },
            Summary = "Inscrite sur la liste Ramsar des zones humides d’importance internationale depuis 2005, la baie de Dakhla constitue une halte vitale sur la voie de migration Est-Atlantique.",
            EditorialText = "À marée basse, les vasières intertidales et les herbiers marins de la baie nourrissent des dizaines de milliers d’oiseaux d’eau : flamants roses, courlis cendrés, spatules blanches et barges à queue noire. Grâce à la remontée d’eaux froides riches en nutriments (upwelling canarien) le long de la côte saharienne, l’écosystème marin abrite également des cétacés côtiers comme le dauphin à bosse de l’Atlantique et le grand dauphin.",
            KeyFacts = new()
            {
                new KeyFact { Label = "Classement Ramsar", Value = "Depuis 2005" },
                new KeyFact { Label = "Superficie protégée", Value = "40 000 ha" },
                new KeyFact { Label = "Corridor aviaire", Value = "Est-Atlantique" }
            },
            LearnedTakeaway = "Rôle écologique des vasières intertidales et du phénomène d’upwelling dans la richesse ornithologique et marine de la baie de Dakhla.",
            Sources = new()
            {
                "Convention de Ramsar — Fiche descriptive n°1472 (Baie de Dakhla)",
                "BirdLife International — Important Bird Area MA042"
            },
            Activity = new StageActivity
            {
                Kind = ActivityKind.EcologicalMatching,
                Prompt = "Associez chaque espèce emblématique observée autour de Dakhla à son milieu ou rôle écologique principal dans la baie :",
                Hint = "Pensez à la différence entre les vasières peu profondes, les bancs sableux de marée et les eaux côtières plus profondes.",
                MatchingPairs = new()
                {
                    new MatchingPair
                    {
                        Id = "pair-flamant",
                        LeftItem = "Flamant rose (Phoenicopterus roseus)",
                        RightItem = "Filtre micro-organismes et crustacés dans les eaux peu profondes de la lagune",
                        Explanation = "Son bec recourbé muni de lamelles filtre la vase et les eaux saumâtres peu profondes pour capter artémias et micro-algues."
                    },
                    new MatchingPair
                    {
                        Id = "pair-courlis",
                        LeftItem = "Courlis cendré (Numenius arquata)",
                        RightItem = "Sonde les vasières intertidales à marée basse durant sa migration hivernale",
                        Explanation = "La baie de Dakhla sert d’aire d’hivernage majeure aux limicoles migrateurs venus d’Europe du Nord."
                    },
                    new MatchingPair
                    {
                        Id = "pair-dauphin",
                        LeftItem = "Dauphin à bosse de l’Atlantique",
                        RightItem = "Évolue dans les passes marines riches en poissons grâce à l’upwelling",
                        Explanation = "Cette espèce côtière vulnérable fréquente les eaux nourricières à l’entrée de la baie et au sud de la péninsule."
                    }
                }
            },
            XpReward = 120,
            BadgeTitle = "Gardien de la Baie",
            BadgeCode = "DKL-BIO-02"
        },
        new PedagogicalStage
        {
            Id = "stage-patrimoine",
            Order = 3,
            Theme = InterestTheme.Patrimoine,
            Title = "Patrimoine & Hospitalité Sahraouie",
            Subtitle = "Découvrir les codes culturels et le rituel d’accueil hassani",
            MapPoint = new MapCoordinate
            {
                XPercent = 34f,
                YPercent = 74f,
                ZoneLabel = "Cité historique & Khaïma d’accueil",
                Gps = "23°42′N 15°56′W"
            },
            Summary = "Carrefour historique entre l’océan et les routes caravanières sahariennes, Dakhla cultive un art de l’hospitalité ancré dans la culture hassanie et le cérémonial du thé.",
            EditorialText = "Fondée à la fin du XIXe siècle sur la presqu’île (anciennement appelée Villa Cisneros jusqu’en 1979), Dakhla conserve quelques repères patrimoniaux côtiers comme son ancien phare et ses quartiers maritimes. Au cœur de l’accueil local se trouve la khaïma (tente traditionnelle) et le rituel des trois verres de thé vert à la menthe : une pratique sociale codifiée qui symbolise l’attention portée à l’hôte, l’échange et le temps partagé.",
            KeyFacts = new()
            {
                new KeyFact { Label = "Culture locale", Value = "Hassanie" },
                new KeyFact { Label = "Rituel d’accueil", Value = "3 verres de thé" },
                new KeyFact { Label = "Savoir-faire", Value = "Cuir & Argent" }
            },
            LearnedTakeaway = "Sens culturel du cérémonial des trois verres de thé et respect des traditions d’hospitalité sahraouie lors d’un accueil touristique.",
            Sources = new()
            {
                "Ministère de la Jeunesse, de la Culture et de la Communication — Patrimoine immatériel",
                "Monographie culturelle de la région Dakhla-Oued Eddahab"
            },
            Activity = new StageActivity
            {
                Kind = ActivityKind.OrderSequence,
                Prompt = "Le dicton hassani associe les trois verres de thé servis à l’hôte à trois étapes symboliques. Sélectionnez l’ordre authentique du premier au troisième verre :",
                Hint = "La préparation évolue d’une première infusion corsée vers une troisième infusion plus douce et parfumée.",
                SequenceSteps = new()
                {
                    new SequenceStep { Id = "verre-1", Text = "1er verre : « Amer comme la vie » (infusion intense et tonique)", CorrectPosition = 1 },
                    new SequenceStep { Id = "verre-2", Text = "2e verre : « Doux comme l’amour » (équilibre entre thé et sucre)", CorrectPosition = 2 },
                    new SequenceStep { Id = "verre-3", Text = "3e verre : « Suave comme la mort » (léger, apaisant et très sucré)", CorrectPosition = 3 }
                },
                SequenceExplanation = "Dans la tradition hassanie, on ne quitte pas l’assemblée avant le troisième verre : la progression du corsé au suave incarne le lien d’hospitalité qui se tisse avec le visiteur."
            },
            XpReward = 100,
            BadgeTitle = "Hôte de la Khaïma",
            BadgeCode = "DKL-PAT-03"
        },
        new PedagogicalStage
        {
            Id = "stage-littoral",
            Order = 4,
            Theme = InterestTheme.Littoral,
            Title = "Dune Blanche & Écotourisme",
            Subtitle = "Préserver un phénomène géomorphologique fragile face aux marées",
            MapPoint = new MapCoordinate
            {
                XPercent = 68f,
                YPercent = 22f,
                ZoneLabel = "Dune Blanche & Île du Dragon",
                Gps = "23°49′N 15°50′W"
            },
            Summary = "À l’intérieur de la baie, la Dune Blanche s’avance directement dans la lagune sous l’effet des vents dominants, formant un site emblématique soumis aux cycles des marées.",
            EditorialText = "Façonnée par le transport éolien du sable siliceux et coquillier, la Dune Blanche change subtilement de silhouette au fil des saisons et s’entoure d’eau à marée haute, créant un lagon naturel éphémère. Plus au sud-ouest, l’Île du Dragon (Herné) n’est accessible à pied qu’à marée basse. La fréquentation croissante de ces sites impose aux visiteurs des réflexes stricts : rester hors des zones de nidification et limiter toute circulation motorisée sur les cordons dunaires.",
            KeyFacts = new()
            {
                new KeyFact { Label = "Formation", Value = "Dune barkhane" },
                new KeyFact { Label = "Île du Dragon", Value = "Marée basse" },
                new KeyFact { Label = "Règle clé", Value = "Zéro trace" }
            },
            LearnedTakeaway = "Compréhension des risques liés aux marées sur l’Île du Dragon et des gestes éco-responsables indispensables sur les dunes côtières.",
            Sources = new()
            {
                "Charte Marocaine du Tourisme Durable — Ministère du Tourisme",
                "Agence Nationale des Eaux et Forêts (ANEF) — Conservation littorale"
            },
            Activity = new StageActivity
            {
                Kind = ActivityKind.EcoDecision,
                Prompt = "Décision de terrain : Vous préparez l’itinéraire de la matinée vers la Dune Blanche et l’Île du Dragon pour un petit groupe. Quelle conduite garantit sécurité et préservation du site ?",
                Hint = "Tenez compte de la sensibilité du cordon dunaire aux véhicules et du calendrier des marées.",
                Options = new()
                {
                    new QuizOption
                    {
                        Id = "eco-quad",
                        Label = "Monter directement au sommet de la Dune Blanche en véhicule 4x4 pour gagner du temps.",
                        IsCorrect = false,
                        Explanation = "La circulation motorisée directement sur les pentes de la dune déstabilise sa structure sableuse et détruit la microfaune littorale."
                    },
                    new QuizOption
                    {
                        Id = "eco-maree",
                        Label = "Consulter les horaires des marées avant l’accès à l’Île du Dragon, stationner en zone dédiée et marcher à pied en emportant ses déchets.",
                        IsCorrect = true,
                        Explanation = "Excellent choix. La vérification des marées évite l’isolement par la montée des eaux, tandis que l’approche pédestre préserve l’intégrité de la dune."
                    },
                    new QuizOption
                    {
                        Id = "eco-coquillage",
                        Label = "Collecter des coquillages vivants et des fragments de roche sur l’estran comme souvenirs.",
                        IsCorrect = false,
                        Explanation = "Le prélèvement d’organismes sur l’estran appauvrit la chaîne alimentaire des oiseaux limicoles du site Ramsar."
                    }
                }
            },
            XpReward = 120,
            BadgeTitle = "Éco-Explorateur Littoral",
            BadgeCode = "DKL-LIT-04"
        }
    };

    public static readonly List<BadgeDefinition> Badges = new()
    {
        new BadgeDefinition { Code = "DKL-PRF-00", Title = "Bienvenue à Dakhla", Category = "Accueil", Tier = "Standard", Description = "Inscription validée au comptoir d’accueil virtuel avec choix de thèmes.", UnlockRule = "Créer votre profil visiteur", BonusXp = 50 },
        new BadgeDefinition { Code = "DKL-LAG-01", Title = "Navigateur des Alizés", Category = "Espace", Tier = "Standard", Description = "Maîtrise de la géographie de la baie et de l’orientation nautique PK25.", UnlockRule = "Compléter La Lagune & Les Alizés", BonusXp = 0 },
        new BadgeDefinition { Code = "DKL-BIO-02", Title = "Gardien de la Baie", Category = "Espace", Tier = "Standard", Description = "Identification des espèces migratrices et du rôle du site Ramsar.", UnlockRule = "Compléter Sanctuaire de Biodiversité", BonusXp = 0 },
        new BadgeDefinition { Code = "DKL-PAT-03", Title = "Hôte de la Khaïma", Category = "Espace", Tier = "Standard", Description = "Connaissance du rituel hassani des trois verres de thé d’accueil.", UnlockRule = "Compléter Patrimoine & Hospitalité", BonusXp = 0 },
        new BadgeDefinition { Code = "DKL-LIT-04", Title = "Éco-Explorateur Littoral", Category = "Espace", Tier = "Standard", Description = "Application des bonnes pratiques de sécurité et d’écotourisme sur les dunes.", UnlockRule = "Compléter Dune Blanche & Écotourisme", BonusXp = 0 },
        new BadgeDefinition { Code = "DKL-PRE-05", Title = "Cap Prioritaire", Category = "Mission", Tier = "Argent", Description = "Achèvement d’une étape correspondant directement à vos intérêts choisis.", UnlockRule = "Valider 1 étape de votre thème prioritaire", BonusXp = 80 },
        new BadgeDefinition { Code = "DKL-ACC-06", Title = "Orientation Maîtrisée", Category = "Excellence", Tier = "Argent", Description = "Précision pédagogique supérieure ou égale à 75 % sur les défis.", UnlockRule = "Atteindre >= 75 % de réussite (min. 2 étapes)", BonusXp = 100 },
        new BadgeDefinition { Code = "DKL-P01-MASTER", Title = "Ambassadeur d’Accueil Dakhla", Category = "Passeport", Tier = "Or", Description = "Sceau officiel du Passeport virtuel attestant la découverte complète de Dakhla.", UnlockRule = "Valider les 4 espaces du parcours", BonusXp = 150 },
        new BadgeDefinition { Code = "DKL-EXP-09", Title = "Capitaine de la Lagune", Category = "Mission", Tier = "Or", Description = "Exploration complète des 5 repères de la baie dans le jeu nautique Dakhla Explorer.", UnlockRule = "Terminer le jeu d’exploration 2D (5/5 repères)", BonusXp = 250 },
        new BadgeDefinition { Code = "DKL-MUS-10", Title = "Maître de l’Azawan", Category = "Mission", Tier = "Argent", Description = "Interprétation réussie d’une phrase musicale hassanie sur l’instrument Tidinit & Tbal.", UnlockRule = "Réussir un défi dans l’atelier Tidinit & Tbal", BonusXp = 120 },
        new BadgeDefinition { Code = "DKL-CHR-11", Title = "Éclair du Sahara", Category = "Excellence", Tier = "Argent", Description = "Réflexes rapides sur l’histoire, la nature et la culture de Dakhla en moins de 30 s.", UnlockRule = "Atteindre 5 bonnes réponses dans le Défi Chrono 30s", BonusXp = 100 },
        new BadgeDefinition { Code = "DKL-SOU-12", Title = "Collectionneur du Souk", Category = "Passeport", Tier = "Or", Description = "Sélection de souvenirs artisanaux acquis avec vos points d’expérience au Souk virtuel.", UnlockRule = "Acquérir au moins 2 objets au Souk virtuel", BonusXp = 100 }
    };

    public static readonly List<WelcomeMission> WelcomeMissions = new()
    {
        new WelcomeMission { Id = "mission-profil", Title = "Enregistrement au comptoir virtuel", Description = "Compléter votre profil visiteur avec un pseudonyme et vos centres d’intérêt.", XpBonus = 50, TargetLabel = "Profil créé" },
        new WelcomeMission { Id = "mission-prefere", Title = "Cap sur votre priorité", Description = "Valider l’étape correspondant à l’un de vos thèmes choisis.", XpBonus = 80, TargetLabel = "1 étape prioritaire" },
        new WelcomeMission { Id = "mission-precision", Title = "Orientation maîtrisée", Description = "Obtenir au moins 75 % de réussite sur les étapes complétées.", XpBonus = 100, TargetLabel = "Réussite >= 75 %" },
        new WelcomeMission { Id = "mission-passeport", Title = "Tampon officiel d’accueil", Description = "Terminer les 4 espaces pour débloquer le sceau du Passeport Dakhla.", XpBonus = 150, TargetLabel = "4 / 4 espaces" }
    };

    public static readonly List<LeaderboardEntry> SimulatedLeaderboard = new()
    {
        new LeaderboardEntry { Id = "sim-1", Pseudonyme = "Youssef_Kite", OriginCity = "Casablanca", PreferredThemeLabel = "Lagune & Sports nautiques", TotalXp = 820, BadgesCount = 8, SuccessRatePct = 100, CompletedStages = 4, IsSimulated = true },
        new LeaderboardEntry { Id = "sim-2", Pseudonyme = "Amina_Eco", OriginCity = "Agadir", PreferredThemeLabel = "Biodiversité & Zones humides", TotalXp = 680, BadgesCount = 7, SuccessRatePct = 75, CompletedStages = 4, IsSimulated = true },
        new LeaderboardEntry { Id = "sim-3", Pseudonyme = "Mehdi_Sahara", OriginCity = "Dakhla", PreferredThemeLabel = "Patrimoine & Culture sahraouie", TotalXp = 510, BadgesCount = 5, SuccessRatePct = 100, CompletedStages = 3, IsSimulated = true },
        new LeaderboardEntry { Id = "sim-4", Pseudonyme = "Kenza_MDIE", OriginCity = "Rabat", PreferredThemeLabel = "Littoral & Dunes", TotalXp = 340, BadgesCount = 4, SuccessRatePct = 50, CompletedStages = 2, IsSimulated = true }
    };

    public static readonly List<HassaniWord> HassaniWords = new()
    {
        new HassaniWord
        {
            Id = "word-marhaba", Word = "Marhaba", Arabic = "مرحبا", Phonetic = "Mar-ha-ba",
            French = "Bienvenue !", English = "Welcome!", ArabicMeaning = "أهلاً وسهلاً بالضيف في الداخلة",
            SpokenArabic = "مَرْحَباً بِكُمْ فِي الدَّاخْلَة", SpokenPhonetic = "Mar-ha-ba bi-koum fi Dakh-la",
            ContextTip = "Premier mot adressé au visiteur dès son arrivée à Dakhla.",
            ContextTipEn = "First warm greeting offered to every visitor arriving in Dakhla.",
            ContextTipAr = "أول عبارة ترحيبية تُقال للضيف فور وصوله إلى الداخلة."
        },
        new HassaniWord
        {
            Id = "word-labass", Word = "Labass", Arabic = "لا باس", Phonetic = "La-bass",
            French = "Tout va bien / Comment allez-vous ?", English = "Everything is fine / How are you?", ArabicMeaning = "كل شيء بخير، كيف حالك؟",
            SpokenArabic = "لَا بَاسْ؟ كُلْ شِي بِخَيْر؟", SpokenPhonetic = "Laa baass? Iaak laa baass?",
            ContextTip = "Salutation chaleureuse utilisée au quotidien entre habitants et voyageurs.",
            ContextTipEn = "Warm everyday greeting shared between locals and travelers.",
            ContextTipAr = "تحية يومية دافئة يتبادلها أهل المنطقة مع المسافرين."
        },
        new HassaniWord
        {
            Id = "word-bahr", Word = "El-Bahr", Arabic = "البحر", Phonetic = "El-bahr",
            French = "La mer / La lagune", English = "The ocean / The lagoon", ArabicMeaning = "المحيط والبحيرة الهادئة",
            SpokenArabic = "البَحْرُ وَالْبُحَيْرَةُ الزَّرْقَاءُ", SpokenPhonetic = "El-ba-har, el la-goune",
            ContextTip = "Désigne aussi bien l’océan Atlantique que la baie calme de Dakhla.",
            ContextTipEn = "Refers both to the Atlantic Ocean and Dakhla’s calm turquoise lagoon.",
            ContextTipAr = "تُطلق على المحيط الأطلسي وعلى خليج الداخلة الهادئ.",
            LinkedStageId = "stage-lagune"
        },
        new HassaniWord
        {
            Id = "word-khaima", Word = "Khaïma", Arabic = "خيمة", Phonetic = "Khaï-ma",
            French = "Tente traditionnelle sahraouie", English = "Traditional Sahrawi tent", ArabicMeaning = "خيمة الضيافة والكرم الصحراوي",
            SpokenArabic = "الخَيْمَةُ بَيْتُ الضِّيَافَةِ وَالْكَرَمِ", SpokenPhonetic = "El kha-ï-ma, tente d'hospitalité",
            ContextTip = "Espace d’hospitalité où l’on partage récits, ombre et thé.",
            ContextTipEn = "Heart of hospitality where stories, shade, and mint tea are shared.",
            ContextTipAr = "فضاء للضيافة الأصيلة حيث يُتَقاسم السمر والظل والشاي.",
            LinkedStageId = "stage-patrimoine"
        },
        new HassaniWord
        {
            Id = "word-atay", Word = "Atay", Arabic = "أتاي", Phonetic = "A-tay",
            French = "Le thé à la menthe", English = "Sahrawi mint tea", ArabicMeaning = "الشاي الصحراوي بالكؤوس الثلاثة",
            SpokenArabic = "أَتَايْ صَحْرَاوِي بِالنَّعْنَاعِ", SpokenPhonetic = "A-taay sa-hra-oui",
            ContextTip = "Préparé en trois verres symboliques dans la tradition hassanie.",
            ContextTipEn = "Prepared in three symbolic glasses according to Hassani tradition.",
            ContextTipAr = "يُحضّر في ثلاث كؤوس رمزية وفق التقاليد الحسانية.",
            LinkedStageId = "stage-biodiversite"
        },
        new HassaniWord
        {
            Id = "word-choukran", Word = "Choukran · Bslama", Arabic = "شكرا · بالسلامة", Phonetic = "Chouk-ran · B-sla-ma",
            French = "Merci · Au revoir", English = "Thank you · Goodbye", ArabicMeaning = "شكراً جزيلاً · في أمان الله",
            SpokenArabic = "شُكْراً جَزِيلاً وَبِالسَّلَامَةِ", SpokenPhonetic = "Chouk-rane, bes-sa-laa-ma",
            ContextTip = "Pour remercier vos hôtes et saluer avant de quitter la presqu’île.",
            ContextTipEn = "Used to thank your hosts and say farewell before leaving the peninsula.",
            ContextTipAr = "لشكر المضيفين وتوديعهم قبل مغادرة شبه الجزيرة.",
            LinkedStageId = "stage-littoral"
        },
        new HassaniWord
        {
            Id = "word-tidinit", Word = "Azawan · Tidinit", Arabic = "أزاوان · تيدينيت", Phonetic = "A-za-wan · Ti-di-nit",
            French = "Musique modale et luth sahraoui", English = "Modal music & Sahrawi lute", ArabicMeaning = "الموسيقى التراثية وآلة التيدينيت",
            SpokenArabic = "أَزَاوَانُ وَآلَةُ التِّيدِينِيتْ", SpokenPhonetic = "A-za-ouane, ti-di-nite",
            ContextTip = "Patrimoine musical hassani joué au luth à 4 cordes et au tambour tbal.",
            ContextTipEn = "Hassani musical heritage performed on the 4-string lute and tbal drum.",
            ContextTipAr = "التراث الموسيقي الحساني المعزوف على التيدينيت والطبل."
        },
        new HassaniWord
        {
            Id = "word-tbarkallah", Word = "Tbarkallah", Arabic = "تبارك الله", Phonetic = "T-bar-kal-lah",
            French = "Merveilleux / Quelle beauté !", English = "Wonderful / How beautiful!", ArabicMeaning = "تعبير عن الإعجاب بجمال الطبيعة",
            SpokenArabic = "تَبَارَكَ اللهُ عَلَى جَمَالِ الدَّاخْلَة", SpokenPhonetic = "Ta-ba-rak-al-lah",
            ContextTip = "Formule d’émerveillement devant la Dune Blanche ou le coucher de soleil.",
            ContextTipEn = "Expression of wonder when admiring the White Dune or lagoon sunset.",
            ContextTipAr = "عبارة إعجاب أمام الكثبان البيضاء وغروب الشمس على البحيرة."
        }
    };

    public static readonly List<ChronoQuizQuestion> ChronoQuestions = new()
    {
        new ChronoQuizQuestion { Id = "chr-1", Statement = "La lagune intérieure de Dakhla mesure environ 40 kilomètres de long.", IsTrue = true, Explanation = "Vrai : la baie s’étire sur près de 40 km à l’abri de la presqu’île du Rio de Oro.", Category = "Géographie" },
        new ChronoQuizQuestion { Id = "chr-2", Statement = "Dans la tradition hassanie, le premier verre de thé (Atay) est décrit comme le plus doux.", IsTrue = false, Explanation = "Faux : le 1er verre est « amer comme la vie », le 2e « doux comme l’amour » et le 3e « suave comme la mort ».", Category = "Culture Hassanie" },
        new ChronoQuizQuestion { Id = "chr-3", Statement = "La baie de Dakhla est classée site Ramsar pour les zones humides depuis 2005.", IsTrue = true, Explanation = "Vrai : ses 40 000 ha constituent une halte vitale sur la voie de migration Est-Atlantique.", Category = "Biodiversité" },
        new ChronoQuizQuestion { Id = "chr-4", Statement = "On peut rejoindre l’Île du Dragon à pied à marée haute sans se mouiller.", IsTrue = false, Explanation = "Faux : l’Île du Dragon (Herné) n’est accessible à pied qu’à marée basse.", Category = "Littoral" },
        new ChronoQuizQuestion { Id = "chr-5", Statement = "Le mot hassani « Marhaba » signifie « Bienvenue ».", IsTrue = true, Explanation = "Vrai : c’est la formule d’accueil adressée au visiteur dès son arrivée.", Category = "Vocabulaire" },
        new ChronoQuizQuestion { Id = "chr-6", Statement = "Le secteur PK25 est réputé pour recevoir directement les grosses vagues du large atlantique.", IsTrue = false, Explanation = "Faux : PK25 est situé à l’intérieur de la lagune abritée ; la houle frappe la côte ouest (Oum Lbouer).", Category = "Lagune" },
        new ChronoQuizQuestion { Id = "chr-7", Statement = "La « Khaïma » désigne la tente traditionnelle sahraouie d’hospitalité.", IsTrue = true, Explanation = "Vrai : c’est sous la khaïma que se partagent les récits, la musique et le thé.", Category = "Culture Hassanie" },
        new ChronoQuizQuestion { Id = "chr-8", Statement = "La Deraa traditionnelle portée par les hommes à Dakhla est souvent bleu indigo ou blanche.", IsTrue = true, Explanation = "Vrai : cette tunique ample protège de la chaleur tout en laissant circuler l’air.", Category = "Traditions" },
        new ChronoQuizQuestion { Id = "chr-9", Statement = "Le « Tidinit » est un instrument de percussion à deux peaux tendues.", IsTrue = false, Explanation = "Faux : le Tidinit est un luth traditionnel à cordes pincées ; le tambour est le « Tbal ».", Category = "Musique" },
        new ChronoQuizQuestion { Id = "chr-10", Statement = "Dakhla bénéficie de plus de 250 jours d’alizés favorables à la navigation par an.", IsTrue = true, Explanation = "Vrai : la configuration péninsulaire crée un couloir d’accélération thermique exceptionnel.", Category = "Lagune" },
        new ChronoQuizQuestion { Id = "chr-11", Statement = "Pour préserver la Dune Blanche, il est conseillé de monter au sommet en 4x4.", IsTrue = false, Explanation = "Faux : les véhicules déstabilisent le cordon dunaire et menacent la microfaune ; la visite se fait à pied.", Category = "Écotourisme" },
        new ChronoQuizQuestion { Id = "chr-12", Statement = "Le mot « El-Bahr » désigne la mer ou la lagune en dialecte hassani.", IsTrue = true, Explanation = "Vrai : un mot essentiel autour de la presqu’île de Dakhla.", Category = "Vocabulaire" }
    };

    public static readonly List<SoukItem> SoukItems = new()
    {
        new SoukItem { Id = "souk-bared", Title = "Théière Bared Sahraouie", HassaniSubtitle = "Atay · أتاي", Category = "Hospitalité", CostXp = 70, Description = "Théière élancée en métal martelé idéale pour verser le thé sahraoui de haut et former la mousse.", VisualType = "theiere" },
        new SoukItem { Id = "souk-perles", Title = "Coffret Perles & Nacres de la Baie", HassaniSubtitle = "El-Bahr · البحر", Category = "Nautique", CostXp = 90, Description = "Souvenir virtuel évoquant les nacres et coquillages récoltés symboliquement dans le jeu 2D.", VisualType = "perles" },
        new SoukItem { Id = "souk-plateau", Title = "Plateau en Laiton Gravé", HassaniSubtitle = "Siniya Sahraouie", Category = "Hospitalité", CostXp = 120, Description = "Grand plateau circulaire ciselé de motifs géométriques d’étoiles et d’ondes atlantiques.", VisualType = "plateau" },
        new SoukItem { Id = "souk-bracelet", Title = "Bracelet en Argent & Ambre", HassaniSubtitle = "Artisanat du Sud", Category = "Artisanat", CostXp = 140, Description = "Bijou traditionnel sahraoui alliant argent travaillé à la main et pierre d’ambre chaude.", VisualType = "bracelet" },
        new SoukItem { Id = "souk-barque", Title = "Maquette de Barque de Dakhla", HassaniSubtitle = "Flotte de la Lagune", Category = "Nautique", CostXp = 160, Description = "Réplique miniature en bois peint bleu et ocre des embarcations traditionnelles de la baie.", VisualType = "barque" },
        new SoukItem { Id = "souk-tidinit", Title = "Mini-Luth Tidinit de Collection", HassaniSubtitle = "Azawan · تيدينيت", Category = "Artisanat", CostXp = 190, Description = "Modèle d’artisanat inspiré du luth à 4 cordes des musiciens de la khaïma.", VisualType = "tidinit" },
        new SoukItem { Id = "souk-zarbia", Title = "Tissage Zarbia de la Khaïma", HassaniSubtitle = "Khaïma · خيمة", Category = "Artisanat", CostXp = 220, Description = "Tapis tissé aux bandes indigo, safran et terre cuite utilisé pour recevoir les voyageurs.", VisualType = "zarbia" },
        new SoukItem { Id = "souk-deraa", Title = "Deraa d’Honneur Indigo", HassaniSubtitle = "Tenue de Prestige", Category = "Artisanat", CostXp = 260, Description = "Tunique sahraouie brodée de fil doré symbolisant le rang d’Ambassadeur virtuel de Dakhla.", VisualType = "deraa" }
    };

    public static readonly List<TouristRewardOffer> TouristRewards = new()
    {
        new TouristRewardOffer { Id = "reward-kitesurf", Code = "DAKHLA-GLISSE-15", Title = "Bon Découverte Nautique (-15 %)", Partner = "Base Lagune PK25 (Offre fictive)", Benefit = "-15 % sur une initiation paddle ou wingfoil" },
        new TouristRewardOffer { Id = "reward-tea", Code = "DAKHLA-KHAIMA-VIP", Title = "Invitation Thé Sahraoui & Récits", Partner = "Khaïma Cité Historique (Offre fictive)", Benefit = "Cérémonial des 3 verres de thé offert" },
        new TouristRewardOffer { Id = "reward-eco", Code = "DAKHLA-DUNE-PASS", Title = "Laissez-Passer Éco-Observateur", Partner = "Observatoire Baie Ramsar (Offre fictive)", Benefit = "Prêt de jumelles & carte des marées" }
    };

    public static readonly List<DakhlaDocumentaryVideo> DocumentaryVideos = new()
    {
        new DakhlaDocumentaryVideo
        {
            Id = "video-hassani-soul",
            Title = "L’Âme Hassanie : Khaïma, Tidinit & Thé",
            Category = "Culture Hassanie",
            DurationLabel = "00:36",
            TotalDurationSec = 36f,
            Atmosphere = VideoAtmosphere.TeaSteam,
            Description = "Immersion vivante dans l’hospitalité sahraouie de Dakhla : musique traditionnelle au tidinit et tbal, tissages de la khaïma et rituel des trois verres d’atay.",
            MusicalNote = "Accompagnement conseillé : Azawan (Tidinit & Tbal)",
            RecommendedSound = SoundscapeMode.Azawan,
            Scenes = new()
            {
                new VideoScene
                {
                    Id = "scene-khaima-1",
                    VisualKey = "khaima",
                    CaptionTitle = "Sous la Khaïma, le chant du Tidinit",
                    Narration = "Au bord de la lagune, les musiciens en deraa bleu indigo font résonner le luth tidinit et le tambour tbal pour souhaiter la bienvenue aux voyageurs.",
                    HassaniCue = "Marhaba · مرحبا",
                    HassaniMeaning = "Bienvenue chaleureuse à l’hôte",
                    DurationSec = 12f,
                    ZoomFrom = 1.0f, ZoomTo = 1.12f,
                    PanXFrom = -0.02f, PanXTo = 0.02f
                },
                new VideoScene
                {
                    Id = "scene-atay-2",
                    VisualKey = "atay",
                    CaptionTitle = "Le cérémonial des trois verres d’Atay",
                    Narration = "Sur le plateau de laiton gravé, le thé vert à la menthe est versé avec hauteur pour former une mousse généreuse : amer, doux, puis suave.",
                    HassaniCue = "Atay · أتاي",
                    HassaniMeaning = "Le thé sahraoui, symbole d’amitié",
                    DurationSec = 12f,
                    ZoomFrom = 1.08f, ZoomTo = 1.0f,
                    PanXFrom = 0.02f, PanXTo = -0.02f
                },
                new VideoScene
                {
                    Id = "scene-terrasse-3",
                    VisualKey = "cliffs",
                    CaptionTitle = "Entre falaises océaniques et mémoire saharienne",
                    Narration = "Dakhla réunit les traditions nomades du Sahara et l’horizon atlantique dans un art de vivre fondé sur l’écoute et le partage.",
                    HassaniCue = "Khaïma · خيمة",
                    HassaniMeaning = "La tente d’accueil et de récit",
                    DurationSec = 12f,
                    ZoomFrom = 1.02f, ZoomTo = 1.13f,
                    PanXFrom = -0.015f, PanXTo = 0.025f
                }
            }
        },
        new DakhlaDocumentaryVideo
        {
            Id = "video-dakhla-panorama",
            Title = "Dakhla, Perle du Sahara Atlantique",
            Category = "Découverte de Dakhla",
            DurationLabel = "00:36",
            TotalDurationSec = 36f,
            Atmosphere = VideoAtmosphere.DuneWind,
            Description = "Voyage visuel au-dessus de la presqu’île du Rio de Oro, là où les dunes dorées du Sahara plongent directement dans les eaux turquoise de l’Atlantique.",
            MusicalNote = "Accompagnement conseillé : Tidinit Solo & Vagues",
            RecommendedSound = SoundscapeMode.Azawan,
            Scenes = new()
            {
                new VideoScene
                {
                    Id = "scene-peninsule-1",
                    VisualKey = "peninsula",
                    CaptionTitle = "Une presqu’île de 40 kilomètres entre deux eaux",
                    Narration = "À l’ouest bat la houle puissante de l’océan Atlantique ; à l’est s’étend une baie intérieure calme, turquoise et abritée.",
                    HassaniCue = "El-Bahr · البحر",
                    HassaniMeaning = "La mer et la lagune nourricière",
                    DurationSec = 12f,
                    ZoomFrom = 1.0f, ZoomTo = 1.14f,
                    PanXFrom = -0.02f, PanXTo = 0.02f
                },
                new VideoScene
                {
                    Id = "scene-dune-2",
                    VisualKey = "dune",
                    CaptionTitle = "La Dune Blanche au soleil couchant",
                    Narration = "Façonnée par les alizés, la dune de sable clair s’avance dans la lagune et devient une île éphémère à marée haute.",
                    HassaniCue = "Labass · لا باس",
                    HassaniMeaning = "La sérénité du paysage saharien",
                    DurationSec = 12f,
                    ZoomFrom = 1.10f, ZoomTo = 1.01f,
                    PanXFrom = 0.02f, PanXTo = -0.02f
                },
                new VideoScene
                {
                    Id = "scene-ecotourisme-3",
                    VisualKey = "dragon",
                    CaptionTitle = "Un littoral fragile à préserver à pied",
                    Narration = "Respecter les marées pour rejoindre l’Île du Dragon et marcher sans véhicule motorisé préserve ce joyau naturel unique.",
                    HassaniCue = "Choukran · شكرا",
                    HassaniMeaning = "Merci pour un tourisme respectueux",
                    DurationSec = 12f,
                    ZoomFrom = 1.01f, ZoomTo = 1.11f,
                    PanXFrom = -0.01f, PanXTo = 0.02f
                }
            }
        },
        new DakhlaDocumentaryVideo
        {
            Id = "video-lagune-alizes",
            Title = "Sur les Vagues des Alizés (PK25)",
            Category = "Lagune & Glisse",
            DurationLabel = "00:30",
            TotalDurationSec = 30f,
            Atmosphere = VideoAtmosphere.KitesWater,
            Description = "Exploration dynamique du secteur nord-est de la lagune, balayé par plus de 250 jours d’alizés réguliers chaque année.",
            MusicalNote = "Accompagnement conseillé : Azawan rythmé",
            RecommendedSound = SoundscapeMode.Azawan,
            Scenes = new()
            {
                new VideoScene
                {
                    Id = "scene-kite-1",
                    VisualKey = "kitesurf",
                    CaptionTitle = "Le couloir thermique du PK25",
                    Narration = "Des voiles colorées glissent sur une eau plate et peu profonde, idéale pour apprendre à lire le vent et les marées.",
                    HassaniCue = "El-Bahr · البحر",
                    HassaniMeaning = "Horizon marin des alizés",
                    DurationSec = 15f,
                    ZoomFrom = 1.0f, ZoomTo = 1.13f,
                    PanXFrom = -0.025f, PanXTo = 0.025f
                },
                new VideoScene
                {
                    Id = "scene-kite-2",
                    VisualKey = "dragon",
                    CaptionTitle = "Repérage de l’Île du Dragon et Pointe du Dragon",
                    Narration = "Depuis la pointe nord jusqu’aux bancs de sable centraux, chaque zone offre un repère précis aux navigateurs.",
                    HassaniCue = "Marhaba · مرحبا",
                    HassaniMeaning = "Accueil des sportifs du monde entier",
                    DurationSec = 15f,
                    ZoomFrom = 1.11f, ZoomTo = 1.0f,
                    PanXFrom = 0.02f, PanXTo = -0.02f
                }
            }
        },
        new DakhlaDocumentaryVideo
        {
            Id = "video-sanctuaire-ramsar",
            Title = "Sanctuaire Ramsar & Flamants Roses",
            Category = "Biodiversité",
            DurationLabel = "00:30",
            TotalDurationSec = 30f,
            Atmosphere = VideoAtmosphere.FlamingosMist,
            Description = "Au lever du jour sur les vasières protégées de la baie de Dakhla, refuge vital de milliers d’oiseaux migrateurs.",
            MusicalNote = "Accompagnement conseillé : Tidinit Solo ou Vagues",
            RecommendedSound = SoundscapeMode.Tidinit,
            Scenes = new()
            {
                new VideoScene
                {
                    Id = "scene-ramsar-1",
                    VisualKey = "flamingos",
                    CaptionTitle = "Une halte sur la voie de migration Est-Atlantique",
                    Narration = "Classée Ramsar depuis 2005 sur 40 000 hectares, la baie nourrit flamants roses, courlis cendrés et spatules blanches.",
                    HassaniCue = "Labass · لا باس",
                    HassaniMeaning = "Harmonie calme de l’aube sur la baie",
                    DurationSec = 15f,
                    ZoomFrom = 1.0f, ZoomTo = 1.12f,
                    PanXFrom = -0.02f, PanXTo = 0.02f
                },
                new VideoScene
                {
                    Id = "scene-ramsar-2",
                    VisualKey = "cliffs",
                    CaptionTitle = "Richesse de l’upwelling et des herbiers marins",
                    Narration = "Les eaux froides nourricières permettent aux oiseaux d’eau et aux dauphins côtiers de s’épanouir loin du tumulte urbain.",
                    HassaniCue = "Bslama · بالسلامة",
                    HassaniMeaning = "Veiller en paix sur la nature",
                    DurationSec = 15f,
                    ZoomFrom = 1.09f, ZoomTo = 1.0f,
                    PanXFrom = 0.02f, PanXTo = -0.02f
                }
            }
        }
    };

    public static readonly List<TidinitNote> TidinitNotes = new()
    {
        new TidinitNote { Id = "D4", Label = "Ré", HassaniName = "Tchar (Grave)", KeyHint = "A", FreqHz = 293.66, StringIndex = 0 },
        new TidinitNote { Id = "F4", Label = "Fa", HassaniName = "M’darrag", KeyHint = "S", FreqHz = 349.23, StringIndex = 1 },
        new TidinitNote { Id = "G4", Label = "Sol", HassaniName = "G’dim", KeyHint = "D", FreqHz = 392.00, StringIndex = 2 },
        new TidinitNote { Id = "A4", Label = "La", HassaniName = "Ch’rara", KeyHint = "F", FreqHz = 440.00, StringIndex = 3 },
        new TidinitNote { Id = "C5", Label = "Do", HassaniName = "Faghou haut", KeyHint = "G", FreqHz = 523.25, StringIndex = 2 },
        new TidinitNote { Id = "D5", Label = "Ré aigu", HassaniName = "Aiguë Ardin", KeyHint = "H", FreqHz = 587.33, StringIndex = 3 }
    };

    public static readonly List<MusicalChallenge> MusicalChallenges = new()
    {
        new MusicalChallenge
        {
            Id = "ch-marhaba",
            Title = "Salutation Marhaba",
            Subtitle = "Mélodie d’ouverture douce sur les cordes du Tidinit",
            Steps = new() { "D4", "F4", "G4", "A4", "G4" }
        },
        new MusicalChallenge
        {
            Id = "ch-khaima",
            Title = "Rythme de la Khaïma",
            Subtitle = "Dialogue entre les cordes hassanies et le tambour Tbal",
            Steps = new() { "DOUM", "D4", "F4", "TAK", "G4", "A4" }
        },
        new MusicalChallenge
        {
            Id = "ch-lagune",
            Title = "Brise de la Lagune",
            Subtitle = "Phrase montante Azawan jusqu’à la note aiguë",
            Steps = new() { "D4", "G4", "A4", "C5", "D5", "DOUM" }
        }
    };

    public static readonly Dictionary<string, string> MusicalStepLabels = new()
    {
        ["D4"] = "Ré (A)",
        ["F4"] = "Fa (S)",
        ["G4"] = "Sol (D)",
        ["A4"] = "La (F)",
        ["C5"] = "Do (G)",
        ["D5"] = "Ré aigu (H)",
        ["DOUM"] = "Doum (J)",
        ["TAK"] = "Tak (K)"
    };

    public static List<TripDayPlan> GenerateItinerary(int daysCount, TravelStyle style)
    {
        var day1Sports = new TripDayPlan
        {
            DayNumber = 1,
            Title = "Cap sur la Lagune & le PK25",
            HassaniPhrase = "Marhaba bikoum",
            HassaniMeaning = "Soyez les bienvenus à Dakhla",
            Slots = new()
            {
                new TripSlot { Moment = "Matin", Place = "Baie de Dakhla (Spot PK25)", Activity = "Session d’initiation ou de perfectionnement en kitesurf/wingfoil sur l’eau plate abritée des alizés.", Tip = "Vérifiez le coefficient de marée pour profiter d’un plan d’eau lisse." },
                new TripSlot { Moment = "Déjeuner", Place = "Ferme ostréicole de la Lagune", Activity = "Dégustation d’huîtres fraîches élevées dans les eaux riches du Rio de Oro face à la baie.", Tip = "Réservez en terrasse avant 13h pour admirer les couleurs turquoise." },
                new TripSlot { Moment = "Après-midi", Place = "La Dune Blanche", Activity = "Marche sur la dune de sable blanc plongeant dans la lagune et descente ou baignade.", Tip = "Privilégiez la fin d’après-midi pour la lumière dorée." },
                new TripSlot { Moment = "Soirée", Place = "Campement face à l’eau", Activity = "Cérémonial des 3 verres de thé sahraoui (Atay) et dîner de poisson grillé au rythme du Tidinit.", Tip = "Emportez un coupe-vent léger pour la brise nocturne." }
            }
        };

        var day1Culture = new TripDayPlan
        {
            DayNumber = 1,
            Title = "Accueil sous la Khaïma & Presqu’île",
            HassaniPhrase = "Bismillah",
            HassaniMeaning = "Formule d’hospitalité avant le thé et le repas",
            Slots = new()
            {
                new TripSlot { Moment = "Matin", Place = "Corniche & Centre de Dakhla", Activity = "Promenade le long de la baie et découverte de l’architecture côtière et du port traditionnel.", Tip = "Idéal le matin lorsque la lumière éclaire les barques colorées." },
                new TripSlot { Moment = "Déjeuner", Place = "Table sahraouie traditionnelle", Activity = "Découverte du couscous aux sept saveurs ou du tajine de poulpe et légumes du Sud.", Tip = "Accompagnez le repas de lben frais." },
                new TripSlot { Moment = "Après-midi", Place = "Souk & Coopératives artisanales", Activity = "Rencontre avec les artisans du cuir, bijoux en argent, tissus indigo (Deraa & Melhfa) et plateaux gravés.", Tip = "Prenez le temps d’échanger avec les maâlems sur les motifs sahariens." },
                new TripSlot { Moment = "Soirée", Place = "Khaïma d’hospitalité hassanie", Activity = "Préparation des 3 verres de thé (amer, doux, suave) et écoute d’une veillée musicale Azawan (Tidinit & Tbal).", Tip = "Saluez vos hôtes avec « Labass » pour engager la conversation." }
            }
        };

        var day1Nature = new TripDayPlan
        {
            DayNumber = 1,
            Title = "Biodiversité & Île du Dragon",
            HassaniPhrase = "Tbarkallah",
            HassaniMeaning = "Émerveillement devant la beauté naturelle",
            Slots = new()
            {
                new TripSlot { Moment = "Matin", Place = "Vasières et herbiers marins (Nord Lagune)", Activity = "Observation ornithologique aux jumelles : flamants roses, spatules blanches et courlis cendrés.", Tip = "Gardez toujours une distance silencieuse respectueuse des oiseaux." },
                new TripSlot { Moment = "Déjeuner", Place = "Parc ostréicole & bord de baie", Activity = "Pause gourmande face à la lagune et découverte du rôle écologique de l’aquaculture locale.", Tip = "Prévoyez chapeau, gourde réutilisable et crème solaire minérale." },
                new TripSlot { Moment = "Après-midi", Place = "Île du Dragon (à marée basse)", Activity = "Traversée guidée vers l’îlot calcaire et observation des poissons juvéniles dans les chenaux.", Tip = "Vérifiez impérativement l’horaire de la marée montante avec un guide." },
                new TripSlot { Moment = "Soirée", Place = "Terrasse panoramique sur la baie", Activity = "Observation des dauphins à bosse à la tombée du jour et verre de thé à la menthe.", Tip = "Notez vos observations dans votre carnet de voyage." }
            }
        };

        var day1Equilibre = new TripDayPlan
        {
            DayNumber = 1,
            Title = "Lagune Turquoise & Hospitalité Hassanie",
            HassaniPhrase = "Marhaba · Atay",
            HassaniMeaning = "Bienvenue et partage du thé à la menthe",
            Slots = new()
            {
                day1Sports.Slots[0],
                day1Nature.Slots[1],
                day1Culture.Slots[2],
                day1Culture.Slots[3]
            }
        };

        var day2 = new TripDayPlan
        {
            DayNumber = 2,
            Title = "Désert, Sources d’Asmaa & Dune Blanche",
            HassaniPhrase = "Zine · Sahara",
            HassaniMeaning = "Admiration devant l’immensité du désert",
            Slots = new()
            {
                new TripSlot { Moment = "Matin", Place = "Dune Blanche & Sources thermales d’Asmaa", Activity = "Ascension matinale de la Dune Blanche suivie d’une pause détente à la source soufrée naturelle d’Asmaa.", Tip = "Passez par la piste avec un guide local connaissant le terrain." },
                new TripSlot { Moment = "Déjeuner", Place = "Halte nomade dans l’arrière-pays", Activity = "Pause ombragée sous tente avec thé sahraoui et mets locaux préparés sur place.", Tip = "Ne laissez aucune trace ni déchet plastique dans les dunes." },
                new TripSlot { Moment = "Après-midi", Place = "Plage sauvage de Porto Rico", Activity = "Découverte de l’immense plage atlantique dorée bordée de falaises face à l’océan.", Tip = "Admirez le contraste saisissant entre sable chaud et vagues atlantiques." },
                new TripSlot { Moment = "Soirée", Place = "Ciel étoilé du Sahara", Activity = "Contemplation des constellations loin des lumières urbaines autour d’un feu doux.", Tip = "Prenez une veste chaude pour la soirée en plein air." }
            }
        };

        var day3 = new TripDayPlan
        {
            DayNumber = 3,
            Title = "Littoral Atlantique, Phare & Artisanat",
            HassaniPhrase = "Sahha w salama",
            HassaniMeaning = "Santé et paix — vœu de bon retour",
            Slots = new()
            {
                new TripSlot { Moment = "Matin", Place = "Phare d’Arciprés & Côte Atlantique", Activity = "Balade vivifiante face aux rouleaux de l’Atlantique ou session de surf matinale à Oum Lbouer.", Tip = "Spot idéal pour observer les surfeurs et photographier les falaises." },
                new TripSlot { Moment = "Déjeuner", Place = "Port de Dakhla", Activity = "Grillades de dorade ou maigre fraîchement débarqués avec salade marocaine.", Tip = "Goûtez aux dattes et amandes en fin de repas." },
                new TripSlot { Moment = "Après-midi", Place = "Atelier musical & Galerie artisanale", Activity = "Découverte du luth Tidinit et choix de souvenirs authentiques (théière ciselée, bracelet en argent).", Tip = "Réécoutez votre morceau favori dans DakhlaQuest." },
                new TripSlot { Moment = "Soirée", Place = "Boulevard maritime de Dakhla", Activity = "Dernier thé d’au revoir face à la baie et création de votre Carte Postale souvenir.", Tip = "Exportez votre Carte Postale PNG dans l’onglet Passeport." }
            }
        };

        var result = new List<TripDayPlan>
        {
            style switch
            {
                TravelStyle.Sportif => day1Sports,
                TravelStyle.Naturaliste => day1Nature,
                TravelStyle.Culturel => day1Culture,
                _ => day1Equilibre
            }
        };
        if (daysCount >= 2) result.Add(day2);
        if (daysCount >= 3) result.Add(day3);
        return result;
    }
}
