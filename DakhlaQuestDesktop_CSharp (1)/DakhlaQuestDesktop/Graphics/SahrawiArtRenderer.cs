using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Graphics;

public static class SahrawiPalette
{
    public static readonly Color SandBg = Color.FromArgb(250, 247, 242);          // #FAF7F2
    public static readonly Color SandSoft = Color.FromArgb(243, 236, 224);        // #F3ECE0
    public static readonly Color BorderSand = Color.FromArgb(229, 220, 205);      // #E5DCCD
    public static readonly Color Indigo = Color.FromArgb(19, 41, 75);             // #13294B
    public static readonly Color IndigoDeep = Color.FromArgb(11, 28, 54);         // #0B1C36
    public static readonly Color IndigoMid = Color.FromArgb(27, 59, 111);         // #1B3B6F
    public static readonly Color Amber = Color.FromArgb(180, 83, 9);              // #B45309
    public static readonly Color Gold = Color.FromArgb(245, 158, 11);             // #F59E0B
    public static readonly Color GoldSoft = Color.FromArgb(253, 230, 138);        // #FDE68A
    public static readonly Color Lagoon = Color.FromArgb(14, 116, 144);           // #0E7490
    public static readonly Color Emerald = Color.FromArgb(4, 120, 87);            // #047857
    public static readonly Color Terracotta = Color.FromArgb(185, 28, 28);        // #B91C1C
    public static readonly Color SlateText = Color.FromArgb(71, 85, 105);         // #475569
}

public sealed class DocParticle
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Vx { get; set; }
    public float Vy { get; set; }
    public float Size { get; set; }
    public float Alpha { get; set; }
    public float Phase { get; set; }
}

public static class SahrawiArtRenderer
{
    private static readonly object PhotoLock = new();
    private static readonly Dictionary<string, Bitmap?> PhotoCache = new();

    private static readonly Dictionary<string, string> PhotoFileMap = new()
    {
        ["hero"] = "hero_dakhla_lagoon.jpg",
        ["lagune"] = "lagune_nautique.jpg",
        ["biodiversite"] = "biodiversite_flamants.jpg",
        ["patrimoine"] = "patrimoine_culture.jpg",
        ["littoral"] = "dunes_littoral.jpg",
        ["dune_sunset"] = "dakhla_dune_sunset.jpg",
        ["khaima_music"] = "hassani_music_khaima.jpg",
        ["tea_artisanat"] = "hassani_tea_artisanat.jpg",
        ["souk_theiere"] = "souk_bared_teapot.jpg",
        ["souk_perles"] = "souk_pearls_chest.jpg",
        ["souk_plateau"] = "souk_brass_siniya.jpg",
        ["souk_bracelet"] = "souk_silver_amber.jpg",
        ["souk_barque"] = "souk_dakhla_boat.jpg",
        ["souk_deraa"] = "souk_deraa_tunic.jpg",
        ["souk_tidinit"] = "hassani_music_khaima.jpg",
        ["souk_zarbia"] = "patrimoine_culture.jpg"
    };

    private static string? ResolvePhotoPath(string fileName)
    {
        var roots = new List<string> { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 4 && dir.Parent != null; i++)
        {
            dir = dir.Parent;
            roots.Add(dir.FullName);
        }

        foreach (var root in roots)
        {
            string p1 = Path.Combine(root, "Assets", "Images", fileName);
            if (File.Exists(p1)) return p1;
            string p2 = Path.Combine(root, fileName);
            if (File.Exists(p2)) return p2;
        }
        return null;
    }

    public static Bitmap? GetPhoto(string key)
    {
        lock (PhotoLock)
        {
            if (PhotoCache.TryGetValue(key, out var cached)) return cached;

            Bitmap? result = null;
            if (PhotoFileMap.TryGetValue(key, out var fileName))
            {
                string? path = ResolvePhotoPath(fileName);
                if (path != null)
                {
                    try
                    {
                        using var raw = Image.FromFile(path);
                        int maxW = 960;
                        int targetW = Math.Min(maxW, raw.Width);
                        int targetH = Math.Max(1, (int)Math.Round(raw.Height * (targetW / (double)raw.Width)));
                        var bmp = new Bitmap(targetW, targetH, PixelFormat.Format32bppPArgb);
                        using var gImg = System.Drawing.Graphics.FromImage(bmp);
                        gImg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        gImg.DrawImage(raw, 0, 0, targetW, targetH);
                        result = bmp;
                    }
                    catch
                    {
                        result = null;
                    }
                }
            }
            PhotoCache[key] = result;
            return result;
        }
    }

    public static bool DrawPhotoCover(
        System.Drawing.Graphics g,
        RectangleF dest,
        string photoKey,
        float zoom = 1f,
        float panXFrac = 0f,
        float panYFrac = 0f,
        bool highQuality = false)
    {
        if (dest.Width < 2f || dest.Height < 2f) return false;
        var bmp = GetPhoto(photoKey);
        if (bmp == null) return false;

        float srcAspect = bmp.Width / (float)bmp.Height;
        float dstAspect = dest.Width / dest.Height;

        float baseW, baseH;
        if (srcAspect > dstAspect)
        {
            baseH = bmp.Height;
            baseW = baseH * dstAspect;
        }
        else
        {
            baseW = bmp.Width;
            baseH = baseW / dstAspect;
        }

        float z = Math.Max(1f, zoom);
        float cropW = baseW / z;
        float cropH = baseH / z;

        float cx = bmp.Width * 0.5f - panXFrac * bmp.Width * 0.45f;
        float cy = bmp.Height * 0.5f - panYFrac * bmp.Height * 0.45f;
        cx = Math.Clamp(cx, cropW * 0.5f, bmp.Width - cropW * 0.5f);
        cy = Math.Clamp(cy, cropH * 0.5f, bmp.Height - cropH * 0.5f);

        var srcRect = new RectangleF(cx - cropW * 0.5f, cy - cropH * 0.5f, cropW, cropH);
        var prevInterp = g.InterpolationMode;
        g.InterpolationMode = highQuality ? InterpolationMode.HighQualityBicubic : InterpolationMode.Bilinear;
        g.DrawImage(bmp, dest, srcRect, GraphicsUnit.Pixel);
        g.InterpolationMode = prevInterp;
        return true;
    }

    public static string ResolveVideoPosterKey(string videoId) => videoId switch
    {
        "video-hassani-soul" or "doc-1" => "khaima_music",
        "video-dakhla-panorama" or "doc-2" => "dune_sunset",
        "video-lagune-alizes" or "doc-3" => "lagune",
        "video-sanctuaire-ramsar" or "doc-4" => "biodiversite",
        _ => "hero"
    };

    public static string ResolvePhotoKey(string visualKey, string videoId = "") => visualKey switch
    {
        "khaima" => "khaima_music",
        "atay" => "tea_artisanat",
        "cliffs" => videoId switch
        {
            "video-hassani-soul" or "doc-1" => "patrimoine",
            "video-sanctuaire-ramsar" or "doc-4" => "dune_sunset",
            _ => "littoral"
        },
        "peninsula" => "hero",
        "dune" => "dune_sunset",
        "dragon" => (videoId is "video-lagune-alizes" or "doc-3") ? "hero" : "littoral",
        "kitesurf" => "lagune",
        "flamingos" => "biodiversite",
        "patrimoine" => "patrimoine",
        "littoral" => "littoral",
        "lagune" => "lagune",
        "biodiversite" => "biodiversite",
        "dune_sunset" => "dune_sunset",
        _ => "hero"
    };

    public static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
    {
        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        if (d <= 0.5f)
        {
            path.AddRectangle(bounds);
            return path;
        }
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void DrawSoukCraftPhoto(System.Drawing.Graphics g, RectangleF area, string visualType, float radius = 10f)
    {
        if (area.Width < 4f || area.Height < 4f) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var prevClip = g.Clip;
        using var path = CreateRoundedRect(area, radius);
        g.SetClip(path, CombineMode.Intersect);

        if (!DrawPhotoCover(g, area, "souk_" + visualType, zoom: 1.04f, panXFrac: 0f, panYFrac: 0f, highQuality: true))
        {
            using var bgBr = new SolidBrush(SahrawiPalette.SandSoft);
            g.FillRectangle(bgBr, area);
            DrawSoukCraftIcon(g, new RectangleF(area.X + 8, area.Y + 6, area.Width - 16, area.Height - 12), visualType);
        }
        else
        {
            using var scrim = new LinearGradientBrush(
                new PointF(0, area.Bottom - area.Height * 0.35f),
                new PointF(0, area.Bottom),
                Color.FromArgb(0, 11, 28, 54),
                Color.FromArgb(75, 11, 28, 54));
            g.FillRectangle(scrim, area.X, area.Bottom - area.Height * 0.35f, area.Width, area.Height * 0.35f);
        }

        g.Clip = prevClip;
        using var borderPen = new Pen(SahrawiPalette.BorderSand, 1.2f);
        g.DrawPath(borderPen, path);
    }

    public static void DrawHassaniBrandEmblem(System.Drawing.Graphics g, RectangleF area)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float r = Math.Min(area.Width, area.Height) * 0.44f;

        var octPts = new PointF[8];
        for (int i = 0; i < 8; i++)
        {
            float a = i * MathF.PI / 4f + MathF.PI / 8f;
            octPts[i] = new PointF(cx + MathF.Cos(a) * r, cy + MathF.Sin(a) * r);
        }

        using var fillBr = new LinearGradientBrush(
            new PointF(cx, cy - r), new PointF(cx, cy + r),
            SahrawiPalette.IndigoMid, SahrawiPalette.IndigoDeep);
        using var goldPen = new Pen(SahrawiPalette.Gold, Math.Max(1.6f, r * 0.09f));
        g.FillPolygon(fillBr, octPts);
        g.DrawPolygon(goldPen, octPts);

        using var innerPen = new Pen(Color.FromArgb(140, 253, 230, 138), 1f);
        g.DrawEllipse(innerPen, cx - r * 0.65f, cy - r * 0.65f, r * 1.30f, r * 1.30f);

        using var wavePen = new Pen(Color.FromArgb(200, 56, 189, 248), Math.Max(1.4f, r * 0.08f))
            { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawBezier(wavePen, cx - r * 0.48f, cy + r * 0.28f, cx - r * 0.16f, cy + r * 0.14f, cx + r * 0.16f, cy + r * 0.42f, cx + r * 0.48f, cy + r * 0.24f);

        var starPts = new PointF[16];
        for (int i = 0; i < 16; i++)
        {
            float a = i * MathF.PI / 8f - MathF.PI / 2f;
            float rad = (i % 2 == 0) ? r * 0.46f : r * 0.20f;
            starPts[i] = new PointF(cx + MathF.Cos(a) * rad, cy - r * 0.06f + MathF.Sin(a) * rad);
        }
        using var starBr = new SolidBrush(SahrawiPalette.GoldSoft);
        g.FillPolygon(starBr, starPts);
    }

    public static void DrawSahrawiMotif(System.Drawing.Graphics g, Rectangle rect, bool darkTone)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color c1 = darkTone ? Color.FromArgb(245, 158, 11) : Color.FromArgb(180, 83, 9);
        Color c2 = darkTone ? Color.FromArgb(56, 189, 248) : Color.FromArgb(14, 116, 144);
        Color line = darkTone ? Color.FromArgb(65, 255, 255, 255) : Color.FromArgb(45, 19, 41, 75);

        using var linePen = new Pen(line, 1f);
        float cy = rect.Top + rect.Height / 2f;
        g.DrawLine(linePen, rect.Left, cy, rect.Right, cy);

        int idx = 0;
        for (float x = rect.Left + 14; x < rect.Right - 10; x += 28)
        {
            using var b = new SolidBrush(idx % 2 == 0 ? c1 : c2);
            PointF[] diamond =
            {
                new(x, cy - 4.5f),
                new(x + 5f, cy),
                new(x, cy + 4.5f),
                new(x - 5f, cy)
            };
            g.FillPolygon(b, diamond);
            idx++;
        }
    }

    public static void DrawSahrawiAvatar(System.Drawing.Graphics g, float cx, float cy, float radius, SahrawiAvatarConfig? cfg)
    {
        cfg ??= new SahrawiAvatarConfig();
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var (bg1, bg2) = cfg.BackgroundTone switch
        {
            "dune" => (Color.FromArgb(217, 119, 6), Color.FromArgb(253, 230, 138)),
            "nuit" => (Color.FromArgb(15, 23, 42), Color.FromArgb(30, 58, 138)),
            _ => (Color.FromArgb(14, 116, 144), Color.FromArgb(56, 189, 248))
        };

        var (clothPrimary, clothTrim) = cfg.FabricColor switch
        {
            "sable" => (Color.FromArgb(180, 83, 9), Color.FromArgb(254, 243, 199)),
            "turquoise" => (Color.FromArgb(14, 116, 144), Color.FromArgb(253, 230, 138)),
            "bordeaux" => (Color.FromArgb(136, 19, 55), Color.FromArgb(252, 211, 77)),
            _ => (Color.FromArgb(27, 59, 111), Color.FromArgb(245, 158, 11))
        };

        var (skinFill, skinShade) = cfg.SkinTone switch
        {
            "light" => (Color.FromArgb(243, 198, 165), Color.FromArgb(221, 167, 131)),
            "medium" => (Color.FromArgb(216, 155, 110), Color.FromArgb(186, 125, 82)),
            "deep" => (Color.FromArgb(123, 75, 42), Color.FromArgb(92, 53, 27)),
            _ => (Color.FromArgb(182, 119, 73), Color.FromArgb(150, 91, 50))
        };

        var prevClip = g.Clip;
        using var clipPath = new GraphicsPath();
        clipPath.AddEllipse(cx - radius, cy - radius, radius * 2f, radius * 2f);
        g.SetClip(clipPath, CombineMode.Intersect);

        using (var bgBrush = new LinearGradientBrush(
                   new PointF(cx, cy - radius),
                   new PointF(cx, cy + radius),
                   bg1,
                   bg2))
        {
            g.FillRectangle(bgBrush, cx - radius, cy - radius, radius * 2f, radius * 2f);
        }

        using (var sunBrush = new SolidBrush(Color.FromArgb(200, 254, 243, 199)))
        {
            g.FillEllipse(sunBrush, cx + radius * 0.28f, cy - radius * 0.62f, radius * 0.34f, radius * 0.34f);
        }

        using (var clothBrush = new SolidBrush(clothPrimary))
        using (var tunicPath = new GraphicsPath())
        {
            tunicPath.AddPolygon(new[]
            {
                new PointF(cx - radius * 0.80f, cy + radius),
                new PointF(cx - radius * 0.56f, cy + radius * 0.28f),
                new PointF(cx, cy + radius * 0.14f),
                new PointF(cx + radius * 0.56f, cy + radius * 0.28f),
                new PointF(cx + radius * 0.80f, cy + radius)
            });
            g.FillPath(clothBrush, tunicPath);

            if (cfg.OutfitStyle == "melhfa")
            {
                using var drapePen = new Pen(Color.FromArgb(120, clothTrim), Math.Max(1.5f, radius * 0.06f));
                g.DrawCurve(drapePen, new[]
                {
                    new PointF(cx - radius * 0.42f, cy - radius * 0.2f),
                    new PointF(cx - radius * 0.45f, cy + radius * 0.45f),
                    new PointF(cx + radius * 0.45f, cy + radius * 0.65f)
                });
            }
        }

        using (var trimPen = new Pen(clothTrim, Math.Max(1.5f, radius * 0.055f)))
        {
            g.DrawLines(trimPen, new[]
            {
                new PointF(cx - radius * 0.20f, cy + radius * 0.24f),
                new PointF(cx, cy + radius * 0.60f),
                new PointF(cx + radius * 0.20f, cy + radius * 0.24f)
            });
        }

        using (var shadeBrush = new SolidBrush(skinShade))
            g.FillRectangle(shadeBrush, cx - radius * 0.13f, cy + radius * 0.04f, radius * 0.26f, radius * 0.25f);

        using (var faceBrush = new SolidBrush(skinFill))
            g.FillEllipse(faceBrush, cx - radius * 0.29f, cy - radius * 0.48f, radius * 0.58f, radius * 0.68f);

        using (var eyeBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
        {
            float er = Math.Max(1.8f, radius * 0.055f);
            g.FillEllipse(eyeBrush, cx - radius * 0.12f - er, cy - radius * 0.17f, er * 2f, er * 2f);
            g.FillEllipse(eyeBrush, cx + radius * 0.12f - er, cy - radius * 0.17f, er * 2f, er * 2f);
        }

        using (var smilePen = new Pen(Color.FromArgb(69, 26, 3), Math.Max(1.4f, radius * 0.045f)))
        {
            smilePen.StartCap = LineCap.Round;
            smilePen.EndCap = LineCap.Round;
            g.DrawArc(smilePen, cx - radius * 0.10f, cy - radius * 0.14f, radius * 0.20f, radius * 0.14f, 20, 140);
        }

        if (cfg.Headwear == "cheche")
        {
            using var checheBrush = new SolidBrush(Color.FromArgb(250, 247, 242));
            g.FillPie(checheBrush, cx - radius * 0.35f, cy - radius * 0.60f, radius * 0.70f, radius * 0.58f, 180, 180);
            using var bandPen = new Pen(clothPrimary, Math.Max(2f, radius * 0.08f));
            g.DrawArc(bandPen, cx - radius * 0.33f, cy - radius * 0.48f, radius * 0.66f, radius * 0.26f, 195, 150);
        }
        else if (cfg.Headwear == "couronne")
        {
            using var hairBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
            g.FillPie(hairBrush, cx - radius * 0.30f, cy - radius * 0.54f, radius * 0.60f, radius * 0.46f, 180, 180);
            using var crownPen = new Pen(Color.FromArgb(245, 158, 11), Math.Max(2f, radius * 0.08f));
            g.DrawLine(crownPen, cx - radius * 0.28f, cy - radius * 0.31f, cx + radius * 0.28f, cy - radius * 0.31f);
        }
        else
        {
            using var hairBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
            g.FillPie(hairBrush, cx - radius * 0.30f, cy - radius * 0.54f, radius * 0.60f, radius * 0.46f, 180, 180);
        }

        DrawAvatarAccessoryBadge(g, cx + radius * 0.42f, cy + radius * 0.46f, radius * 0.24f, cfg.Accessory);

        g.Clip = prevClip;

        using var ringPen = new Pen(Color.FromArgb(245, 158, 11), Math.Max(2f, radius * 0.06f));
        g.DrawEllipse(ringPen, cx - radius, cy - radius, radius * 2f, radius * 2f);
    }

    private static void DrawAvatarAccessoryBadge(System.Drawing.Graphics g, float x, float y, float r, string accessory)
    {
        using var bg = new SolidBrush(Color.FromArgb(235, 250, 247, 242));
        using var border = new Pen(Color.FromArgb(180, 83, 9), 1.5f);
        g.FillEllipse(bg, x - r, y - r, r * 2f, r * 2f);
        g.DrawEllipse(border, x - r, y - r, r * 2f, r * 2f);

        using var pen = new Pen(SahrawiPalette.Indigo, 1.8f);
        switch (accessory)
        {
            case "tidinit":
                using (var tidBody = new SolidBrush(SahrawiPalette.Amber))
                    g.FillEllipse(tidBody, x - r * 0.35f, y - r * 0.1f, r * 0.65f, r * 0.65f);
                g.DrawLine(pen, x, y, x + r * 0.45f, y - r * 0.55f);
                break;
            case "kitesurf":
                using (var kiteBr = new SolidBrush(SahrawiPalette.Lagoon))
                {
                    g.FillPolygon(kiteBr, new[]
                    {
                        new PointF(x - r * 0.5f, y + r * 0.2f),
                        new PointF(x + r * 0.15f, y - r * 0.55f),
                        new PointF(x + r * 0.5f, y + r * 0.25f)
                    });
                }
                break;
            case "boussole":
                g.DrawEllipse(pen, x - r * 0.45f, y - r * 0.45f, r * 0.9f, r * 0.9f);
                using (var needleBr = new SolidBrush(SahrawiPalette.Terracotta))
                {
                    g.FillPolygon(needleBr, new[]
                    {
                        new PointF(x, y - r * 0.38f),
                        new PointF(x + r * 0.15f, y),
                        new PointF(x - r * 0.15f, y)
                    });
                }
                break;
            default:
                using (var teaBr = new SolidBrush(SahrawiPalette.Amber))
                    g.FillEllipse(teaBr, x - r * 0.36f, y - r * 0.22f, r * 0.72f, r * 0.62f);
                g.DrawLine(pen, x + r * 0.3f, y, x + r * 0.55f, y - r * 0.28f);
                break;
        }
    }

    public static void DrawSoukCraftIcon(System.Drawing.Graphics g, RectangleF area, string visualType)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float scale = Math.Min(area.Width / 120f, area.Height / 90f);

        var prev = g.Transform;
        g.TranslateTransform(cx - 60f * scale, cy - 45f * scale);
        g.ScaleTransform(scale, scale);

        switch (visualType)
        {
            case "theiere":
                using (var shadow = new SolidBrush(Color.FromArgb(65, 180, 83, 9)))
                    g.FillEllipse(shadow, 26, 70, 68, 12);
                using (var body = new SolidBrush(Color.FromArgb(217, 119, 6)))
                using (var darkPen = new Pen(Color.FromArgb(120, 53, 15), 2f))
                using (var lidBr = new SolidBrush(Color.FromArgb(251, 191, 36)))
                using (var knobBr = new SolidBrush(SahrawiPalette.Gold))
                using (var spout = new Pen(SahrawiPalette.Amber, 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.FillEllipse(body, 40, 34, 40, 36);
                    g.DrawEllipse(darkPen, 40, 34, 40, 36);
                    g.FillPolygon(lidBr, new[] { new PointF(49, 34), new PointF(71, 34), new PointF(64, 21), new PointF(56, 21) });
                    g.FillEllipse(knobBr, 56.5f, 14f, 7f, 7f);
                    g.DrawBezier(spout, 77, 44, 96, 24, 96, 42, 87, 50);
                    g.DrawBezier(spout, 43, 40, 26, 40, 26, 56, 42, 58);
                }
                break;

            case "plateau":
                using (var brass = new SolidBrush(SahrawiPalette.Gold))
                using (var rim = new Pen(Color.FromArgb(120, 53, 15), 2.5f))
                using (var inner = new SolidBrush(Color.FromArgb(254, 243, 199)))
                using (var starPen = new Pen(SahrawiPalette.Amber, 1.8f))
                using (var centerBr = new SolidBrush(SahrawiPalette.Indigo))
                {
                    g.FillEllipse(brass, 18, 18, 84, 60);
                    g.DrawEllipse(rim, 18, 18, 84, 60);
                    g.FillEllipse(inner, 27, 25, 66, 46);
                    g.DrawPolygon(starPen, new[]
                    {
                        new PointF(60, 30), new PointF(65, 43), new PointF(78, 48), new PointF(65, 53),
                        new PointF(60, 66), new PointF(55, 53), new PointF(42, 48), new PointF(55, 43)
                    });
                    g.FillEllipse(centerBr, 56, 44, 8, 8);
                }
                break;

            case "tidinit":
                g.TranslateTransform(60, 48);
                g.RotateTransform(-15f);
                using (var wood = new SolidBrush(Color.FromArgb(146, 64, 14)))
                using (var skin = new SolidBrush(Color.FromArgb(230, 201, 153)))
                using (var goldPen = new Pen(SahrawiPalette.GoldSoft, 2f))
                using (var holeBr = new SolidBrush(Color.FromArgb(69, 26, 3)))
                using (var neckBr = new SolidBrush(Color.FromArgb(120, 53, 15)))
                using (var str = new Pen(Color.FromArgb(255, 251, 235), 1.2f))
                {
                    g.FillEllipse(wood, -2, -26, 44, 52);
                    g.DrawEllipse(goldPen, -2, -26, 44, 52);
                    g.FillEllipse(skin, 3, -20, 34, 40);
                    g.FillEllipse(holeBr, 14, -5, 10, 10);
                    g.FillRectangle(neckBr, -42, -4, 44, 8);
                    g.DrawLine(str, -40, -2, 32, -2);
                    g.DrawLine(str, -40, 2, 32, 2);
                }
                break;

            case "zarbia":
                using (var bg = new SolidBrush(SahrawiPalette.Indigo))
                using (var border = new Pen(SahrawiPalette.Amber, 2f))
                using (var b1 = new SolidBrush(SahrawiPalette.Amber))
                using (var b2 = new SolidBrush(SahrawiPalette.SandBg))
                using (var b3 = new SolidBrush(SahrawiPalette.Lagoon))
                using (var b4 = new SolidBrush(SahrawiPalette.Gold))
                {
                    g.FillRectangle(bg, 22, 14, 76, 62);
                    g.DrawRectangle(border, 22, 14, 76, 62);
                    g.FillRectangle(b1, 28, 20, 64, 50);
                    g.FillPolygon(b2, new[] { new PointF(60, 24), new PointF(84, 45), new PointF(60, 66), new PointF(36, 45) });
                    g.FillPolygon(b3, new[] { new PointF(60, 31), new PointF(74, 45), new PointF(60, 59), new PointF(46, 45) });
                    g.FillEllipse(b4, 55, 40, 10, 10);
                }
                break;

            case "bracelet":
                using (var silver = new Pen(Color.FromArgb(203, 213, 225), 8f))
                using (var detail = new Pen(Color.FromArgb(71, 85, 105), 1.5f) { DashStyle = DashStyle.Dot })
                using (var amber = new SolidBrush(Color.FromArgb(217, 119, 6)))
                using (var gem = new SolidBrush(SahrawiPalette.Lagoon))
                {
                    g.DrawEllipse(silver, 28, 24, 64, 48);
                    g.DrawEllipse(detail, 28, 24, 64, 48);
                    g.FillEllipse(amber, 51, 18, 18, 12);
                    g.FillEllipse(gem, 39, 25, 6, 6);
                    g.FillEllipse(gem, 75, 25, 6, 6);
                }
                break;

            case "barque":
                using (var wave = new Pen(SahrawiPalette.Lagoon, 2.8f))
                using (var hull = new SolidBrush(SahrawiPalette.IndigoMid))
                using (var mast = new Pen(Color.FromArgb(120, 53, 15), 3f))
                using (var sail = new SolidBrush(Color.FromArgb(254, 243, 199)))
                {
                    g.DrawBezier(wave, 18, 68, 40, 62, 75, 74, 102, 68);
                    g.FillPolygon(hull, new[] { new PointF(24, 58), new PointF(96, 58), new PointF(82, 70), new PointF(38, 70) });
                    g.DrawLine(mast, 60, 58, 60, 16);
                    g.FillPolygon(sail, new[] { new PointF(60, 18), new PointF(90, 52), new PointF(60, 52) });
                }
                break;

            case "deraa":
                using (var cloth = new SolidBrush(SahrawiPalette.IndigoMid))
                using (var goldLine = new Pen(SahrawiPalette.Gold, 2.5f))
                using (var pocket = new SolidBrush(SahrawiPalette.GoldSoft))
                {
                    g.FillPolygon(cloth, new[]
                    {
                        new PointF(38, 18), new PointF(82, 18), new PointF(102, 42), new PointF(88, 50),
                        new PointF(82, 42), new PointF(82, 76), new PointF(38, 76), new PointF(38, 42),
                        new PointF(32, 50), new PointF(18, 42)
                    });
                    g.DrawLines(goldLine, new[] { new PointF(50, 18), new PointF(60, 42), new PointF(70, 18) });
                    g.FillRectangle(pocket, 57, 40, 6, 16);
                }
                break;

            default:
                using (var chest = new SolidBrush(Color.FromArgb(120, 53, 15)))
                using (var lid = new SolidBrush(Color.FromArgb(146, 64, 14)))
                using (var rim = new Pen(SahrawiPalette.Gold, 2f))
                using (var p1 = new SolidBrush(Color.FromArgb(255, 251, 235)))
                using (var p2 = new SolidBrush(Color.FromArgb(254, 243, 199)))
                using (var p3 = new SolidBrush(Color.FromArgb(224, 242, 254)))
                {
                    g.FillRectangle(chest, 28, 42, 64, 32);
                    g.FillPie(lid, 28, 28, 64, 28, 180, 180);
                    g.DrawRectangle(rim, 28, 42, 64, 32);
                    g.FillEllipse(p1, 42, 36, 12, 12);
                    g.FillEllipse(p2, 53, 32, 14, 14);
                    g.FillEllipse(p3, 66, 36, 12, 12);
                }
                break;
        }

        g.Transform = prev;
    }

    public static void RenderDocumentaryFrame(
        System.Drawing.Graphics g,
        RectangleF bounds,
        DakhlaDocumentaryVideo video,
        VideoScene scene,
        float sceneProgress,
        double globalTimeSec,
        IReadOnlyList<DocParticle> particles,
        bool showOverlayText = true)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var prevClip = g.Clip;
        g.SetClip(bounds);

        float zoom = scene.ZoomFrom + (scene.ZoomTo - scene.ZoomFrom) * Math.Clamp(sceneProgress, 0f, 1f);
        float panXFrac = scene.PanXFrom + (scene.PanXTo - scene.PanXFrom) * sceneProgress;
        float panYFrac = scene.PanYFrom + (scene.PanYTo - scene.PanYFrom) * sceneProgress;

        string photoKey = ResolvePhotoKey(scene.VisualKey, video.Id);
        if (!DrawPhotoCover(g, bounds, photoKey, zoom, panXFrac, panYFrac, highQuality: !showOverlayText && bounds.Width < 500f))
        {
            var prevTx = g.Transform;
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            g.TranslateTransform(cx + panXFrac * bounds.Width, cy + panYFrac * bounds.Height);
            g.ScaleTransform(zoom, zoom);
            g.TranslateTransform(-cx, -cy);
            DrawDocumentarySceneBackdrop(g, bounds, scene.VisualKey, globalTimeSec);
            g.Transform = prevTx;
        }
        else
        {
            using var vignette = new SolidBrush(Color.FromArgb(24, 11, 28, 54));
            g.FillRectangle(vignette, bounds);
        }

        foreach (var pt in particles)
        {
            float px = bounds.X + pt.X * bounds.Width + (float)Math.Sin(globalTimeSec * 1.4 + pt.Phase) * 8f;
            float py = bounds.Y + pt.Y * bounds.Height;
            int a = Math.Clamp((int)(pt.Alpha * 255), 12, 200);

            if (video.Atmosphere == VideoAtmosphere.TeaSteam)
            {
                using var b = new SolidBrush(Color.FromArgb(a / 3, 255, 248, 232));
                g.FillEllipse(b, px - pt.Size / 2f, py - pt.Size / 2f, pt.Size, pt.Size);
            }
            else if (video.Atmosphere == VideoAtmosphere.DuneWind)
            {
                using var b = new SolidBrush(Color.FromArgb(a / 2, 253, 230, 138));
                g.FillEllipse(b, px, py, pt.Size * 1.5f, pt.Size * 1.5f);
            }
            else if (video.Atmosphere == VideoAtmosphere.KitesWater)
            {
                using var b = new SolidBrush(Color.FromArgb(a / 2, 224, 242, 254));
                g.FillRectangle(b, px, py, pt.Size * 4f, 1.8f);
            }
            else
            {
                using var b = new SolidBrush(Color.FromArgb(a / 2, 255, 237, 213));
                g.FillEllipse(b, px, py, pt.Size * 1.8f, pt.Size * 1.8f);
            }
        }

        if (video.Atmosphere == VideoAtmosphere.DuneWind || video.Atmosphere == VideoAtmosphere.FlamingosMist)
        {
            Color birdColor = video.Atmosphere == VideoAtmosphere.FlamingosMist
                ? Color.FromArgb(190, 251, 207, 232)
                : Color.FromArgb(170, 19, 41, 75);
            using var birdPen = new Pen(birdColor, 2f);
            for (int i = 0; i < 5; i++)
            {
                float bx = bounds.X + (float)(((globalTimeSec * 0.045 + i * 0.17) % 1.2 - 0.1) * bounds.Width);
                float by = bounds.Y + bounds.Height * (0.20f + (i % 3) * 0.055f) + (float)Math.Sin(globalTimeSec * 2 + i) * 6f;
                float flap = (float)Math.Sin(globalTimeSec * 6.0 + i * 1.4) * 4f;
                g.DrawBezier(birdPen, bx - 9, by + flap, bx - 4, by - 4, bx - 1, by - 2, bx, by);
                g.DrawBezier(birdPen, bx, by, bx + 1, by - 2, bx + 4, by - 4, bx + 9, by + flap);
            }
        }

        if (showOverlayText && bounds.Height >= 180f)
        {
            using (var topScrim = new LinearGradientBrush(
                       new PointF(0, bounds.Y),
                       new PointF(0, bounds.Y + 60),
                       Color.FromArgb(195, 8, 22, 41),
                       Color.FromArgb(0, 8, 22, 41)))
            {
                g.FillRectangle(topScrim, bounds.X, bounds.Y, bounds.Width, 60);
            }

            float bottomH = 112f;
            using (var botScrim = new LinearGradientBrush(
                       new PointF(0, bounds.Bottom - bottomH),
                       new PointF(0, bounds.Bottom),
                       Color.FromArgb(0, 8, 22, 41),
                       Color.FromArgb(240, 8, 22, 41)))
            {
                g.FillRectangle(botScrim, bounds.X, bounds.Bottom - bottomH, bounds.Width, bottomH);
            }

            using var fCat = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var fTitle = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            using var fNarr = new Font("Segoe UI", 9f, FontStyle.Regular);
            using var fCue = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var cueBrush = new SolidBrush(SahrawiPalette.GoldSoft);
            using var narrBrush = new SolidBrush(Color.FromArgb(226, 232, 240));

            string locCat = DakhlaI18n.VideoCategory(video).ToUpperInvariant();
            string locTitle = DakhlaI18n.VideoTitle(video);
            g.DrawString($"{locCat}  ·  {locTitle}", fCat, Brushes.Gold, bounds.X + 16, bounds.Y + 12);
            g.DrawString(scene.CaptionTitle, fTitle, Brushes.White, bounds.X + 16, bounds.Bottom - 98);
            g.DrawString($"{scene.HassaniCue} — {scene.HassaniMeaning}", fCue, cueBrush, bounds.X + 16, bounds.Bottom - 70);
            g.DrawString(scene.Narration, fNarr, narrBrush,
                new RectangleF(bounds.X + 16, bounds.Bottom - 46, bounds.Width - 32, 40));
        }

        g.Clip = prevClip;
    }

    private static void DrawDocumentarySceneBackdrop(System.Drawing.Graphics g, RectangleF b, string visualKey, double t)
    {
        switch (visualKey)
        {
            case "khaima":
            case "atay":
                using (var sky = new LinearGradientBrush(new PointF(0, b.Y), new PointF(0, b.Bottom),
                           Color.FromArgb(19, 41, 75), Color.FromArgb(146, 64, 14)))
                    g.FillRectangle(sky, b);
                using (var tent = new SolidBrush(Color.FromArgb(40, 22, 12)))
                    g.FillPolygon(tent, new[]
                    {
                        new PointF(b.X + b.Width * 0.08f, b.Bottom),
                        new PointF(b.X + b.Width * 0.35f, b.Y + b.Height * 0.30f),
                        new PointF(b.X + b.Width * 0.72f, b.Y + b.Height * 0.36f),
                        new PointF(b.Right - b.Width * 0.06f, b.Bottom)
                    });
                using (var carpet = new SolidBrush(Color.FromArgb(180, 83, 9)))
                    g.FillRectangle(carpet, b.X, b.Y + b.Height * 0.72f, b.Width, b.Height * 0.28f);
                using (var tray = new SolidBrush(SahrawiPalette.Gold))
                    g.FillEllipse(tray, b.X + b.Width * 0.38f, b.Y + b.Height * 0.65f, 170, 56);
                DrawSoukCraftIcon(g, new RectangleF(b.X + b.Width * 0.44f, b.Y + b.Height * 0.48f, 90, 72), "theiere");
                using (var glassBr = new SolidBrush(Color.FromArgb(215, 254, 240, 138)))
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float gx = b.X + b.Width * (0.41f + k * 0.045f);
                        float gy = b.Y + b.Height * 0.67f;
                        g.FillRectangle(glassBr, gx, gy, 12, 18);
                    }
                }
                if (visualKey == "khaima")
                {
                    DrawSoukCraftIcon(g, new RectangleF(b.X + b.Width * 0.62f, b.Y + b.Height * 0.44f, 120, 90), "tidinit");
                }
                break;

            case "kitesurf":
                using (var sky = new LinearGradientBrush(new PointF(0, b.Y), new PointF(0, b.Y + b.Height * 0.52f),
                           Color.FromArgb(2, 132, 199), Color.FromArgb(186, 230, 253)))
                    g.FillRectangle(sky, b.X, b.Y, b.Width, b.Height * 0.52f);
                using (var water = new LinearGradientBrush(new PointF(0, b.Y + b.Height * 0.50f), new PointF(0, b.Bottom),
                           Color.FromArgb(6, 182, 212), Color.FromArgb(14, 116, 144)))
                    g.FillRectangle(water, b.X, b.Y + b.Height * 0.50f, b.Width, b.Height * 0.50f);
                using (var linePen = new Pen(Color.FromArgb(160, 255, 255, 255), 1f))
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float kx = b.X + b.Width * (0.24f + k * 0.25f) + (float)Math.Sin(t * 0.9 + k * 2) * 24f;
                        float ky = b.Y + b.Height * (0.22f + (k % 2) * 0.08f) + (float)Math.Cos(t * 1.1 + k) * 10f;
                        Color kiteCol = k == 0 ? SahrawiPalette.Amber : k == 1 ? Color.FromArgb(225, 29, 72) : SahrawiPalette.Indigo;
                        using var kiteBr = new SolidBrush(kiteCol);
                        g.FillPie(kiteBr, kx - 28, ky - 14, 56, 30, 180, 180);
                        g.DrawLine(linePen, kx, ky, kx - 12, b.Y + b.Height * 0.57f);
                    }
                }
                break;

            case "flamingos":
                using (var dawn = new LinearGradientBrush(new PointF(0, b.Y), new PointF(0, b.Y + b.Height * 0.58f),
                           Color.FromArgb(49, 46, 129), Color.FromArgb(251, 146, 60)))
                    g.FillRectangle(dawn, b.X, b.Y, b.Width, b.Height * 0.58f);
                using (var sun = new SolidBrush(Color.FromArgb(220, 254, 243, 199)))
                    g.FillEllipse(sun, b.X + b.Width * 0.72f, b.Y + b.Height * 0.25f, 74, 74);
                using (var calm = new LinearGradientBrush(new PointF(0, b.Y + b.Height * 0.55f), new PointF(0, b.Bottom),
                           Color.FromArgb(14, 116, 144), Color.FromArgb(19, 41, 75)))
                    g.FillRectangle(calm, b.X, b.Y + b.Height * 0.55f, b.Width, b.Height * 0.45f);
                using (var legPen = new Pen(Color.FromArgb(251, 113, 133), 2.5f))
                using (var bodyBr = new SolidBrush(Color.FromArgb(253, 164, 175)))
                using (var headBr = new SolidBrush(Color.FromArgb(251, 113, 133)))
                {
                    for (int f = 0; f < 4; f++)
                    {
                        float fx = b.X + b.Width * (0.22f + f * 0.16f);
                        float fy = b.Y + b.Height * (0.64f + (f % 2) * 0.04f);
                        g.DrawLine(legPen, fx, fy, fx, fy + 28);
                        g.FillEllipse(bodyBr, fx - 14, fy - 8, 26, 14);
                        g.FillEllipse(headBr, fx + 12, fy - 22, 9, 9);
                    }
                }
                break;

            default:
                using (var sky = new LinearGradientBrush(new PointF(0, b.Y), new PointF(0, b.Y + b.Height * 0.54f),
                           Color.FromArgb(19, 41, 75), Color.FromArgb(217, 119, 6)))
                    g.FillRectangle(sky, b.X, b.Y, b.Width, b.Height * 0.54f);
                using (var sun = new SolidBrush(Color.FromArgb(220, 254, 243, 199)))
                    g.FillEllipse(sun, b.X + b.Width * 0.70f, b.Y + b.Height * 0.18f, 80, 80);
                using (var lag = new LinearGradientBrush(new PointF(0, b.Y + b.Height * 0.50f), new PointF(0, b.Bottom),
                           Color.FromArgb(14, 116, 144), Color.FromArgb(22, 78, 99)))
                    g.FillRectangle(lag, b.X, b.Y + b.Height * 0.50f, b.Width, b.Height * 0.50f);
                using (var dunePath = new GraphicsPath())
                using (var duneBr = new SolidBrush(SahrawiPalette.GoldSoft))
                {
                    dunePath.AddPolygon(new[]
                    {
                        new PointF(b.X, b.Y + b.Height * 0.56f),
                        new PointF(b.X + b.Width * 0.28f, b.Y + b.Height * 0.36f),
                        new PointF(b.X + b.Width * 0.62f, b.Y + b.Height * 0.54f),
                        new PointF(b.Right, b.Y + b.Height * 0.50f),
                        new PointF(b.Right, b.Y + b.Height * 0.64f),
                        new PointF(b.X, b.Y + b.Height * 0.64f)
                    });
                    g.FillPath(duneBr, dunePath);
                }
                break;
        }
    }

    public static Bitmap RenderPostcardBitmap(
        VisitorProfile? profile,
        ComputedStats stats,
        List<string> purchasedSoukIds,
        string sceneId,
        string greetingFr,
        string greetingAr,
        string customNote)
    {
        const int W = 1120;
        const int H = 690;
        var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb);
        using var g = System.Drawing.Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        g.Clear(SahrawiPalette.SandBg);
        using (var pIndigo = new Pen(SahrawiPalette.Indigo, 10f))
            g.DrawRectangle(pIndigo, 16, 16, W - 32, H - 32);
        using (var pAmber = new Pen(SahrawiPalette.Amber, 2f))
            g.DrawRectangle(pAmber, 28, 28, W - 56, H - 56);

        for (int x = 60; x <= W - 60; x += 44)
        {
            using var br = new SolidBrush(x % 88 == 0 ? SahrawiPalette.Lagoon : SahrawiPalette.Amber);
            g.FillPolygon(br, new PointF[] { new(x, 20), new(x + 7, 28), new(x, 36), new(x - 7, 28) });
            g.FillPolygon(br, new PointF[] { new(x, H - 36), new(x + 7, H - 28), new(x, H - 20), new(x - 7, H - 28) });
        }

        var artRect = new RectangleF(52, 54, 585, 412);
        var (sky1, sky2, wat1, wat2, duneCol) = sceneId switch
        {
            "lagune-azur" => (Color.FromArgb(2, 132, 199), Color.FromArgb(186, 230, 253), Color.FromArgb(6, 182, 212), Color.FromArgb(14, 116, 144), Color.FromArgb(254, 243, 199)),
            "nuit-khaima" => (Color.FromArgb(11, 23, 48), Color.FromArgb(30, 58, 138), Color.FromArgb(15, 23, 42), Color.FromArgb(19, 41, 75), Color.FromArgb(217, 119, 6)),
            _ => (SahrawiPalette.Indigo, Color.FromArgb(217, 119, 6), SahrawiPalette.Lagoon, Color.FromArgb(22, 78, 99), SahrawiPalette.GoldSoft)
        };

        var prevClip = g.Clip;
        using var artPath = CreateRoundedRect(artRect, 14f);
        g.SetClip(artPath);

        string postPhotoKey = sceneId switch
        {
            "lagune-azur" => "hero",
            "nuit-khaima" => "khaima_music",
            _ => "dune_sunset"
        };
        if (!DrawPhotoCover(g, artRect, postPhotoKey, zoom: 1.03f, highQuality: true))
        {
            using (var skyBrush = new LinearGradientBrush(new PointF(0, artRect.Y), new PointF(0, artRect.Y + 240), sky1, sky2))
                g.FillRectangle(skyBrush, artRect.X, artRect.Y, artRect.Width, 245);
            using (var watBrush = new LinearGradientBrush(new PointF(0, artRect.Y + 225), new PointF(0, artRect.Bottom), wat1, wat2))
                g.FillRectangle(watBrush, artRect.X, artRect.Y + 225, artRect.Width, artRect.Height - 225);
            using (var sunBrush = new SolidBrush(Color.FromArgb(230, 254, 243, 199)))
                g.FillEllipse(sunBrush, artRect.X + 435, artRect.Y + 75, 76, 76);
            using (var dunePath = new GraphicsPath())
            using (var duneBr = new SolidBrush(duneCol))
            {
                dunePath.AddPolygon(new[]
                {
                    new PointF(artRect.X, artRect.Y + 245),
                    new PointF(artRect.X + 165, artRect.Y + 170),
                    new PointF(artRect.X + 350, artRect.Y + 240),
                    new PointF(artRect.Right, artRect.Y + 235),
                    new PointF(artRect.Right, artRect.Y + 275),
                    new PointF(artRect.X, artRect.Y + 275)
                });
                g.FillPath(duneBr, dunePath);
            }
        }

        using (var scrim = new LinearGradientBrush(new PointF(0, artRect.Bottom - 105), new PointF(0, artRect.Bottom),
                   Color.FromArgb(0, 19, 41, 75), Color.FromArgb(240, 11, 28, 54)))
            g.FillRectangle(scrim, artRect.X, artRect.Bottom - 105, artRect.Width, 105);

        using var fSubArt = new Font("Segoe UI", 10f, FontStyle.Bold);
        using var fTitArt = new Font("Georgia", 22f, FontStyle.Bold);
        using var goldTitleBr = new SolidBrush(Color.FromArgb(252, 211, 77));
        g.DrawString("ROYAUME DU MAROC · SAHARA ATLANTIQUE", fSubArt, goldTitleBr, artRect.X + 22, artRect.Bottom - 66);
        g.DrawString("Salutation de Dakhla", fTitArt, Brushes.White, artRect.X + 22, artRect.Bottom - 44);
        g.Clip = prevClip;

        var noteBox = new RectangleF(52, 486, 585, 152);
        using var notePath = CreateRoundedRect(noteBox, 12f);
        g.FillPath(Brushes.White, notePath);
        using (var pBox = new Pen(SahrawiPalette.BorderSand, 2f))
            g.DrawPath(pBox, notePath);

        using var fGreet = new Font("Georgia", 15f, FontStyle.Bold);
        using var fAr = new Font("Segoe UI", 13f, FontStyle.Bold);
        using var fNote = new Font("Georgia", 11.5f, FontStyle.Italic);
        using var fGps = new Font("Consolas", 9.5f, FontStyle.Bold);
        using var amberBr = new SolidBrush(SahrawiPalette.Amber);
        using var indigoBr = new SolidBrush(SahrawiPalette.Indigo);
        using var slateBr = new SolidBrush(SahrawiPalette.SlateText);
        using var lagoonBr = new SolidBrush(SahrawiPalette.Lagoon);

        g.DrawString(greetingFr, fGreet, amberBr, 72, 504);
        g.DrawString(greetingAr, fAr, indigoBr, 72, 534);
        string trimmedNote = string.IsNullOrWhiteSpace(customNote) ? "Souvenir virtuel de la lagune de Dakhla." : customNote.Trim();
        if (trimmedNote.Length > 66) trimmedNote = trimmedNote[..66];
        g.DrawString($"« {trimmedNote} »", fNote, slateBr, 72, 568);
        g.DrawString("23°43′N 15°56′W · PRESQU’ÎLE DU RIO DE ORO", fGps, lagoonBr, 72, 606);

        using (var dash = new Pen(Color.FromArgb(214, 206, 190), 2f) { DashStyle = DashStyle.Dash })
            g.DrawLine(dash, 656, 54, 656, H - 54);

        float rightX = 678f;
        using (var stampPen = new Pen(SahrawiPalette.Amber, 2.2f))
        {
            g.DrawEllipse(stampPen, 954, 66, 98, 98);
            g.DrawEllipse(stampPen, 964, 76, 78, 78);
        }
        using (var fStamp = new Font("Consolas", 9.5f, FontStyle.Bold))
        {
            var sfCenter = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("DAKHLA", fStamp, amberBr, 1003, 92, sfCenter);
            g.DrawString("POSTE", fStamp, amberBr, 1003, 108, sfCenter);
            g.DrawString("2026", fStamp, amberBr, 1003, 124, sfCenter);
        }

        DrawSahrawiAvatar(g, rightX + 68, 126, 62, profile?.Avatar);

        using var fName = new Font("Georgia", 18f, FontStyle.Bold);
        using var fCity = new Font("Segoe UI", 10.5f, FontStyle.Regular);
        using var fRowLbl = new Font("Consolas", 8.5f, FontStyle.Bold);
        using var fRowVal = new Font("Segoe UI", 12f, FontStyle.Bold);

        g.DrawString(profile?.Pseudonyme ?? DakhlaI18n.T("prof.default_name"), fName, indigoBr, rightX, 208);
        string cityTxt = string.IsNullOrWhiteSpace(profile?.OriginCity) ? "Passeport virtuel DakhlaQuest" : DakhlaI18n.T("prof.origin_prefix", profile.OriginCity);
        g.DrawString(cityTxt, fCity, slateBr, rightX, 240);

        string themeTxt = profile?.PreferredThemes.Count > 0
            ? string.Join(" · ", profile.PreferredThemes.Select(t => DakhlaI18n.ThemeLabel(t)))
            : "Lagune · Patrimoine Sahraoui";
        g.DrawString(themeTxt, fRowLbl, lagoonBr, rightX, 266);

        var rows = new (string Lbl, string Val)[]
        {
            ("QUÊTES VALIDÉES", $"{stats.CompletedCount} / {stats.TotalStages} espaces de Dakhla"),
            ("BADGES OBTENUS", $"{stats.UnlockedBadgeCodes.Count} / {stats.TotalBadgesCount} distinctions"),
            ("EXPÉRIENCE ACQUISE", $"{stats.TotalXp} XP"),
            ("SOUVENIRS DU SOUK", purchasedSoukIds.Count > 0
                ? $"{purchasedSoukIds.Count} / {DakhlaContentCatalog.SoukItems.Count} créations artisanales"
                : "À découvrir au Souk virtuel")
        };

        using var lineSep = new Pen(SahrawiPalette.BorderSand, 1.5f);
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 315 + i * 74;
            g.DrawString(rows[i].Lbl, fRowLbl, slateBr, rightX, y);
            g.DrawString(rows[i].Val, fRowVal, indigoBr, rightX, y + 19);
            g.DrawLine(lineSep, rightX, y + 48, W - 52, y + 48);
        }

        g.DrawString("DakhlaQuest (.NET 10) · Accueil virtuel & patrimoine hassani", fRowLbl, slateBr, rightX, 628);

        return bmp;
    }

    public static void DrawBadgeMedallion(System.Drawing.Graphics g, RectangleF area, BadgeDefinition badge, bool unlocked, float animPhase)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float size = Math.Min(area.Width, area.Height) - 6f;
        if (size < 24f) return;
        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float r = size / 2f;

        Color cLight, cDark, rimCol, ribbonCol;
        if (!unlocked)
        {
            cLight = Color.FromArgb(236, 232, 224);
            cDark = Color.FromArgb(209, 203, 192);
            rimCol = Color.FromArgb(168, 162, 152);
            ribbonCol = Color.FromArgb(180, 174, 164);
        }
        else if (badge.Tier == "Or")
        {
            cLight = Color.FromArgb(254, 240, 138);
            cDark = Color.FromArgb(217, 119, 6);
            rimCol = Color.FromArgb(180, 83, 9);
            ribbonCol = SahrawiPalette.Indigo;
        }
        else if (badge.Tier == "Argent")
        {
            cLight = Color.FromArgb(241, 245, 249);
            cDark = Color.FromArgb(148, 163, 184);
            rimCol = SahrawiPalette.Lagoon;
            ribbonCol = SahrawiPalette.Lagoon;
        }
        else
        {
            cLight = Color.FromArgb(167, 243, 208);
            cDark = Color.FromArgb(5, 150, 105);
            rimCol = SahrawiPalette.Emerald;
            ribbonCol = SahrawiPalette.Amber;
        }

        using (var ribBr = new SolidBrush(ribbonCol))
        {
            g.FillPolygon(ribBr, new[]
            {
                new PointF(cx - r * 0.42f, cy + r * 0.45f),
                new PointF(cx - r * 0.14f, cy + r * 0.45f),
                new PointF(cx - r * 0.20f, cy + r * 1.02f),
                new PointF(cx - r * 0.34f, cy + r * 0.88f),
                new PointF(cx - r * 0.48f, cy + r * 1.02f)
            });
            g.FillPolygon(ribBr, new[]
            {
                new PointF(cx + r * 0.14f, cy + r * 0.45f),
                new PointF(cx + r * 0.42f, cy + r * 0.45f),
                new PointF(cx + r * 0.48f, cy + r * 1.02f),
                new PointF(cx + r * 0.34f, cy + r * 0.88f),
                new PointF(cx + r * 0.20f, cy + r * 1.02f)
            });
        }

        if (unlocked)
        {
            float pulse = 0.5f + 0.5f * MathF.Sin(animPhase * 2.5f);
            int alpha = 35 + (int)(pulse * 55);
            using var glow = new SolidBrush(Color.FromArgb(alpha, badge.Tier == "Or" ? SahrawiPalette.Gold : SahrawiPalette.Lagoon));
            g.FillEllipse(glow, cx - r * 1.08f, cy - r * 1.08f, r * 2.16f, r * 2.16f);
        }

        var starPts = new PointF[24];
        for (int i = 0; i < 24; i++)
        {
            float ang = i * MathF.PI / 12f - MathF.PI / 2f;
            float rad = (i % 2 == 0) ? r * 0.96f : r * 0.84f;
            starPts[i] = new PointF(cx + MathF.Cos(ang) * rad, cy + MathF.Sin(ang) * rad);
        }
        using (var rimBr = new SolidBrush(rimCol))
            g.FillPolygon(rimBr, starPts);

        float ir = r * 0.74f;
        using (var disc = new LinearGradientBrush(
                   new PointF(cx - ir, cy - ir), new PointF(cx + ir, cy + ir), cLight, cDark))
        {
            g.FillEllipse(disc, cx - ir, cy - ir, ir * 2f, ir * 2f);
        }
        using (var innerRing = new Pen(unlocked ? Color.FromArgb(200, 255, 255, 255) : Color.FromArgb(140, 255, 255, 255), 1.8f))
            g.DrawEllipse(innerRing, cx - ir * 0.84f, cy - ir * 0.84f, ir * 1.68f, ir * 1.68f);

        if (unlocked)
        {
            float sweep = ((animPhase * 0.45f) % 2.4f) - 1.2f;
            using var sheenPen = new Pen(Color.FromArgb(95, 255, 255, 255), r * 0.22f);
            float sx = cx + sweep * ir * 0.7f;
            g.DrawLine(sheenPen, sx - ir * 0.35f, cy - ir * 0.55f, sx + ir * 0.35f, cy + ir * 0.55f);
        }

        Color ink = unlocked ? SahrawiPalette.IndigoDeep : Color.FromArgb(120, 113, 108);
        Color accent = unlocked ? Color.White : Color.FromArgb(235, 232, 226);
        using var inkBr = new SolidBrush(ink);
        using var accBr = new SolidBrush(accent);
        using var inkPen = new Pen(ink, Math.Max(1.8f, r * 0.075f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };

        switch (badge.Code)
        {
            case "DKL-PRF-00":
                g.DrawArc(inkPen, cx - r * 0.30f, cy - r * 0.36f, r * 0.60f, r * 0.72f, 180, 180);
                g.DrawLine(inkPen, cx - r * 0.30f, cy, cx - r * 0.30f, cy + r * 0.34f);
                g.DrawLine(inkPen, cx + r * 0.30f, cy, cx + r * 0.30f, cy + r * 0.34f);
                g.FillEllipse(accBr, cx - r * 0.14f, cy - r * 0.12f, r * 0.28f, r * 0.28f);
                break;
            case "DKL-LAG-01":
                g.FillPolygon(inkBr, new[] { new PointF(cx - r * 0.10f, cy - r * 0.42f), new PointF(cx + r * 0.34f, cy + r * 0.12f), new PointF(cx - r * 0.22f, cy + r * 0.12f) });
                g.DrawBezier(inkPen, cx - r * 0.38f, cy + r * 0.28f, cx - r * 0.12f, cy + r * 0.16f, cx + r * 0.12f, cy + r * 0.40f, cx + r * 0.38f, cy + r * 0.26f);
                break;
            case "DKL-BIO-02":
                g.DrawBezier(inkPen, cx - r * 0.06f, cy + r * 0.05f, cx + r * 0.22f, cy - r * 0.10f, cx + r * 0.26f, cy - r * 0.40f, cx + r * 0.08f, cy - r * 0.36f);
                g.FillEllipse(inkBr, cx - r * 0.32f, cy - r * 0.04f, r * 0.36f, r * 0.22f);
                g.DrawLine(inkPen, cx - r * 0.12f, cy + r * 0.15f, cx - r * 0.12f, cy + r * 0.42f);
                break;
            case "DKL-PAT-03":
                g.FillRectangle(inkBr, cx - r * 0.34f, cy + r * 0.02f, r * 0.16f, r * 0.28f);
                g.FillRectangle(accBr, cx - r * 0.08f, cy - r * 0.08f, r * 0.16f, r * 0.38f);
                g.FillRectangle(inkBr, cx + r * 0.18f, cy + r * 0.02f, r * 0.16f, r * 0.28f);
                g.DrawArc(inkPen, cx - r * 0.25f, cy - r * 0.36f, r * 0.50f, r * 0.24f, 190, 160);
                break;
            case "DKL-LIT-04":
                g.FillEllipse(accBr, cx + r * 0.08f, cy - r * 0.34f, r * 0.24f, r * 0.24f);
                g.FillPolygon(inkBr, new[] { new PointF(cx - r * 0.42f, cy + r * 0.28f), new PointF(cx - r * 0.08f, cy - r * 0.14f), new PointF(cx + r * 0.42f, cy + r * 0.28f) });
                break;
            case "DKL-PRE-05":
                g.DrawEllipse(inkPen, cx - r * 0.32f, cy - r * 0.32f, r * 0.64f, r * 0.64f);
                g.FillPolygon(inkBr, new[] { new PointF(cx, cy - r * 0.42f), new PointF(cx + r * 0.12f, cy), new PointF(cx, cy + r * 0.42f), new PointF(cx - r * 0.12f, cy) });
                break;
            case "DKL-ACC-06":
                g.DrawArc(inkPen, cx - r * 0.36f, cy - r * 0.32f, r * 0.72f, r * 0.68f, 35, 110);
                g.DrawLines(inkPen, new[] { new PointF(cx - r * 0.20f, cy - r * 0.02f), new PointF(cx - r * 0.04f, cy + r * 0.16f), new PointF(cx + r * 0.26f, cy - r * 0.20f) });
                break;
            case "DKL-P01-MASTER":
                g.FillPolygon(inkBr, new[]
                {
                    new PointF(cx - r * 0.34f, cy + r * 0.24f),
                    new PointF(cx - r * 0.38f, cy - r * 0.16f),
                    new PointF(cx - r * 0.14f, cy + r * 0.04f),
                    new PointF(cx, cy - r * 0.30f),
                    new PointF(cx + r * 0.14f, cy + r * 0.04f),
                    new PointF(cx + r * 0.38f, cy - r * 0.16f),
                    new PointF(cx + r * 0.34f, cy + r * 0.24f)
                });
                break;
            case "DKL-EXP-09":
                g.DrawEllipse(inkPen, cx - r * 0.28f, cy - r * 0.28f, r * 0.56f, r * 0.56f);
                g.DrawLine(inkPen, cx - r * 0.40f, cy, cx + r * 0.40f, cy);
                g.DrawLine(inkPen, cx, cy - r * 0.40f, cx, cy + r * 0.40f);
                g.FillEllipse(accBr, cx - r * 0.10f, cy - r * 0.10f, r * 0.20f, r * 0.20f);
                break;
            case "DKL-MUS-10":
                g.FillEllipse(inkBr, cx - r * 0.32f, cy - r * 0.04f, r * 0.32f, r * 0.36f);
                g.DrawLine(inkPen, cx - r * 0.06f, cy + r * 0.04f, cx + r * 0.28f, cy - r * 0.30f);
                g.FillEllipse(accBr, cx + r * 0.12f, cy + r * 0.10f, r * 0.18f, r * 0.14f);
                break;
            case "DKL-CHR-11":
                g.FillPolygon(inkBr, new[]
                {
                    new PointF(cx + r * 0.08f, cy - r * 0.38f),
                    new PointF(cx - r * 0.26f, cy + r * 0.04f),
                    new PointF(cx - r * 0.02f, cy + r * 0.04f),
                    new PointF(cx - r * 0.12f, cy + r * 0.38f),
                    new PointF(cx + r * 0.28f, cy - r * 0.04f),
                    new PointF(cx + r * 0.02f, cy - r * 0.04f)
                });
                break;
            default:
                g.FillPolygon(inkBr, new[]
                {
                    new PointF(cx - r * 0.24f, cy - r * 0.24f),
                    new PointF(cx + r * 0.24f, cy - r * 0.24f),
                    new PointF(cx + r * 0.38f, cy - r * 0.04f),
                    new PointF(cx, cy + r * 0.36f),
                    new PointF(cx - r * 0.38f, cy - r * 0.04f)
                });
                using (var gemPen = new Pen(accent, 1.5f))
                    g.DrawLine(gemPen, cx - r * 0.36f, cy - r * 0.04f, cx + r * 0.36f, cy - r * 0.04f);
                break;
        }
    }

    public static void DrawTraditionIcon(System.Drawing.Graphics g, RectangleF area, string kind, float animPhase)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var bg = new SolidBrush(Color.FromArgb(45, 255, 255, 255));
        using var path = CreateRoundedRect(area, 10f);
        g.FillPath(bg, path);

        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float bob = MathF.Sin(animPhase * 2f) * 2f;

        if (kind == "deraa")
        {
            DrawSoukCraftIcon(g, new RectangleF(area.X + 4, area.Y + 4 + bob * 0.4f, area.Width - 8, area.Height - 8), "deraa");
        }
        else if (kind == "tea3")
        {
            DrawSoukCraftIcon(g, new RectangleF(area.X + 2, area.Y + 4, area.Width - 4, area.Height - 8), "theiere");
            using var steamPen = new Pen(Color.FromArgb(140, 254, 243, 199), 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            for (int k = 0; k < 2; k++)
            {
                float sx = cx + (k == 0 ? 12 : 18);
                float sy = cy - 10 + bob;
                g.DrawBezier(steamPen, sx, sy, sx - 4, sy - 6, sx + 4, sy - 11, sx, sy - 16);
            }
        }
        else
        {
            DrawSoukCraftIcon(g, new RectangleF(area.X + 4, area.Y + 4, area.Width - 8, area.Height - 8), "zarbia");
        }
    }

    public static void DrawPlannerSlotIcon(System.Drawing.Graphics g, RectangleF area, int momentIdx)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float r = Math.Min(area.Width, area.Height) * 0.42f;

        Color bgCol = momentIdx switch
        {
            0 => Color.FromArgb(254, 243, 199),
            1 => Color.FromArgb(224, 242, 254),
            2 => Color.FromArgb(255, 237, 213),
            _ => Color.FromArgb(224, 231, 255)
        };
        using (var bg = new SolidBrush(bgCol))
            g.FillEllipse(bg, cx - r, cy - r, r * 2f, r * 2f);

        using var pen = new Pen(SahrawiPalette.Indigo, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        switch (momentIdx)
        {
            case 0:
                using (var sun = new SolidBrush(SahrawiPalette.Gold))
                    g.FillEllipse(sun, cx - r * 0.42f, cy - r * 0.42f, r * 0.84f, r * 0.84f);
                g.DrawLine(pen, cx - r * 0.65f, cy + r * 0.35f, cx + r * 0.65f, cy + r * 0.35f);
                break;
            case 1:
                using (var lag = new Pen(SahrawiPalette.Lagoon, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawBezier(lag, cx - r * 0.55f, cy - r * 0.1f, cx - r * 0.2f, cy - r * 0.35f, cx + r * 0.2f, cy + r * 0.15f, cx + r * 0.55f, cy - r * 0.1f);
                    g.DrawBezier(lag, cx - r * 0.55f, cy + r * 0.25f, cx - r * 0.2f, cy, cx + r * 0.2f, cy + r * 0.45f, cx + r * 0.55f, cy + r * 0.25f);
                }
                break;
            case 2:
                using (var dune = new SolidBrush(SahrawiPalette.Amber))
                    g.FillPolygon(dune, new[] { new PointF(cx - r * 0.65f, cy + r * 0.4f), new PointF(cx - r * 0.1f, cy - r * 0.3f), new PointF(cx + r * 0.65f, cy + r * 0.4f) });
                break;
            default:
                using (var moon = new SolidBrush(SahrawiPalette.Indigo))
                    g.FillEllipse(moon, cx - r * 0.38f, cy - r * 0.38f, r * 0.72f, r * 0.72f);
                using (var cut = new SolidBrush(bgCol))
                    g.FillEllipse(cut, cx - r * 0.14f, cy - r * 0.44f, r * 0.64f, r * 0.64f);
                using (var star = new SolidBrush(SahrawiPalette.Gold))
                    g.FillEllipse(star, cx + r * 0.20f, cy - r * 0.28f, r * 0.22f, r * 0.22f);
                break;
        }
    }

    public static void DrawPassportCrest(System.Drawing.Graphics g, RectangleF area, bool masterUnlocked, float animPhase)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float r = Math.Min(area.Width, area.Height) * 0.44f;

        float pulse = masterUnlocked ? (0.5f + 0.5f * MathF.Sin(animPhase * 2.4f)) : 0f;
        if (masterUnlocked)
        {
            using var aura = new SolidBrush(Color.FromArgb(45 + (int)(pulse * 50), 245, 158, 11));
            g.FillEllipse(aura, cx - r * 1.15f, cy - r * 1.15f, r * 2.3f, r * 2.3f);
        }

        using var outerPen = new Pen(masterUnlocked ? SahrawiPalette.Gold : SahrawiPalette.Lagoon, 2.5f);
        using var innerPen = new Pen(SahrawiPalette.GoldSoft, 1.2f) { DashStyle = DashStyle.Dot };
        using var fill = new SolidBrush(SahrawiPalette.IndigoMid);
        g.FillEllipse(fill, cx - r, cy - r, r * 2f, r * 2f);
        g.DrawEllipse(outerPen, cx - r, cy - r, r * 2f, r * 2f);
        g.DrawEllipse(innerPen, cx - r * 0.78f, cy - r * 0.78f, r * 1.56f, r * 1.56f);

        var pts = new PointF[10];
        for (int i = 0; i < 10; i++)
        {
            float ang = i * MathF.PI / 5f - MathF.PI / 2f;
            float rad = (i % 2 == 0) ? r * 0.52f : r * 0.22f;
            pts[i] = new PointF(cx + MathF.Cos(ang) * rad, cy + MathF.Sin(ang) * rad);
        }
        using var starBr = new SolidBrush(masterUnlocked ? SahrawiPalette.Gold : Color.FromArgb(148, 163, 184));
        g.FillPolygon(starBr, pts);
    }

    public static void DrawGameCardBanner(System.Drawing.Graphics g, RectangleF b, string gameTab, float animPhase)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var prev = g.Clip;
        using var clip = CreateRoundedRect(b, 8f);
        g.SetClip(clip);

        string gPhoto = gameTab switch
        {
            "explorer" => "lagune",
            "chrono" => "dune_sunset",
            _ => "khaima_music"
        };
        float kb = 1.03f + 0.04f * MathF.Sin(animPhase * 0.4f);
        bool drewPhoto = DrawPhotoCover(g, b, gPhoto, zoom: kb, panXFrac: MathF.Cos(animPhase * 0.35f) * 0.015f);

        if (gameTab == "explorer")
        {
            if (!drewPhoto)
            {
                using var sky = new LinearGradientBrush(new PointF(0, b.Y), new PointF(0, b.Bottom),
                    Color.FromArgb(14, 77, 122), Color.FromArgb(14, 116, 144));
                g.FillRectangle(sky, b);
            }
            else
            {
                using var tint = new SolidBrush(Color.FromArgb(90, 11, 28, 54));
                g.FillRectangle(tint, b);
            }
            using var wavePen = new Pen(Color.FromArgb(170, 103, 232, 249), 2f);
            for (int w = 0; w < 2; w++)
            {
                float wy = b.Y + b.Height * (0.68f + w * 0.14f);
                float off = MathF.Sin(animPhase * 2.2f + w) * 6f;
                g.DrawBezier(wavePen, b.X, wy, b.X + b.Width * 0.33f, wy + off, b.X + b.Width * 0.66f, wy - off, b.Right, wy);
            }
            float bx = b.X + b.Width * 0.52f + MathF.Sin(animPhase * 1.4f) * 14f;
            float by = b.Y + b.Height * 0.56f + MathF.Cos(animPhase * 2.2f) * 2.5f;
            using var sail = new SolidBrush(Color.White);
            using var hull = new SolidBrush(SahrawiPalette.Gold);
            g.FillPolygon(sail, new[] { new PointF(bx, by - 22), new PointF(bx + 18, by), new PointF(bx, by) });
            g.FillPolygon(hull, new[] { new PointF(bx - 13, by + 2), new PointF(bx + 22, by + 2), new PointF(bx + 15, by + 9), new PointF(bx - 8, by + 9) });
        }
        else if (gameTab == "chrono")
        {
            if (!drewPhoto)
            {
                using var bg = new LinearGradientBrush(new PointF(0, b.Y), new PointF(b.Right, b.Bottom),
                    SahrawiPalette.Indigo, SahrawiPalette.Amber);
                g.FillRectangle(bg, b);
            }
            else
            {
                using var tint = new SolidBrush(Color.FromArgb(115, 19, 41, 75));
                g.FillRectangle(tint, b);
            }
            float cx = b.X + b.Width / 2f;
            float cy = b.Y + b.Height / 2f;
            float r = 26f;
            using var dialPen = new Pen(Color.FromArgb(165, 255, 255, 255), 3f);
            g.DrawEllipse(dialPen, cx - r, cy - r, r * 2f, r * 2f);
            using var arcPen = new Pen(SahrawiPalette.GoldSoft, 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(arcPen, cx - r, cy - r, r * 2f, r * 2f, -90f, 180f + MathF.Sin(animPhase * 2f) * 110f);
            using var bolt = new SolidBrush(SahrawiPalette.Gold);
            g.FillPolygon(bolt, new[] { new PointF(cx + 3, cy - 14), new PointF(cx - 9, cy + 2), new PointF(cx, cy + 2), new PointF(cx - 3, cy + 14), new PointF(cx + 10, cy - 2), new PointF(cx + 1, cy - 2) });
        }
        else
        {
            if (!drewPhoto)
            {
                using var bg = new LinearGradientBrush(new PointF(0, b.Y), new PointF(b.Right, b.Bottom),
                    SahrawiPalette.IndigoDeep, Color.FromArgb(4, 120, 87));
                g.FillRectangle(bg, b);
            }
            else
            {
                using var tint = new SolidBrush(Color.FromArgb(115, 11, 28, 54));
                g.FillRectangle(tint, b);
            }
            for (int s = 0; s < 4; s++)
            {
                float sy = b.Y + 24 + s * 14f;
                float vib = MathF.Sin(animPhase * 9f + s * 1.3f) * 2.2f;
                using var sp = new Pen(s == 1 ? SahrawiPalette.Gold : Color.FromArgb(185, 255, 255, 255), 1.8f);
                g.DrawBezier(sp, b.X + 18, sy, b.X + b.Width * 0.35f, sy + vib, b.X + b.Width * 0.65f, sy - vib, b.Right - 18, sy);
            }
            DrawSoukCraftIcon(g, new RectangleF(b.X + b.Width * 0.25f, b.Y + 6, b.Width * 0.5f, b.Height - 12), "tidinit");
        }

        g.Clip = prev;
    }

    public static void DrawKpiIcon(System.Drawing.Graphics g, RectangleF area, int index)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float r = Math.Min(area.Width, area.Height) * 0.44f;

        Color bg = index switch
        {
            0 => Color.FromArgb(224, 242, 254),
            1 => Color.FromArgb(254, 243, 199),
            2 => Color.FromArgb(236, 253, 245),
            _ => Color.FromArgb(255, 237, 213)
        };
        Color fg = index switch
        {
            0 => SahrawiPalette.Lagoon,
            1 => SahrawiPalette.Amber,
            2 => SahrawiPalette.Emerald,
            _ => SahrawiPalette.Indigo
        };

        using (var br = new SolidBrush(bg))
            g.FillEllipse(br, cx - r, cy - r, r * 2f, r * 2f);

        using var pen = new Pen(fg, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var fgBr = new SolidBrush(fg);
        switch (index)
        {
            case 0:
                g.DrawEllipse(pen, cx - r * 0.48f, cy - r * 0.48f, r * 0.96f, r * 0.96f);
                g.FillPolygon(fgBr, new[] { new PointF(cx, cy - r * 0.36f), new PointF(cx + r * 0.16f, cy + r * 0.14f), new PointF(cx - r * 0.16f, cy + r * 0.14f) });
                break;
            case 1:
                g.FillEllipse(fgBr, cx - r * 0.34f, cy - r * 0.42f, r * 0.68f, r * 0.68f);
                g.DrawLine(pen, cx - r * 0.18f, cy + r * 0.24f, cx - r * 0.24f, cy + r * 0.52f);
                g.DrawLine(pen, cx + r * 0.18f, cy + r * 0.24f, cx + r * 0.24f, cy + r * 0.52f);
                break;
            case 2:
                g.FillRectangle(fgBr, cx - r * 0.46f, cy + r * 0.04f, r * 0.26f, r * 0.38f);
                g.FillRectangle(fgBr, cx - r * 0.13f, cy - r * 0.32f, r * 0.26f, r * 0.74f);
                g.FillRectangle(fgBr, cx + r * 0.20f, cy + r * 0.14f, r * 0.26f, r * 0.28f);
                break;
            default:
                var pts = new PointF[10];
                for (int i = 0; i < 10; i++)
                {
                    float a = i * MathF.PI / 5f - MathF.PI / 2f;
                    float rad = (i % 2 == 0) ? r * 0.52f : r * 0.22f;
                    pts[i] = new PointF(cx + MathF.Cos(a) * rad, cy + MathF.Sin(a) * rad);
                }
                g.FillPolygon(fgBr, pts);
                break;
        }
    }

    /// <summary>
    /// 11 icônes vectorielles exclusives inspirées du Sahara Hassani :
    /// Khaïma, Tagelmust, Boussole saharienne, Étoile des dunes, Khaïma Cinéma,
    /// Luth Tidinit, Théière Bared, Piste caravanière, Étoile sahraouie, Couronne Siniya & Sceau Khatem.
    /// </summary>
    public static void DrawSidebarIcon(System.Drawing.Graphics g, RectangleF area, string navId, Color color)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = area.X + area.Width / 2f;
        float cy = area.Y + area.Height / 2f;
        float r = Math.Min(area.Width, area.Height) * 0.43f;

        using var pen = new Pen(color, 1.75f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using var br = new SolidBrush(color);

        switch (navId)
        {
            case "overview": // Khaïma hassanie (tente saharienne à faîte central)
                g.DrawCurve(pen, new[]
                {
                    new PointF(cx - r * 0.96f, cy + r * 0.56f),
                    new PointF(cx - r * 0.42f, cy - r * 0.15f),
                    new PointF(cx, cy - r * 0.72f),
                    new PointF(cx + r * 0.42f, cy - r * 0.15f),
                    new PointF(cx + r * 0.96f, cy + r * 0.56f)
                }, 0.35f);
                g.DrawLine(pen, cx - r * 0.96f, cy + r * 0.56f, cx + r * 0.96f, cy + r * 0.56f);
                g.DrawLine(pen, cx, cy - r * 0.85f, cx, cy + r * 0.56f);
                g.DrawArc(pen, cx - r * 0.28f, cy + r * 0.12f, r * 0.56f, r * 0.88f, 180, 180);
                break;

            case "profile": // Tagelmust (chèche sahraoui)
                g.DrawArc(pen, cx - r * 0.56f, cy - r * 0.82f, r * 1.12f, r * 0.92f, 170, 200);
                g.DrawLine(pen, cx - r * 0.50f, cy - r * 0.38f, cx + r * 0.52f, cy - r * 0.22f);
                g.DrawArc(pen, cx - r * 0.34f, cy - r * 0.28f, r * 0.68f, r * 0.54f, 0, 180);
                g.DrawBezier(pen, cx - r * 0.72f, cy + r * 0.76f, cx - r * 0.36f, cy + r * 0.26f, cx + r * 0.36f, cy + r * 0.26f, cx + r * 0.72f, cy + r * 0.76f);
                break;

            case "map": // Boussole saharienne 4 pointes
                g.DrawEllipse(pen, cx - r * 0.84f, cy - r * 0.84f, r * 1.68f, r * 1.68f);
                g.FillPolygon(br, new[]
                {
                    new PointF(cx, cy - r * 0.58f),
                    new PointF(cx + r * 0.20f, cy),
                    new PointF(cx, cy + r * 0.58f),
                    new PointF(cx - r * 0.20f, cy)
                });
                g.DrawLine(pen, cx - r * 0.52f, cy, cx + r * 0.52f, cy);
                break;

            case "stages": // Dune du désert & étoile guide
                g.DrawBezier(pen, cx - r * 0.95f, cy + r * 0.64f, cx - r * 0.35f, cy + r * 0.04f, cx + r * 0.06f, cy + r * 0.20f, cx + r * 0.95f, cy + r * 0.64f);
                g.DrawLine(pen, cx - r * 0.95f, cy + r * 0.64f, cx + r * 0.95f, cy + r * 0.64f);
                g.FillPolygon(br, new[]
                {
                    new PointF(cx + r * 0.24f, cy - r * 0.80f),
                    new PointF(cx + r * 0.35f, cy - r * 0.44f),
                    new PointF(cx + r * 0.70f, cy - r * 0.34f),
                    new PointF(cx + r * 0.35f, cy - r * 0.24f),
                    new PointF(cx + r * 0.24f, cy + r * 0.10f),
                    new PointF(cx + r * 0.13f, cy - r * 0.24f),
                    new PointF(cx - r * 0.22f, cy - r * 0.34f),
                    new PointF(cx + r * 0.13f, cy - r * 0.44f)
                });
                break;

            case "videos": // Khaïma Cinéma (cadre arrondi + lecture)
                using (var framePath = CreateRoundedRect(new RectangleF(cx - r * 0.86f, cy - r * 0.60f, r * 1.72f, r * 1.20f), 3.2f))
                    g.DrawPath(pen, framePath);
                g.FillPolygon(br, new[]
                {
                    new PointF(cx - r * 0.22f, cy - r * 0.30f),
                    new PointF(cx + r * 0.40f, cy),
                    new PointF(cx - r * 0.22f, cy + r * 0.30f)
                });
                break;

            case "games": // Luth Tidinit à manche incliné
                g.DrawEllipse(pen, cx - r * 0.16f, cy - r * 0.16f, r * 0.92f, r * 0.92f);
                g.FillEllipse(br, cx + r * 0.18f, cy + r * 0.18f, r * 0.24f, r * 0.24f);
                g.DrawLine(pen, cx + r * 0.04f, cy + r * 0.04f, cx - r * 0.76f, cy - r * 0.76f);
                g.DrawLine(pen, cx - r * 0.82f, cy - r * 0.60f, cx - r * 0.60f, cy - r * 0.82f);
                break;

            case "souk": // Théière Bared sahraouie (bec galbé + anse)
                g.DrawEllipse(pen, cx - r * 0.44f, cy - r * 0.20f, r * 0.84f, r * 0.86f);
                g.DrawPolygon(pen, new[] { new PointF(cx - r * 0.24f, cy - r * 0.20f), new PointF(cx + r * 0.20f, cy - r * 0.20f), new PointF(cx - r * 0.02f, cy - r * 0.62f) });
                g.DrawBezier(pen, cx + r * 0.34f, cy + r * 0.06f, cx + r * 0.88f, cy - r * 0.42f, cx + r * 0.92f, cy + r * 0.12f, cx + r * 0.56f, cy + r * 0.36f);
                g.DrawArc(pen, cx - r * 0.76f, cy - r * 0.10f, r * 0.44f, r * 0.56f, 90, 180);
                break;

            case "planner": // Piste caravanière & étape
                g.DrawBezier(pen, cx - r * 0.75f, cy + r * 0.65f, cx - r * 0.10f, cy + r * 0.45f, cx - r * 0.40f, cy - r * 0.15f, cx + r * 0.32f, cy - r * 0.22f);
                g.DrawEllipse(pen, cx + r * 0.12f, cy - r * 0.82f, r * 0.64f, r * 0.64f);
                g.FillEllipse(br, cx + r * 0.34f, cy - r * 0.60f, r * 0.20f, r * 0.20f);
                break;

            case "badges": // Étoile sahraouie à 8 pointes
                var sPts = new PointF[16];
                for (int i = 0; i < 16; i++)
                {
                    float a = i * MathF.PI / 8f - MathF.PI / 2f;
                    float rad = (i % 2 == 0) ? r * 0.86f : r * 0.42f;
                    sPts[i] = new PointF(cx + MathF.Cos(a) * rad, cy - r * 0.08f + MathF.Sin(a) * rad);
                }
                g.DrawPolygon(pen, sPts);
                g.FillEllipse(br, cx - r * 0.18f, cy - r * 0.26f, r * 0.36f, r * 0.36f);
                break;

            case "leaderboard": // Couronne Siniya (plateau ciselé)
                g.DrawPolygon(pen, new[]
                {
                    new PointF(cx - r * 0.78f, cy + r * 0.46f),
                    new PointF(cx - r * 0.82f, cy - r * 0.32f),
                    new PointF(cx - r * 0.36f, cy + r * 0.04f),
                    new PointF(cx, cy - r * 0.66f),
                    new PointF(cx + r * 0.36f, cy + r * 0.04f),
                    new PointF(cx + r * 0.82f, cy - r * 0.32f),
                    new PointF(cx + r * 0.78f, cy + r * 0.46f)
                });
                g.DrawLine(pen, cx - r * 0.78f, cy + r * 0.72f, cx + r * 0.78f, cy + r * 0.72f);
                break;

            default: // Sceau Khatem octogonal (Passeport)
                var oPts = new PointF[8];
                for (int i = 0; i < 8; i++)
                {
                    float a = i * MathF.PI / 4f + MathF.PI / 8f;
                    oPts[i] = new PointF(cx + MathF.Cos(a) * r * 0.86f, cy + MathF.Sin(a) * r * 0.86f);
                }
                g.DrawPolygon(pen, oPts);
                g.DrawEllipse(pen, cx - r * 0.38f, cy - r * 0.38f, r * 0.76f, r * 0.76f);
                g.FillEllipse(br, cx - r * 0.14f, cy - r * 0.14f, r * 0.28f, r * 0.28f);
                break;
        }
    }
}
