<div dir="rtl" lang="he">

# OralQuest | גינה בתלת־ממד (מטלה 6, חלק ב)

**מגישה:** עדי פלצקי

עולם תלת־ממדי קטן שנבנה ב־Unity עם `Terrain`: גינה עם גבעות, טבעת הרים מסביב, שביל שנחצב באדמה, עצים, שיחים, פרחים וסלעים. השחקן הולך משער הגינה אל ערוגת פרחים. **כל גינה נוצרת באקראי**, ובלחיצה על `R` נוצרת גינה חדשה.

| מה | קישור |
|---|---|
| המשחק ב־itch.io (לשחק בדפדפן) | ITCH_LINK_HERE |
| המשחק האמיתי (OralQuest, דו־ממדי) | [Game_Development / Week-05](https://github.com/AdiPlatzky/Game_Development/tree/main/Week-05) |

## למה תלת־ממד?

המשחק האמיתי, OralQuest, הוא משחק **דו־ממדי**: הכול קורה על מישור אחד, שנראה במצלמה שטוחה מלמעלה (האבק, הרוח והחזרות). לפי ההנחיות של מטלה 6, חלק ב', משחק דו־ממדי בונה רמה אחת בממד השני, ולכן כאן נבנה עולם **תלת־ממדי באמצעות `Terrain`**, כולל הליכה של דמות על פני הגבעות.

הפרויקט הזה **נפרד** מהמשחק האמיתי: מאגר נפרד ב־GitHub ומשחק נפרד ב־itch.io. הוא לא משתמש במצלמת הרשת ובזיהוי הפנים של OralQuest.

## איך משחקים

| מקש | פעולה |
|---|---|
| `W` `A` `S` `D` או החיצים | הליכה |
| `Shift` | ריצה |
| `Q` / `E` | סיבוב המצלמה סביב הדמות |
| `R` או הכפתור "גינה חדשה" | יצירת גינה אקראית חדשה |

המטרה: ללכת בשביל אל הערוגה. כשמגיעים מופיעה ההודעה "הגעתם לערוגה. הגינה פורחת". אין זמן, ניקוד או כישלון. הציפור צופית מתעופפת בגינה, ובאה אל השחקן כשהוא קרוב.

## איך נבנה העולם

הפיתוח הוא בצנרת של שישה שלבים, וכל שלב הוא רכיב קטן עם אחריות אחת. כל התהליך מורץ ב־[`GardenBootstrap.Generate`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/GardenBootstrap.cs#L88).

| שלב | מה עושה | איפה בקוד |
|---|---|---|
| 1 | **גבעות והרים אקראיים.** רעש פרלין (Perlin) בכמה שכבות, מוזרע בגרעין (seed) כך שאותו גרעין נותן אותה גינה. טבעת הרים גבוהה לאורך השוליים סוגרת את הגינה | [`HeightmapGenerator.Generate`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/HeightmapGenerator.cs#L11), [`Fbm`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/HeightmapGenerator.cs#L38), [`MountainRing`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/HeightmapGenerator.cs#L56) |
| 2 | **חיפוש מסלול.** המפה מוקטנת לרשת גסה (33 על 33) ועליה רץ אלגוריתם A*. מעבר בין תאים מותר רק אם העלייה קטנה מהמגבלה, וקטעים תלולים יותר יקרים יותר, כך שהמסלול עוקף גבעות. אם אין מסלול, המגבלה מתרופפת בהדרגה | [`GridPathfinder.Search`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/GridPathfinder.cs#L56), [`FindPathRelaxing`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/GridPathfinder.cs#L43), [`MinHeap`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/MinHeap.cs#L6) |
| 3 | **החלקת המסלול.** חיתוך פינות של צ'יקין (Chaikin) הופך את הצעדים החדים לקו עגול | [`PathSmoother.Chaikin`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PathSmoother.cs#L16) |
| 4 | **חציבת השביל.** לאורך המסלול האדמה נשטחת לרצועה שעולה בעדינות, ובצדדיה היא נמהלת חזרה בגבעות בעזרת `SmoothStep`. נוצרת גם מסכה של השביל. משטחי כניסה והגעה מיושרים בעיגול | [`PathCarver.Carve`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PathCarver.cs#L15), [`FlattenDisc`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PathCarver.cs#L65) |
| 5 | **צביעת הקרקע.** שביל במקום החצוב, סלע בשיפוע תלול או בגובה רב, ודשא בשאר המקומות | [`SplatMapBuilder.Build`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/SplatMapBuilder.cs#L16) |
| 6 | **פיזור עצמים אקראי.** עצים, שיחים, סלעים ופרחים. כל מיקום נבדק מול גובה, שיפוע, מרווח מעצמים אחרים והמסכה של השביל, כדי שדבר לא יצמח על השביל. פרחים נוטים לצמוח לצד השביל | [`PropPlacer.Place`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PropPlacer.cs#L38), [`IsAllowed`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PropPlacer.cs#L106) |

אחר כך נוצר ה־`Terrain` ב־[`TerrainFactory.Create`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/TerrainFactory.cs#L9), והשער, ערוגת הפרחים, הדמות והציפור מוצבים במקומם.

### הציפור (מכונת מצבים)

הציפור צופית מנוהלת ב־[`BirdStateMachine.Tick`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/BirdStateMachine.cs#L32), מחלקה טהורה בלי אובייקטים של Unity, ולכן קל לבדוק אותה:

`Idle` (יושבת) ← `Wander` (טיול קצר) ← `FollowPlayer` (באה אל השחקן כשהוא קרוב) ← `Rest` (נחה אחרי זמן ארוך)

היא לא עוזבת את הגינה, ואין בה שום דבר שמעניש את השחקן. את התנועה וההנפשה עושה [`BirdController`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/BirdController.cs#L10).

## מבנה הקוד

| תיקייה | תפקיד |
|---|---|
| `Assets/Garden/Core` | אלגוריתמים טהורים, בלי `MonoBehaviour` (אסמבלי `Garden.Core`). אפשר לבדוק אותם ביחידות |
| `Assets/Garden/Runtime` | רכיבי Unity קטנים שמריצים את האלגוריתמים: [`TerrainFactory`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/TerrainFactory.cs#L7), [`PropSpawner`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/PropSpawner.cs#L8), [`PlayerMotor`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/PlayerMotor.cs#L11), [`FollowCamera`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/FollowCamera.cs#L9), [`GoalBed`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/GoalBed.cs#L7), [`GardenHud`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/GardenHud.cs#L11) |
| `Assets/Garden/Editor` | כלי עריכה: בניית העצמים והסצנה, ובניית WebGL. לא נכללים במשחק |
| `Assets/Garden/Tests/EditMode` | בדיקות יחידה |

כל רכיב עושה דבר אחד, והרכיבים מתקשרים באירועים (למשל `GoalBed.Reached` ו־`GardenHud.NewGardenRequested`) ולא דרך סינגלטונים.

### כל ההגדרות ניתנות לשינוי ב־Unity

אין בקוד האלגוריתמים מספרים קבועים של העולם. כל ההגדרות נמצאות במחלקות הגדרה ([`GardenSettings.cs`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/GardenSettings.cs#L11)) ונחשפות ב־Inspector של האובייקט `Garden Bootstrap`: גודל הקרקע, תדירות הגבעות, גובה ההרים, רוחב השביל, מגבלת השיפוע, כמות העצמים ומרווחיהם, מרחקי הציפור ועוד. אפשר לשנות אותם בלי לגעת בקוד. מעט ערכים נשארו קבועים בקוד, כשהם נובעים מהמתמטיקה עצמה (למשל `NearPoint = 0.25` בחיתוך פינות).

## בדיקות יחידה

65 בדיקות EditMode, שכולן עוברות, מכסות את הרכיבים הלא־טריוויאליים:

| רכיב | קובץ הבדיקות |
|---|---|
| מחולל הגבעות (אותו גרעין ← אותו עולם, טווח הערכים, השוליים גבוהים מהמרכז) | [`HeightmapGeneratorTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/HeightmapGeneratorTests.cs#L6) |
| חיפוש המסלול (קיים מסלול, קיר חוסם, מעבר בפער, מגבלת העלייה, התרופפות), ערימת המינימום | [`GridPathfinderTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/GridPathfinderTests.cs#L8) |
| חציבת השביל, יישור משטח, החלקה | [`PathCarverTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/PathCarverTests.cs#L8) |
| פיזור העצמים (לא על השביל, אותו גרעין, מרווחים, אזורי איסור, גבהים) | [`PropPlacerTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/PropPlacerTests.cs#L8) |
| מכונת המצבים של הציפור | [`BirdStateMachineTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/BirdAndLayoutTests.cs#L7) |
| מיקום השער והערוגה | [`GardenLayoutPlannerTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/BirdAndLayoutTests.cs#L113) |
| צביעת הקרקע, הקטנת הרשת, שיפוע, תנועה יחסית למצלמה | [`SplatAndHelpersTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/SplatAndHelpersTests.cs#L8) |

הרצה: ב־Unity, `Window > General > Test Runner`, לשונית `EditMode`, ולחיצה על `Run All`. או משורת הפקודה:

```
Unity.exe -batchmode -projectPath <נתיב הפרויקט> -runTests -testPlatform EditMode -testResults results.xml
```

## הרצת הפרויקט

1. פותחים את התיקייה ב־Unity **6000.6.7f1** (מנוע Built-in, בלי חבילות חיצוניות מלבד `ugui` ו־`test-framework`).
2. פותחים את הסצנה `Assets/Scenes/Garden.unity` ולוחצים על Play.
3. אם צריך לבנות את העצמים והסצנה מחדש: בתפריט `Garden > Build Scene`. לבניית גרסת אינטרנט: `Garden > Build WebGL`.

כל העצמים (עצים, פרחים, שער, דמות, ציפור) נבנו מצורות בסיסיות של Unity, והמרקמים נוצרו בקוד, כך שאין בפרויקט נכסים חיצוניים. הגופן David Libre בשימוש תחת רישיון OFL (ראו `Assets/Garden/Fonts/OFL.txt`).

## מגבלות ידועות

- הפרויקט נבדק ב־65 בדיקות יחידה, בהרצה אוטומטית ב־Unity (יצירת גינות, הליכה על השביל, יצירה חוזרת) ובבניית ה־WebGL בדפדפן Chrome (טעינה, הליכה ו־R). הוא לא נבדק במכשירי מגע, ויש בו רק שליטה במקלדת.
- בדפדפן הטעינה הראשונה לוקחת כחצי דקה (כ־33MB), ויצירת גינה חדשה לוקחת כמה רגעים.

## שימוש ב־AI

הפרויקט נבנה בעזרת Claude Code (Anthropic): הקוד, הבדיקות וה־README נכתבו בשיתוף איתו, על בסיס החלטות העיצוב של המגישה (גינה כנושא, עולם תלת־ממדי בגלל שהמשחק דו־ממדי). הקוד נבדק בבדיקות היחידה, בהרצה אוטומטית של הסצנה ובצילומי מסך שנבחנו ידנית.

</div>
