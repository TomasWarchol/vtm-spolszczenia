using System.Globalization;
using Microsoft.Win32;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AssetsTools.NET;
using AssetsTools.NET.Extra;
using Mono.Cecil;

const long DialogueDatabasePathId = 1457;
const long ChineseLanguagePathId = 117;
const long FrenchLanguagePathId = 120;
const long FontsSetShadowsOrkneyLightPathId = 114;
const long FontsSetShadowsOrkneyRegularPathId = 116;
const long OrkneyBoldFontPathId = 66;
const long OrkneyRegularFontPathId = 68;
const long OrkneyLightFontPathId = 85;
const long OrkneyMediumFontPathId = 87;
const long PtSansRegularFontPathId = 72;
const long OrkneyLightSdfPathId = 106;
const long PtSansRegularSdfPathId = 105;
const long DialogueTextTmpPathId = 1928;
const long DialogueSizerTmpPathId = 1927;
const long ResponseLegacyTextPathId = 1645;
const long ResponseLegacyFontReceiverPathId = 1648;
const long ResponseTmpFontReceiverPathId = 1649;
const long ResponseButtonLabelPathId = 1652;
const long Bodoni72BoldFontPathId = 70;
const long CinzelRegularFontPathId = 71;
const long GandhiSansRegularFontPathId = 73;
const long GandhiSansRegularSdfPathId = 124;
const long ShadowsJournalTextFontReceiver1PathId = 1029;
const long ShadowsJournalTextFontReceiver2PathId = 1030;
const long ShadowsJournalHeaderTextRectTransform1PathId = 1008;
const long ShadowsJournalHeaderTextRectTransform2PathId = 1009;
const long ShadowsJournalTraitLineFontReceiverPathId = 1037;
const long ShadowsJournalDescriptionLegacyTextPathId = 1031;
const long ShadowsJournalTraitLineTmpPathId = 1050;
const long ShadowsJournalDescriptionTmpPathId = 1060;
const long ShadowsJournalDescriptionFontReceiverPathId = 1038;
const int UnityDefaultResourcesFileId = 2;
const long UnityDefaultArialFontPathId = 10102;
const int ResourcesAssetsFileId = 3;
const long LiberationSansSdfFallbackPathId = 281;

const long CoteriesDialogueDatabasePathId = 1284;
const long CoteriesFrenchLanguagePathId = 122;
const long CoteriesGandhiRegularFontSetPathId = 112;
const long CoteriesFontsSetShadowsOrkneyLightPathId = 115;
const long CoteriesFontsSetShadowsOrkneyRegularPathId = 117;
const long CoteriesGandhiSansRegularFontPathId = 73;
const long CoteriesGandhiSansRegularSdfPathId = 126;
const long CoteriesOrkneyLightFontPathId = 85;
const long CoteriesPtSansRegularFontPathId = 72;
const long CoteriesOrkneyLightSdfPathId = 107;
const long CoteriesPtSansRegularSdfPathId = 106;
const long CoteriesResponseButtonLabelPathId = 1597;

const string ShadowsDataDirName = "VtM Shadows of New York_Data";
const string CoteriesDataDirName = "VtM Coteries of New York_Data";
const string ShadowsExeName = "vtm shadows of new york.exe";
const string ReckoningDataDirName = "VtM Reckoning of New York_Data";
const string ReckoningExeName = "vtm reckoning of new york.exe";
const string TranslationWorkDirName = "translation_work";
const string CoteriesTranslationSubdir = "coteries";
const string ShadowsTranslationSubdir = "shadows";
const string ReckoningTranslationSubdir = "reckoning_of_new_york";

try
{
    // Bez argumentow (dwuklik), z argumentem-sciezka (gre przeciagnieto na .exe) albo
    // z flaga typu --odinstaluj: tryb dla gracza. Komendy narzedziowe ponizej zostaja
    // dla autora spolszczenia.
    if (Environment.GetEnvironmentVariable(PlayerInstaller.EngineEnvVar) == "1")
    {
        // Proces potomny uruchomiony przez PlayerInstaller: bez pauz, wyjscie w UTF-8.
        InstallerSession.SuppressPause = true;
        Console.OutputEncoding = Encoding.UTF8;
    }
    else if (PlayerInstaller.IsPlayerInvocation(args))
        return PlayerInstaller.Run(args, RunPlayerEngine);

    var command = args[0].ToLowerInvariant();
    var currentWorkspace = Environment.CurrentDirectory;
    var dataDir = Path.Combine(currentWorkspace, ShadowsDataDirName);
    var sharedAssets0Path = Path.Combine(dataDir, "sharedassets0.assets");
    var sharedAssets1Path = Path.Combine(dataDir, "sharedassets1.assets");

    return command switch
    {
        "export-sony" => ExportSony(sharedAssets1Path, Path.Combine(GetShadowsTranslationDir(currentWorkspace), "sony_fr_slot.csv")),
        "export-shadows-context" => ExportShadowsContext(args.Skip(1).ToArray()),
        "install-shadows" => SetupShadowsNativePl(args.Skip(1).ToArray()),
        "install-coteries" => InstallCoteries(args.Skip(1).ToArray()),
        "init-coteries-polish" => InitCoteriesPolish(args.Skip(1).ToArray()),
        "add-coteries-polish-option" => AddCoteriesPolishOption(args.Skip(1).ToArray()),
        "enable-coteries-native-pl-option" => EnableCoteriesNativePolishOption(args.Skip(1).ToArray()),
        "setup-coteries-native-pl" => SetupCoteriesNativePl(args.Skip(1).ToArray()),
        "patch-optionpicker-runtime-options" => PatchOptionPickerRuntimeOptions(args.Skip(1).ToArray()),
        "inspect-coteries-settings-menu" => InspectCoteriesSettingsMenu(args.Skip(1).ToArray()),
        "export-coteries" => ExportCoteries(args.Skip(1).ToArray()),
        "import-coteries" => ImportCoteries(args.Skip(1).ToArray()),
        "import-coteries-native-pl" => ImportCoteriesNativePl(args.Skip(1).ToArray()),
        "missing-coteries" => MissingCoteries(args.Skip(1).ToArray()),
        "next-batch-coteries" => NextBatchCoteries(args.Skip(1).ToArray()),
        "validate-coteries-lexicon" => ValidateCoteriesLexicon(args.Skip(1).ToArray()),
        "checkpoint-coteries" => CheckpointCoteries(args.Skip(1).ToArray()),
        "patch-coteries-hardcoded-ui" => PatchCoteriesHardcodedUi(args.Skip(1).ToArray()),
        "patch-coteries-sharedassets2-fallbacks" => PatchCoteriesSharedAssets2Fallbacks(args.Skip(1).ToArray()),
        "patch-coteries-menu-ui-fr" => PatchCoteriesMenuUiFrench(args.Skip(1).ToArray()),
        "patch-coteries-google2u-fr" => PatchCoteriesGoogle2uFrench(args.Skip(1).ToArray()),
        "patch-coteries-menu-ui-pl" => PatchCoteriesMenuUiNativePl(args.Skip(1).ToArray()),
        "patch-coteries-google2u-pl" => PatchCoteriesGoogle2uNativePl(args.Skip(1).ToArray()),
        "inspect-coteries-credits" => InspectCoteriesCredits(args.Skip(1).ToArray()),
        "patch-coteries-credits" => PatchCoteriesCredits(args.Skip(1).ToArray()),
        "patch-coteries-native-pl-fonts" => PatchCoteriesNativePlFonts(args.Skip(1).ToArray()),
        "import-sony" => ImportSony(
            sharedAssets1Path,
            Path.Combine(GetShadowsTranslationDir(currentWorkspace), "sony_fr_slot.csv"),
            Path.Combine(GetShadowsTranslationDir(currentWorkspace), "sony_polish_overrides.tsv")),
        "patch-shadows-menu-ui-fr" => PatchShadowsMenuUiFrench(args.Skip(1).ToArray()),
        "patch-shadows-menu-ui-pl" => PatchShadowsMenuUiNativePl(args.Skip(1).ToArray()),
        "patch-shadows-google2u-fr" => PatchShadowsGoogle2uFrench(args.Skip(1).ToArray()),
        "patch-shadows-google2u-pl" => PatchShadowsGoogle2uNativePl(args.Skip(1).ToArray()),
        "patch-shadows-response-fonts" => PatchShadowsResponseFontsCommand(args.Skip(1).ToArray()),
        "patch-shadows-dialogue-fonts" => PatchShadowsDialogueFontsCommand(args.Skip(1).ToArray()),
        "patch-shadows-journal-fonts" => PatchShadowsJournalFontsCommand(args.Skip(1).ToArray()),
        "patch-shadows-journal-components" => PatchShadowsJournalComponentsCommand(args.Skip(1).ToArray()),
        "patch-shadows-journal-receiver" => PatchShadowsJournalReceiverCommand(args.Skip(1).ToArray()),
        "setup-shadows-native-pl" => SetupShadowsNativePl(args.Skip(1).ToArray()),
        "import-sony-native-pl" => ImportSonyNativePl(args.Skip(1).ToArray()),
        "setup-reckoning-native-pl" => SetupReckoningNativePl(args.Skip(1).ToArray()),
        "import-reckoning-native-pl-strict-assets" => ImportReckoningNativePlStrictAssets(args.Skip(1).ToArray()),
        "inspect-reckoning-native-pl" => InspectReckoningNativePl(args.Skip(1).ToArray()),
        "inspect-reckoning-language-state" => InspectReckoningLanguageState(args.Skip(1).ToArray()),
        "inspect-reckoning-ui-scripts" => InspectReckoningUiScripts(args.Skip(1).ToArray()),
        "dump-reckoning-ui-asset-names" => DumpReckoningUiAssetNames(args.Skip(1).ToArray()),
        "inspect-reckoning-ui-component" => InspectReckoningUiComponent(args.Skip(1).ToArray()),
        "dump-reckoning-lifetime-asset-names" => DumpReckoningLifetimeAssetNames(args.Skip(1).ToArray()),
        "inspect-reckoning-lifetime-asset" => InspectReckoningLifetimeAsset(args.Skip(1).ToArray()),
        "dump-reckoning-bundle-names" => DumpReckoningBundleNames(args.Skip(1).ToArray()),
        "inspect-reckoning-bundle-asset" => InspectReckoningBundleAsset(args.Skip(1).ToArray()),
        "diagnose-reckoning-dialogue-keys" => DiagnoseReckoningDialogueKeys(args.Skip(1).ToArray()),
        "export-reckoning-pl-dictionary" => ExportReckoningPlDictionary(args.Skip(1).ToArray()),
        "deploy-reckoning-plugin" => DeployReckoningPlugin(args.Skip(1).ToArray()),
        "patch-reckoning-font-source" => PatchReckoningFontSource(args.Skip(1).ToArray()),
        "patch-reckoning-texture-readable" => PatchReckoningTextureReadable(args.Skip(1).ToArray()),
        "patch-reckoning-texture-inline" => PatchReckoningTextureInline(args.Skip(1).ToArray()),
        "patch-reckoning-inject-font" => PatchReckoningInjectFont(args.Skip(1).ToArray()),
        "patch-reckoning-fonts-polish" => PatchReckoningFontsPolish(args.Skip(1).ToArray()),
        "patch-reckoning-native-pl-getvalue-force-pl" => PatchReckoningNativePlGetValueForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-getvalue-force-pl" => PatchReckoningNativePlGetValueForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-apply-index2-force-pl" => PatchReckoningNativePlApplyIndex2ForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-apply-index2-force-pl" => PatchReckoningNativePlApplyIndex2ForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-sentinel" => PatchReckoningNativePlSentinel(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-sentinel" => PatchReckoningNativePlSentinel(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-language-slot-sentinels" => PatchReckoningLanguageSlotSentinels(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-language-slot-sentinels" => PatchReckoningLanguageSlotSentinels(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-default-index" => PatchReckoningNativePlDefaultIndex(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-default-index" => PatchReckoningNativePlDefaultIndex(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-language-setter" => PatchReckoningNativePlLanguageSetterCommand(args.Skip(1).ToArray()),
        "patch-reckoning-native-pl-pl-only-language-setter" => PatchReckoningNativePlPlOnlyLanguageSetterCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-pl-only-language-setter" => PatchReckoningNativePlPlOnlyLanguageSetterCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-runtime-working-mode" => PatchReckoningNativePlRuntimeWorkingMode(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-runtime-working-mode" => PatchReckoningNativePlRuntimeWorkingMode(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-force-refresh" => PatchReckoningNativePlForceRefreshCommand(args.Skip(1).ToArray()),
        "patch-reckoning-native-pl-i2-code-gate" => PatchReckoningNativePlI2CodeGateCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-i2-code-gate" => PatchReckoningNativePlI2CodeGateCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-i2-name-gate" => PatchReckoningNativePlI2NameGateCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-i2-name-gate" => PatchReckoningNativePlI2NameGateCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-apply-force-pl" => PatchReckoningNativePlApplyForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-apply-force-pl" => PatchReckoningNativePlApplyForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-apply-index-map" => PatchReckoningNativePlApplyIndexMapCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-apply-index-map" => PatchReckoningNativePlApplyIndexMapCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-apply-preget-pl-index" => PatchReckoningNativePlApplyPreGetPlIndexCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-apply-preget-pl-index" => PatchReckoningNativePlApplyPreGetPlIndexCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-apply-use-set-language-data" => PatchReckoningNativePlApplyUseSetLanguageDataCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-apply-use-set-language-data" => PatchReckoningNativePlApplyUseSetLanguageDataCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-apply-pl-vs-not-probe" => PatchReckoningNativePlApplyPlVsNotProbeCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-apply-pl-vs-not-probe" => PatchReckoningNativePlApplyPlVsNotProbeCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-apply-preview-name-then-set-pl" => PatchReckoningNativePlApplyPreviewNameThenSetPlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-apply-preview-name-then-set-pl" => PatchReckoningNativePlApplyPreviewNameThenSetPlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-int-setter-store-pl-index" => PatchReckoningNativePlIntSetterStorePlIndexCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-int-setter-store-pl-index" => PatchReckoningNativePlIntSetterStorePlIndexCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-ui-int-onchange-reapply-pl" => PatchReckoningNativePlUiIntOnChangeReapplyPlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-ui-int-onchange-reapply-pl" => PatchReckoningNativePlUiIntOnChangeReapplyPlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-ui-int-onchange-restore-pl-key" => PatchReckoningNativePlUiIntOnChangeRestorePlKeyCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-ui-int-onchange-restore-pl-key" => PatchReckoningNativePlUiIntOnChangeRestorePlKeyCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-ui-int-onchange-replay-selected-key" => PatchReckoningNativePlUiIntOnChangeReplaySelectedKeyCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-ui-int-onchange-replay-selected-key" => PatchReckoningNativePlUiIntOnChangeReplaySelectedKeyCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-ui-int-onchange-raw-value-probe" => PatchReckoningNativePlUiIntOnChangeRawValueProbeCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-ui-int-onchange-raw-value-probe" => PatchReckoningNativePlUiIntOnChangeRawValueProbeCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-setlanguage-enum-probe" => PatchReckoningNativePlSetLanguageEnumProbeCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-setlanguage-enum-probe" => PatchReckoningNativePlSetLanguageEnumProbeCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-setlanguage-pl-vs-not-probe" => PatchReckoningNativePlSetLanguagePlVsNotProbeCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-setlanguage-pl-vs-not-probe" => PatchReckoningNativePlSetLanguagePlVsNotProbeCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-hardcoded-display-texts" => PatchReckoningHardcodedDisplayTextsCommand(args.Skip(1).ToArray()),
        "patch-reckoning-ui-display-text-fallbacks" => PatchReckoningUiDisplayTextFallbacksCommand(args.Skip(1).ToArray()),
        "patch-reckoning-ui-targeted-texts" => PatchReckoningUiTargetedTextsCommand(args.Skip(1).ToArray()),
        "patch-reckoning-lifetime-targeted-texts" => PatchReckoningLifetimeTargetedTextsCommand(args.Skip(1).ToArray()),
        "patch-reckoning-gameplay-targeted-texts" => PatchReckoningGameplayTargetedTextsCommand(args.Skip(1).ToArray()),
        "patch-reckoning-visible-polish-fallbacks" => PatchReckoningVisiblePolishFallbacksCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-visible-polish-fallbacks" => PatchReckoningVisiblePolishFallbacksCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-gameplay-hardcoded-display-texts" => PatchReckoningGameplayHardcodedDisplayTextsCommand(args.Skip(1).ToArray()),
        "restore-reckoning-hardcoded-display-texts" => RestoreReckoningHardcodedDisplayTextsCommand(args.Skip(1).ToArray()),
        "repair-reckoning-catalog-lifetime" => RepairReckoningCatalogLifetimeCommand(args.Skip(1).ToArray()),
        "patch-reckoning-native-pl-settingssystem-onchange-force-pl" => PatchReckoningNativePlSettingsSystemOnChangeForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-settingssystem-onchange-force-pl" => PatchReckoningNativePlSettingsSystemOnChangeForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-settingssystem-onchange-apply-config" => PatchReckoningNativePlSettingsSystemOnChangeApplyConfigCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-settingssystem-onchange-apply-config" => PatchReckoningNativePlSettingsSystemOnChangeApplyConfigCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-savedata-vs-value-probe" => PatchReckoningNativePlSaveDataVsValueProbeCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-savedata-vs-value-probe" => PatchReckoningNativePlSaveDataVsValueProbeCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-languagesdata-count-probe" => PatchReckoningNativePlLanguagesDataCountProbeCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-languagesdata-count-probe" => PatchReckoningNativePlLanguagesDataCountProbeCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-process-value-map" => PatchReckoningNativePlProcessValueMapCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-process-value-map" => PatchReckoningNativePlProcessValueMapCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-getsavedata-force-pl" => PatchReckoningNativePlGetSaveDataForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-getsavedata-force-pl" => PatchReckoningNativePlGetSaveDataForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-getsavedata-key-force-pl" => PatchReckoningNativePlGetSaveDataKeyForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-getsavedata-key-force-pl" => PatchReckoningNativePlGetSaveDataKeyForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-ui-int-onsettingchanged-force-pl" => PatchReckoningNativePlUiIntOnSettingChangedForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-ui-int-onsettingchanged-force-pl" => PatchReckoningNativePlUiIntOnSettingChangedForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-byte-setter-force-pl" => PatchReckoningNativePlByteSetterForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-byte-setter-force-pl" => PatchReckoningNativePlByteSetterForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-preview-to-current-language" => PatchReckoningNativePlPreviewToCurrentLanguageCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-preview-to-current-language" => PatchReckoningNativePlPreviewToCurrentLanguageCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-switcher-third-option-force-pl" => PatchReckoningNativePlSwitcherThirdOptionForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-switcher-third-option-force-pl" => PatchReckoningNativePlSwitcherThirdOptionForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-switcher-language-target-force-pl" => PatchReckoningNativePlSwitcherLanguageTargetForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-switcher-language-target-force-pl" => PatchReckoningNativePlSwitcherLanguageTargetForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-switcher-post-event-language-target" => PatchReckoningNativePlSwitcherPostEventLanguageTargetCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-switcher-post-event-language-target" => PatchReckoningNativePlSwitcherPostEventLanguageTargetCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-int-setter-force-pl" => PatchReckoningNativePlIntSetterForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-int-setter-force-pl" => PatchReckoningNativePlIntSetterForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-ui-int-onchange-force-pl" => PatchReckoningNativePlUiIntOnChangeForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-ui-int-onchange-force-pl" => PatchReckoningNativePlUiIntOnChangeForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-create-languagesdata-pl-code-map" => PatchReckoningNativePlCreateLanguagesDataPlCodeMapCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-create-languagesdata-pl-code-map" => PatchReckoningNativePlCreateLanguagesDataPlCodeMapCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-int-setter-input-force-pl" => PatchReckoningNativePlIntSetterInputForcePlCommand(args.Skip(1).ToArray(), restore: false),
        "restore-reckoning-native-pl-int-setter-input-force-pl" => PatchReckoningNativePlIntSetterInputForcePlCommand(args.Skip(1).ToArray(), restore: true),
        "patch-reckoning-native-pl-code-name-experiment" => PatchReckoningNativePlCodeNameExperiment(args.Skip(1).ToArray()),
        "restore-reckoning-native-pl-standard-names" => RestoreReckoningNativePlStandardNames(args.Skip(1).ToArray()),
        "import-reckoning-native-pl" => ImportReckoningNativePl(args.Skip(1).ToArray()),
        "import-reckoning-native-pl-third-slot" => ImportReckoningNativePlThirdSlot(args.Skip(1).ToArray()),
        "missing-sony" => MissingSony(
            Path.Combine(GetShadowsTranslationDir(currentWorkspace), "sony_fr_slot.csv"),
            Path.Combine(GetShadowsTranslationDir(currentWorkspace), "sony_polish_overrides.tsv"),
            args.Skip(1).ToArray()),
        "dump-asset-names" => DumpAssetNames(args.Skip(1).ToArray()),
        "dump-asset-fields" => DumpAssetFields(args.Skip(1).ToArray()),
        "list-script-components" => ListScriptComponents(args.Skip(1).ToArray()),
        "dump-asset-externals" => DumpAssetExternals(args.Skip(1).ToArray()),
        "search-asset-fields" => SearchAssetFields(args.Skip(1).ToArray()),
        "list-asset-info" => ListAssetInfo(args.Skip(1).ToArray()),
        "list-bundle-files" => ListBundleFiles(args.Skip(1).ToArray()),
        "dump-bundle-asset-names" => DumpBundleAssetNames(args.Skip(1).ToArray()),
        "dump-bundle-asset-fields" => DumpBundleAssetFields(args.Skip(1).ToArray()),
        "list-bundle-asset-info" => ListBundleAssetInfo(args.Skip(1).ToArray()),
        "search-bundle-asset-fields" => SearchBundleAssetFields(args.Skip(1).ToArray()),
        "list-bundle-monobehaviours" => ListBundleMonoBehaviours(args.Skip(1).ToArray()),
        "prepare-rony-project" => PrepareRonyProject(args.Skip(1).ToArray()),
        "dump-assembly-strings" => DumpAssemblyStrings(args.Skip(1).ToArray()),
        "dump-google2u-strings" => DumpGoogle2uStrings(args.Skip(1).ToArray()),
        "dump-assembly-types" => DumpAssemblyTypes(args.Skip(1).ToArray()),
        "dump-google2u-types" => DumpGoogle2uTypes(args.Skip(1).ToArray()),
        "dump-method-il" => DumpMethodIl(args.Skip(1).ToArray()),
        "dump-enum-values" => DumpEnumValues(args.Skip(1).ToArray()),
        "inspect-coteries-language-setup" => InspectCoteriesLanguageSetup(args.Skip(1).ToArray()),
        _ => UnknownCommand(command)
    };
}
catch (Exception ex)
{
    Console.Error.WriteLine("\n!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
    Console.Error.WriteLine("KRYTYCZNY BŁĄD PROGRAMU:");
    Console.Error.WriteLine(ex.Message);
    Console.Error.WriteLine(ex.StackTrace);
    Console.Error.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
    if (!InstallerSession.SuppressPause)
    {
        Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
        if (!Console.IsInputRedirected) Console.ReadKey();
    }
    return 1;
}

static int InstallShadows(string[] args)
{
    var gameRootArg = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var gameRoot = TryResolveShadowsGameRoot(gameRootArg) ?? Path.GetFullPath(gameRootArg);

    if (!IsValidShadowsGameRoot(gameRoot))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono folderu danych gry w: {gameRoot}");
        Console.Error.WriteLine("Upewnij się, że uruchamiasz instalator w folderze z grą Shadows of New York lub w jego podfolderze.");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");
    }

    Console.WriteLine("Rozpoczynanie pełnej instalacji polonizacji Shadows of New York...");

    var subArgs = new[] { gameRoot };

    Console.WriteLine("\n[1/4] Patchowanie menu i nazwy języka (FR/PL)...");
    if (PatchShadowsMenuUiFrench(subArgs) != 0)
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się spaczować menu Shadows.");

    Console.WriteLine("\n[2/4] Patchowanie tablic Google2u Shadows (imiona, leksykon, questy, inne)...");
    if (PatchShadowsGoogle2uFrench(subArgs) != 0)
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się spaczować wszystkich tablic Google2u Shadows.");

    Console.WriteLine("\n[3/4] Patchowanie fontów i komponentów dziennika...");
    if (PatchShadowsResponseFontsCommand(subArgs) != 0 ||
        PatchShadowsDialogueFontsCommand(subArgs) != 0 ||
        PatchShadowsJournalFontsCommand(subArgs) != 0 ||
        PatchShadowsJournalComponentsCommand(subArgs) != 0 ||
        PatchShadowsJournalReceiverCommand(subArgs) != 0)
    {
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się w pełni spaczować fontów lub komponentów dziennika.");
    }

    Console.WriteLine("\n[4/4] Importowanie bazy dialogów Shadows...");
    var paths = GetShadowsPaths(gameRoot);
    if (ImportSony(
            paths.SharedAssets1Path,
            Path.Combine(GetShadowsTranslationDir(gameRoot), "sony_fr_slot.csv"),
            Path.Combine(GetShadowsTranslationDir(gameRoot), "sony_polish_overrides.tsv")) != 0)
    {
        Console.Error.WriteLine("BŁĄD: Nie udało się zaimportować dialogów Shadows.");
        return 1;
    }

    Console.WriteLine("\nInstalacja polonizacji Shadows zakończona.");
    return 0;
}

static int InstallCoteries(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;

    var resolvedGameRoot = TryResolveCoteriesGameRoot(gameRoot);
    if (!string.IsNullOrWhiteSpace(resolvedGameRoot))
        gameRoot = resolvedGameRoot;

    if (!Directory.Exists(Path.Combine(gameRoot, CoteriesDataDirName)))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono folderu danych gry w: {gameRoot}");
        Console.Error.WriteLine("Upewnij się, że uruchamiasz instalator w folderze gry, w jego podfolderze albo obok folderu gry.");
        Console.Error.WriteLine("Obsługiwane nazwy folderu głównego gry:");
        Console.Error.WriteLine(" - Vampire The Masquerade Coteries of New York");
        Console.Error.WriteLine(" - VtM Coteries of New York");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");
    }

    Console.WriteLine("Rozpoczynanie pełnej instalacji polonizacji Coteries...");
    
    var subArgs = new[] { gameRoot };
    
    // Step 1: Initialize Polish localization (Renaming French to Polish while keeping internal 'fr' tag)
    Console.WriteLine("\n[1/5] Inicjalizacja konfiguracji językowej...");
    if (InitCoteriesPolish(subArgs) != 0)
    {
        Console.Error.WriteLine("BŁĄD: Nie udało się zainicjować polonizacji.");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");
    }

    // Step 2: Patch sharedassets2 descriptions (Clan descriptions, etc.)
    Console.WriteLine("\n[2/5] Patchowanie opisów klanów (sharedassets2)...");
    if (PatchCoteriesSharedAssets2Fallbacks(subArgs) != 0)
    {
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się spaczować sharedassets2.");
    }

    // Step 3: Patch hardcoded UI in DLL (Actor names, buttons, etc.)
    Console.WriteLine("\n[3/5] Patchowanie zakodowanych tekstów (imiona postaci, menu)...");
    if (PatchCoteriesHardcodedUi(subArgs) != 0)
    {
        Console.Error.WriteLine("BŁĄD: Nie udało się spaczować plików binarnych DLL.");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");
    }

    // Step 3.5: Patch Menu UI specifically (Google2u Tables) to overwrite French slot
    Console.WriteLine("\n[3.5/5] Patchowanie menu głównego (slota FR/PL w Google2u)...");
    if (PatchCoteriesMenuUiFrench(subArgs) != 0)
    {
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się spaczować menu głównego w DLL.");
    }

    // Step 3.6: Patch remaining Google2u tables (actor names, quests, dictionary, other)
    // DictionaryDatabaseTranslations is already covered here, so the extra lexicon-only step is redundant.
    Console.WriteLine("\n[3.6/5] Patchowanie tablic Google2u Coteries (FR/PL)...");
    if (PatchCoteriesGoogle2uFrench(subArgs) != 0)
    {
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się spaczować wszystkich tablic Google2u Coteries.");
    }

    // Step 4: Import full dialogue translation
    Console.WriteLine("\n[4/5] Importowanie bazy dialogów (sharedassets1)...");
    if (ImportCoteries(subArgs) != 0)
    {
        Console.Error.WriteLine("BŁĄD: Nie udało się zaimportować tłumaczeń dialogów.");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");
    }

    // Step 5: Finalize & Post-patching (SharedAssets3 and fonts)
    Console.WriteLine("\n[5/6] Aktualizacja napisów końcowych...");
    if (PatchCoteriesCredits(subArgs) != 0)
    {
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się zaktualizować creditsów.");
    }

    Console.WriteLine("\n[6/6] Finalizacja instalacji...");

    return FinishInstaller(0, "Instalacja zakończona sukcesem.", "Wybierz język 'Polski' w ustawieniach gry.");
}

static int ExportSony(string assetPath, string outputCsvPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == DialogueDatabasePathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var conversations = root.Get("conversations").Get("Array");

    Directory.CreateDirectory(Path.GetDirectoryName(outputCsvPath)!);

    using var writer = new StreamWriter(outputCsvPath, false, new UTF8Encoding(true));
    writer.WriteLine("ConvID,EntryID,FieldKind,English,Polish,French,Portuguese,Russian,Notes");

    for (var i = 0; i < conversations.Children.Count; i++)
    {
        var conversation = conversations[i];
        var conversationId = conversation.Get("id").AsInt;

        WriteFieldRows(writer, conversationId, -1, "conversation", conversation.Get("fields").Get("Array"));

        var entries = conversation.Get("dialogueEntries").Get("Array");
        for (var j = 0; j < entries.Children.Count; j++)
        {
            var entry = entries[j];
            var entryId = entry.Get("id").AsInt;
            WriteFieldRows(writer, conversationId, entryId, "entry", entry.Get("fields").Get("Array"));
        }
    }

    Console.WriteLine($"Exported: {outputCsvPath}");
    return 0;
}

static int ExportShadowsContext(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: export-shadows-context <sharedassets1.assets> <output-tsv> [managed-dir] [actors-tsv]");
        return 1;
    }

    var assetPath = Path.GetFullPath(args[0]);
    var outputTsvPath = Path.GetFullPath(args[1]);
    var managedDir = args.Length >= 3 ? Path.GetFullPath(args[2]) : Path.Combine(Path.GetDirectoryName(assetPath)!, "Managed");
    var actorsTsvPath = args.Length >= 4
        ? Path.GetFullPath(args[3])
        : Path.Combine(Path.GetDirectoryName(outputTsvPath)!, "shadows_actor_context.tsv");
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == DialogueDatabasePathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var conversations = root.Get("conversations").Get("Array");

    Directory.CreateDirectory(Path.GetDirectoryName(outputTsvPath)!);
    using var writer = new StreamWriter(outputTsvPath, false, new UTF8Encoding(true));
    writer.WriteLine("ConvID\tConversationTitle\tEntryID\tFieldKind\tActorID\tConversantID\tEnglish");

    foreach (var conversation in conversations.Children)
    {
        var conversationId = conversation.Get("id").AsInt;
        var conversationFields = ReadDialogueFieldMap(conversation.Get("fields").Get("Array"));
        var conversationTitle = FindDialogueField(conversationFields, "Title");
        var entries = conversation.Get("dialogueEntries").Get("Array");

        foreach (var entry in entries.Children)
        {
            var entryId = entry.Get("id").AsInt;
            var fields = ReadDialogueFieldMap(entry.Get("fields").Get("Array"));
            var actorId = FindDialogueField(fields, "Actor");
            var conversantId = FindDialogueField(fields, "Conversant");
            var dialogue = FindDialogueField(fields, "en-us", "Dialogue Text");
            var menu = FindDialogueField(fields, "Menu Text en-us", "Menu Text");

            WriteContextRow("entry", dialogue);
            WriteContextRow("entry-menu", menu);

            void WriteContextRow(string fieldKind, string english)
            {
                if (string.IsNullOrWhiteSpace(english))
                    return;

                writer.WriteLine(string.Join("\t", new[]
                {
                    conversationId.ToString(),
                    EscapeTsv(conversationTitle),
                    entryId.ToString(),
                    fieldKind,
                    EscapeTsv(actorId),
                    EscapeTsv(conversantId),
                    EscapeTsv(english),
                }));
            }
        }
    }

    var dialogueDatabaseInfo = file.AssetInfos.First(a => a.PathId == DialogueDatabasePathId + 1);
    var dialogueDatabaseRoot = manager.GetExtAsset(inst, 0, dialogueDatabaseInfo.PathId, false, AssetReadFlags.None).baseField!;
    var actors = dialogueDatabaseRoot.Get("actors").Get("Array");
    Directory.CreateDirectory(Path.GetDirectoryName(actorsTsvPath)!);
    using (var actorWriter = new StreamWriter(actorsTsvPath, false, new UTF8Encoding(true)))
    {
        actorWriter.WriteLine("ActorID\tTechnicalName\tDisplayName\tIsPlayer");
        foreach (var actor in actors.Children)
        {
            var actorId = actor.Get("id").AsInt;
            var fields = ReadDialogueFieldMap(actor.Get("fields").Get("Array"));
            actorWriter.WriteLine(string.Join("\t", new[]
            {
                actorId.ToString(),
                EscapeTsv(FindDialogueField(fields, "Name")),
                EscapeTsv(FindDialogueField(fields, "Display Name")),
                EscapeTsv(FindDialogueField(fields, "IsPlayer")),
            }));
        }
    }

    manager.UnloadAll(true);
    Console.WriteLine($"Exported Shadows dialogue context: {outputTsvPath}");
    Console.WriteLine($"Exported Shadows actor context: {actorsTsvPath}");
    return 0;
}

static Dictionary<string, string> ReadDialogueFieldMap(AssetTypeValueField fieldsArray)
{
    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    foreach (var field in fieldsArray.Children)
    {
        var title = field.Get("title").AsString;
        if (!string.IsNullOrWhiteSpace(title) && !map.ContainsKey(title))
            map[title] = field.Get("value").AsString;
    }
    return map;
}

static string FindDialogueField(IReadOnlyDictionary<string, string> fields, params string[] names)
{
    foreach (var name in names)
    {
        if (fields.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value))
            return value;
    }
    return string.Empty;
}

static void WriteFieldRows(StreamWriter writer, int conversationId, int entryId, string fieldKind, AssetTypeValueField fieldsArray)
{
    var fieldMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    foreach (var child in fieldsArray.Children)
    {
        var title = child.Get("title").AsString;
        if (string.IsNullOrWhiteSpace(title) || fieldMap.ContainsKey(title))
            continue;

        fieldMap[title] = child.Get("value").AsString;
    }

    WriteRow("Dialogue Text", "dialogue");
    WriteRow("Menu Text", "menu");

    void WriteRow(string baseTitle, string notes)
    {
        var english = FindValue(fieldMap, "en-us", $"Menu Text en-us", baseTitle);
        var french = FindValue(fieldMap, "fr[Female]", $"Menu Text fr[Female]", baseTitle);
        var portuguese = FindValue(fieldMap, "pt-br[Female]", $"Menu Text pt-br[Female]", baseTitle);
        var russian = FindValue(fieldMap, "ru[Female]", $"Menu Text ru[Female]", baseTitle);

        if (string.IsNullOrWhiteSpace(english) &&
            string.IsNullOrWhiteSpace(french) &&
            string.IsNullOrWhiteSpace(portuguese) &&
            string.IsNullOrWhiteSpace(russian))
        {
            return;
        }

        var fieldLabel = baseTitle == "Dialogue Text" ? fieldKind : $"{fieldKind}-menu";
        WriteCsvRow(writer, conversationId.ToString(), entryId.ToString(), fieldLabel, english, string.Empty, french, portuguese, russian, notes);
    }
}

static string FindValue(Dictionary<string, string> fieldMap, string localizedTitle, string localizedMenuTitle, string baseTitle)
{
    if (baseTitle == "Dialogue Text")
        return fieldMap.GetValueOrDefault(localizedTitle, string.Empty);
    return fieldMap.GetValueOrDefault(localizedMenuTitle, string.Empty);
}

static void WriteFieldRowsCoteries(StreamWriter writer, int conversationId, int entryId, string fieldKind, AssetTypeValueField fieldsArray)
{
    var fieldMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    foreach (var child in fieldsArray.Children)
    {
        var title = child.Get("title").AsString;
        if (string.IsNullOrWhiteSpace(title) || fieldMap.ContainsKey(title))
            continue;

        fieldMap[title] = child.Get("value").AsString;
    }

    WriteRow("Dialogue Text", "dialogue");
    WriteRow("Menu Text", "menu");

    void WriteRow(string baseTitle, string notes)
    {
        var english = baseTitle == "Dialogue Text"
            ? FindAnyValue(fieldMap, "en-us[Female]", "en-us[Male]", "en-us")
            : FindAnyValue(fieldMap, "Menu Text en-us[Female]", "Menu Text en-us[Male]", "Menu Text en-us");
        var polish = baseTitle == "Dialogue Text"
            ? FindAnyValue(fieldMap, "pl[Female]", "pl[Male]", "pl")
            : FindAnyValue(fieldMap, "Menu Text pl[Female]", "Menu Text pl[Male]", "Menu Text pl");
        var french = baseTitle == "Dialogue Text"
            ? FindAnyValue(fieldMap, "fr[Female]", "fr[Male]", "fr")
            : FindAnyValue(fieldMap, "Menu Text fr[Female]", "Menu Text fr[Male]", "Menu Text fr");
        var portuguese = baseTitle == "Dialogue Text"
            ? FindAnyValue(fieldMap, "pt-br[Female]", "pt-br[Male]", "pt-br")
            : FindAnyValue(fieldMap, "Menu Text pt-br[Female]", "Menu Text pt-br[Male]", "Menu Text pt-br");
        var russian = baseTitle == "Dialogue Text"
            ? FindAnyValue(fieldMap, "ru[Female]", "ru[Male]", "ru")
            : FindAnyValue(fieldMap, "Menu Text ru[Female]", "Menu Text ru[Male]", "Menu Text ru");

        if (string.IsNullOrWhiteSpace(english) &&
            string.IsNullOrWhiteSpace(polish) &&
            string.IsNullOrWhiteSpace(french) &&
            string.IsNullOrWhiteSpace(portuguese) &&
            string.IsNullOrWhiteSpace(russian))
        {
            return;
        }

        var fieldLabel = baseTitle == "Dialogue Text" ? fieldKind : $"{fieldKind}-menu";
        WriteCsvRow(writer, conversationId.ToString(), entryId.ToString(), fieldLabel, english, polish, french, portuguese, russian, notes);
    }
}

static string FindAnyValue(Dictionary<string, string> fieldMap, params string[] titles)
{
    foreach (var title in titles)
    {
        if (fieldMap.TryGetValue(title, out var value) && !string.IsNullOrWhiteSpace(value))
            return value;
    }

    return string.Empty;
}

static int RenameFrench(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == FrenchLanguagePathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("languageOptionName").AsString = "Polski";

    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Updated: {assetPath}");
    Console.WriteLine($"Backup:  {backupPath}");
    return 0;
}

static int FixPolishFonts(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == FontsSetShadowsOrkneyLightPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("fontSet").Get("euFont").Get("m_FileID").AsInt = 0;
    root.Get("fontSet").Get("euFont").Get("m_PathID").AsLong = OrkneyLightFontPathId;
    root.Get("fontSet").Get("euTMPFont").Get("m_FileID").AsInt = 0;
    root.Get("fontSet").Get("euTMPFont").Get("m_PathID").AsLong = PtSansRegularSdfPathId;
    var inMemoryEuFont = root.Get("fontSet").Get("euFont").Get("m_PathID").AsLong;
    var inMemoryEuTmpFont = root.Get("fontSet").Get("euTMPFont").Get("m_PathID").AsLong;
    Console.WriteLine($"In-memory euFont -> {inMemoryEuFont}");
    Console.WriteLine($"In-memory euTMPFont -> {inMemoryEuTmpFont}");

    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Updated Polish-capable font set in: {assetPath}");
    Console.WriteLine($"Backup:  {backupPath}");

    var verifyManager = CreateManager();
    var verifyInst = verifyManager.LoadAssetsFile(assetPath, false);
    var verifyInfo = verifyInst.file.AssetInfos.First(a => a.PathId == FontsSetShadowsOrkneyLightPathId);
    var verifyRoot = verifyManager.GetExtAsset(verifyInst, 0, verifyInfo.PathId, false, AssetReadFlags.None).baseField!;
    var verifiedEuFont = verifyRoot.Get("fontSet").Get("euFont").Get("m_PathID").AsLong;
    var verifiedEuTmpFont = verifyRoot.Get("fontSet").Get("euTMPFont").Get("m_PathID").AsLong;
    Console.WriteLine($"Verified euFont -> {verifiedEuFont}");
    Console.WriteLine($"Verified euTMPFont -> {verifiedEuTmpFont}");
    verifyManager.UnloadAll(true);
    return 0;
}

static int RestoreDialogueFonts(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == FontsSetShadowsOrkneyLightPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("fontSet").Get("euFont").Get("m_FileID").AsInt = 0;
    root.Get("fontSet").Get("euFont").Get("m_PathID").AsLong = OrkneyLightFontPathId;
    root.Get("fontSet").Get("euTMPFont").Get("m_FileID").AsInt = 0;
    root.Get("fontSet").Get("euTMPFont").Get("m_PathID").AsLong = OrkneyLightSdfPathId;

    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Restored original dialogue font set in: {assetPath}");
    Console.WriteLine($"Backup:  {backupPath}");
    return 0;
}

static int AddResponseFallback(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == OrkneyLightSdfPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    var fallbackTemplate = root.Get("m_FallbackFontAssetTable").Get("Array");
    var legacyFallbackTemplate = root.Get("fallbackFontAssets").Get("Array");
    root.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
    root.Get("m_SourceFontFile").Get("m_PathID").AsLong = OrkneyLightFontPathId;

    fallbackTemplate.Children = new List<AssetTypeValueField>
    {
        CreateTmpFontPPtr(PtSansRegularSdfPathId)
    };

    legacyFallbackTemplate.Children = new List<AssetTypeValueField>
    {
        CreateTmpFontPPtr(PtSansRegularSdfPathId)
    };

    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Added PTSans fallback to: {assetPath}");
    Console.WriteLine($"Backup:  {backupPath}");
    return 0;
}

static int RepairOrkneySourceFont(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == OrkneyLightSdfPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
    root.Get("m_SourceFontFile").Get("m_PathID").AsLong = OrkneyLightFontPathId;

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Repaired Orkney source font in: {assetPath}");
    return 0;
}

static int RepairPtSansSourceFont(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == PtSansRegularSdfPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
    root.Get("m_SourceFontFile").Get("m_PathID").AsLong = PtSansRegularFontPathId;
    root.Get("m_AtlasPopulationMode").AsInt = 1;

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Repaired PTSans source font in: {assetPath}");
    return 0;
}

static int PatchResponseTemplateFont(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == ResponseButtonLabelPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_fontAsset").Get("m_FileID").AsInt = 4;
    root.Get("m_fontAsset").Get("m_PathID").AsLong = PtSansRegularSdfPathId;
    root.Get("m_sharedMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_sharedMaterial").Get("m_PathID").AsLong = 0;
    root.Get("m_fontMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_fontMaterial").Get("m_PathID").AsLong = 0;
    root.Get("m_baseMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_baseMaterial").Get("m_PathID").AsLong = 0;

    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Patched response template font to PTSans-Regular SDF in: {assetPath}");
    Console.WriteLine($"Backup:  {backupPath}");
    return 0;
}

static int PatchResponseFontSet(string assetPath)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == FontsSetShadowsOrkneyRegularPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("fontSet").Get("euTMPFont").Get("m_FileID").AsInt = 0;
    root.Get("fontSet").Get("euTMPFont").Get("m_PathID").AsLong = PtSansRegularSdfPathId;

    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Patched response font set to PTSans-Regular SDF in: {assetPath}");
    Console.WriteLine($"Backup:  {backupPath}");
    return 0;
}

static int PatchShadowsJournalFonts(string sharedAssets0Path, string managedDir)
{
    // Mirror Coteries for the main dialogue body font: keep Orkney as the
    // primary face, but give its TMP asset a PT Sans fallback for Polish
    // glyphs such as ń/ż that are missing in the shipped atlas.
    RepairTmpFontSource(sharedAssets0Path, OrkneyLightSdfPathId, OrkneyLightFontPathId, true, managedDir);
    AddTmpFontFallback(sharedAssets0Path, OrkneyLightSdfPathId, OrkneyLightFontPathId, PtSansRegularSdfPathId, managedDir);
    PatchFontSet(sharedAssets0Path, FontsSetShadowsOrkneyLightPathId, OrkneyLightFontPathId, OrkneyLightSdfPathId, managedDir);
    RepairTmpFontSource(sharedAssets0Path, GandhiSansRegularSdfPathId, GandhiSansRegularFontPathId, true, managedDir);
    AddTmpFontFallback(sharedAssets0Path, GandhiSansRegularSdfPathId, GandhiSansRegularFontPathId, PtSansRegularSdfPathId, managedDir);
    AddLegacyFontFallback(sharedAssets0Path, OrkneyBoldFontPathId, PtSansRegularFontPathId);
    AddLegacyFontFallback(sharedAssets0Path, OrkneyRegularFontPathId, PtSansRegularFontPathId);
    AddLegacyFontFallback(sharedAssets0Path, Bodoni72BoldFontPathId, PtSansRegularFontPathId);
    AddLegacyFontFallback(sharedAssets0Path, CinzelRegularFontPathId, PtSansRegularFontPathId);
    AddLegacyFontFallback(sharedAssets0Path, GandhiSansRegularFontPathId, PtSansRegularFontPathId);
    AddLegacyFontFallback(sharedAssets0Path, OrkneyLightFontPathId, PtSansRegularFontPathId);
    AddLegacyFontFallback(sharedAssets0Path, OrkneyMediumFontPathId, PtSansRegularFontPathId);
    Console.WriteLine($"Patched Shadows journal fonts in: {sharedAssets0Path}");
    return 0;
}

static int PatchShadowsResponseFonts(string sharedAssets0Path, string sharedAssets1Path, string managedDir)
{
    // Mirror the Coteries setup for response labels: use PT Sans for both the
    // legacy Text and TMP variants, and steer the runtime font receivers to
    // the same Polish-safe slot.
    RepairTmpFontSource(sharedAssets0Path, PtSansRegularSdfPathId, PtSansRegularFontPathId, true, managedDir);
    PatchFontSet(sharedAssets0Path, FontsSetShadowsOrkneyRegularPathId, PtSansRegularFontPathId, PtSansRegularSdfPathId, managedDir);
    PatchLegacyTextComponentFont(sharedAssets1Path, ResponseLegacyTextPathId, PtSansRegularFontPathId, managedDir);
    PatchTmpComponentFont(sharedAssets1Path, ResponseButtonLabelPathId, PtSansRegularSdfPathId, managedDir);
    PatchIntField(sharedAssets1Path, ResponseLegacyFontReceiverPathId, "fontShadowsName", 4, managedDir);
    PatchIntField(sharedAssets1Path, ResponseTmpFontReceiverPathId, "fontShadowsName", 4, managedDir);
    Console.WriteLine($"Patched Shadows response fonts in: {sharedAssets1Path}");
    return 0;
}

static int PatchShadowsDialogueFonts(string levelPath, string managedDir)
{
    var manager = CreateManager(managedDir);
    var sharedAssets0FileId = -1;

    try
    {
        var inst = manager.LoadAssetsFile(levelPath, false);
        for (var i = 0; i < inst.file.Metadata.Externals.Count; i++)
        {
            var external = inst.file.Metadata.Externals[i];
            var candidate = external.PathName;
            if (string.IsNullOrWhiteSpace(candidate))
                candidate = external.OriginalPathName;
            if (string.IsNullOrWhiteSpace(candidate))
                candidate = external.VirtualAssetPathName;
            if (string.IsNullOrWhiteSpace(candidate))
                continue;

            var fileName = Path.GetFileName(candidate.Replace("archive:/", string.Empty));
            if (string.Equals(fileName, "sharedassets0.assets", StringComparison.OrdinalIgnoreCase))
            {
                sharedAssets0FileId = i + 1;
                break;
            }
        }
    }
    finally
    {
        manager.UnloadAll(true);
    }

    if (sharedAssets0FileId <= 0)
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono referencji do sharedassets0.assets w: {levelPath}");
        return 1;
    }

    PatchTmpComponentFontExternal(levelPath, DialogueTextTmpPathId, sharedAssets0FileId, PtSansRegularSdfPathId, managedDir);
    PatchTmpComponentFontExternal(levelPath, DialogueSizerTmpPathId, sharedAssets0FileId, PtSansRegularSdfPathId, managedDir);
    Console.WriteLine($"Patched Shadows dialogue TMP fonts in: {levelPath}");
    return 0;
}

static int PatchShadowsJournalComponents(string sharedAssets3Path, string managedDir)
{
    // Mirror the response fix: keep the description on TMP and point it to
    // a broader Latin TMP asset. The in-game PTSans atlas still drops some
    // Polish glyphs in the lexicon description (notably Ś/ń).
    PatchLegacyTextComponentFont(sharedAssets3Path, ShadowsJournalDescriptionLegacyTextPathId, PtSansRegularFontPathId, managedDir);
    PatchByteField(sharedAssets3Path, ShadowsJournalDescriptionLegacyTextPathId, "m_Enabled", 0, managedDir);
    PatchTmpComponentFont(sharedAssets3Path, ShadowsJournalTraitLineTmpPathId, PtSansRegularSdfPathId, managedDir);
    PatchTmpComponentFontExternal(sharedAssets3Path, ShadowsJournalDescriptionTmpPathId, ResourcesAssetsFileId, LiberationSansSdfFallbackPathId, managedDir);
    PatchByteField(sharedAssets3Path, ShadowsJournalDescriptionTmpPathId, "m_Enabled", 1, managedDir);
    PatchRectTransformAnchoredX(sharedAssets3Path, ShadowsJournalHeaderTextRectTransform1PathId, 60f, managedDir);
    PatchRectTransformAnchoredX(sharedAssets3Path, ShadowsJournalHeaderTextRectTransform2PathId, 60f, managedDir);
    Console.WriteLine($"Patched Shadows journal TMP components in: {sharedAssets3Path}");
    return 0;
}

static int PatchShadowsJournalReceiver(string sharedAssets3Path, string managedDir)
{
    PatchIntField(sharedAssets3Path, ShadowsJournalTextFontReceiver1PathId, "fontShadowsName", 4, managedDir);
    PatchIntField(sharedAssets3Path, ShadowsJournalTextFontReceiver2PathId, "fontShadowsName", 4, managedDir);
    PatchIntField(sharedAssets3Path, ShadowsJournalTraitLineFontReceiverPathId, "fontShadowsName", 4, managedDir);
    PatchByteField(sharedAssets3Path, ShadowsJournalDescriptionFontReceiverPathId, "m_Enabled", 0, managedDir);
    Console.WriteLine($"Patched Shadows journal font receiver in: {sharedAssets3Path}");
    return 0;
}

static int PatchShadowsJournalFontsCommand(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetShadowsPaths(gameRoot);
    return PatchShadowsJournalFonts(paths.SharedAssets0Path, paths.ManagedDir);
}

static int PatchShadowsDialogueFontsCommand(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetShadowsPaths(gameRoot);
    return PatchShadowsDialogueFonts(Path.Combine(paths.DataDir, "level3"), paths.ManagedDir);
}

static int PatchShadowsResponseFontsCommand(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetShadowsPaths(gameRoot);
    return PatchShadowsResponseFonts(paths.SharedAssets0Path, paths.SharedAssets1Path, paths.ManagedDir);
}

static int PatchShadowsJournalComponentsCommand(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetShadowsPaths(gameRoot);
    return PatchShadowsJournalComponents(paths.SharedAssets3Path, paths.ManagedDir);
}

static int PatchShadowsJournalReceiverCommand(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetShadowsPaths(gameRoot);
    return PatchShadowsJournalReceiver(paths.SharedAssets3Path, paths.ManagedDir);
}

static AssetTypeValueField CreateTmpFontPPtr(long pathId)
{
    var fileIdTemplate = new AssetTypeTemplateField
    {
        Name = "m_FileID",
        Type = "int",
        ValueType = AssetValueType.Int32,
        HasValue = true
    };

    var pathIdTemplate = new AssetTypeTemplateField
    {
        Name = "m_PathID",
        Type = "SInt64",
        ValueType = AssetValueType.Int64,
        HasValue = true
    };

    var pptrTemplate = new AssetTypeTemplateField
    {
        Name = "data",
        Type = "PPtr<$TMP_FontAsset>",
        ValueType = AssetValueType.None,
        HasValue = false,
        Children = new List<AssetTypeTemplateField> { fileIdTemplate, pathIdTemplate }
    };

    return new AssetTypeValueField
    {
        TemplateField = pptrTemplate,
        Value = new AssetTypeValue(false),
        Children = new List<AssetTypeValueField>
        {
            new()
            {
                TemplateField = fileIdTemplate,
                Value = new AssetTypeValue(0),
                Children = new List<AssetTypeValueField>(),
                IsDummy = false
            },
            new()
            {
                TemplateField = pathIdTemplate,
                Value = new AssetTypeValue(pathId),
                Children = new List<AssetTypeValueField>(),
                IsDummy = false
            }
        },
        IsDummy = false
    };
}

static AssetTypeValueField CreateTmpFontPPtrExternal(int fileId, long pathId)
{
    var field = CreateTmpFontPPtr(pathId);
    field.Children[0].AsInt = fileId;
    field.Children[1].AsLong = pathId;
    return field;
}

static AssetTypeValueField CreateFontPPtr(long pathId)
{
    var fileIdTemplate = new AssetTypeTemplateField
    {
        Name = "m_FileID",
        Type = "int",
        ValueType = AssetValueType.Int32,
        HasValue = true
    };

    var pathIdTemplate = new AssetTypeTemplateField
    {
        Name = "m_PathID",
        Type = "SInt64",
        ValueType = AssetValueType.Int64,
        HasValue = true
    };

    var pptrTemplate = new AssetTypeTemplateField
    {
        Name = "data",
        Type = "PPtr<$Font>",
        ValueType = AssetValueType.None,
        HasValue = false,
        Children = new List<AssetTypeTemplateField> { fileIdTemplate, pathIdTemplate }
    };

    return new AssetTypeValueField
    {
        TemplateField = pptrTemplate,
        Value = new AssetTypeValue(false),
        Children = new List<AssetTypeValueField>
        {
            new()
            {
                TemplateField = fileIdTemplate,
                Value = new AssetTypeValue(0),
                Children = new List<AssetTypeValueField>(),
                IsDummy = false
            },
            new()
            {
                TemplateField = pathIdTemplate,
                Value = new AssetTypeValue(pathId),
                Children = new List<AssetTypeValueField>(),
                IsDummy = false
            }
        },
        IsDummy = false
    };
}

static Dictionary<string, string> BuildBaseMenuTranslations()
{
    return new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["MENU_EXIT"] = "Wyjście",
        ["MENU_SAVEEXIT"] = "Zapisz i wyjdź",
        ["MENU_BACK"] = "Wstecz",
        ["MENU_LOAD"] = "Wczytaj",
        ["MENU_NEWGAME"] = "Nowa gra",
        ["MENU_ACCEPT"] = "Potwierdź",
        ["MENU_SETTINGS"] = "Ustawienia",
        ["MENU_CREDITS"] = "Twórcy",
        ["MENU_CONTINUE"] = "Dalej",
        ["MENU_YES"] = "Tak",
        ["MENU_NO"] = "Nie",
        ["MENU_EMPTY"] = "Puste",
        ["MENU_CHOOSESAVESLOT"] = "Wybierz slot zapisu",
        ["MENU_NIGHT"] = "Noc:",
        ["CREDITS_HOLDTOSKIP"] = "Przytrzymaj, aby pominąć",
        ["SETTINGS_TEXT"] = "Tekst",
        ["SETTINGS_VIDEO"] = "Wideo",
        ["SETTINGS_AUDIO"] = "Dźwięk",
        ["SETTINGS_CONTROLS"] = "Sterowanie",
        ["TEXT_TEXTSIZE"] = "rozmiar tekstu",
        ["TEXT_TEXTSIZE_SMALL"] = "mały",
        ["TEXT_TEXTSIZE_MEDIUM"] = "średni",
        ["TEXT_TEXTSIZE_BIG"] = "duży",
        ["TEXT_TYPINGSPEED"] = "szybkość pisania",
        ["TEXT_TYPINGSPEED_SLOW"] = "wolna",
        ["TEXT_TYPINGSPEED_STANDARD"] = "standardowa",
        ["TEXT_TYPINGSPEED_FAST"] = "szybka",
        ["TEXT_DIALOGUEOPTIONSMIDDLE"] = "opcje dialogowe pośrodku",
        ["VIDEO_RESOLUTION"] = "rozdzielczość:",
        ["VIDEO_DYNAMICBACKGROUNDS"] = "dynamiczne tła",
        ["VIDEO_FULLSCREEN"] = "pełny ekran",
        ["AUDIO_MASTERVOL"] = "głośność główna",
        ["AUDIO_EFFECTSVOL"] = "głośność efektów",
        ["AUDIO_MUSICVOL"] = "głośność muzyki",
        ["AUDIO_AMBIENCEVOL"] = "głośność otoczenia",
        ["CONTROLS_CONFIRM"] = "potwierdź",
        ["CONTROLS_PAUSEMENU"] = "menu pauzy",
        ["CONTROLS_BACK"] = "wstecz",
        ["CONTROLS_LOG"] = "dziennik",
        ["NEWGAME_OVERWRITE"] = "Nadpisać zapis?",
        ["NEWGAME_CHOOSECLAN"] = "Wybierz klan",
        ["NEWGAME_BRUJAH"] = "Brujah",
        ["NEWGAME_TOREADOR"] = "Toreador",
        ["NEWGAME_VENTRUE"] = "Ventrue",
        ["NEWGAME_BRUJAH_DESC"] = "Buntownicy występują przeciw władzy i wściekle sprzeciwiają się autorytetom. Tej nocy dołączy do nich niepozorny mężczyzna o wielkich ideach.",
        ["NEWGAME_TOREADOR_DESC"] = "Diwy szukają dreszczu sztuki, romansu i okrucieństwa pośród zastygłego nie-życia. Tej nocy dołączy do nich udręczony artysta.",
        ["NEWGAME_VENTRUE_DESC"] = "Arystokratyczni Błękitnokrwiści ucieleśniają bogactwo, suwerenność i kontrolę. Tej nocy dołączy do nich wysoko postawiony menedżer korporacyjny.",
        ["NEWGAME_NAME"] = "Imię",
        ["NEWGAME_CHOOSENAME"] = "Wybierz imię",
        ["NEWGAME_BRUJAH_NAME"] = "Eric",
        ["NEWGAME_TOREADOR_NAME"] = "Lamar",
        ["NEWGAME_VENTRUE_NAME"] = "Amanda",
        ["LOG_LOG"] = "Dziennik",
        ["DICTIONARY_NEW"] = "Nowe",
        ["DICTIONARY_UNREAD"] = "Nieprzeczytane",
        ["DICTIONARY_ALL"] = "Wszystko",
        ["CONTROLS_DICTIONARY"] = "leksykon",
        ["DICTIONARY_DICTIONARY"] = "Leksykon",
        ["GAMEOVER"] = "Koniec gry",
        ["MAP_REST"] = "Odpocznij",
        ["GAMEOVER_SHADOWS"] = "Koniec gry",
        ["SETTINGS_BACK"] = "Wstecz",
        ["SETTINGS_APPLY"] = "Zastosuj",
        ["TEXT_LANGUAGE"] = "Język",
        ["CONTROLS_SKIP"] = "pomiń",
        ["LANGUAGE_ENG"] = "Angielski",
        ["LANGUAGE_RUS"] = "Rosyjski",
        ["LANGUAGE_FR"] = "Polski",
        ["LANGUAGE_PT"] = "Portugalski",
        ["LANGUAGE_CN"] = "Chiński",
        ["LANGUAGE_IT"] = "Włoski"
    };
}

static Dictionary<string, string> BuildShadowsMenuTranslations()
{
    var translations = BuildBaseMenuTranslations();
    translations["NEWGAME_NAME_WARNING"] = "Wpisz imię bohaterki.";
    translations["MAP_REST_WARNING"] = "Odpoczynek zakończy noc. Kontynuować?";
    translations["TRAITS_SECTION"] = "Cechy charakteru Julii";
    translations["DICTIONARY_UPDATEDPOPUP"] = "Nowy wpis w leksykonie";
    translations["TRAIT_UPDATEDPOPUP"] = "Nowa cecha Julii";
    return translations;
}

static Dictionary<string, string> BuildShadowsNativePlMenuTranslations()
{
    var translations = BuildShadowsMenuTranslations();
    translations["LANGUAGE_FR"] = "Francuski";
    return translations;
}

static Dictionary<string, string> BuildCoteriesMenuTranslations()
{
    var translations = BuildBaseMenuTranslations();
    translations["NEWGAME_NAME_WARNING"] = "Dozwolone są tylko litery A-Z, a-z oraz cyfry 0-9.";
    translations["MAP_REST_WARNING"] = "Musisz odpocząć.";
    translations["TRAITS_SECTION"] = "Cechy postaci";
    translations["DICTIONARY_UPDATEDPOPUP"] = "Zaktualizowano leksykon";
    translations["TRAIT_UPDATEDPOPUP"] = "Zaktualizowano cechę";
    return translations;
}

static Dictionary<string, string> BuildCoteriesNativePlMenuTranslations()
{
    var translations = BuildCoteriesMenuTranslations();
    translations["MENU_NEXT"] = "Dalej";
    translations["MENU_OPTIONS"] = "Opcje";
    translations["MENU_CONTROLS"] = "Sterowanie";
    translations["MENU_STARTNEWGAME_LABEL"] = "Rozpocznij nową grę";
    translations["MENU_STARTNEWGAME_CONFIRMATION"] = "Czy na pewno chcesz rozpocząć nową grę?";
    translations["MENU_QUITGAME_LABEL"] = "Wyjdź z gry";
    translations["MENU_QUITGAME_CONFIRMATION"] = "Czy na pewno chcesz wyjść z gry?";
    translations["OPTIONS_QUALITY"] = "Jakość";
    translations["OPTIONS_RESOLUTION"] = "Rozdzielczość";
    translations["OPTIONS_MUSIC_VOL"] = "Głośność muzyki";
    translations["OPTIONS_SFX_VOL"] = "Głośność efektów";
    translations["OPTIONS_LANGUAGE"] = "Język";
    translations["OPTIONS_FREE_AIM"] = "Swobodne celowanie";
    translations["OPTIONS_QUALITY_VERYLOW"] = "Bardzo niska";
    translations["OPTIONS_QUALITY_LOW"] = "Niska";
    translations["OPTIONS_QUALITY_MEDIUM"] = "Średnia";
    translations["OPTIONS_QUALITY_HIGH"] = "Wysoka";
    translations["OPTIONS_QUALITY_VERYHIGH"] = "Bardzo wysoka";
    translations["LANGUAGE_FR"] = "Francuski";
    return translations;
}

static int PatchMenuUiFrench(string assemblyPath)
{
    var translations = BuildShadowsMenuTranslations();
    return PatchMenuUiFrenchInternal(assemblyPath, translations);
}

static int PatchShadowsMenuUiFrench(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetShadowsPaths(gameRoot);
    return PatchMenuUiFrench(paths.FirstpassAssemblyPath);
}

static int PatchShadowsMenuUiNativePl(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-shadows-menu-ui-pl <shadows-game-root>");
        return 1;
    }

    var assemblyPath = Path.Combine(args[0], ShadowsDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");
    return PatchGoogle2uLanguageColumnsInternal(
        assemblyPath,
        "Google2u.MenuUITranslations",
        BuildShadowsNativePlMenuTranslations(),
        8);
}

static int PatchShadowsGoogle2uFrench(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var translationDir = GetShadowsTranslationDir(gameRoot);
    var paths = GetShadowsPaths(gameRoot);

    var patchJobs = new[]
    {
        new
        {
            TypeName = "Google2u.ShadowsActorNamesTranslations",
            InputPath = Path.Combine(translationDir, "shadows_actor_names_overrides.tsv")
        },
        new
        {
            TypeName = "Google2u.ShadowsDictionaryDatabaseTranslations",
            InputPath = Path.Combine(translationDir, "shadows_dictionary_overrides.tsv")
        },
        new
        {
            TypeName = "Google2u.ShadowsQuestTranslations",
            InputPath = Path.Combine(translationDir, "shadows_quests_overrides.tsv")
        },
        new
        {
            TypeName = "Google2u.OtherTranslations",
            InputPath = Path.Combine(translationDir, "shadows_other_overrides.tsv")
        }
    };

    var failures = 0;
    foreach (var job in patchJobs)
    {
        if (!File.Exists(job.InputPath))
        {
            Console.Error.WriteLine($"OSTRZEŻENIE: Brak pliku źródłowego dla {job.TypeName}: {job.InputPath}");
            failures++;
            continue;
        }

        var translations = LoadGoogle2uPolishTranslations(job.InputPath);
        var result = PatchGoogle2uFrPlInternal(paths.FirstpassAssemblyPath, job.TypeName, translations);
        if (result != 0)
            failures++;
    }

    return failures == 0 ? 0 : 1;
}

static int PatchShadowsGoogle2uNativePl(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-shadows-google2u-pl <shadows-game-root>");
        return 1;
    }

    var gameRoot = TryResolveShadowsGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var translationDir = GetShadowsTranslationDir(gameRoot);
    var paths = GetShadowsPaths(gameRoot);

    var patchJobs = new[]
    {
        new
        {
            TypeName = "Google2u.ShadowsActorNamesTranslations",
            InputPath = Path.Combine(translationDir, "shadows_actor_names_overrides.tsv")
        },
        new
        {
            TypeName = "Google2u.ShadowsDictionaryDatabaseTranslations",
            InputPath = Path.Combine(translationDir, "shadows_dictionary_overrides.tsv")
        },
        new
        {
            TypeName = "Google2u.ShadowsQuestTranslations",
            InputPath = Path.Combine(translationDir, "shadows_quests_overrides.tsv")
        },
        new
        {
            TypeName = "Google2u.OtherTranslations",
            InputPath = Path.Combine(translationDir, "shadows_other_overrides.tsv")
        }
    };

    var failures = 0;
    foreach (var job in patchJobs)
    {
        if (!File.Exists(job.InputPath))
        {
            Console.Error.WriteLine($"OSTRZEŻENIE: Brak pliku źródłowego dla {job.TypeName}: {job.InputPath}");
            failures++;
            continue;
        }

        var translations = LoadGoogle2uPolishTranslations(job.InputPath);
        var result = PatchGoogle2uLanguageColumnsInternal(paths.FirstpassAssemblyPath, job.TypeName, translations, 8);
        if (result != 0)
            failures++;
    }

    return failures == 0 ? 0 : 1;
}

static int PatchMenuUiFrenchInternal(string assemblyPath, Dictionary<string, string> translations)
{
    return PatchGoogle2uLanguageColumnsInternal(
        assemblyPath,
        "Google2u.MenuUITranslations",
        translations,
        2,
        8);
}

static int PatchCoteriesLexiconFrench(string[] args)
{
    if (args.Length < 1) return 1;

    var gameRoot = args[0];
    var translationDir = GetCoteriesTranslationDir(gameRoot);
    var lexiconPath = Path.Combine(Path.GetDirectoryName(translationDir) ?? gameRoot, "localization_lexicon.md");
    var lexicon = LoadLexiconMap(lexiconPath);

    var assemblyPath = Path.Combine(gameRoot, CoteriesDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");

    // We assume Coteries uses 'Google2u.DictionaryDatabaseTranslations' for the lexicon.
    // Index 2 is FR, Index 8 is PL in the standard 11-column Google2u layout.
    return PatchGoogle2uFrPlInternal(assemblyPath, "Google2u.DictionaryDatabaseTranslations", lexicon);
}

static int PatchGoogle2uFrPlInternal(string assemblyPath, string fullTypeName, Dictionary<string, string> translations)
{
    return PatchGoogle2uLanguageColumnsInternal(assemblyPath, fullTypeName, translations, 2, 8);
}

static int PatchGoogle2uLanguageColumnsInternal(
    string assemblyPath,
    string fullTypeName,
    Dictionary<string, string> translations,
    params int[] targetColumnIndexes)
{
    var backupPath = assemblyPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assemblyPath, backupPath);

    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var type = assembly.MainModule.Types.FirstOrDefault(t => t.FullName == fullTypeName);
    if (type == null)
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono klasy {fullTypeName} w {assemblyPath}");
        return 1;
    }

    var ctor = type.Methods.First(m => m.Name == ".ctor");
    var instructions = ctor.Body.Instructions.Where(i => i.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr).ToList();
    var strings = instructions.Select(i => i.Operand as string ?? string.Empty).ToList();

    if (!TryFindGoogle2uDataBlock(strings, translations.Keys, out var dataStart, out var rowCount))
    {
        Console.Error.WriteLine($"OSTRZEŻENIE: Nie udało się wykryć bloku danych Google2u dla {fullTypeName}.");
        return 1;
    }

    var updated = 0;
    for (var row = 0; row < rowCount; row++)
    {
        var offset = dataStart + row * 11;
        if (offset + 10 >= strings.Count) break;

        var key = strings[offset];
        if (!translations.TryGetValue(key, out var polish))
            continue;

        foreach (var targetColumnIndex in targetColumnIndexes.Distinct().Where(index => index >= 1 && index <= 10))
            instructions[offset + targetColumnIndex].Operand = polish;
        updated++;
    }

    var tempPath = assemblyPath + ".tmp";
    using var outputStream = new MemoryStream();
    assembly.Write(outputStream);
    assembly.Dispose();

    File.WriteAllBytes(tempPath, outputStream.ToArray());
    GC.Collect();
    GC.WaitForPendingFinalizers();
    File.Copy(tempPath, assemblyPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Patched {updated} rows in {fullTypeName} ({DescribeGoogle2uColumns(targetColumnIndexes)}) in: {assemblyPath}");
    return 0;
}

static string DescribeGoogle2uColumns(IEnumerable<int> targetColumnIndexes)
{
    var names = targetColumnIndexes
        .Distinct()
        .Select(index => index switch
        {
            1 => "EN",
            2 => "FR",
            3 => "DE",
            4 => "IT",
            5 => "ES",
            6 => "RU",
            7 => "PT",
            8 => "PL",
            9 => "JP",
            10 => "CN",
            _ => $"col{index}"
        })
        .ToArray();

    return names.Length == 0 ? "no-target-columns" : string.Join("/", names);
}

static bool TryFindGoogle2uDataBlock(IReadOnlyList<string> strings, IEnumerable<string> knownKeys, out int dataStart, out int rowCount)
{
    var knownKeySet = new HashSet<string>(knownKeys.Where(key => !string.IsNullOrWhiteSpace(key)), StringComparer.Ordinal);
    foreach (var firstKeyIndex in Enumerable.Range(0, strings.Count))
    {
        var candidate = strings[firstKeyIndex];
        if (!knownKeySet.Contains(candidate))
            continue;

        var repeatedIndex = -1;
        for (var i = firstKeyIndex + 1; i < strings.Count; i++)
        {
            if (strings[i] == candidate)
            {
                repeatedIndex = i;
                break;
            }
        }

        if (repeatedIndex < 0)
            continue;

        var candidateRowCount = repeatedIndex - firstKeyIndex;
        if (candidateRowCount <= 0)
            continue;

        var samplesToCheck = Math.Min(candidateRowCount, 5);
        var matchingSampleRows = 0;
        for (var row = 0; row < samplesToCheck; row++)
        {
            var offset = repeatedIndex + row * 11;
            if (offset >= strings.Count)
                break;

            if (knownKeySet.Contains(strings[offset]))
                matchingSampleRows++;
        }

        if (matchingSampleRows == samplesToCheck && repeatedIndex + ((candidateRowCount - 1) * 11) + 10 < strings.Count)
        {
            dataStart = repeatedIndex;
            rowCount = candidateRowCount;
            return true;
        }
    }

    if (TryFindGoogle2uDataBlockLoose(strings, knownKeySet, out dataStart, out rowCount))
        return true;

    dataStart = 0;
    rowCount = 0;
    return false;
}

static bool TryFindGoogle2uDataBlockLoose(IReadOnlyList<string> strings, HashSet<string> knownKeySet, out int dataStart, out int rowCount)
{
    foreach (var firstKeyIndex in Enumerable.Range(0, strings.Count))
    {
        var candidate = strings[firstKeyIndex];
        if (!knownKeySet.Contains(candidate))
            continue;

        var repeatedIndex = -1;
        for (var i = firstKeyIndex + 1; i < strings.Count; i++)
        {
            if (strings[i] == candidate)
            {
                repeatedIndex = i;
                break;
            }
        }

        if (repeatedIndex < 0)
            continue;

        var candidateRowCount = 0;
        for (var offset = repeatedIndex; offset + 10 < strings.Count; offset += 11)
        {
            if (!knownKeySet.Contains(strings[offset]))
                break;

            candidateRowCount++;
        }

        if (candidateRowCount > 0)
        {
            dataStart = repeatedIndex;
            rowCount = candidateRowCount;
            return true;
        }
    }

    dataStart = 0;
    rowCount = 0;
    return false;
}

static int PatchCoteriesMenuUiFrench(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-coteries-menu-ui-fr <coteries-game-root>");
        return 1;
    }

    var assemblyPath = Path.Combine(args[0], CoteriesDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");
    return PatchMenuUiFrenchInternal(assemblyPath, BuildCoteriesMenuTranslations());
}

static int PatchCoteriesMenuUiNativePl(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-coteries-menu-ui-pl <coteries-game-root>");
        return 1;
    }

    var assemblyPath = Path.Combine(args[0], CoteriesDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");
    var translations = BuildCoteriesNativePlMenuTranslations();
    var failures = 0;

    if (PatchGoogle2uLanguageColumnsInternal(assemblyPath, "Google2u.Translations", translations, 8) != 0)
        failures++;
    if (PatchGoogle2uLanguageColumnsInternal(assemblyPath, "Google2u.MenuUITranslations", translations, 8) != 0)
        failures++;

    return failures == 0 ? 0 : 1;
}

static int PatchCoteriesGoogle2uFrench(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-coteries-google2u-fr <coteries-game-root>");
        return 1;
    }

    var gameRoot = args[0];
    var translationDir = GetCoteriesTranslationDir(gameRoot);
    var assemblyPath = Path.Combine(gameRoot, CoteriesDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");

    var patchJobs = new[]
    {
        new
        {
            TypeName = "Google2u.ActorNamesTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "ActorNamesTranslations.tsv")
        },
        new
        {
            TypeName = "Google2u.DictionaryDatabaseTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "DictionaryDatabaseTranslations.tsv")
        },
        new
        {
            TypeName = "Google2u.QuestsTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "QuestsTranslations.tsv")
        },
        new
        {
            TypeName = "Google2u.OtherTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "OtherTranslations.tsv")
        }
    };

    var failures = 0;
    foreach (var job in patchJobs)
    {
        if (!File.Exists(job.InputPath))
        {
            Console.Error.WriteLine($"OSTRZEŻENIE: Brak pliku źródłowego dla {job.TypeName}: {job.InputPath}");
            failures++;
            continue;
        }

        var translations = LoadGoogle2uPolishTranslations(job.InputPath);
        var result = PatchGoogle2uFrPlInternal(assemblyPath, job.TypeName, translations);
        if (result != 0)
            failures++;
    }

    return failures == 0 ? 0 : 1;
}

static int PatchCoteriesGoogle2uNativePl(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-coteries-google2u-pl <coteries-game-root>");
        return 1;
    }

    var gameRoot = args[0];
    var translationDir = GetCoteriesTranslationDir(gameRoot);
    var assemblyPath = Path.Combine(gameRoot, CoteriesDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");

    var patchJobs = new[]
    {
        new
        {
            TypeName = "Google2u.ActorNamesTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "ActorNamesTranslations.tsv")
        },
        new
        {
            TypeName = "Google2u.DictionaryDatabaseTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "DictionaryDatabaseTranslations.tsv")
        },
        new
        {
            TypeName = "Google2u.QuestsTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "QuestsTranslations.tsv")
        },
        new
        {
            TypeName = "Google2u.OtherTranslations",
            InputPath = Path.Combine(translationDir, "coteries_dll_scan", "OtherTranslations.tsv")
        }
    };

    var failures = 0;
    foreach (var job in patchJobs)
    {
        if (!File.Exists(job.InputPath))
        {
            Console.Error.WriteLine($"OSTRZEŻENIE: Brak pliku źródłowego dla {job.TypeName}: {job.InputPath}");
            failures++;
            continue;
        }

        var translations = LoadGoogle2uPolishTranslations(job.InputPath);
        var result = PatchGoogle2uLanguageColumnsInternal(assemblyPath, job.TypeName, translations, 8);
        if (result != 0)
            failures++;
    }

    return failures == 0 ? 0 : 1;
}

static int PatchCoteriesHardcodedUi(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetCoteriesPaths(gameRoot);
    if (paths == null) return 1;

    Console.WriteLine("Zastosowanie patcha imion postaci i interfejsu (Coteries)...");

    var uiMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        // --- Actor Names ---
        ["Agathon"] = "Agathon",
        ["Aisling"] = "Aisling",
        ["Adelaide Davis"] = "Adelaida Davis",
        ["Benoit"] = "Benoit",
        ["Boss Callihan"] = "Szef Callihan",
        ["Callihan"] = "Callihan",
        ["D'Angelo"] = "D'Angelo",
        ["Hope"] = "Hope",
        ["Kaiser"] = "Kaiser",
        ["Newman"] = "Newman",
        ["Panhard"] = "Panhard",
        ["Prince Panhard"] = "Książę Panhard",
        ["Qadir"] = "Qadir",
        ["Raoul"] = "Raoul",
        ["Sophie"] = "Sophie",
        ["Tamika"] = "Tamika",
        ["Torque"] = "Torque",
        ["Valerie"] = "Valerie",
        ["Vince"] = "Vince",

        // --- Shared Types ---
        ["Bartender"] = "Barman",
        ["Bouncer"] = "Bramkarz",
        ["Brute"] = "Oprych",
        ["Child"] = "Dziecko",
        ["Concierge"] = "Konsjerż",
        ["Creature"] = "Stworzenie",
        ["Directeur"] = "Kierownik",
        ["Girl"] = "Dziewczyna",
        ["Hoodlum"] = "Chuligan",
        ["Man"] = "Mężczyzna",
        ["Man 1"] = "Mężczyzna 1",
        ["Man 2"] = "Mężczyzna 2",
        ["Manager"] = "Kierownik",
        ["Police Officer"] = "Policjant",
        ["Priest"] = "Ksiądz",
        ["The Priest"] = "Ksiądz",
        ["Proprietor"] = "Właściciel",
        ["Skateur"] = "Skater",
        ["Inconnu"] = "Inconnu",
        ["Stranger"] = "Nieznajomy",
        ["Tennis Player"] = "Tenisista",
        ["Tutorial"] = "Samouczek",
        ["Voice"] = "Głos",
        ["Waiter"] = "Kelner",
        ["Waitress"] = "Barmanka",
        ["Woman"] = "Kobieta",

        // --- Key Terms ---
        ["The Hunger"] = "Głód",
        ["Ghouls"] = "Ghule",
        ["Masquerade"] = "Maskarada",
        ["Camarilla"] = "Camarilla",
        ["Anarchs"] = "Anarchoci",
        ["Kindred"] = "Spokrewnieni",
        ["Sire"] = "Stwórca",
        ["Prince"] = "Książę",
        ["Elysium"] = "Elizjum",

        // --- Basic UI ---
        ["New Game"] = "Nowa Gra",
        ["Continue"] = "Kontynuuj",
        ["Load Game"] = "Wczytaj Grę",
        ["Settings"] = "Ustawienia",
        ["Credits"] = "Twórcy",
        ["Exit"] = "Wyjście",
        ["Back"] = "Wstecz",
        ["Accept"] = "Akceptuj",
        ["Yes"] = "Tak",
        ["No"] = "Nie",
        ["None"] = "Brak",
        ["Empty"] = "Puste",
        ["Save and Exit"] = "Zapisz i wyjdź",
        ["Are you sure?"] = "Czy jesteś pewien?",
        ["Choose Save Slot"] = "Wybierz slot zapisu"
    };

    var replacementsByType = new Dictionary<string, Dictionary<string, string>>
    {
        ["Google2u.Translations"] = uiMap,
        ["Google2u.ActorNamesTranslations"] = uiMap,
        ["Google2u.MenuUITranslations"] = uiMap,
        ["Google2u.OtherTranslations"] = uiMap,
        ["Google2u.QuestsTranslations"] = uiMap
    };

    return PatchAssemblyStringLiterals(paths.FirstpassAssemblyPath, replacementsByType);
}

static int PatchCoteriesSharedAssets2Fallbacks(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-coteries-sharedassets2-fallbacks <coteries-game-root>");
        return 1;
    }

    var paths = GetCoteriesPaths(args[0]);
    var sharedAssets2Path = Path.Combine(paths.DataDir, "sharedassets2.assets");

    var replacements = new Dictionary<long, Dictionary<string, string>>
    {
        [51] = new()
        {
            ["description"] = "Postać należąca do klanu Brujah."
        },
        [52] = new()
        {
            ["description"] = "Postać należąca do klanu Toreador."
        },
        [53] = new()
        {
            ["description"] = "Postać należąca do klanu Ventrue."
        },
        [54] = new()
        {
            ["description"] = "Buntownicy występują przeciw władzy i wściekle sprzeciwiają się autorytetom. Tej nocy dołączy do nich niepozorny mężczyzna o wielkich ideach."
        },
        [56] = new()
        {
            ["description"] = "Diwy szukają dreszczu sztuki, romansu i okrucieństwa pośród zastygłego nie-życia. Tej nocy dołączy do nich udręczony artysta."
        },
        [57] = new()
        {
            ["description"] = "Arystokratyczni Błękitnokrwiści ucieleśniają bogactwo, suwerenność i kontrolę. Tej nocy dołączy do nich wysoko postawiony menedżer korporacyjny."
        },
        [58] = new()
        {
            ["description"] = "Pozazmysłowa percepcja, wyostrzona świadomość i przeczucia."
        },
        [59] = new()
        {
            ["description"] = "Nadnaturalna szybkość i refleks."
        },
        [60] = new()
        {
            ["description"] = "Kontrola umysłu sprawowana za pomocą przeszywającego spojrzenia."
        },
        [61] = new()
        {
            ["description"] = "Nieludzka wytrzymałość, zdolna oprzeć się nawet ogniowi i światłu słonecznemu."
        },
        [62] = new()
        {
            ["description"] = "Dyscyplina nadludzkiej siły i fizycznej mocy."
        },
        [63] = new()
        {
            ["description"] = "Zdolność przyciągania, wpływania na innych i kontrolowania emocji."
        }
    };

    var updated = 0;
    foreach (var assetReplacement in replacements)
    {
        foreach (var fieldReplacement in assetReplacement.Value)
        {
            PatchAssetStringField(sharedAssets2Path, assetReplacement.Key, fieldReplacement.Key, fieldReplacement.Value, paths.ManagedDir);
            updated++;
        }
    }

    Console.WriteLine($"Patched {updated} sharedassets2 fallback strings in: {sharedAssets2Path}");
    return 0;
}

static List<string[]> ReadGoogle2uRows(string assemblyPath, string fullTypeName)
{
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var type = assembly.MainModule.Types.First(t => t.FullName == fullTypeName);
    var ctor = type.Methods.First(m => m.Name == ".ctor");
    var strings = ctor.Body.Instructions
        .Where(i => i.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr)
        .Select(i => i.Operand as string ?? string.Empty)
        .ToList();

    var firstKeyIndex = strings.FindIndex(s =>
        s.StartsWith("DIC_", StringComparison.Ordinal) ||
        s.StartsWith("MQ", StringComparison.Ordinal) ||
        s.StartsWith("NIGHT", StringComparison.Ordinal) ||
        s.StartsWith("HUNGER", StringComparison.Ordinal) ||
        s.StartsWith("ACTOR_", StringComparison.Ordinal) ||
        s.StartsWith("TRAIT_", StringComparison.Ordinal) ||
        s.StartsWith("LQ_", StringComparison.Ordinal));
    if (firstKeyIndex < 0)
        throw new InvalidOperationException($"No dictionary keys found in {fullTypeName}.");

    var firstKey = strings[firstKeyIndex];
    var dataStart = strings.FindIndex(firstKeyIndex + 1, s => s == firstKey);
    if (dataStart < 0)
        throw new InvalidOperationException($"Dictionary data block not found in {fullTypeName}.");

    var rowCount = dataStart - firstKeyIndex;
    var rows = new List<string[]>(rowCount);
    for (var row = 0; row < rowCount; row++)
    {
        var offset = dataStart + row * 11;
        if (offset + 10 >= strings.Count)
            throw new InvalidOperationException($"Unexpected end of data while reading {fullTypeName}.");

        var rowData = new string[11];
        for (var col = 0; col < 11; col++)
            rowData[col] = strings[offset + col];

        rows.Add(rowData);
    }

    return rows;
}

static int ExportShadowsDictionary(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: export-shadows-dictionary <output-tsv>");
        return 1;
    }

    var outputPath = Path.GetFullPath(args[0]);
    var assemblyPath = Path.Combine(Environment.CurrentDirectory, ShadowsDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");
    var rows = ReadGoogle2uRows(assemblyPath, "Google2u.ShadowsDictionaryDatabaseTranslations");

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false));
    writer.WriteLine("Key\tEN\tFR\tPL");
    foreach (var row in rows)
    {
        writer.WriteLine($"{EscapeTsv(row[0])}\t{EscapeTsv(row[1])}\t{EscapeTsv(row[2])}\t{EscapeTsv(row[8])}");
    }

    Console.WriteLine($"Exported {rows.Count} Shadows dictionary rows to: {outputPath}");
    return 0;
}

static int PatchShadowsDictionary(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-shadows-dictionary <input-tsv>");
        return 1;
    }

    var inputPath = Path.GetFullPath(args[0]);
    if (!File.Exists(inputPath))
        throw new FileNotFoundException("Dictionary TSV not found.", inputPath);

    var translations = File.ReadLines(inputPath)
        .Skip(1)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(ParseSimpleTsv)
        .Where(parts => parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[0]))
        .Select(parts =>
        {
            var polish = parts.Length >= 4 ? parts[3] : parts[1];
            return new { Key = parts[0], Polish = polish };
        })
        .Where(x => !string.IsNullOrWhiteSpace(x.Polish))
        .ToDictionary(x => x.Key, x => x.Polish, StringComparer.Ordinal);

    var assemblyPath = Path.Combine(Environment.CurrentDirectory, ShadowsDataDirName, "Managed", "Assembly-CSharp-firstpass.dll");
    var backupPath = assemblyPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assemblyPath, backupPath);

    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var type = assembly.MainModule.Types.First(t => t.FullName == "Google2u.ShadowsDictionaryDatabaseTranslations");
    var ctor = type.Methods.First(m => m.Name == ".ctor");
    var instructions = ctor.Body.Instructions.Where(i => i.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr).ToList();
    var strings = instructions.Select(i => i.Operand as string ?? string.Empty).ToList();

    var firstKeyIndex = strings.FindIndex(s => s.StartsWith("DIC_", StringComparison.Ordinal));
    if (firstKeyIndex < 0)
        throw new InvalidOperationException("No dictionary keys found.");

    var firstKey = strings[firstKeyIndex];
    var dataStart = strings.FindIndex(firstKeyIndex + 1, s => s == firstKey);
    if (dataStart < 0)
        throw new InvalidOperationException("Dictionary data block not found.");

    var rowCount = dataStart - firstKeyIndex;
    var updated = 0;
    for (var row = 0; row < rowCount; row++)
    {
        var offset = dataStart + row * 11;
        var key = strings[offset];
        if (!translations.TryGetValue(key, out var polish))
            continue;

        instructions[offset + 2].Operand = polish; // FR slot used as PL in-game
        instructions[offset + 8].Operand = polish; // PL slot for consistency
        updated++;
    }

    var tempPath = assemblyPath + ".tmp";
    using var outputStream = new MemoryStream();
    assembly.Write(outputStream);
    assembly.Dispose();

    File.WriteAllBytes(tempPath, outputStream.ToArray());
    File.Copy(tempPath, assemblyPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Patched {updated} Shadows dictionary FR/PL rows in: {assemblyPath}");
    Console.WriteLine($"Backup: {backupPath}");
    return 0;
}

static string EscapeTsv(string value) => value.Replace("\t", " ").Replace("\r\n", "\\n").Replace("\n", "\\n").Replace("\r", "\\n");

static string[] ParseSimpleTsv(string line) => line.Split('\t');

static int ExportGoogle2uTable(string[] args)
{
    if (args.Length != 3)
    {
        Console.Error.WriteLine("Usage: export-google2u-table <assembly-path> <full-type-name> <output-tsv>");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var fullTypeName = args[1];
    var outputPath = Path.GetFullPath(args[2]);
    var rows = ReadGoogle2uRows(assemblyPath, fullTypeName);

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false));
    writer.WriteLine("Key\tEN\tFR\tDE\tIT\tES\tRU\tPT\tPL\tJP\tCN");
    foreach (var row in rows)
    {
        writer.WriteLine(string.Join('\t', row.Select(EscapeTsv)));
    }

    Console.WriteLine($"Exported {rows.Count} rows from {fullTypeName} to: {outputPath}");
    return 0;
}

static int PatchGoogle2uFrPl(string[] args)
{
    if (args.Length != 3)
    {
        Console.Error.WriteLine("Usage: patch-google2u-fr-pl <assembly-path> <full-type-name> <input-tsv>");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var fullTypeName = args[1];
    var inputPath = Path.GetFullPath(args[2]);
    if (!File.Exists(inputPath))
        throw new FileNotFoundException("Overrides TSV not found.", inputPath);

    var translations = LoadGoogle2uPolishTranslations(inputPath);
    return PatchGoogle2uFrPlInternal(assemblyPath, fullTypeName, translations);
}

static Dictionary<string, string> LoadGoogle2uPolishTranslations(string inputPath)
{
    var lines = File.ReadLines(inputPath)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .ToList();

    if (lines.Count == 0)
        return new Dictionary<string, string>(StringComparer.Ordinal);

    var header = ParseSimpleTsv(lines[0])
        .Select(NormalizeTsvCell)
        .ToArray();
    var keyIndex = Array.FindIndex(header, h => string.Equals(h, "Key", StringComparison.OrdinalIgnoreCase));
    var polishIndex = Array.FindIndex(header, h => string.Equals(h, "Polish", StringComparison.OrdinalIgnoreCase) ||
                                                   string.Equals(h, "PL", StringComparison.OrdinalIgnoreCase));

    if (keyIndex >= 0 && polishIndex >= 0)
    {
        return lines
            .Skip(1)
            .Select(ParseSimpleTsv)
            .Where(parts => parts.Length > Math.Max(keyIndex, polishIndex))
            .Select(parts => new
            {
                Key = NormalizeTsvCell(parts[keyIndex]),
                Polish = parts[polishIndex].Replace("\\n", "\n")
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.Key) && !string.IsNullOrWhiteSpace(x.Polish))
            .ToDictionary(x => x.Key, x => x.Polish, StringComparer.Ordinal);
    }

    return lines
        .Skip(1)
        .Select(ParseSimpleTsv)
        .Where(parts => parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[0]) && !string.IsNullOrWhiteSpace(parts[1]))
        .ToDictionary(parts => NormalizeTsvCell(parts[0]), parts => parts[1].Replace("\\n", "\n"), StringComparer.Ordinal);
}

static string NormalizeTsvCell(string value)
{
    return value.TrimStart('\uFEFF').Trim().Trim('"');
}

static int DumpGoogle2uTypes(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: dump-google2u-types <assembly-path> [name-filter]");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var filter = args.Length >= 2 ? args[1] : string.Empty;
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    foreach (var type in assembly.MainModule.Types.OrderBy(t => t.FullName))
    {
        if (!type.FullName.Contains("Google2u", StringComparison.OrdinalIgnoreCase))
            continue;

        if (!string.IsNullOrWhiteSpace(filter) &&
            type.FullName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
        {
            continue;
        }

        Console.WriteLine(type.FullName);
    }

    return 0;
}

static int PatchAssemblyStringLiterals(string assemblyPath, IReadOnlyDictionary<string, Dictionary<string, string>> replacementsByType)
{
    var backupPath = assemblyPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assemblyPath, backupPath);

    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    var assemblyBytes = File.ReadAllBytes(assemblyPath);
    using var assemblyStream = new MemoryStream(assemblyBytes);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyStream, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var updated = 0;
    foreach (var type in assembly.MainModule.Types)
    {
        if (!replacementsByType.TryGetValue(type.FullName, out var replacements))
            continue;

        foreach (var method in type.Methods.Where(m => m.HasBody))
        {
            foreach (var instruction in method.Body.Instructions.Where(i => i.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr))
            {
                if (instruction.Operand is not string value)
                    continue;

                if (!replacements.TryGetValue(value, out var replacement))
                    continue;

                instruction.Operand = replacement;
                updated++;
            }
        }
    }

    var tempPath = assemblyPath + ".tmp";
    using var outputStream = new MemoryStream();
    assembly.Write(outputStream);

    File.WriteAllBytes(tempPath, outputStream.ToArray());
    File.Copy(tempPath, assemblyPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Patched {updated} hardcoded UI strings in: {assemblyPath}");
    Console.WriteLine($"Backup: {backupPath}");
    return 0;
}

static int DumpGoogle2uStrings(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: dump-google2u-strings <assembly-path> <type-name-fragment>");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var typeFilter = args[1];
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var matches = assembly.MainModule.Types
        .Where(t => t.FullName.Contains("Google2u", StringComparison.OrdinalIgnoreCase) &&
                    t.FullName.IndexOf(typeFilter, StringComparison.OrdinalIgnoreCase) >= 0)
        .OrderBy(t => t.FullName)
        .ToList();

    if (matches.Count == 0)
    {
        Console.Error.WriteLine($"No Google2u types matched '{typeFilter}'.");
        return 1;
    }

    foreach (var type in matches)
    {
        Console.WriteLine($"[{type.FullName}]");
        foreach (var method in type.Methods.Where(m => m.HasBody))
        {
            Console.WriteLine($"  <{method.Name}>");
            foreach (var instruction in method.Body.Instructions.Where(i => i.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr))
            {
                if (instruction.Operand is string value)
                    Console.WriteLine($"    {value}");
            }
        }
    }

    return 0;
}

static int DumpAssemblyTypes(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: dump-assembly-types <assembly-path> [name-filter]");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var filter = args.Length >= 2 ? args[1] : string.Empty;
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    foreach (var type in assembly.MainModule.Types.OrderBy(t => t.FullName))
    {
        if (!string.IsNullOrWhiteSpace(filter) &&
            type.FullName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
        {
            continue;
        }

        Console.WriteLine(type.FullName);
    }

    return 0;
}

static int DumpAssemblyStrings(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: dump-assembly-strings <assembly-path> <type-name-fragment>");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var typeFilter = args[1];
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var matches = assembly.MainModule.Types
        .Where(t => t.FullName.IndexOf(typeFilter, StringComparison.OrdinalIgnoreCase) >= 0)
        .OrderBy(t => t.FullName)
        .ToList();

    if (matches.Count == 0)
    {
        Console.Error.WriteLine($"No types matched '{typeFilter}'.");
        return 1;
    }

    foreach (var type in matches)
    {
        Console.WriteLine($"[{type.FullName}]");
        foreach (var method in type.Methods.Where(m => m.HasBody))
        {
            Console.WriteLine($"  <{method.Name}>");
            foreach (var instruction in method.Body.Instructions.Where(i => i.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr))
            {
                if (instruction.Operand is string value)
                    Console.WriteLine($"    {value}");
            }
        }
    }

    return 0;
}

static int DumpMethodIl(string[] args)
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: dump-method-il <assembly-path> <type-name-fragment> <method-name>");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var typeFilter = args[1];
    var methodName = args[2];
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var type = assembly.MainModule.Types
        .FirstOrDefault(t => string.Equals(t.Name, typeFilter, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(t.FullName, typeFilter, StringComparison.OrdinalIgnoreCase)) ??
               assembly.MainModule.Types
        .FirstOrDefault(t => t.FullName.IndexOf(typeFilter, StringComparison.OrdinalIgnoreCase) >= 0);
    if (type is null)
    {
        Console.Error.WriteLine($"No type matched '{typeFilter}'.");
        return 1;
    }

    var method = type.Methods.FirstOrDefault(m => string.Equals(m.Name, methodName, StringComparison.OrdinalIgnoreCase));
    if (method is null || !method.HasBody)
    {
        Console.Error.WriteLine($"Method '{methodName}' not found in '{type.FullName}'.");
        return 1;
    }

    Console.WriteLine($"[{type.FullName}::{method.Name}]");
    foreach (var instruction in method.Body.Instructions)
    {
        var operand = instruction.Operand switch
        {
            null => string.Empty,
            MethodReference mr => mr.FullName,
            FieldReference fr => fr.FullName,
            TypeReference tr => tr.FullName,
            ParameterDefinition pd => pd.Name,
            Mono.Cecil.Cil.VariableDefinition vd => $"V_{vd.Index}",
            Mono.Cecil.Cil.Instruction target => $"IL_{target.Offset:x4}",
            Mono.Cecil.Cil.Instruction[] targets => string.Join(", ", targets.Select(t => $"IL_{t.Offset:x4}")),
            _ => instruction.Operand.ToString() ?? string.Empty
        };

        Console.WriteLine($"IL_{instruction.Offset:x4}: {instruction.OpCode} {operand}".TrimEnd());
    }

    return 0;
}

static int DumpEnumValues(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: dump-enum-values <assembly-path> <enum-name-fragment>");
        return 1;
    }

    var assemblyPath = Path.GetFullPath(args[0]);
    var enumFilter = args[1];
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var enums = assembly.MainModule.Types
        .SelectMany(t => FlattenTypes(t))
        .Where(t => t.IsEnum && t.FullName.IndexOf(enumFilter, StringComparison.OrdinalIgnoreCase) >= 0)
        .OrderBy(t => t.FullName)
        .ToList();

    if (enums.Count == 0)
    {
        Console.Error.WriteLine($"No enums matched '{enumFilter}'.");
        return 1;
    }

    foreach (var enumType in enums)
    {
        Console.WriteLine($"[{enumType.FullName}]");
        foreach (var field in enumType.Fields.Where(f => !f.IsSpecialName))
        {
            var constant = field.Constant?.ToString() ?? "?";
            Console.WriteLine($"  {constant}\t{field.Name}");
        }
    }

    return 0;
}

static int InspectCoteriesLanguageSetup(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: inspect-coteries-language-setup <coteries-game-root> [output-md]");
        return 1;
    }

    var paths = GetCoteriesPaths(args[0]);
    if (!IsValidShadowsGameRoot(paths.GameRoot))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry: {paths.DataDir}");
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry: {paths.DataDir}");
        return 1;
    }

    var outputPath = args.Length >= 2
        ? Path.GetFullPath(args[1])
        : Path.Combine(Environment.CurrentDirectory, TranslationWorkDirName, "coteries_native_pl_experiment", "notes", "coteries_native_pl_feasibility.md");
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var mainAssemblyPath = Path.Combine(paths.ManagedDir, "Assembly-CSharp.dll");
    var codeInfo = ReadCoteriesLanguageCodeInfo(mainAssemblyPath);
    var languageHits = new List<LanguageAssetScan>();
    var translationManagers = new List<TranslationManagerAssetScan>();
    var switchSettings = new List<SwitchLanguageSettingScan>();
    var xboxSupportedLists = new List<XboxSupportedLanguageScan>();
    var scriptInstances = new List<MonoBehaviourScriptInstanceScan>();

    foreach (var assetPath in GetCoteriesInspectionFiles(paths.DataDir))
    {
        ScanCoteriesLanguageAssetFile(paths.ManagedDir, assetPath, languageHits, translationManagers, switchSettings, xboxSupportedLists, scriptInstances);
    }

    using (var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false)))
    {
        writer.WriteLine("# Coteries native PL feasibility scan");
        writer.WriteLine();
        writer.WriteLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine($"Game root: `{paths.GameRoot}`");
        writer.WriteLine();

        writer.WriteLine("## Code");
        writer.WriteLine();
        writer.WriteLine($"- `TranslationManager.Language` enum values: `{string.Join(", ", codeInfo.EnumValues)}`");
        writer.WriteLine($"- `TranslationManager` serialized `LanguageSO` fields: `{string.Join(", ", codeInfo.FixedLanguageFields)}`");
        writer.WriteLine($"- `TranslationManager.get_Languages()` order: `{string.Join(" -> ", codeInfo.GetLanguagesOrder)}`");
        writer.WriteLine($"- `TranslationManager.GetSystemLanguage()` string tags: `{string.Join(", ", codeInfo.SystemLanguageStrings)}`");
        writer.WriteLine($"- `TranslationManager.GetTextPl()` present: `{codeInfo.HasGetTextPl}`");
        writer.WriteLine($"- Polish system-language auto-detection present: `{codeInfo.HandlesPolishSystemLanguage}`");
        writer.WriteLine();

        writer.WriteLine("## LanguageSO Assets");
        writer.WriteLine();
        if (languageHits.Count == 0)
        {
            writer.WriteLine("- No `LanguageSO` assets found.");
        }
        else
        {
            foreach (var hit in languageHits.OrderBy(h => h.FileName).ThenBy(h => h.PathId))
            {
                writer.WriteLine($"- `{hit.FileName}` `pathId={hit.PathId}` `{hit.Name}` | option=`{hit.OptionName}` | tag=`{hit.Tag}` | enum=`{hit.EnumValue}` | gendered=`{hit.Gendered}`");
            }
        }

        writer.WriteLine();
        writer.WriteLine("## TranslationManager Assets");
        writer.WriteLine();
        if (translationManagers.Count == 0)
        {
            writer.WriteLine("- No `TranslationManager` instances found.");
        }
        else
        {
            foreach (var hit in translationManagers.OrderBy(h => h.FileName).ThenBy(h => h.PathId))
            {
                writer.WriteLine($"### `{hit.FileName}` `pathId={hit.PathId}`");
                writer.WriteLine($"- `currentSelectedLanguage`: `{hit.CurrentSelectedLanguage}`");
                writer.WriteLine($"- `languages` serialized count: `{hit.SerializedLanguages.Count}`");
                writer.WriteLine($"- `languages` refs: `{string.Join(", ", hit.SerializedLanguages)}`");
                writer.WriteLine($"- fixed refs: `{string.Join(", ", hit.FixedLanguageRefs)}`");
                writer.WriteLine($"- top-level fields: `{string.Join(", ", hit.TopLevelFields)}`");
                writer.WriteLine();
            }
        }

        writer.WriteLine("## MonoBehaviour Script Instances");
        writer.WriteLine();
        if (scriptInstances.Count == 0)
        {
            writer.WriteLine("- No matching `MonoBehaviour` script instances found.");
        }
        else
        {
            foreach (var hit in scriptInstances.OrderBy(h => h.ScriptName).ThenBy(h => h.FileName).ThenBy(h => h.PathId))
            {
                writer.WriteLine($"- `{hit.ScriptName}` in `{hit.FileName}` `pathId={hit.PathId}` via `{hit.ScriptAssetFile}` (`{hit.ScriptAssembly}`)");
            }
        }

        writer.WriteLine("## SwitchLanguageSettings");
        writer.WriteLine();
        if (switchSettings.Count == 0)
        {
            writer.WriteLine("- No `SwitchLanguageSettings` instances found.");
        }
        else
        {
            foreach (var hit in switchSettings.OrderBy(h => h.LanguageId).ThenBy(h => h.FileName).ThenBy(h => h.PathId))
            {
                writer.WriteLine($"- `{hit.FileName}` `pathId={hit.PathId}` | languageID=`{hit.LanguageId}` | title=`{hit.TitleName}`");
            }
        }

        writer.WriteLine();
        writer.WriteLine("## XboxSupportedLanguages");
        writer.WriteLine();
        if (xboxSupportedLists.Count == 0)
        {
            writer.WriteLine("- No `XboxSupportedLanguages` instances found.");
        }
        else
        {
            foreach (var hit in xboxSupportedLists.OrderBy(h => h.FileName).ThenBy(h => h.PathId))
            {
                writer.WriteLine($"### `{hit.FileName}` `pathId={hit.PathId}` `{hit.Name}`");
                foreach (var entry in hit.Entries)
                {
                    writer.WriteLine($"- `{entry}`");
                }

                writer.WriteLine();
            }
        }

        var hasNativePolishLanguageAsset = languageHits.Any(hit =>
            hit.Tag.Equals("pl", StringComparison.OrdinalIgnoreCase) ||
            hit.OptionName.Equals("Polski", StringComparison.OrdinalIgnoreCase) ||
            hit.EnumValue.Equals("4", StringComparison.OrdinalIgnoreCase));
        var translationManagerMentionsPolishField = codeInfo.FixedLanguageFields.Any(field =>
            field.IndexOf("polish", StringComparison.OrdinalIgnoreCase) >= 0);
        var translationManagerInstanceExists = translationManagers.Count > 0 ||
            scriptInstances.Any(hit => hit.ScriptName.Equals("TranslationManager", StringComparison.OrdinalIgnoreCase));
        var serializedLanguagesState = translationManagers.Count > 0
            ? (translationManagers.Any(hit => hit.SerializedLanguages.Count > 0) ? "true" : "false")
            : (translationManagerInstanceExists ? "unresolved" : "not-found");
        var switchSettingsContainPl = switchSettings.Any(hit => hit.LanguageId == "4" ||
            hit.TitleName.IndexOf("pol", StringComparison.OrdinalIgnoreCase) >= 0);

        writer.WriteLine("## Verdict");
        writer.WriteLine();
        writer.WriteLine($"- Native Polish `LanguageSO` asset present: `{hasNativePolishLanguageAsset}`");
        writer.WriteLine($"- Dedicated `polishLanguage` field in `TranslationManager`: `{translationManagerMentionsPolishField}`");
        writer.WriteLine($"- `TranslationManager` instance located: `{translationManagerInstanceExists}`");
        writer.WriteLine($"- Serialized `languages` list already populated: `{serializedLanguagesState}`");
        writer.WriteLine($"- `SwitchLanguageSettings` already contains PL entry: `{switchSettingsContainPl}`");
        writer.WriteLine();
        writer.WriteLine("### Assessment");
        writer.WriteLine();

        if (hasNativePolishLanguageAsset && translationManagers.Any(hit => hit.SerializedLanguages.Count > 0))
        {
            writer.WriteLine("Polish looks partially wired already. The next experiment should focus on redirecting menu/settings data rather than replacing French.");
        }
        else
        {
            writer.WriteLine("Code and tables already support `_PL`, but the selectable language layer is incomplete.");
            writer.WriteLine("A separate Polish option will require at least one new `LanguageSO` entry plus wiring it into the runtime language list.");
            writer.WriteLine("If `languages` is not serialized, cannot be read, or is empty, a pure data patch is unlikely and an IL patch of `TranslationManager.get_Languages()` becomes the main path.");
            writer.WriteLine("Even with a working menu entry, `GetSystemLanguage()` still needs a `pl` / `polish` case for auto-detection.");
        }
    }

    Console.WriteLine($"Saved Coteries language setup report to: {outputPath}");
    return 0;
}

static int PatchCoteriesNativePolishOptionAssembly(
    string assemblyPath,
    string nativePolishOptionName,
    string languageTag,
    int languageEnumValue,
    bool isUsingGenderedLocalization)
{
    var backupPath = assemblyPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assemblyPath, backupPath);

    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);

    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var module = assembly.MainModule;
    var translationManagerType = module.Types.First(t => t.FullName == "TranslationManager");
    var languageSoType = module.Types.First(t => t.FullName == "LanguageSO");

    var cacheField = EnsureNativePolishLanguageField(translationManagerType, languageSoType);
    var helperMethod = EnsureNativePolishLanguageFactoryMethod(
        module,
        translationManagerType,
        languageSoType,
        cacheField,
        nativePolishOptionName,
        languageTag,
        languageEnumValue,
        isUsingGenderedLocalization);
    var getLanguagesMethod = translationManagerType.Methods.First(method => method.Name == "get_Languages");

    var patchedLanguagesMethod = PatchGetLanguagesWithNativePolish(module, translationManagerType, getLanguagesMethod, helperMethod);
    var patchedSettingsMenu = PatchSettingsMenuStartForNativeLanguages(module);

    var tempPath = assemblyPath + ".tmp";
    using var outputStream = new MemoryStream();
    assembly.Write(outputStream);
    assembly.Dispose();

    File.WriteAllBytes(tempPath, outputStream.ToArray());
    File.Copy(tempPath, assemblyPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Patched native Polish language option in: {assemblyPath}");
    Console.WriteLine($"Native Polish runtime label: {nativePolishOptionName}");
    Console.WriteLine($"Native Polish tag: {languageTag}");
    Console.WriteLine($"Native Polish enum/content source: {languageEnumValue}");
    Console.WriteLine($"Native Polish gendered localization: {isUsingGenderedLocalization}");
    Console.WriteLine($"Updated get_Languages: {patchedLanguagesMethod}");
    Console.WriteLine($"Updated SettingsMenu.Start null-guard: {patchedSettingsMenu}");
    return 0;
}

static int PatchOptionPickerFillWithOptionsInternal(string assemblyPath)
{
    var backupPath = assemblyPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assemblyPath, backupPath);

    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);

    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var module = assembly.MainModule;
    var optionPickerType = module.Types.First(t => t.FullName == "OptionPicker");
    var fillWithOptionsMethod = optionPickerType.Methods.First(method => method.Name == "FillWithOptions");
    var optionsTextIdField = optionPickerType.Fields.First(field => field.Name == "options_textID");
    var clearMethod = new MethodReference("Clear", module.TypeSystem.Void, optionsTextIdField.FieldType)
    {
        HasThis = true
    };

    if (fillWithOptionsMethod.Body.Instructions.Any(instruction =>
            instruction.Operand is FieldReference field && field.Name == "options_textID"))
    {
        Console.WriteLine($"OptionPicker.FillWithOptions already patched in: {assemblyPath}");
        return 0;
    }

    var il = fillWithOptionsMethod.Body.GetILProcessor();
    var firstRealInstruction = fillWithOptionsMethod.Body.Instructions.First();
    il.InsertBefore(firstRealInstruction, Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.InsertBefore(firstRealInstruction, Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, optionsTextIdField));
    il.InsertBefore(firstRealInstruction, Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Callvirt, clearMethod));

    var tempPath = assemblyPath + ".tmp";
    using var outputStream = new MemoryStream();
    assembly.Write(outputStream);
    assembly.Dispose();

    File.WriteAllBytes(tempPath, outputStream.ToArray());
    File.Copy(tempPath, assemblyPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Patched OptionPicker.FillWithOptions to clear runtime localization IDs in: {assemblyPath}");
    return 0;
}

static FieldDefinition EnsureNativePolishLanguageField(TypeDefinition translationManagerType, TypeDefinition languageSoType)
{
    var field = translationManagerType.Fields.FirstOrDefault(existing =>
        existing.Name == "nativePolishLanguage" &&
        existing.FieldType.FullName == languageSoType.FullName);
    if (field != null)
        return field;

    field = new FieldDefinition("nativePolishLanguage", FieldAttributes.Private, languageSoType);
    translationManagerType.Fields.Add(field);
    return field;
}

static MethodDefinition EnsureNativePolishLanguageFactoryMethod(
    ModuleDefinition module,
    TypeDefinition translationManagerType,
    TypeDefinition languageSoType,
    FieldDefinition cacheField,
    string nativePolishOptionName,
    string languageTag,
    int languageEnumValue,
    bool isUsingGenderedLocalization)
{
    var method = translationManagerType.Methods.FirstOrDefault(method =>
        method.Name == "GetOrCreateNativePolishLanguage" &&
        method.Parameters.Count == 0 &&
        method.ReturnType.FullName == languageSoType.FullName);

    var languageOptionNameField = languageSoType.Fields.First(field => field.Name == "languageOptionName");
    var languageTagField = languageSoType.Fields.First(field => field.Name == "languageTag");
    var languageEnumField = languageSoType.Fields.First(field => field.Name == "languageENUM");
    var genderedField = languageSoType.Fields.First(field => field.Name == "isUsingGenderedLocalization");

    var scriptableObjectType = languageSoType.BaseType.Resolve()!;
    var createInstanceDefinition = scriptableObjectType.Methods.First(method =>
        method.Name == "CreateInstance" &&
        method.HasGenericParameters &&
        method.Parameters.Count == 0);
    var createInstanceReference = module.ImportReference(createInstanceDefinition);
    var createPolishLanguageReference = new GenericInstanceMethod(createInstanceReference);
    createPolishLanguageReference.GenericArguments.Add(languageSoType);

    if (method is null)
    {
        method = new MethodDefinition(
            "GetOrCreateNativePolishLanguage",
            MethodAttributes.Private | MethodAttributes.HideBySig,
            languageSoType);
        translationManagerType.Methods.Add(method);
    }

    method.Body = new Mono.Cecil.Cil.MethodBody(method);

    var il = method.Body.GetILProcessor();
    var returnExisting = Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Nop);

    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, cacheField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Brtrue_S, returnExisting));

    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Call, createPolishLanguageReference));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Stfld, cacheField));

    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, cacheField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldstr, nativePolishOptionName));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Stfld, languageOptionNameField));

    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, cacheField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldstr, languageTag));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Stfld, languageTagField));

    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, cacheField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldc_I4, languageEnumValue));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Stfld, languageEnumField));

    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, cacheField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldc_I4, isUsingGenderedLocalization ? 1 : 0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Stfld, genderedField));

    il.Append(returnExisting);
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, cacheField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ret));
    return method;
}

static bool PatchGetLanguagesWithNativePolish(
    ModuleDefinition module,
    TypeDefinition translationManagerType,
    MethodDefinition getLanguagesMethod,
    MethodDefinition helperMethod)
{
    var languagesField = translationManagerType.Fields.First(field => field.Name == "languages");
    var constructorMethod = getLanguagesMethod.Body.Instructions
        .Select(instruction => instruction.Operand as MethodReference)
        .First(method => method is not null &&
                         method.Name == ".ctor" &&
                         method.DeclaringType.FullName.StartsWith("System.Collections.Generic.List`1", StringComparison.Ordinal));
    var addMethod = getLanguagesMethod.Body.Instructions
        .Select(instruction => instruction.Operand as MethodReference)
        .First(method => method is not null &&
                         method.Name == "Add" &&
                         method.DeclaringType.FullName.StartsWith("System.Collections.Generic.List`1", StringComparison.Ordinal) &&
                         method.FullName.Contains("Add(!0)", StringComparison.Ordinal));
    var builtInLanguageFields = new[]
    {
        "englishLanguage",
        "frenchLanguage",
        "portugueseLanguage",
        "russianLanguage",
        "chineseLanguage",
        "italianLanguage",
        "spanishLanguage",
        "germanLanguage"
    }
    .Select(name => translationManagerType.Fields.FirstOrDefault(field => field.Name == name))
    .Where(field => field is not null)
    .Cast<FieldDefinition>()
    .ToList();

    getLanguagesMethod.Body = new Mono.Cecil.Cil.MethodBody(getLanguagesMethod);
    getLanguagesMethod.Body.Instructions.Clear();
    getLanguagesMethod.Body.Variables.Clear();
    getLanguagesMethod.Body.ExceptionHandlers.Clear();
    var il = getLanguagesMethod.Body.GetILProcessor();

    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Newobj, constructorMethod));
    foreach (var builtInField in builtInLanguageFields)
    {
        il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Dup));
        il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
        il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, builtInField));
        il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Callvirt, addMethod));
    }
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Dup));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Call, helperMethod));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Callvirt, addMethod));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Stfld, languagesField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldfld, languagesField));
    il.Append(Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ret));
    return true;
}

static bool PatchSettingsMenuStartForNativeLanguages(ModuleDefinition module)
{
    var settingsMenuType = module.Types.First(type => type.FullName == "SettingsMenu");
    var startMethod = settingsMenuType.Methods.First(method => method.Name == "Start");
    var instructions = startMethod.Body.Instructions;

    var storeCurrentLanguage = instructions.FirstOrDefault(instruction =>
        (instruction.OpCode == Mono.Cecil.Cil.OpCodes.Stloc || instruction.OpCode == Mono.Cecil.Cil.OpCodes.Stloc_S) &&
        instruction.Previous?.Operand is MethodReference previousMethod &&
        previousMethod.Name == "get_Current" &&
        previousMethod.DeclaringType.FullName.Contains("Enumerator<LanguageSO>", StringComparison.Ordinal));
    if (storeCurrentLanguage is null || storeCurrentLanguage.Operand is not Mono.Cecil.Cil.VariableDefinition currentLanguageVariable)
        return false;

    var moveNextStart = instructions.SkipWhile(instruction => instruction != storeCurrentLanguage).FirstOrDefault(instruction =>
        (instruction.OpCode == Mono.Cecil.Cil.OpCodes.Ldloca || instruction.OpCode == Mono.Cecil.Cil.OpCodes.Ldloca_S) &&
        instruction.Next?.Operand is MethodReference nextMethod &&
        nextMethod.Name == "MoveNext" &&
        nextMethod.DeclaringType.FullName.Contains("Enumerator<LanguageSO>", StringComparison.Ordinal));
    if (moveNextStart is null)
        return false;

    if ((storeCurrentLanguage.Next?.OpCode == Mono.Cecil.Cil.OpCodes.Ldloc ||
         storeCurrentLanguage.Next?.OpCode == Mono.Cecil.Cil.OpCodes.Ldloc_S) &&
        object.Equals(storeCurrentLanguage.Next.Operand, currentLanguageVariable) &&
        (storeCurrentLanguage.Next.Next?.OpCode == Mono.Cecil.Cil.OpCodes.Brfalse ||
         storeCurrentLanguage.Next.Next?.OpCode == Mono.Cecil.Cil.OpCodes.Brfalse_S))
    {
        return false;
    }

    var il = startMethod.Body.GetILProcessor();
    var loadCurrentLanguage = Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Ldloc, currentLanguageVariable);
    var skipNullLanguage = Mono.Cecil.Cil.Instruction.Create(Mono.Cecil.Cil.OpCodes.Brfalse, moveNextStart);
    il.InsertAfter(storeCurrentLanguage, loadCurrentLanguage);
    il.InsertAfter(loadCurrentLanguage, skipNullLanguage);
    return true;
}

static CoteriesLanguageCodeInfo ReadCoteriesLanguageCodeInfo(string assemblyPath)
{
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(Path.GetDirectoryName(assemblyPath)!);
    using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters
    {
        ReadWrite = false,
        ReadSymbols = false,
        AssemblyResolver = resolver
    });

    var translationManagerType = assembly.MainModule.Types.First(t => t.FullName == "TranslationManager");
    var languageEnum = translationManagerType.NestedTypes.First(t => t.FullName == "TranslationManager/Language");
    var enumValues = languageEnum.Fields
        .Where(field => !field.IsSpecialName)
        .Select(field => $"{field.Name}={field.Constant}")
        .ToList();

    var fixedLanguageFields = translationManagerType.Fields
        .Where(field => field.FieldType.FullName == "LanguageSO")
        .Select(field => field.Name)
        .ToList();

    var getLanguagesOrder = translationManagerType.Methods
        .First(method => method.Name == "get_Languages")
        .Body.Instructions
        .Where(instruction => instruction.Operand is FieldReference field &&
                              field.DeclaringType.FullName == translationManagerType.FullName &&
                              field.FieldType.FullName == "LanguageSO" &&
                              field.Name != "languages")
        .Select(instruction => ((FieldReference)instruction.Operand!).Name)
        .Distinct()
        .ToList();

    var systemLanguageStrings = translationManagerType.Methods
        .First(method => method.Name == "GetSystemLanguage")
        .Body.Instructions
        .Where(instruction => instruction.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr &&
                              instruction.Operand is string)
        .Select(instruction => (string)instruction.Operand!)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var hasGetTextPl = translationManagerType.Methods.Any(method => method.Name == "GetTextPl");
    var handlesPolishSystemLanguage = systemLanguageStrings.Any(value =>
        value.Equals("pl", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("polish", StringComparison.OrdinalIgnoreCase));

    return new CoteriesLanguageCodeInfo(
        enumValues,
        fixedLanguageFields,
        getLanguagesOrder,
        systemLanguageStrings,
        hasGetTextPl,
        handlesPolishSystemLanguage);
}

static IEnumerable<string> GetCoteriesInspectionFiles(string dataDir)
{
    var orderedNames = new[]
    {
        "globalgamemanagers.assets",
        "resources.assets",
        "sharedassets0.assets",
        "sharedassets1.assets",
        "sharedassets2.assets",
        "sharedassets3.assets",
        "sharedassets4.assets",
        "sharedassets5.assets",
        "sharedassets6.assets",
        "level0",
        "level1",
        "level2",
        "level3",
        "level4",
        "level5",
        "level6"
    };

    foreach (var name in orderedNames)
    {
        var path = Path.Combine(dataDir, name);
        if (File.Exists(path))
            yield return path;
    }
}

static IEnumerable<string> GetReckoningInspectionFiles(string dataDir)
{
    var orderedNames = new[]
    {
        "globalgamemanagers.assets",
        "resources.assets",
        "sharedassets0.assets",
        "sharedassets1.assets",
        "sharedassets2.assets",
        "sharedassets3.assets",
        "sharedassets4.assets",
        "sharedassets5.assets",
        "sharedassets6.assets",
        "level0",
        "level1",
        "level2",
        "level3",
        "level4",
        "level5",
        "level6"
    };

    foreach (var name in orderedNames)
    {
        var path = Path.Combine(dataDir, name);
        if (File.Exists(path))
            yield return path;
    }
}

static void ScanCoteriesLanguageAssetFile(
    string managedDir,
    string assetPath,
    List<LanguageAssetScan> languageHits,
    List<TranslationManagerAssetScan> translationManagers,
    List<SwitchLanguageSettingScan> switchSettings,
    List<XboxSupportedLanguageScan> xboxSupportedLists,
    List<MonoBehaviourScriptInstanceScan> scriptInstances)
{
    var manager = CreateManager(managedDir);
    try
    {
        var inst = manager.LoadAssetsFile(assetPath, false);
        var fileName = Path.GetFileName(assetPath);
        var monoScriptCache = new Dictionary<string, Dictionary<long, MonoScriptAssetScan>>(StringComparer.OrdinalIgnoreCase);

        foreach (var info in inst.file.AssetInfos)
        {
            try
            {
                var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
                if (root is null)
                    continue;

                var name = TryGetString(root, "m_Name") ?? TryGetString(root, "name") ?? string.Empty;
                var topLevelFields = root.Children.Select(child => child.FieldName).Where(field => !string.IsNullOrWhiteSpace(field)).ToList();

                if (info.TypeId == 114)
                {
                    var scriptInfo = ResolveMonoScriptInfo(managedDir, assetPath, inst, root, monoScriptCache);
                    if (scriptInfo is not null &&
                        (scriptInfo.ClassName.Equals("TranslationManager", StringComparison.OrdinalIgnoreCase) ||
                         scriptInfo.ClassName.Equals("SwitchLanguageSettings", StringComparison.OrdinalIgnoreCase) ||
                         scriptInfo.ClassName.Equals("XboxSupportedLanguages", StringComparison.OrdinalIgnoreCase) ||
                         scriptInfo.ClassName.Equals("LanguageSO", StringComparison.OrdinalIgnoreCase)))
                    {
                        scriptInstances.Add(new MonoBehaviourScriptInstanceScan(
                            fileName,
                            info.PathId,
                            scriptInfo.ClassName,
                            scriptInfo.AssemblyName,
                            scriptInfo.AssetFileName));
                    }
                }

                if (TryGetField(root, "languageOptionName") is { } optionField &&
                    TryGetField(root, "languageTag") is { } tagField &&
                    TryGetField(root, "languageENUM") is { } enumField)
                {
                    languageHits.Add(new LanguageAssetScan(
                        fileName,
                        info.PathId,
                        name,
                        optionField.AsString,
                        tagField.AsString,
                        enumField.AsInt.ToString(),
                        TryGetField(root, "isUsingGenderedLocalization")?.AsBool.ToString() ?? string.Empty));
                }

                if (TryGetField(root, "currentSelectedLanguage") is { } currentLanguageField &&
                    TryGetField(root, "englishLanguage") is not null)
                {
                    var serializedLanguages = new List<string>();
                    if (TryGetField(root, "languages") is { } languagesField &&
                        TryGetField(languagesField, "Array") is { } languagesArray)
                    {
                        foreach (var child in languagesArray.Children)
                            serializedLanguages.Add(DescribePPtr(child));
                    }

                    var fixedLanguageRefs = new List<string>();
                    foreach (var fieldName in new[]
                    {
                        "englishLanguage",
                        "frenchLanguage",
                        "portugueseLanguage",
                        "russianLanguage",
                        "chineseLanguage",
                        "italianLanguage",
                        "spanishLanguage",
                        "germanLanguage"
                    })
                    {
                        if (TryGetField(root, fieldName) is { } refField)
                            fixedLanguageRefs.Add($"{fieldName}={DescribePPtr(refField)}");
                    }

                    translationManagers.Add(new TranslationManagerAssetScan(
                        fileName,
                        info.PathId,
                        currentLanguageField.AsInt.ToString(),
                        serializedLanguages,
                        topLevelFields,
                        fixedLanguageRefs));
                }

                if (TryGetField(root, "languageID") is { } languageIdField &&
                    TryGetField(root, "titleName") is { } titleField)
                {
                    switchSettings.Add(new SwitchLanguageSettingScan(
                        fileName,
                        info.PathId,
                        languageIdField.AsInt.ToString(),
                        titleField.AsString));
                }

                if (TryGetField(root, "supportedLanguages") is { } supportedLanguagesField &&
                    TryGetField(supportedLanguagesField, "Array") is { } supportedLanguagesArray)
                {
                    var entries = new List<string>();
                    foreach (var child in supportedLanguagesArray.Children)
                    {
                        var languageName = TryGetString(child, "languageName") ?? string.Empty;
                        var isEnabled = TryGetField(child, "isEnabled")?.AsBool.ToString() ?? string.Empty;
                        entries.Add($"{languageName} | enabled={isEnabled}");
                    }

                    xboxSupportedLists.Add(new XboxSupportedLanguageScan(
                        fileName,
                        info.PathId,
                        name,
                        entries));
                }
            }
            catch
            {
            }
        }
    }
    finally
    {
        manager.UnloadAll(true);
    }
}

static MonoScriptAssetScan? ResolveMonoScriptInfo(
    string managedDir,
    string assetPath,
    AssetsFileInstance inst,
    AssetTypeValueField monoBehaviourRoot,
    Dictionary<string, Dictionary<long, MonoScriptAssetScan>> monoScriptCache)
{
    var scriptField = TryGetField(monoBehaviourRoot, "m_Script");
    if (scriptField is null)
        return null;

    var fileId = TryGetField(scriptField, "m_FileID")?.AsInt;
    var pathId = TryGetField(scriptField, "m_PathID")?.AsLong;
    if (fileId is null || pathId is null || pathId.Value == 0)
        return null;

    var scriptAssetPath = ResolveExternalAssetPath(assetPath, inst, fileId.Value);
    if (scriptAssetPath is null)
        return null;

    if (!monoScriptCache.TryGetValue(scriptAssetPath, out var monoScripts))
    {
        monoScripts = LoadMonoScriptIndex(managedDir, scriptAssetPath);
        monoScriptCache[scriptAssetPath] = monoScripts;
    }

    return monoScripts.TryGetValue(pathId.Value, out var info) ? info : null;
}

static string? ResolveExternalAssetPath(string assetPath, AssetsFileInstance inst, int fileId)
{
    if (fileId == 0)
        return assetPath;

    var externalIndex = fileId - 1;
    if (externalIndex < 0 || externalIndex >= inst.file.Metadata.Externals.Count)
        return null;

    var external = inst.file.Metadata.Externals[externalIndex];
    var candidate = external.PathName;
    if (string.IsNullOrWhiteSpace(candidate))
        candidate = external.OriginalPathName;
    if (string.IsNullOrWhiteSpace(candidate))
        candidate = external.VirtualAssetPathName;
    if (string.IsNullOrWhiteSpace(candidate))
        return null;

    var fileName = Path.GetFileName(candidate.Replace("archive:/", string.Empty));
    return Path.Combine(Path.GetDirectoryName(assetPath)!, fileName);
}

static Dictionary<long, MonoScriptAssetScan> LoadMonoScriptIndex(string managedDir, string assetPath)
{
    var results = new Dictionary<long, MonoScriptAssetScan>();
    if (!File.Exists(assetPath))
        return results;

    var manager = CreateManager(managedDir);
    try
    {
        var inst = manager.LoadAssetsFile(assetPath, false);
        var fileName = Path.GetFileName(assetPath);

        foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 115))
        {
            try
            {
                var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
                if (root is null)
                    continue;

                results[info.PathId] = new MonoScriptAssetScan(
                    info.PathId,
                    fileName,
                    TryGetString(root, "m_Name") ?? string.Empty,
                    TryGetString(root, "m_ClassName") ?? string.Empty,
                    TryGetString(root, "m_AssemblyName") ?? string.Empty);
            }
            catch
            {
            }
        }
    }
    finally
    {
        manager.UnloadAll(true);
    }

    return results;
}

static string DescribePPtr(AssetTypeValueField field)
{
    var fileIdField = TryGetField(field, "m_FileID");
    var pathIdField = TryGetField(field, "m_PathID");
    if (fileIdField is null || pathIdField is null)
        return TryDescribeValue(field).Trim();

    return $"file:{fileIdField.AsInt} path:{pathIdField.AsLong}";
}

static string DescribeIntraFilePPtr(AssetsManager manager, AssetsFileInstance inst, AssetTypeValueField field)
{
    var fileIdField = TryGetField(field, "m_FileID");
    var pathIdField = TryGetField(field, "m_PathID");
    if (fileIdField is null || pathIdField is null)
        return TryDescribeValue(field).Trim();

    var fileId = fileIdField.AsInt;
    var pathId = pathIdField.AsLong;
    if (pathId == 0 || fileId != 0)
        return $"file:{fileId} path:{pathId}";

    try
    {
        var targetRoot = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField;
        var targetName = targetRoot is null
            ? string.Empty
            : (TryGetString(targetRoot, "m_Name") ?? TryGetString(targetRoot, "name") ?? string.Empty);
        return string.IsNullOrEmpty(targetName)
            ? $"file:{fileId} path:{pathId}"
            : $"file:{fileId} path:{pathId} name:'{targetName}'";
    }
    catch
    {
        return $"file:{fileId} path:{pathId}";
    }
}

static List<SettingsMenuInspection> ScanSettingsMenuInAsset(string managedDir, string assetPath)
{
    var results = new List<SettingsMenuInspection>();
    var manager = CreateManager(managedDir);
    try
    {
        var inst = manager.LoadAssetsFile(assetPath, false);
        var fileName = Path.GetFileName(assetPath);
        var monoScriptCache = new Dictionary<string, Dictionary<long, MonoScriptAssetScan>>(StringComparer.OrdinalIgnoreCase);

        foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
        {
            try
            {
                var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
                if (root is null)
                    continue;

                var scriptInfo = ResolveMonoScriptInfo(managedDir, assetPath, inst, root, monoScriptCache);
                if (scriptInfo is null || !scriptInfo.ClassName.Equals("SettingsMenu", StringComparison.OrdinalIgnoreCase))
                    continue;

                var pickers = new List<SettingsMenuPickerInspection>();
                foreach (var fieldName in new[]
                {
                    "dialogueTextSizePicker",
                    "typingSpeedPicker",
                    "resolutionPicker",
                    "languagePicker"
                })
                {
                    if (TryGetField(root, fieldName) is not { } pickerField)
                        continue;

                    pickers.Add(InspectOptionPickerReference(managedDir, assetPath, inst, pickerField, fieldName, monoScriptCache));
                }

                results.Add(new SettingsMenuInspection(
                    fileName,
                    info.PathId,
                    ResolveGameObjectName(managedDir, assetPath, inst, root, monoScriptCache),
                    pickers));
            }
            catch
            {
            }
        }
    }
    finally
    {
        manager.UnloadAll(true);
    }

    return results;
}

static SettingsMenuPickerInspection InspectOptionPickerReference(
    string managedDir,
    string assetPath,
    AssetsFileInstance inst,
    AssetTypeValueField pickerField,
    string fieldName,
    Dictionary<string, Dictionary<long, MonoScriptAssetScan>> monoScriptCache)
{
    var reference = DescribePPtr(pickerField);
    var fileId = TryGetField(pickerField, "m_FileID")?.AsInt ?? 0;
    var pathId = TryGetField(pickerField, "m_PathID")?.AsLong ?? 0;
    if (pathId == 0)
        return new SettingsMenuPickerInspection(fieldName, reference, string.Empty, string.Empty, "0", "0", string.Empty, string.Empty, string.Empty, string.Empty, "0");

    var targetAssetPath = ResolveExternalAssetPath(assetPath, inst, fileId);
    if (targetAssetPath is null || !File.Exists(targetAssetPath))
        return new SettingsMenuPickerInspection(fieldName, reference, string.Empty, string.Empty, "0", "0", string.Empty, string.Empty, string.Empty, string.Empty, "0");

    var manager = CreateManager(managedDir);
    try
    {
        var targetInst = manager.LoadAssetsFile(targetAssetPath, false);
        var targetInfo = targetInst.file.AssetInfos.FirstOrDefault(assetInfo => assetInfo.PathId == pathId);
        if (targetInfo is null)
            return new SettingsMenuPickerInspection(fieldName, reference, string.Empty, string.Empty, "0", "0", string.Empty, string.Empty, string.Empty, string.Empty, "0");

        var targetRoot = manager.GetExtAsset(targetInst, 0, targetInfo.PathId, false, AssetReadFlags.None).baseField;
        if (targetRoot is null)
            return new SettingsMenuPickerInspection(fieldName, reference, string.Empty, string.Empty, "0", "0", string.Empty, string.Empty, string.Empty, string.Empty, "0");

        var targetScript = ResolveMonoScriptInfo(managedDir, targetAssetPath, targetInst, targetRoot, monoScriptCache)?.ClassName ?? string.Empty;
        var targetGameObject = ResolveGameObjectName(managedDir, targetAssetPath, targetInst, targetRoot, monoScriptCache);
        var optionsCount = TryGetField(targetRoot, "options") is { } optionsField && TryGetField(optionsField, "Array") is { } optionsArray
            ? optionsArray.Children.Count.ToString()
            : "0";
        var textIdCount = TryGetField(targetRoot, "options_textID") is { } textIdField && TryGetField(textIdField, "Array") is { } textIdArray
            ? textIdArray.Children.Count.ToString()
            : "0";

        var sample = string.Empty;
        if (TryGetField(targetRoot, "options") is { } sampleOptionsField &&
            TryGetField(sampleOptionsField, "Array") is { } sampleArray &&
            sampleArray.Children.Count > 0)
        {
            sample = string.Join(", ", sampleArray.Children.Take(3).Select(child => child.AsString));
        }

        var textLabelRef = DescribeOptionalPPtr(targetRoot, "textLabel");
        var textLabelObject = ResolveReferencedGameObjectName(managedDir, targetAssetPath, targetInst, targetRoot, "textLabel", monoScriptCache);
        var highlightRef = DescribeOptionalPPtr(targetRoot, "highlight");
        var currentOption = TryGetField(targetRoot, "currentOption")?.AsInt.ToString() ?? "0";

        return new SettingsMenuPickerInspection(
            fieldName,
            reference,
            targetGameObject,
            targetScript,
            optionsCount,
            textIdCount,
            sample,
            textLabelRef,
            textLabelObject,
            highlightRef,
            currentOption);
    }
    catch
    {
        return new SettingsMenuPickerInspection(fieldName, reference, string.Empty, string.Empty, "0", "0", string.Empty, string.Empty, string.Empty, string.Empty, "0");
    }
    finally
    {
        manager.UnloadAll(true);
    }
}

static string DescribeOptionalPPtr(AssetTypeValueField root, string fieldName)
{
    return TryGetField(root, fieldName) is { } field ? DescribePPtr(field) : string.Empty;
}

static string ResolveReferencedGameObjectName(
    string managedDir,
    string assetPath,
    AssetsFileInstance inst,
    AssetTypeValueField componentRoot,
    string fieldName,
    Dictionary<string, Dictionary<long, MonoScriptAssetScan>> monoScriptCache)
{
    if (TryGetField(componentRoot, fieldName) is not { } referenceField)
        return string.Empty;

    var fileId = TryGetField(referenceField, "m_FileID")?.AsInt ?? 0;
    var pathId = TryGetField(referenceField, "m_PathID")?.AsLong ?? 0;
    if (pathId == 0)
        return string.Empty;

    var targetAssetPath = ResolveExternalAssetPath(assetPath, inst, fileId);
    if (targetAssetPath is null || !File.Exists(targetAssetPath))
        return string.Empty;

    var manager = CreateManager(managedDir);
    try
    {
        var targetInst = manager.LoadAssetsFile(targetAssetPath, false);
        var targetInfo = targetInst.file.AssetInfos.FirstOrDefault(assetInfo => assetInfo.PathId == pathId);
        if (targetInfo is null)
            return string.Empty;

        var targetRoot = manager.GetExtAsset(targetInst, 0, targetInfo.PathId, false, AssetReadFlags.None).baseField;
        if (targetRoot is null)
            return string.Empty;

        var componentObjectName = ResolveGameObjectName(managedDir, targetAssetPath, targetInst, targetRoot, monoScriptCache);
        if (!string.IsNullOrWhiteSpace(componentObjectName))
            return componentObjectName;

        return TryGetString(targetRoot, "m_Name") ?? TryGetString(targetRoot, "name") ?? string.Empty;
    }
    catch
    {
        return string.Empty;
    }
    finally
    {
        manager.UnloadAll(true);
    }
}

static string ResolveGameObjectName(
    string managedDir,
    string assetPath,
    AssetsFileInstance inst,
    AssetTypeValueField componentRoot,
    Dictionary<string, Dictionary<long, MonoScriptAssetScan>> monoScriptCache)
{
    var gameObjectField = TryGetField(componentRoot, "m_GameObject");
    if (gameObjectField is null)
        return string.Empty;

    var fileId = TryGetField(gameObjectField, "m_FileID")?.AsInt ?? 0;
    var pathId = TryGetField(gameObjectField, "m_PathID")?.AsLong ?? 0;
    if (pathId == 0)
        return string.Empty;

    var targetAssetPath = ResolveExternalAssetPath(assetPath, inst, fileId);
    if (targetAssetPath is null || !File.Exists(targetAssetPath))
        return string.Empty;

    var manager = CreateManager(managedDir);
    try
    {
        var targetInst = manager.LoadAssetsFile(targetAssetPath, false);
        var targetInfo = targetInst.file.AssetInfos.FirstOrDefault(assetInfo => assetInfo.PathId == pathId);
        if (targetInfo is null)
            return string.Empty;

        var targetRoot = manager.GetExtAsset(targetInst, 0, targetInfo.PathId, false, AssetReadFlags.None).baseField;
        if (targetRoot is null)
            return string.Empty;

        return TryGetString(targetRoot, "m_Name") ?? TryGetString(targetRoot, "name") ?? string.Empty;
    }
    catch
    {
        return string.Empty;
    }
    finally
    {
        manager.UnloadAll(true);
    }
}

static string ResolveIntraFileGameObjectName(AssetsManager manager, AssetsFileInstance inst, AssetTypeValueField componentRoot)
{
    var gameObjectField = TryGetField(componentRoot, "m_GameObject");
    var pathId = TryGetField(gameObjectField, "m_PathID")?.AsLong ?? 0;
    if (pathId == 0)
        return string.Empty;

    try
    {
        var targetRoot = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField;
        return targetRoot is null
            ? string.Empty
            : (TryGetString(targetRoot, "m_Name") ?? TryGetString(targetRoot, "name") ?? string.Empty);
    }
    catch
    {
        return string.Empty;
    }
}

static string? TryReadReckoningSettingsLanguage(string settingsPath)
{
    try
    {
        var root = JsonNode.Parse(File.ReadAllText(settingsPath)) as JsonObject;
        var data = root?["_data"] as JsonArray;
        if (data is null)
            return null;

        foreach (var entryNode in data)
        {
            if (entryNode is not JsonObject entry)
                continue;

            var keyType = entry["Key"]?["Type"]?.GetValue<string>() ?? string.Empty;
            if (!keyType.Contains("DrawDistance.Settings.LanguageSetting", StringComparison.Ordinal))
                continue;

            return entry["Value"]?["Value"]?.GetValue<string>();
        }
    }
    catch
    {
    }

    return null;
}

static string? DecodeRegistryString(object? value)
{
    return value switch
    {
        byte[] bytes => Encoding.UTF8.GetString(bytes).TrimEnd('\0'),
        string text => text,
        _ => value?.ToString()
    };
}

static IEnumerable<TypeDefinition> FlattenTypes(TypeDefinition root)
{
    yield return root;
    foreach (var nested in root.NestedTypes)
    {
        foreach (var type in FlattenTypes(nested))
            yield return type;
    }
}

static int InitCoteriesPolish(string[] args)
{
    var gameRoot = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
    var paths = GetCoteriesPaths(gameRoot);
    if (paths == null) return 1;

    Console.WriteLine("Inicjowanie polonizacji (aktywacja kontenera 'fr')...");

    // We use the RenameLanguageAsset to set the internal tag to 'fr'
    // but we can set the display name to 'Polski' if we manage to find the field.
    // For now, we just ensure it's 'fr'.
    RenameLanguageAsset(paths.SharedAssets0Path, CoteriesFrenchLanguagePathId, "Language fr", "Polski", "fr", paths.ManagedDir);
    
    ApplyCoteriesPolishFontSupport(paths);

    return 0;
}

static int EnableCoteriesNativePolishOption(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: enable-coteries-native-pl-option <coteries-game-root> [native-pl-option-name] [legacy-fr-option-name]");
        return 1;
    }

    var gameRoot = args[0];
    var nativePolishOptionName = args.Length >= 2 ? args[1] : "Polski (native PL)";
    var legacyFrenchOptionName = args.Length >= 3 ? args[2] : "Polski (FR legacy)";
    var paths = GetCoteriesPaths(gameRoot);

    if (!Directory.Exists(paths.DataDir))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry: {paths.DataDir}");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");
    }

    var assemblyPath = Path.Combine(paths.ManagedDir, "Assembly-CSharp.dll");
    var patchResult = PatchCoteriesNativePolishOptionAssembly(assemblyPath, nativePolishOptionName, "pl", 4, true);
    if (patchResult != 0)
        return patchResult;
    PatchOptionPickerFillWithOptionsInternal(assemblyPath);

    RenameLanguageAsset(paths.SharedAssets0Path, CoteriesFrenchLanguagePathId, "Language fr", legacyFrenchOptionName, "fr", paths.ManagedDir);

    Console.WriteLine($"Enabled native Polish language option in: {gameRoot}");
    Console.WriteLine($"Native option label: {nativePolishOptionName}");
    Console.WriteLine($"Legacy FR label: {legacyFrenchOptionName}");
    return 0;
}

static (int EnumValue, bool IsGendered) ResolvePolishOptionContentSource(string contentSource)
{
    return contentSource.Trim().ToLowerInvariant() switch
    {
        "pl" or "polish" => (4, true),
        "en" or "english" => (1, false),
        _ => throw new ArgumentException($"Nieznane zrodlo tresci dla opcji polskiej: {contentSource}. Uzyj 'pl' albo 'en'.")
    };
}

static int AddCoteriesPolishOption(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: add-coteries-polish-option <coteries-game-root> [option-name] [content-source]");
        Console.Error.WriteLine("content-source: pl | en");
        return 1;
    }

    var gameRoot = args[0];
    var optionName = args.Length >= 2 ? args[1] : "Polski";
    var contentSource = args.Length >= 3 ? args[2] : "en";
    var paths = GetCoteriesPaths(gameRoot);

    if (!Directory.Exists(paths.DataDir))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry: {paths.DataDir}");
        return 1;
    }

    var (enumValue, isGendered) = ResolvePolishOptionContentSource(contentSource);
    var assemblyPath = Path.Combine(paths.ManagedDir, "Assembly-CSharp.dll");
    var patchResult = PatchCoteriesNativePolishOptionAssembly(assemblyPath, optionName, "pl", enumValue, isGendered);
    if (patchResult != 0)
        return patchResult;

    PatchOptionPickerFillWithOptionsInternal(assemblyPath);

    Console.WriteLine($"Added standalone Polish option in: {gameRoot}");
    Console.WriteLine($"Visible label: {optionName}");
    Console.WriteLine($"Content source: {contentSource}");
    Console.WriteLine("Existing languages were left unchanged.");
    return 0;
}

static int SetupCoteriesNativePl(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: setup-coteries-native-pl <coteries-game-root> [option-name]");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Nie podano katalogu gry.");
    }

    var gameRoot = args[0];
    var optionName = args.Length >= 2 ? args[1] : "Polski";
    var paths = GetCoteriesPaths(gameRoot);

    if (!Directory.Exists(paths.DataDir))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry: {paths.DataDir}");
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");
    }

    var assemblyPath = Path.Combine(paths.ManagedDir, "Assembly-CSharp.dll");

    Console.WriteLine("Rozpoczynanie instalacji native PL dla Coteries...");
    Console.WriteLine("\n[1/4] Inicjalizacja konfiguracji jezykowej (aktywacja kontenera 'pl')...");
    var patchResult = PatchCoteriesNativePolishOptionAssembly(assemblyPath, optionName, "pl", 4, true);
    if (patchResult != 0)
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");

    if (PatchOptionPickerFillWithOptionsInternal(assemblyPath) != 0)
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");

    ApplyCoteriesPolishFontSupport(paths);
    PatchCoteriesSupportedLanguages(paths);

    var subArgs = new[] { gameRoot };

    Console.WriteLine("\n[2/4] Patchowanie menu glownego (slota PL w Google2u)...");
    if (PatchCoteriesMenuUiNativePl(subArgs) != 0)
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");

    Console.WriteLine("\n[3/4] Patchowanie tablic Google2u Coteries (PL)...");
    if (PatchCoteriesGoogle2uNativePl(subArgs) != 0)
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");

    Console.WriteLine("\n[4/4] Importowanie bazy dialogow (PL mirror)...");
    if (ImportCoteriesInternal(gameRoot, false) != 0)
        return FinishInstaller(1, "Instalacja zakończona błędem.", "Sprawdź komunikaty powyżej.");

    Console.WriteLine($"Loaded native Polish content into: {gameRoot}");
    Console.WriteLine("The built-in languages were left in place.");
    return FinishInstaller(0, "Instalacja zakończona sukcesem.", "Wybierz język 'Polski' w ustawieniach gry.");
}

static void PatchCoteriesSupportedLanguages(CoteriesPaths paths)
{
    foreach (var assetPath in new[]
    {
        paths.SharedAssets1Path,
        Path.Combine(paths.DataDir, "sharedassets6.assets")
    })
    {
        if (!File.Exists(assetPath))
            continue;

        PatchSupportedLanguagesAsset(assetPath, paths.ManagedDir, "pl-pl");
    }
}

static void PatchSupportedLanguagesAsset(string assetPath, string managedDir, string languageName)
{
    var manager = CreateManager(managedDir);
    var wroteFile = false;
    var tempPath = assetPath + ".tmp";
    try
    {
        var inst = manager.LoadAssetsFile(assetPath, false);
        var file = inst.file;
        var replacers = new List<AssetsReplacer>();

        foreach (var info in file.AssetInfos)
        {
            try
            {
                var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
                if (root is null)
                    continue;

                var supportedLanguagesField = TryGetField(root, "supportedLanguages");
                var supportedLanguagesArray = supportedLanguagesField is null ? null : TryGetField(supportedLanguagesField, "Array");
                if (supportedLanguagesArray is null)
                    continue;

                var changed = false;
                foreach (var child in supportedLanguagesArray.Children)
                {
                    var entryLanguageName = TryGetString(child, "languageName");
                    if (!string.Equals(entryLanguageName, languageName, StringComparison.OrdinalIgnoreCase))
                        continue;

                    var isEnabledField = TryGetField(child, "isEnabled");
                    if (isEnabledField is null || isEnabledField.AsBool)
                        continue;

                    isEnabledField.AsBool = true;
                    changed = true;
                }

                if (!changed)
                    continue;

                replacers.Add(new AssetsReplacerFromMemory(file, info, root));
                Console.WriteLine($"Enabled {languageName} in supportedLanguages asset {info.PathId} at: {assetPath}");
            }
            catch
            {
            }
        }

        if (replacers.Count == 0)
            return;

        var backupPath = assetPath + ".bak";
        if (!File.Exists(backupPath))
            File.Copy(assetPath, backupPath);

        using (var writer = new AssetsFileWriter(tempPath))
        {
            file.Write(writer, 0, replacers, manager.ClassDatabase);
        }
        wroteFile = true;
    }
    finally
    {
        manager.UnloadAll(true);
    }

    if (!wroteFile)
        return;

    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);
}

static int PatchOptionPickerRuntimeOptions(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-optionpicker-runtime-options <game-root>");
        return 1;
    }

    var gameRoot = args[0];
    var dataDir = Directory.Exists(Path.Combine(gameRoot, CoteriesDataDirName))
        ? Path.Combine(gameRoot, CoteriesDataDirName)
        : Directory.Exists(Path.Combine(gameRoot, ShadowsDataDirName))
            ? Path.Combine(gameRoot, ShadowsDataDirName)
            : null;
    if (dataDir is null)
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry w: {gameRoot}");
        return 1;
    }

    var assemblyPath = Path.Combine(dataDir, "Managed", "Assembly-CSharp.dll");
    return PatchOptionPickerFillWithOptionsInternal(assemblyPath);
}

static int InspectCoteriesSettingsMenu(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: inspect-coteries-settings-menu <coteries-game-root> [output-md]");
        return 1;
    }

    var paths = GetCoteriesPaths(args[0]);
    if (!Directory.Exists(paths.DataDir))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry: {paths.DataDir}");
        return 1;
    }

    var outputPath = args.Length >= 2
        ? Path.GetFullPath(args[1])
        : Path.Combine(Environment.CurrentDirectory, TranslationWorkDirName, "coteries_native_pl_experiment", "notes", "settings_menu_inspection.md");
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var findings = new List<SettingsMenuInspection>();
    foreach (var assetPath in GetCoteriesInspectionFiles(paths.DataDir))
        findings.AddRange(ScanSettingsMenuInAsset(paths.ManagedDir, assetPath));

    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false));
    writer.WriteLine("# SettingsMenu inspection");
    writer.WriteLine();
    writer.WriteLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    writer.WriteLine($"Game root: `{paths.GameRoot}`");
    writer.WriteLine();

    if (findings.Count == 0)
    {
        writer.WriteLine("No `SettingsMenu` instances found.");
    }
    else
    {
        foreach (var finding in findings.OrderBy(f => f.AssetFileName).ThenBy(f => f.PathId))
        {
            writer.WriteLine($"## `{finding.AssetFileName}` `pathId={finding.PathId}`");
            writer.WriteLine($"- GameObject: `{finding.GameObjectName}`");
            foreach (var picker in finding.Pickers)
            {
            writer.WriteLine($"- `{picker.FieldName}` -> `{picker.Reference}` | object=`{picker.TargetGameObject}` | script=`{picker.TargetScript}` | options=`{picker.OptionsCount}` | textIds=`{picker.TextIdCount}` | current=`{picker.CurrentOption}` | sample=`{picker.Sample}` | textLabel=`{picker.TextLabelReference}` -> `{picker.TextLabelObject}` | highlight=`{picker.HighlightReference}`");
        }
            writer.WriteLine();
        }
    }

    Console.WriteLine($"Saved SettingsMenu inspection to: {outputPath}");
    return 0;
}

static int ExportCoteries(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: export-coteries <coteries-game-root>");
        return 1;
    }

    var paths = GetCoteriesPaths(args[0]);
    var outputCsvPath = Path.Combine(GetOrCreateCoteriesTranslationDir(Environment.CurrentDirectory), "coteries_pl_slot.csv");
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(paths.SharedAssets1Path, false);
    var file = inst.file;
    var dbInfo = file.AssetInfos.First(a => a.PathId == CoteriesDialogueDatabasePathId);
    var dbRoot = manager.GetExtAsset(inst, 0, dbInfo.PathId, false, AssetReadFlags.None).baseField!;
    var conversationsPathId = dbRoot.Get("runtimeConversations").Get("m_PathID").AsLong;
    var info = file.AssetInfos.First(a => a.PathId == conversationsPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var conversations = root.Get("conversations").Get("Array");

    Directory.CreateDirectory(Path.GetDirectoryName(outputCsvPath)!);

    using var writer = new StreamWriter(outputCsvPath, false, new UTF8Encoding(true));
    writer.WriteLine("ConvID,EntryID,FieldKind,English,Polish,French,Portuguese,Russian,Notes");

    for (var i = 0; i < conversations.Children.Count; i++)
    {
        var conversation = conversations[i];
        var conversationId = conversation.Get("id").AsInt;

        WriteFieldRowsCoteries(writer, conversationId, -1, "conversation", conversation.Get("fields").Get("Array"));

        var entries = conversation.Get("dialogueEntries").Get("Array");
        for (var j = 0; j < entries.Children.Count; j++)
        {
            var entry = entries[j];
            var entryId = entry.Get("id").AsInt;
            WriteFieldRowsCoteries(writer, conversationId, entryId, "entry", entry.Get("fields").Get("Array"));
        }
    }

    manager.UnloadAll(true);
    Console.WriteLine($"Exported: {outputCsvPath}");
    return 0;
}

static string GetCoteriesTranslationDir(string gameRoot)
{
    gameRoot = Path.GetFullPath(gameRoot);

    // Priority 1: packaged translation_work\coteries near the executable
    var localPath = FindInstallerResourceDirectory(TranslationWorkDirName, CoteriesTranslationSubdir);
    if (!string.IsNullOrWhiteSpace(localPath)) return localPath;

    // Priority 2: translation_work\coteries folder in the game root
    var remotePath = Path.Combine(gameRoot, TranslationWorkDirName, CoteriesTranslationSubdir);
    if (Directory.Exists(remotePath)) return remotePath;

    // Priority 3: translation_work\coteries folder in the parent of the game root
    var parent = Path.GetDirectoryName(gameRoot);
    if (!string.IsNullOrWhiteSpace(parent))
    {
        var parentPath = Path.Combine(parent, TranslationWorkDirName, CoteriesTranslationSubdir);
        if (Directory.Exists(parentPath)) return parentPath;
    }

    // Backward compatibility: legacy flat translation_work layout
    var legacyLocalPath = FindInstallerResourceDirectory(TranslationWorkDirName);
    if (!string.IsNullOrWhiteSpace(legacyLocalPath)) return legacyLocalPath;

    var legacyRemotePath = Path.Combine(gameRoot, TranslationWorkDirName);
    if (Directory.Exists(legacyRemotePath)) return legacyRemotePath;

    if (!string.IsNullOrWhiteSpace(parent))
    {
        var legacyParentPath = Path.Combine(parent, TranslationWorkDirName);
        if (Directory.Exists(legacyParentPath)) return legacyParentPath;
    }

    // Fallback: return the namespaced location even if it doesn't exist yet
    return remotePath;
}

static string GetOrCreateCoteriesTranslationDir(string root)
{
    root = Path.GetFullPath(root);
    var path = Path.Combine(root, TranslationWorkDirName, CoteriesTranslationSubdir);
    Directory.CreateDirectory(path);
    return path;
}

static string GetShadowsTranslationDir(string root)
{
    root = Path.GetFullPath(root);

    var localPath = FindInstallerResourceDirectory(TranslationWorkDirName, ShadowsTranslationSubdir);
    if (!string.IsNullOrWhiteSpace(localPath)) return localPath;

    var remotePath = Path.Combine(root, TranslationWorkDirName, ShadowsTranslationSubdir);
    if (Directory.Exists(remotePath)) return remotePath;

    var parent = Path.GetDirectoryName(root);
    if (!string.IsNullOrWhiteSpace(parent))
    {
        var parentPath = Path.Combine(parent, TranslationWorkDirName, ShadowsTranslationSubdir);
        if (Directory.Exists(parentPath)) return parentPath;
    }

    var legacyLocalPath = FindInstallerResourceDirectory(TranslationWorkDirName);
    if (!string.IsNullOrWhiteSpace(legacyLocalPath)) return legacyLocalPath;

    var legacyRemotePath = Path.Combine(root, TranslationWorkDirName);
    if (Directory.Exists(legacyRemotePath)) return legacyRemotePath;

    if (!string.IsNullOrWhiteSpace(parent))
    {
        var legacyParentPath = Path.Combine(parent, TranslationWorkDirName);
        if (Directory.Exists(legacyParentPath)) return legacyParentPath;
    }

    return remotePath;
}

static string GetOrCreateShadowsTranslationDir(string root)
{
    root = Path.GetFullPath(root);
    var path = GetShadowsTranslationDir(root);
    Directory.CreateDirectory(path);
    return path;
}

static string GetReckoningTranslationDir(string root)
{
    root = Path.GetFullPath(root);

    var localPath = FindInstallerResourceDirectory(TranslationWorkDirName, ReckoningTranslationSubdir);
    if (!string.IsNullOrWhiteSpace(localPath)) return localPath;

    var remotePath = Path.Combine(root, TranslationWorkDirName, ReckoningTranslationSubdir);
    if (Directory.Exists(remotePath)) return remotePath;

    var parent = Path.GetDirectoryName(root);
    if (!string.IsNullOrWhiteSpace(parent))
    {
        var parentPath = Path.Combine(parent, TranslationWorkDirName, ReckoningTranslationSubdir);
        if (Directory.Exists(parentPath)) return parentPath;
    }

    return remotePath;
}


static int ImportCoteries(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: import-coteries <coteries-game-root>");
        return 1;
    }

    return ImportCoteriesInternal(args[0], true);
}

static int ImportCoteriesNativePl(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: import-coteries-native-pl <coteries-game-root>");
        return 1;
    }

    return ImportCoteriesInternal(args[0], false);
}

static int ImportCoteriesInternal(string gameRoot, bool mirrorFrenchSlot)
{
    var paths = GetCoteriesPaths(gameRoot);
    var translationDir = GetCoteriesTranslationDir(gameRoot);
    var csvPath = Path.Combine(translationDir, "coteries_pl_slot.csv");
    var overridesPath = Path.Combine(translationDir, "coteries_polish_overrides.tsv");
    var translations = LoadTranslations(csvPath);
    MergeOverrideTranslations(translations, overridesPath);
    var maleVariantTranslations = LoadScopedTranslations(Path.Combine(translationDir, "coteries_protagonist_scope_male_only.tsv"));
    var femaleVariantTranslations = LoadScopedTranslations(Path.Combine(translationDir, "coteries_protagonist_scope_female_only.tsv"));

    var manager = CreateManager(paths.ManagedDir);
    var inst = manager.LoadAssetsFile(paths.SharedAssets1Path, false);
    var file = inst.file;
    var dbInfo = file.AssetInfos.First(a => a.PathId == CoteriesDialogueDatabasePathId);
    var dbRoot = manager.GetExtAsset(inst, 0, dbInfo.PathId, false, AssetReadFlags.None).baseField!;
    var conversationsPathId = dbRoot.Get("runtimeConversations").Get("m_PathID").AsLong;
    var info = file.AssetInfos.First(a => a.PathId == conversationsPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var conversations = root.Get("conversations").Get("Array");

    var applied = 0;
    for (var i = 0; i < conversations.Children.Count; i++)
    {
        var conversation = conversations[i];
        var conversationId = conversation.Get("id").AsInt;

        applied += ApplyCoteriesTranslation(
            conversationId,
            -1,
            "conversation",
            conversation.Get("fields").Get("Array"),
            translations,
            maleVariantTranslations,
            femaleVariantTranslations,
            mirrorFrenchSlot);

        var entries = conversation.Get("dialogueEntries").Get("Array");
        for (var j = 0; j < entries.Children.Count; j++)
        {
            var entry = entries[j];
            var entryId = entry.Get("id").AsInt;
            applied += ApplyCoteriesTranslation(
                conversationId,
                entryId,
                "entry",
                entry.Get("fields").Get("Array"),
                translations,
                maleVariantTranslations,
                femaleVariantTranslations,
                mirrorFrenchSlot);
        }
    }

    SaveModifiedAsset(manager, file, info, root, paths.SharedAssets1Path);
    Console.WriteLine($"Imported {applied} translated rows into: {paths.SharedAssets1Path} ({(mirrorFrenchSlot ? "FR+PL mirror" : "PL mirror")})");
    return 0;
}

static int MissingCoteries(string[] args)
{
    var offset = 0;
    if (args.Length >= 1 && Directory.Exists(args[0]))
        offset = 1;

    int? conversationFilter = null;
    var limit = 40;

    if (args.Length >= offset + 1 && int.TryParse(args[offset], out var parsedConversation))
        conversationFilter = parsedConversation;

    if (args.Length >= offset + 2 && int.TryParse(args[offset + 1], out var parsedLimit))
        limit = parsedLimit;

    var gameRoot = offset > 0 ? args[0] : Environment.CurrentDirectory;
    var translationDir = GetCoteriesTranslationDir(gameRoot);
    var csvPath = Path.Combine(translationDir, "coteries_pl_slot.csv");
    var overridesPath = Path.Combine(translationDir, "coteries_polish_overrides.tsv");
    var translated = LoadTranslatedKeysFromCsv(csvPath);
    foreach (var key in LoadOverrideKeys(overridesPath))
        translated.Add(key);

    var rows = LoadTranslationCandidatesFromCsv(csvPath)
        .Where(row => row.ConversationId >= 0 && !string.IsNullOrWhiteSpace(row.FieldKind))
        .Where(row => conversationFilter is null || row.ConversationId == conversationFilter.Value)
        .Where(row => !HasRealPolishTranslation(row.English, row.Polish))
        .Where(row => !translated.Contains(new TranslationKey(row.ConversationId, row.EntryId, row.FieldKind)))
        .Take(limit)
        .ToList();

    foreach (var row in rows)
    {
        Console.WriteLine($"{row.ConversationId}\t{row.EntryId}\t{row.FieldKind}\t{row.English.Replace("\r", "\\r").Replace("\n", "\\n")}");
    }

    Console.WriteLine($"Listed {rows.Count} missing rows{(conversationFilter is null ? string.Empty : $" for conversation {conversationFilter}")}.");
    return 0;
}

static int NextBatchCoteries(string[] args)
{
    var limit = args.Length >= 1 && int.TryParse(args[0], out var parsedLimit) ? parsedLimit : 120;
    var conversationCount = args.Length >= 2 && int.TryParse(args[1], out var parsedConversationCount) ? parsedConversationCount : 3;
    var gameRoot = Environment.CurrentDirectory;
    var translationDir = GetCoteriesTranslationDir(gameRoot);

    var outputPath = args.Length >= 3
        ? Path.GetFullPath(args[2])
        : Path.Combine(translationDir, "coteries_next_batch.tsv");

    var csvPath = Path.Combine(translationDir, "coteries_pl_slot.csv");
    var overridesPath = Path.Combine(translationDir, "coteries_polish_overrides.tsv");
    var lexiconPath = Path.Combine(Path.GetDirectoryName(translationDir) ?? gameRoot, "localization_lexicon.md");

    var translated = LoadTranslatedKeysFromCsv(csvPath);
    foreach (var key in LoadOverrideKeys(overridesPath))
        translated.Add(key);

    var candidates = LoadTranslationCandidatesFromCsv(csvPath)
        .Where(row => row.ConversationId >= 0 && !string.IsNullOrWhiteSpace(row.FieldKind))
        .Where(row => !HasRealPolishTranslation(row.English, row.Polish))
        .Where(row => !translated.Contains(new TranslationKey(row.ConversationId, row.EntryId, row.FieldKind)))
        .ToList();

    var targetConversations = candidates
        .GroupBy(row => row.ConversationId)
        .OrderByDescending(group => group.Count())
        .ThenBy(group => group.Key)
        .Take(conversationCount)
        .Select(group => group.Key)
        .ToHashSet();

    var lexicon = LoadLexiconMap(lexiconPath);
    var translationMemory = BuildTranslationMemory(csvPath, overridesPath);
    var batchRows = candidates
        .Where(row => targetConversations.Contains(row.ConversationId))
        .Take(limit)
        .Select(row =>
        {
            var suggestion = SuggestTranslation(row.English, translationMemory, lexicon);
            return new BatchSuggestion(
                row.ConversationId,
                row.EntryId,
                row.FieldKind,
                row.English,
                suggestion,
                suggestion.Length > 0 ? "memory/lexicon" : string.Empty);
        })
        .ToList();

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    writer.WriteLine("ConvID\tEntryID\tFieldKind\tEnglish\tSuggestedPolish\tNotes");
    foreach (var row in batchRows)
    {
        writer.Write(row.ConversationId);
        writer.Write('\t');
        writer.Write(row.EntryId);
        writer.Write('\t');
        writer.Write(row.FieldKind);
        writer.Write('\t');
        writer.Write(EscapeTsv(row.English));
        writer.Write('\t');
        writer.Write(EscapeTsv(row.SuggestedPolish));
        writer.Write('\t');
        writer.WriteLine(EscapeTsv(row.Notes));
    }

    Console.WriteLine($"Wrote {batchRows.Count} batch rows to: {outputPath}");
    if (targetConversations.Count > 0)
        Console.WriteLine($"Focused conversations: {string.Join(", ", targetConversations.OrderBy(id => id))}");
    return 0;
}

static int ValidateCoteriesLexicon(string[] args)
{
    var limit = args.Length >= 1 && int.TryParse(args[0], out var parsedLimit) ? parsedLimit : 80;
    var outputPath = args.Length >= 2
        ? Path.GetFullPath(args[1])
        : Path.Combine(GetOrCreateCoteriesTranslationDir(Environment.CurrentDirectory), "coteries_lexicon_warnings.tsv");

    var coteriesTranslationDir = GetOrCreateCoteriesTranslationDir(Environment.CurrentDirectory);
    var csvPath = Path.Combine(coteriesTranslationDir, "coteries_pl_slot.csv");
    var overridesPath = Path.Combine(coteriesTranslationDir, "coteries_polish_overrides.tsv");
    var lexiconPath = Path.Combine(Environment.CurrentDirectory, "localization_lexicon.md");

    var merged = LoadMergedTranslations(csvPath, overridesPath);
    var lexicon = LoadLexiconMap(lexiconPath);
    var warnings = new List<LexiconWarning>();

    foreach (var row in merged)
    {
        foreach (var pair in lexicon)
        {
            if (!ContainsWholeWord(row.English, pair.Key))
                continue;

            if (!ContainsWholeWord(row.Polish, pair.Value))
            {
                warnings.Add(new LexiconWarning(
                    row.ConversationId,
                    row.EntryId,
                    row.FieldKind,
                    pair.Key,
                    pair.Value,
                    row.English,
                    row.Polish));
            }
        }
    }

    var materialized = warnings
        .Distinct()
        .Take(limit)
        .ToList();

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    writer.WriteLine("ConvID\tEntryID\tFieldKind\tSourceTerm\tPreferredPolish\tEnglish\tPolish");
    foreach (var warning in materialized)
    {
        writer.Write(warning.ConversationId);
        writer.Write('\t');
        writer.Write(warning.EntryId);
        writer.Write('\t');
        writer.Write(warning.FieldKind);
        writer.Write('\t');
        writer.Write(EscapeTsv(warning.SourceTerm));
        writer.Write('\t');
        writer.Write(EscapeTsv(warning.PreferredPolish));
        writer.Write('\t');
        writer.Write(EscapeTsv(warning.English));
        writer.Write('\t');
        writer.WriteLine(EscapeTsv(warning.Polish));
    }

    Console.WriteLine($"Wrote {materialized.Count} lexicon warnings to: {outputPath}");
    return 0;
}

static int CheckpointCoteries(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: checkpoint-coteries <coteries-game-root> [label]");
        return 1;
    }

    var label = args.Length >= 2 ? args[1] : DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
    var paths = GetCoteriesPaths(args[0]);
    var backupDir = Path.Combine(
        Environment.CurrentDirectory,
        "backups",
        $"coteries_checkpoint_{SanitizeFileName(label)}");

    Directory.CreateDirectory(backupDir);
    File.Copy(Path.Combine(GetOrCreateCoteriesTranslationDir(Environment.CurrentDirectory), "coteries_polish_overrides.tsv"),
        Path.Combine(backupDir, "coteries_polish_overrides.tsv"), true);
    File.Copy(paths.SharedAssets1Path, Path.Combine(backupDir, "sharedassets1.assets"), true);
    File.Copy(paths.SharedAssets0Path, Path.Combine(backupDir, "sharedassets0.assets"), true);
    File.Copy(paths.FirstpassAssemblyPath, Path.Combine(backupDir, "Assembly-CSharp-firstpass.dll"), true);

    Console.WriteLine($"Created checkpoint: {backupDir}");
    return 0;
}

static int ImportSony(string assetPath, string csvPath, string overridesPath)
{
    var translations = LoadTranslations(csvPath);
    MergeOverrideTranslations(translations, overridesPath);
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == DialogueDatabasePathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var conversations = root.Get("conversations").Get("Array");

    var applied = 0;
    for (var i = 0; i < conversations.Children.Count; i++)
    {
        var conversation = conversations[i];
        var conversationId = conversation.Get("id").AsInt;

        applied += ApplyTranslation(conversationId, -1, "conversation", conversation.Get("fields").Get("Array"), translations);

        var entries = conversation.Get("dialogueEntries").Get("Array");
        for (var j = 0; j < entries.Children.Count; j++)
        {
            var entry = entries[j];
            var entryId = entry.Get("id").AsInt;
            applied += ApplyTranslation(conversationId, entryId, "entry", entry.Get("fields").Get("Array"), translations);
        }
    }

    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);

    Console.WriteLine($"Imported {applied} translated rows into: {assetPath}");
    return 0;
}

static int SetupShadowsNativePl(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: setup-shadows-native-pl <shadows-game-root> [option-name]");
        return 1;
    }

    var gameRoot = args[0];
    var optionName = args.Length >= 2 ? args[1] : "Polski";
    var paths = GetShadowsPaths(gameRoot);

    if (!Directory.Exists(paths.DataDir))
    {
        Console.Error.WriteLine($"BŁĄD: Nie znaleziono katalogu danych gry: {paths.DataDir}");
        return 1;
    }

    var assemblyPath = Path.Combine(paths.ManagedDir, "Assembly-CSharp.dll");

    Console.WriteLine("Rozpoczynanie instalacji native PL dla Shadows...");
    Console.WriteLine("\n[1/5] Inicjalizacja konfiguracji jezykowej (dodanie osobnego slotu 'pl')...");
    var patchResult = PatchCoteriesNativePolishOptionAssembly(assemblyPath, optionName, "pl", 4, true);
    if (patchResult != 0)
        return patchResult;

    if (PatchOptionPickerFillWithOptionsInternal(assemblyPath) != 0)
        return 1;

    PatchShadowsSupportedLanguages(paths);
    PatchShadowsLanguageLabels(paths);

    var subArgs = new[] { gameRoot };

    Console.WriteLine("\n[2/5] Patchowanie menu glównego (kolumna PL)...");
    if (PatchShadowsMenuUiNativePl(subArgs) != 0)
        return 1;

    Console.WriteLine("\n[3/5] Patchowanie tablic Google2u Shadows (kolumna PL)...");
    if (PatchShadowsGoogle2uNativePl(subArgs) != 0)
        return 1;

    Console.WriteLine("\n[4/5] Patchowanie fontów i komponentów dziennika...");
    if (PatchShadowsResponseFontsCommand(subArgs) != 0 ||
        PatchShadowsDialogueFontsCommand(subArgs) != 0 ||
        PatchShadowsJournalFontsCommand(subArgs) != 0 ||
        PatchShadowsJournalComponentsCommand(subArgs) != 0 ||
        PatchShadowsJournalReceiverCommand(subArgs) != 0)
    {
        Console.Error.WriteLine("OSTRZEŻENIE: Nie udało się w pełni spaczować fontów lub komponentów dziennika.");
    }

    Console.WriteLine("\n[5/5] Importowanie dialogów do osobnego slota PL...");
    if (ImportSonyNativePl(subArgs) != 0)
        return 1;
    Console.WriteLine("The built-in languages were left in place.");
    return 0;
}

static void PatchShadowsSupportedLanguages(ShadowsPaths paths)
{
    foreach (var assetPath in new[]
    {
        paths.SharedAssets1Path,
        Path.Combine(paths.DataDir, "sharedassets6.assets")
    })
    {
        if (!File.Exists(assetPath))
            continue;

        PatchSupportedLanguagesAsset(assetPath, paths.ManagedDir, "pl-pl");
    }
}

static void PatchShadowsLanguageLabels(ShadowsPaths paths)
{
    RenameLanguageAsset(paths.SharedAssets0Path, FrenchLanguagePathId, "Language fr", "Français", "fr", paths.ManagedDir);
    RenameLanguageAsset(paths.SharedAssets0Path, ChineseLanguagePathId, "Language cn", "Chinese", "cn", paths.ManagedDir);
}

static int ImportSonyNativePl(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: import-sony-native-pl <shadows-game-root>");
        return 1;
    }

    var gameRoot = args[0];
    var paths = GetShadowsPaths(gameRoot);
    var translationDir = GetShadowsTranslationDir(gameRoot);
    var csvPath = ResolveShadowsDialogueCsvPath(translationDir);
    var overridesPath = Path.Combine(translationDir, "sony_polish_overrides.tsv");
    var translations = LoadTranslations(csvPath);
    MergeOverrideTranslations(translations, overridesPath);

    var manager = CreateManager(paths.ManagedDir);
    var inst = manager.LoadAssetsFile(paths.SharedAssets1Path, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == DialogueDatabasePathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var conversations = root.Get("conversations").Get("Array");

    var applied = 0;
    for (var i = 0; i < conversations.Children.Count; i++)
    {
        var conversation = conversations[i];
        var conversationId = conversation.Get("id").AsInt;
        applied += ApplyShadowsTranslationNativePl(conversationId, -1, "conversation", conversation.Get("fields").Get("Array"), translations);

        var entries = conversation.Get("dialogueEntries").Get("Array");
        for (var j = 0; j < entries.Children.Count; j++)
        {
            var entry = entries[j];
            var entryId = entry.Get("id").AsInt;
            applied += ApplyShadowsTranslationNativePl(conversationId, entryId, "entry", entry.Get("fields").Get("Array"), translations);
        }
    }

    SaveModifiedAsset(manager, file, info, root, paths.SharedAssets1Path);
    Console.WriteLine($"Imported {applied} translated rows into: {paths.SharedAssets1Path} (PL female slot)");
    return 0;
}

static string ResolveShadowsDialogueCsvPath(string translationDir)
{
    var preferredPath = Path.Combine(translationDir, "shadows_pl_slot.csv");
    if (File.Exists(preferredPath))
        return preferredPath;

    var legacyPath = Path.Combine(translationDir, "sony_fr_slot.csv");
    if (File.Exists(legacyPath))
        return legacyPath;

    throw new FileNotFoundException(
        $"Could not find Shadows dialogue CSV. Expected one of: '{preferredPath}' or '{legacyPath}'.");
}

static int MissingSony(string csvPath, string overridesPath, string[] args)
{
    int? conversationFilter = null;
    var limit = 40;

    if (args.Length >= 1 && int.TryParse(args[0], out var parsedConversation))
        conversationFilter = parsedConversation;

    if (args.Length >= 2 && int.TryParse(args[1], out var parsedLimit))
        limit = parsedLimit;

    var translated = LoadOverrideKeys(overridesPath);
    var rows = ReadCsvRecords(csvPath).Skip(1)
        .Where(columns => columns.Count >= 9)
        .Select(columns => new TranslationRow(
            int.TryParse(columns[0], out var convId) ? convId : -1,
            int.TryParse(columns[1], out var entryId) ? entryId : -1,
            columns[2],
            columns[3]))
        .Where(row => row.ConversationId >= 0 && !string.IsNullOrWhiteSpace(row.FieldKind))
        .Where(row => conversationFilter is null || row.ConversationId == conversationFilter.Value)
        .Where(row => !translated.Contains(new TranslationKey(row.ConversationId, row.EntryId, row.FieldKind)))
        .Take(limit)
        .ToList();

    foreach (var row in rows)
    {
        Console.WriteLine($"{row.ConversationId}\t{row.EntryId}\t{row.FieldKind}\t{row.English.Replace("\r", "\\r").Replace("\n", "\\n")}");
    }

    Console.WriteLine($"Listed {rows.Count} missing rows{(conversationFilter is null ? string.Empty : $" for conversation {conversationFilter}")}.");
    return 0;
}

static int DumpAssetNames(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: dump-asset-names <asset-file> [name-filter]");
        return 1;
    }

    var assetPath = Path.GetFullPath(args[0]);
    var filter = args.Length >= 2 ? args[1] : string.Empty;
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;

    foreach (var info in file.AssetInfos)
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            var name = TryGetString(root, "m_Name") ?? TryGetString(root, "name");
            if (string.IsNullOrWhiteSpace(name))
                continue;

            if (!string.IsNullOrWhiteSpace(filter) &&
                name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            Console.WriteLine($"{info.PathId}\t{info.TypeId}\t{name}");
        }
        catch
        {
        }
    }

    manager.UnloadAll(true);
    return 0;
}

static int DumpAssetFields(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: dump-asset-fields <asset-file> <path-id> [max-depth] [managed-dir]");
        return 1;
    }

    var assetPath = Path.GetFullPath(args[0]);
    if (!long.TryParse(args[1], out var pathId))
    {
        Console.Error.WriteLine("Invalid path id.");
        return 1;
    }

    var managedDir = args.Length >= 4 && !string.IsNullOrWhiteSpace(args[3])
        ? Path.GetFullPath(args[3])
        : null;
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == pathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    var maxDepth = args.Length >= 3 && int.TryParse(args[2], out var parsedDepth) ? parsedDepth : 3;
    DumpField(root, 0, maxDepth);
    manager.UnloadAll(true);
    return 0;
}

static int ListScriptComponents(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: list-script-components <asset-file> [script-filter] [gameobject-filter] [managed-dir]");
        return 1;
    }

    var assetPath = Path.GetFullPath(args[0]);
    var scriptFilter = args.Length >= 2 ? args[1] : string.Empty;
    var gameObjectFilter = args.Length >= 3 ? args[2] : string.Empty;
    var managedDir = args.Length >= 4 && !string.IsNullOrWhiteSpace(args[3])
        ? Path.GetFullPath(args[3])
        : Path.Combine(Path.GetDirectoryName(assetPath) ?? string.Empty, "Managed");

    var manager = CreateManager(Directory.Exists(managedDir) ? managedDir : null);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var monoScriptCache = new Dictionary<string, Dictionary<long, MonoScriptAssetScan>>(StringComparer.OrdinalIgnoreCase);

    foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            var scriptInfo = ResolveMonoScriptInfo(managedDir, assetPath, inst, root, monoScriptCache);
            var scriptName = scriptInfo?.ClassName ?? string.Empty;
            var gameObjectName = ResolveGameObjectName(managedDir, assetPath, inst, root, monoScriptCache);

            if (!string.IsNullOrWhiteSpace(scriptFilter) &&
                scriptName.IndexOf(scriptFilter, StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(gameObjectFilter) &&
                gameObjectName.IndexOf(gameObjectFilter, StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            var fontShadowsName = TryGetField(root, "fontShadowsName")?.AsInt.ToString() ?? string.Empty;
            var tmpFont = DescribeOptionalPPtr(root, "m_fontAsset");
            var legacyFont = TryGetField(root, "m_FontData") is { } fontData
                ? DescribeOptionalPPtr(fontData, "m_Font")
                : string.Empty;
            var enabled = TryGetField(root, "m_Enabled")?.AsInt.ToString()
                ?? TryGetField(root, "m_Enabled")?.AsByte.ToString()
                ?? string.Empty;
            var sampleText = TryGetString(root, "m_text")
                ?? TryGetString(root, "text")
                ?? TryGetString(root, "m_Name")
                ?? string.Empty;
            if (sampleText.Length > 80)
                sampleText = sampleText[..80] + "...";

            Console.WriteLine(
                $"{info.PathId}\tscript={scriptName}\tgameObject={gameObjectName}\tenabled={enabled}\tfontShadowsName={fontShadowsName}\ttmpFont={tmpFont}\tlegacyFont={legacyFont}\ttext={sampleText}");
        }
        catch
        {
        }
    }

    manager.UnloadAll(true);
    return 0;
}

static int DumpAssetExternals(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: dump-asset-externals <asset-file>");
        return 1;
    }

    var assetPath = Path.GetFullPath(args[0]);
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;

    Console.WriteLine($"Asset: {assetPath}");
    for (var i = 0; i < file.Metadata.Externals.Count; i++)
    {
        var ext = file.Metadata.Externals[i];
        Console.WriteLine($"{i + 1}\tType={ext.Type}\tPath={ext.PathName}\tOriginal={ext.OriginalPathName}\tVirtual={ext.VirtualAssetPathName}");
    }

    manager.UnloadAll(true);
    return 0;
}

static int SearchAssetFields(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: search-asset-fields <asset-file> <pattern> [max-hits]");
        return 1;
    }

    var assetPath = Path.GetFullPath(args[0]);
    var pattern = args[1];
    var maxHits = args.Length >= 3 && int.TryParse(args[2], out var parsedMaxHits) ? parsedMaxHits : 100;
    var totalHits = 0;

    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;

    foreach (var info in file.AssetInfos)
    {
        if (totalHits >= maxHits)
            break;

        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            var matches = new List<(string Path, string Preview)>();
            SearchFieldRecursive(root, root.FieldName, pattern, matches, maxHits - totalHits);
            if (matches.Count == 0)
                continue;

            var name = TryGetString(root, "m_Name") ?? TryGetString(root, "name") ?? string.Empty;
            Console.WriteLine($"{info.PathId}\t{info.TypeId}\t{name}");
            foreach (var match in matches)
            {
                Console.WriteLine($"  {match.Path} => {match.Preview}");
            }

            totalHits += matches.Count;
        }
        catch
        {
        }
    }

    manager.UnloadAll(true);
    Console.WriteLine($"Found {totalHits} matching field hits.");
    return 0;
}

static int ListAssetInfo(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: list-asset-info <asset-file>");
        return 1;
    }

    var assetPath = Path.GetFullPath(args[0]);
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    ListAssetInfoFromInstance(inst);
    manager.UnloadAll(true);
    return 0;
}

static int ListBundleFiles(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: list-bundle-files <bundle-file>");
        return 1;
    }

    var bundlePath = Path.GetFullPath(args[0]);
    var manager = CreateManager();
    var bunInst = manager.LoadBundleFile(bundlePath, true);

    foreach (var dir in bunInst.file.BlockAndDirInfo.DirectoryInfos)
    {
        Console.WriteLine($"{dir.Name}\t{dir.DecompressedSize}\t0x{dir.Flags:X}");
    }

    manager.UnloadAll(true);
    return 0;
}

static int DumpBundleAssetNames(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: dump-bundle-asset-names <bundle-file> <assets-file-in-bundle> [name-filter]");
        return 1;
    }

    var bundlePath = Path.GetFullPath(args[0]);
    var assetsName = args[1];
    var filter = args.Length >= 3 ? args[2] : string.Empty;
    var manager = CreateManager();
    var bunInst = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bunInst, assetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{assetsName}' from bundle '{bundlePath}'.");
        Console.Error.WriteLine("Available files:");
        foreach (var dirInfo in bunInst.file.BlockAndDirInfo.DirectoryInfos)
            Console.Error.WriteLine($"  {dirInfo.Name}");
        manager.UnloadAll(true);
        return 1;
    }

    DumpAssetNamesFromInstance(manager, inst, filter);
    manager.UnloadAll(true);
    return 0;
}

static int DumpBundleAssetFields(string[] args)
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: dump-bundle-asset-fields <bundle-file> <assets-file-in-bundle> <path-id> [max-depth]");
        return 1;
    }

    var bundlePath = Path.GetFullPath(args[0]);
    var assetsName = args[1];
    if (!long.TryParse(args[2], out var pathId))
    {
        Console.Error.WriteLine("Invalid path id.");
        return 1;
    }

    var manager = CreateManager();
    var bunInst = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bunInst, assetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{assetsName}' from bundle '{bundlePath}'.");
        Console.Error.WriteLine("Available files:");
        foreach (var dirInfo in bunInst.file.BlockAndDirInfo.DirectoryInfos)
            Console.Error.WriteLine($"  {dirInfo.Name}");
        manager.UnloadAll(true);
        return 1;
    }
    var maxDepth = args.Length >= 4 && int.TryParse(args[3], out var parsedDepth) ? parsedDepth : 3;
    DumpAssetFieldsFromInstance(manager, inst, pathId, maxDepth);
    manager.UnloadAll(true);
    return 0;
}

static int ListBundleAssetInfo(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: list-bundle-asset-info <bundle-file> <assets-file-in-bundle>");
        return 1;
    }

    var bundlePath = Path.GetFullPath(args[0]);
    var assetsName = args[1];
    var manager = CreateManager();
    var bunInst = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bunInst, assetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{assetsName}' from bundle '{bundlePath}'.");
        Console.Error.WriteLine("Available files:");
        foreach (var dirInfo in bunInst.file.BlockAndDirInfo.DirectoryInfos)
            Console.Error.WriteLine($"  {dirInfo.Name}");
        manager.UnloadAll(true);
        return 1;
    }
    ListAssetInfoFromInstance(inst);
    manager.UnloadAll(true);
    return 0;
}

static int ListBundleMonoBehaviours(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: list-bundle-monobehaviours <bundle-file> <assets-file-in-bundle> [filter]");
        return 1;
    }

    var bundlePath = Path.GetFullPath(args[0]);
    var assetsName = args[1];
    var filter = args.Length >= 3 ? args[2] : string.Empty;
    var manager = CreateManager();
    var bunInst = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bunInst, assetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{assetsName}' from bundle '{bundlePath}'.");
        Console.Error.WriteLine("Available files:");
        foreach (var dirInfo in bunInst.file.BlockAndDirInfo.DirectoryInfos)
            Console.Error.WriteLine($"  {dirInfo.Name}");
        manager.UnloadAll(true);
        return 1;
    }

    var monoScripts = new Dictionary<long, (string Name, string ClassName, string AssemblyName)>();
    foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 115))
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            monoScripts[info.PathId] = (
                TryGetString(root, "m_Name") ?? string.Empty,
                TryGetString(root, "m_ClassName") ?? string.Empty,
                TryGetString(root, "m_AssemblyName") ?? string.Empty);
        }
        catch
        {
        }
    }

    foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            var assetName = TryGetString(root, "m_Name") ?? string.Empty;
            var scriptPathId = TryGetField(TryGetField(root, "m_Script"), "m_PathID")?.AsLong ?? 0;
            monoScripts.TryGetValue(scriptPathId, out var scriptInfo);

            var line = $"{info.PathId}\t{assetName}\t{scriptInfo.Name}\t{scriptInfo.ClassName}\t{scriptInfo.AssemblyName}";
            if (!string.IsNullOrWhiteSpace(filter) &&
                line.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            Console.WriteLine(line);
        }
        catch
        {
        }
    }

    manager.UnloadAll(true);
    return 0;
}

static int SearchBundleAssetFields(string[] args)
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: search-bundle-asset-fields <bundle-file> <assets-file-in-bundle> <pattern> [max-hits]");
        return 1;
    }

    var bundlePath = Path.GetFullPath(args[0]);
    var assetsName = args[1];
    var pattern = args[2];
    var maxHits = args.Length >= 4 && int.TryParse(args[3], out var parsedMaxHits) ? parsedMaxHits : 100;

    var manager = CreateManager();
    var bunInst = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bunInst, assetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{assetsName}' from bundle '{bundlePath}'.");
        Console.Error.WriteLine("Available files:");
        foreach (var dirInfo in bunInst.file.BlockAndDirInfo.DirectoryInfos)
            Console.Error.WriteLine($"  {dirInfo.Name}");
        manager.UnloadAll(true);
        return 1;
    }
    var file = inst.file;
    var totalHits = 0;

    foreach (var info in file.AssetInfos)
    {
        if (info is null || totalHits >= maxHits)
            break;

        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            var matches = new List<(string Path, string Preview)>();
            SearchFieldRecursive(root, root.FieldName, pattern, matches, maxHits - totalHits);
            if (matches.Count == 0)
                continue;

            var name = TryGetString(root, "m_Name") ?? TryGetString(root, "name") ?? string.Empty;
            Console.WriteLine($"{info.PathId}\t{info.TypeId}\t{name}");
            foreach (var match in matches)
                Console.WriteLine($"  {match.Path} => {match.Preview}");

            totalHits += matches.Count;
        }
        catch
        {
        }
    }

    manager.UnloadAll(true);
    Console.WriteLine($"Found {totalHits} matching field hits.");
    return 0;
}

static int SetupReckoningNativePl(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: setup-reckoning-native-pl <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (!Directory.Exists(paths.BundlesDir))
    {
        Console.Error.WriteLine($"BLAD: Nie znaleziono katalogu addressables Reckoning: {paths.BundlesDir}");
        return FinishInstaller(1, "Instalacja zakonczona bledem.", "Sprawdz komunikaty powyzej.");
    }

    Console.WriteLine("Rozpoczynanie instalacji polonizacji Reckoning of New York...");
    Console.WriteLine("\n[1/3] Przygotowywanie slotu jezykowego w assetach...");
    var importArgs = new List<string> { gameRoot };
    importArgs.AddRange(args.Skip(1));
    try
    {
        var result = ImportReckoningNativePlStrictAssets(importArgs.ToArray());
        if (result != 0)
        {
            Console.WriteLine("  [INFO] Krok 1 zakonczony w trybie alternatywnym. Glowny runtime (BepInEx) zapewni pelne tlumaczenie.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  [INFO] Modyfikacja bezposrednia assetow pominieta dla tego wydania ({ex.Message}).");
        Console.WriteLine("  Pelne tlumaczenie zostanie wstrzykniete dynamicznie przez modul BepInEx.");
    }

    // Sam slot w bundlu nie wystarczy: runtime I2 zna tylko en/fr, wiec polski nigdy
    // nie stanie sie wybieralny natywnie. Teksty dostarcza plugin BepInEx.
    Console.WriteLine("\n[2/3] Instalowanie pluginu BepInEx (bez niego gra pokaze angielski)...");
    var pluginResult = DeployReckoningPlugin(new[] { gameRoot });
    if (pluginResult != 0)
        return FinishInstaller(pluginResult,
            "Instalacja zakonczona bledem na kroku pluginu.",
            "Teksty sa przygotowane, ale bez pluginu gra ich nie pokaze.");

    // Krok 3 nie jest krytyczny: gdy padnie, teksty i tak beda po polsku, tylko
    // polskie znaki wyjda innym krojem. Dlatego nie przerywa instalacji.
    Console.WriteLine();
    Console.WriteLine("[3/3] Polskie znaki w czcionkach...");
    Console.WriteLine("      UWAGA: ten krok przepakowuje kilkadziesiat megabajtow danych gry");
    Console.WriteLine("      i trwa chwile. Konsola moze na moment zamilknac - to normalne, nie zamykaj okna.");
    try { SetupReckoningPolishFonts(gameRoot); }
    catch (Exception ex)
    {
        Console.WriteLine($"  UWAGA: krok czcionek nie powiodl sie ({ex.Message}).");
        Console.WriteLine("  Spolszczenie zadziala, ale polskie znaki moga byc innym krojem.");
    }

    return FinishInstaller(0, "Instalacja polonizacji Reckoning zakonczona.", "W grze wybierz jezyk Polski w ustawieniach.");
}

// Wstrzykuje plik TTF do bundla jako nowy asset typu Font i podpina go pod wskazany
// asset TMP jako zrodlo glifow.
//
// Po co: Vollkorn (czcionka dialogow) ma w grze tylko gotowy atlas 242 znakow, bez
// polskich diakrytykow z Latin Extended-A i bez zrodlowego TTF - Unity wycina zrodla
// przy budowaniu. Bez pliku czcionki TMP nie ma z czego dogenerowac brakujacych
// glifow. Fraunces dziala poprawnie wlasnie dlatego, ze swoj TTF w grze ma.
//
// Nowy asset powstaje przez sklonowanie istniejacego, dzialajacego Fonta i podmiane
// nazwy oraz m_FontData. Budowanie go od zera wymagaloby odtworzenia calego drzewa
// typu, a tak mamy pewnosc, ze uklad pol zgadza sie z tym, czego oczekuje runtime.
// Naprawia polskie znaki we WSZYSTKICH czcionkach TMP w bundlu za jednym zapisem.
//
// Dla kazdego assetu TMP bez polskich diakrytykow robi to samo, co sprawdzone recznie
// na Vollkorn-Regular:
//   1. jego teksturze atlasu wciaga piksele ze strumienia .resS i ustawia m_IsReadable,
//   2. wskazuje mu zrodlowy plik czcionki i przelacza atlas na dynamiczny.
// TMP dogenerowuje wtedy brakujace glify zamiast siegac po czcionke zastepcza.
//
// Zrodlo dobierane po nazwie: szeryfowe czcionki dostaja Frauncesa, bezszeryfowe
// LiberationSans - oba TTF-y leza juz w bundlu. Podstawienie pliku spoza gry nie dziala:
// asset odwoluje sie do glifow przez indeksy, a te sa wlasciwe konkretnemu buildowi
// (sprawdzone - inny build Vollkorna daje 'z' z kreska zamiast 'a' z kreska).
static int PatchReckoningFontsPolish(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-fonts-polish <game-root> <bundle> [--dry-run]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlePath = Path.Combine(Path.GetDirectoryName(paths.LifetimeBundlePath)!, args[1]);
    if (!File.Exists(bundlePath)) { Console.Error.WriteLine($"Nie ma bundla: {bundlePath}"); return 1; }
    var dryRun = args.Skip(2).Any(a => string.Equals(a, "--dry-run", StringComparison.OrdinalIgnoreCase));

    // Polskie znaki spoza Latin-1: samo 'o z kreska' nie swiadczy o niczym, bo siedzi
    // w kazdym atlasie standardowo.
    var polish = new[] { 0x105, 0x107, 0x119, 0x142, 0x144, 0x15B, 0x17A, 0x17C };

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var assetsName = ResolveBundleAssetsFileName(bundle)!;
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
    var file = inst.file;

    // Zrodlowe TTF-y: szukamy po nazwie wsrod assetow typu Font (classId 128).
    long serifSource = 0, sansSource = 0;
    foreach (var info in file.AssetInfos.Where(a => a.TypeId == 128))
    {
        var f = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
        var n = TryGetString(f, "m_Name") ?? string.Empty;
        if (n.StartsWith("Fraunces", StringComparison.OrdinalIgnoreCase)) serifSource = info.PathId;
        else if (n.StartsWith("LiberationSans", StringComparison.OrdinalIgnoreCase)) sansSource = info.PathId;
    }
    if (serifSource == 0 && sansSource == 0)
    {
        Console.Error.WriteLine("W tym bundlu nie ma zadnego zrodlowego pliku czcionki - nie ma z czego generowac.");
        manager.UnloadAll(true);
        return 1;
    }
    Console.WriteLine($"Zrodla: szeryfowe={serifSource}, bezszeryfowe={sansSource}");

    var replacers = new List<AssetsReplacer>();
    var fixedCount = 0;
    var atlasesToInline = new List<long>();

    foreach (var info in file.AssetInfos.Where(a => a.TypeId == 114).ToList())
    {
        AssetTypeValueField root;
        try { root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!; }
        catch { continue; }

        var name = TryGetString(root, "m_Name") ?? string.Empty;
        if (!name.EndsWith(" SDF", StringComparison.Ordinal)) continue;

        var chars = root.Get("m_CharacterTable").Get("Array");
        if (chars.IsDummy) continue;
        var have = new HashSet<int>();
        foreach (var c in chars.Children)
        {
            var u = c.Get("m_Unicode");
            if (!u.IsDummy) have.Add((int)u.AsUInt);
        }
        if (polish.All(have.Contains)) { Console.WriteLine($"  {name}: ma juz polskie znaki"); continue; }

        // Nie ruszamy czcionek, ktore ktos juz ustawil na tryb dynamiczny z wlasnym
        // zrodlem - inaczej ten przebieg nadpisalby wstrzyknietego wczesniej Vollkorna
        // zastepczym Frauncesem i dialogi dostalyby obcy krój.
        if (root.Get("m_AtlasPopulationMode").AsInt == 1
            && root.Get("m_SourceFontFile").Get("m_PathID").AsLong != 0)
        {
            Console.WriteLine($"  {name}: ma juz wlasne zrodlo, zostawiam");
            continue;
        }

        var isSans = name.StartsWith("SofiaSans", StringComparison.OrdinalIgnoreCase)
                     || name.StartsWith("LiberationSans", StringComparison.OrdinalIgnoreCase)
                     || name.Contains("Inter", StringComparison.OrdinalIgnoreCase);
        var source = isSans ? (sansSource != 0 ? sansSource : serifSource)
                            : (serifSource != 0 ? serifSource : sansSource);

        foreach (var tex in root.Get("m_AtlasTextures").Get("Array").Children)
        {
            var texId = tex.Get("m_PathID").AsLong;
            if (texId != 0 && !atlasesToInline.Contains(texId)) atlasesToInline.Add(texId);
        }

        root.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
        root.Get("m_SourceFontFile").Get("m_PathID").AsLong = source;
        root.Get("m_AtlasPopulationMode").AsInt = 1;
        var multi = root.Get("m_IsMultiAtlasTexturesEnabled");
        if (!multi.IsDummy) multi.AsBool = true;

        if (!dryRun) replacers.Add(new AssetsReplacerFromMemory(file, info, root));
        Console.WriteLine($"  {name}: zrodlo -> {source} ({(isSans ? "bezszeryfowe" : "szeryfowe")}), atlas dynamiczny");
        fixedCount++;
    }

    foreach (var texId in atlasesToInline)
    {
        var info = file.AssetInfos.FirstOrDefault(a => a.PathId == texId);
        if (info is null) continue;
        var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
        var name = TryGetString(root, "m_Name");
        var stream = root.Get("m_StreamData");
        var streamPath = stream.Get("path").AsString ?? string.Empty;
        var size = (int)stream.Get("size").AsUInt;

        if (!string.IsNullOrEmpty(streamPath) && size > 0)
        {
            var resName = streamPath.Substring(streamPath.LastIndexOf('/') + 1);
            var resIndex = bundle.file.GetFileIndex(resName);
            if (resIndex < 0) { Console.Error.WriteLine($"  {name}: brak {resName}"); continue; }
            bundle.file.GetFileRange(resIndex, out var resStart, out _);
            var reader = bundle.file.DataReader;
            reader.Position = resStart + (long)stream.Get("offset").AsULong;
            root.Get("image data").AsByteArray = reader.ReadBytes(size);
            var sizeField = root.Get("m_CompleteImageSize");
            if (!sizeField.IsDummy) sizeField.AsUInt = (uint)size;
            stream.Get("offset").AsULong = 0;
            stream.Get("size").AsUInt = 0;
            stream.Get("path").AsString = string.Empty;
        }
        root.Get("m_IsReadable").AsBool = true;
        if (!dryRun) replacers.Add(new AssetsReplacerFromMemory(file, info, root));
        Console.WriteLine($"  atlas {name}: dane w assecie, do odczytu");
    }

    if (dryRun || replacers.Count == 0)
    {
        Console.WriteLine($"\n{(dryRun ? "Przebieg probny" : "Nic do zrobienia")}: czcionek do poprawy {fixedCount}.");
        manager.UnloadAll(true);

        // Nawet gdy nie ma czego poprawiac, katalog Addressables musi zgadzac sie
        // z plikiem na dysku. Rozjazd zdarza sie realnie: bundel zostal juz kiedys
        // zalatany, a catalog.json wrocil do oryginalu (np. po czesciowym
        // przywroceniu plikow). Gra odrzuca wtedy bundel z bledem "CRC Mismatch"
        // i nie wczytuje sceny. Zapis samego katalogu jest natychmiastowy -
        // nie przepakowuje niczego - wiec robimy go bezwarunkowo.
        if (!dryRun)
            SyncReckoningCatalogWithFile(paths.CatalogPath, bundlePath, args[1]);
        return 0;
    }

    var backupPath = bundlePath + ".bak";
    if (!File.Exists(backupPath)) File.Copy(bundlePath, backupPath);

    var bundleIndex = bundle.file.GetFileIndex(assetsName);
    var bundleReplacers = new List<BundleReplacer>
    {
        new BundleReplacerFromAssets(assetsName, assetsName, file, replacers, bundleIndex, manager.ClassDatabase)
    };
    var tempPath = bundlePath + ".tmp";
    WriteBundleWithOriginalCompression(bundle.file, bundleReplacers, manager.ClassDatabase, tempPath);
    manager.UnloadAll(true);
    File.Copy(tempPath, bundlePath, true);
    File.Delete(tempPath);

    PatchReckoningCatalogBundleOptions(paths.CatalogPath, args[1].Split('_').Last().Replace(".bundle", ""),
        new FileInfo(bundlePath).Length, 0);

    Console.WriteLine($"\nPoprawionych czcionek: {fixedCount}, atlasow: {atlasesToInline.Count}.");
    return 0;
}

static int PatchReckoningInjectFont(string[] args)
{
    if (args.Length < 5)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-inject-font <game-root> <bundle> <font-path-id> <ttf-file> <sdf-path-id> [nazwa]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlePath = Path.Combine(Path.GetDirectoryName(paths.LifetimeBundlePath)!, args[1]);
    var fontId = long.Parse(args[2]);
    var ttfPath = Path.GetFullPath(args[3]);
    var sdfId = long.Parse(args[4]);
    if (!File.Exists(bundlePath)) { Console.Error.WriteLine($"Nie ma bundla: {bundlePath}"); return 1; }
    if (!File.Exists(ttfPath)) { Console.Error.WriteLine($"Nie ma pliku czcionki: {ttfPath}"); return 1; }

    var fontBytes = File.ReadAllBytes(ttfPath);
    var fontName = args.Length >= 6 ? args[5] : Path.GetFileNameWithoutExtension(ttfPath);

    // Krok 1: podmiana zawartosci istniejacego assetu Font.
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var assetsName = ResolveBundleAssetsFileName(bundle)!;
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
    var file = inst.file;
    var fontInfo = file.AssetInfos.First(a => a.PathId == fontId);
    var fontRoot = manager.GetExtAsset(inst, 0, fontInfo.PathId, false, AssetReadFlags.None).baseField!;
    var oldName = TryGetString(fontRoot, "m_Name");

    // m_FontData to wektor, wiec same bajty siedza w podwezle "Array" - siegniecie
    // po AsByteArray na samym wektorze wywala sie na null.
    var dataField = fontRoot.Get("m_FontData");
    var dataArray = dataField.Get("Array");
    var target = dataArray.IsDummy ? dataField : dataArray;
    // Odczytu starego rozmiaru nie robimy: getter AsByteArray na tym polu rzuca
    // NullReference, mimo ze setter dziala. Liczbe elementow bierzemy z drzewa.
    var oldSize = target.Children?.Count ?? 0;

    fontRoot.Get("m_Name").AsString = fontName;
    target.AsByteArray = fontBytes;

    // Krok 2: przepiecie assetu TMP na nowy plik. Robimy to w TYM SAMYM zapisie -
    // osobny przebieg oznaczalby drugie przepakowanie 50-megabajtowego bundla,
    // czyli kilkadziesiat sekund czekania bez zadnego zysku.
    var sdfInfo = file.AssetInfos.First(a => a.PathId == sdfId);
    var sdfRoot = manager.GetExtAsset(inst, 0, sdfInfo.PathId, false, AssetReadFlags.None).baseField!;
    var sdfName = TryGetString(sdfRoot, "m_Name");
    sdfRoot.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
    sdfRoot.Get("m_SourceFontFile").Get("m_PathID").AsLong = fontId;
    sdfRoot.Get("m_AtlasPopulationMode").AsInt = 1;
    var multi = sdfRoot.Get("m_IsMultiAtlasTexturesEnabled");
    if (!multi.IsDummy) multi.AsBool = true;

    Console.WriteLine($"  {oldName} ({oldSize} B) -> {fontName} ({fontBytes.Length} B)");
    Console.WriteLine($"  {sdfName}: zrodlo -> {fontId}, atlas dynamiczny");

    var backupPath = bundlePath + ".bak";
    if (!File.Exists(backupPath)) File.Copy(bundlePath, backupPath);

    var replacers = new List<AssetsReplacer>
    {
        new AssetsReplacerFromMemory(file, fontInfo, fontRoot),
        new AssetsReplacerFromMemory(file, sdfInfo, sdfRoot),
    };
    var bundleReplacers = new List<BundleReplacer>
    {
        new BundleReplacerFromAssets(assetsName, assetsName, file, replacers,
            bundle.file.GetFileIndex(assetsName), manager.ClassDatabase)
    };

    var tempPath = bundlePath + ".tmp";
    WriteBundleWithOriginalCompression(bundle.file, bundleReplacers, manager.ClassDatabase, tempPath);
    manager.UnloadAll(true);
    File.Copy(tempPath, bundlePath, true);
    File.Delete(tempPath);

    PatchReckoningCatalogBundleOptions(paths.CatalogPath, args[1].Split('_').Last().Replace(".bundle", ""),
        new FileInfo(bundlePath).Length, 0);
    return 0;
}

// Wciaga piksele tekstury ze strumienia .resS z powrotem do assetu i oznacza ja
// jako czytelna.
//
// Po co: atlas TMP ma dane w zewnetrznym strumieniu (m_StreamData.path -> .resS).
// Unity laduje takie tekstury prosto na GPU i nie trzyma kopii po stronie procesora,
// wiec samo m_IsReadable = 1 nie ma czego udostepnic - TMP dalej nie moze dopisac
// glifu i wypisuje "Please make the texture readable". Dopiero dane wpisane do pola
// "image data" daja mu kopie, w ktorej moze pisac.
static int PatchReckoningTextureInline(string[] args)
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-texture-inline <game-root> <bundle> <path-id> [<path-id>...]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlePath = Path.Combine(Path.GetDirectoryName(paths.LifetimeBundlePath)!, args[1]);
    if (!File.Exists(bundlePath))
    {
        Console.Error.WriteLine($"Nie ma takiego bundla: {bundlePath}");
        return 1;
    }

    foreach (var raw in args.Skip(2))
    {
        var pathId = long.Parse(raw);
        var manager = CreateManager(paths.ManagedDir);
        var bundle = manager.LoadBundleFile(bundlePath, true);
        var assetsName = ResolveBundleAssetsFileName(bundle)!;
        var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
        var file = inst.file;
        var info = file.AssetInfos.FirstOrDefault(a => a.PathId == pathId);
        if (info is null)
        {
            Console.Error.WriteLine($"  Brak assetu {pathId}");
            manager.UnloadAll(true);
            continue;
        }

        var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
        var name = TryGetString(root, "m_Name");
        var stream = root.Get("m_StreamData");
        var streamPath = stream.Get("path").AsString ?? string.Empty;
        var size = (int)stream.Get("size").AsUInt;
        var offset = (long)stream.Get("offset").AsULong;

        if (string.IsNullOrEmpty(streamPath) || size == 0)
        {
            Console.WriteLine($"  {name}: dane juz w assecie");
            root.Get("m_IsReadable").AsBool = true;
            SaveModifiedBundleAsset(manager, bundle, file, info, root, bundlePath, assetsName);
            continue;
        }

        // Nazwa w m_StreamData jest sciezka w archiwum ("archive:/CAB-xxx/CAB-xxx.resS"),
        // a w bundlu ten plik siedzi pod sama nazwa.
        var resName = streamPath.Substring(streamPath.LastIndexOf('/') + 1);
        var resIndex = bundle.file.GetFileIndex(resName);
        if (resIndex < 0)
        {
            Console.Error.WriteLine($"  {name}: nie znalazlem {resName} w bundlu");
            manager.UnloadAll(true);
            continue;
        }

        // GetFileRange daje polozenie pliku wewnatrz rozpakowanych blokow bundla,
        // a offset z m_StreamData liczy sie wzgledem poczatku tego pliku.
        bundle.file.GetFileRange(resIndex, out var resStart, out _);
        var reader = bundle.file.DataReader;
        reader.Position = resStart + offset;
        var pixels = reader.ReadBytes(size);

        var imageData = root.Get("image data");
        imageData.AsByteArray = pixels;
        // Rownolegly licznik dlugosci - AssetsTools trzyma go osobno od samych bajtow.
        var sizeField = root.Get("m_CompleteImageSize");
        if (!sizeField.IsDummy) sizeField.AsUInt = (uint)pixels.Length;

        stream.Get("offset").AsULong = 0;
        stream.Get("size").AsUInt = 0;
        stream.Get("path").AsString = string.Empty;
        root.Get("m_IsReadable").AsBool = true;

        SaveModifiedBundleAsset(manager, bundle, file, info, root, bundlePath, assetsName);

        // Odczyt kontrolny: zrzut assetu nie pokazuje wartosci pol logicznych, wiec
        // bez tego nie wiadomo, czy zapis w ogole wszedl.
        var check = CreateManager(paths.ManagedDir);
        var b2 = check.LoadBundleFile(bundlePath, true);
        var i2 = check.LoadAssetsFileFromBundle(b2, ResolveBundleAssetsFileName(b2)!, false);
        var inf2 = i2.file.AssetInfos.First(a => a.PathId == pathId);
        var r2 = check.GetExtAsset(i2, 0, inf2.PathId, false, AssetReadFlags.None).baseField!;
        Console.WriteLine($"  {name}: wciagniete {pixels.Length} B, m_IsReadable = {r2.Get("m_IsReadable").AsBool}, "
                          + $"strumien = '{r2.Get("m_StreamData").Get("path").AsString}'");
        check.UnloadAll(true);
    }

    PatchReckoningCatalogBundleOptions(paths.CatalogPath, args[1].Split('_').Last().Replace(".bundle", ""),
        new FileInfo(bundlePath).Length, 0);
    return 0;
}

// Ustawia teksturze m_IsReadable = 1.
//
// TMP z dynamicznym atlasem musi dopisywac nowe glify do istniejacej tekstury, a ta
// przyjechala z buildu jako nie-do-odczytu. Runtime mowi to wprost:
// "Unable to add the requested character (...) Please make the texture readable."
static int PatchReckoningTextureReadable(string[] args)
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-texture-readable <game-root> <bundle> <path-id> [<path-id>...]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlePath = Path.Combine(Path.GetDirectoryName(paths.LifetimeBundlePath)!, args[1]);
    if (!File.Exists(bundlePath))
    {
        Console.Error.WriteLine($"Nie ma takiego bundla: {bundlePath}");
        return 1;
    }

    // Kazda tekstura to osobny zapis bundla, wiec lecimy po kolei - inaczej trzeba by
    // przepisywac replacery na liste, a przy kilkunastu teksturach i tak zapisujemy raz.
    foreach (var raw in args.Skip(2))
    {
        var pathId = long.Parse(raw);
        var manager = CreateManager(paths.ManagedDir);
        var bundle = manager.LoadBundleFile(bundlePath, true);
        var assetsName = bundle.file.GetAllFileNames().First(n => n.StartsWith("CAB-", StringComparison.OrdinalIgnoreCase));
        var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
        var file = inst.file;
        var info = file.AssetInfos.FirstOrDefault(a => a.PathId == pathId);
        if (info is null)
        {
            Console.Error.WriteLine($"  Brak assetu {pathId} w {args[1]}");
            manager.UnloadAll(true);
            continue;
        }

        var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
        var name = TryGetString(root, "m_Name");
        var readable = root.Get("m_IsReadable");
        if (readable.IsDummy)
        {
            Console.Error.WriteLine($"  {name}: brak pola m_IsReadable - pomijam");
            manager.UnloadAll(true);
            continue;
        }

        if (readable.AsBool)
        {
            Console.WriteLine($"  {name}: juz do odczytu");
            manager.UnloadAll(true);
            continue;
        }

        readable.AsBool = true;
        SaveModifiedBundleAsset(manager, bundle, file, info, root, bundlePath, assetsName);
        Console.WriteLine($"  {name}: m_IsReadable -> 1");
    }

    PatchReckoningCatalogBundleOptions(paths.CatalogPath, args[1].Split('_').Last().Replace(".bundle", ""),
        new FileInfo(bundlePath).Length, 0);
    return 0;
}

// Wskazuje assetowi TMP zrodlowy plik czcionki i przelacza atlas na dynamiczny.
//
// Po co: atlas Vollkorna jest statyczny i ma 242 znaki bez polskich diakrytykow
// z Latin Extended-A (jest samo "o z kreska", bo to Latin-1). TextMeshPro dobiera
// brakujace znaki z czcionki zapasowej - stad dwa kroje w jednym slowie.
// Fraunces tego nie ma, bo ma dolaczony plik TTF i tryb dynamiczny: TMP dogenerowuje
// sobie brakujace glify wlasciwym krojem.
//
// To polecenie sluzy do TANIEJ WERYFIKACJI, czy dynamiczny atlas w ogole dziala
// w tej grze - wskazuje istniejacy juz w bundlu TTF. Docelowo trzeba wstrzyknac
// wlasciwy TTF Vollkorna jako nowy asset.
static int PatchReckoningFontSource(string[] args)
{
    if (args.Length < 4)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-font-source <game-root> <bundle> <sdf-path-id> <font-path-id> [--static]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlePath = Path.Combine(Path.GetDirectoryName(paths.LifetimeBundlePath)!, args[1]);
    if (!File.Exists(bundlePath))
    {
        Console.Error.WriteLine($"Nie ma takiego bundla: {bundlePath}");
        return 1;
    }

    var sdfPathId = long.Parse(args[2]);
    var fontPathId = long.Parse(args[3]);
    var dynamic = !args.Skip(4).Any(a => string.Equals(a, "--static", StringComparison.OrdinalIgnoreCase));

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var assetsName = bundle.file.GetAllFileNames().First(n => n.StartsWith("CAB-", StringComparison.OrdinalIgnoreCase));
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == sdfPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    var name = TryGetString(root, "m_Name");
    root.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
    root.Get("m_SourceFontFile").Get("m_PathID").AsLong = fontPathId;
    root.Get("m_AtlasPopulationMode").AsInt = dynamic ? 1 : 0;

    // Bez tego TMP nie ma gdzie dopisac nowych glifow: oryginalny atlas jest pelny.
    var multi = root.Get("m_IsMultiAtlasTexturesEnabled");
    if (!multi.IsDummy) multi.AsInt = 1;

    SaveModifiedBundleAsset(manager, bundle, file, info, root, bundlePath, assetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, args[1].Split('_').Last().Replace(".bundle", ""),
        new FileInfo(bundlePath).Length, 0);

    Console.WriteLine($"{name}: zrodlo czcionki -> {fontPathId}, atlas {(dynamic ? "dynamiczny" : "statyczny")}");
    return 0;
}

// Krok 2 instalacji: BepInEx + plugin + slownik. Bez tego gra pokazuje angielski,
// bo runtime I2 rejestruje wylacznie en/fr i polski slot z bundla jest nieosiagalny.
static int DeployReckoningPlugin(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: deploy-reckoning-plugin <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var force = args.Skip(1).Any(a => string.Equals(a, "--force", StringComparison.OrdinalIgnoreCase));

    var pluginDll = FindInstallerResourceFile("plugin", "ReckoningPlPlugin.dll");
    if (pluginDll is null)
    {
        Console.Error.WriteLine("BLAD: Nie znaleziono pliku plugin/ReckoningPlPlugin.dll w paczce instalatora.");
        return 1;
    }

    var bepInExDir = Path.Combine(gameRoot, "BepInEx");
    var coreDir = Path.Combine(bepInExDir, "core");
    if (force || !Directory.Exists(coreDir))
    {
        var payload = FindInstallerResourceFile("plugin", "BepInEx_IL2CPP.zip");
        if (payload is null)
        {
            Console.Error.WriteLine("BLAD: Brak BepInEx w katalogu gry i brak plugin/BepInEx_IL2CPP.zip w paczce.");
            return 1;
        }

        Console.WriteLine($"  Rozpakowywanie BepInEx: {Path.GetFileName(payload)}");
        System.IO.Compression.ZipFile.ExtractToDirectory(payload, gameRoot, overwriteFiles: true);
    }
    else
    {
        Console.WriteLine("  BepInEx juz zainstalowany - pomijam rozpakowanie (--force wymusza).");
    }

    var pluginsDir = Path.Combine(bepInExDir, "plugins");
    Directory.CreateDirectory(pluginsDir);
    var targetDll = Path.Combine(pluginsDir, "ReckoningPlPlugin.dll");
    File.Copy(pluginDll, targetDll, true);
    Console.WriteLine($"  Skopiowano plugin: {targetDll}");

    // Slownik czytamy ze slotu PL, ktory krok 1 wlasnie zapisal w bundlu - dzieki temu
    // plik tekstowy nie moze sie rozjechac z tym, co siedzi w assetach.
    var dictResult = ExportReckoningPlDictionary(new[] { gameRoot, Path.Combine(pluginsDir, "reckoning_pl.txt") });
    if (dictResult != 0)
        return dictResult;

    EnsureReckoningSteamAppId(gameRoot);

    Console.WriteLine("Plugin gotowy. Przy pierwszym uruchomieniu BepInEx generuje interopy - to trwa dluzej niz zwykle.");
    return 0;
}

// Bundle, w ktorych siedza atlasy czcionek z tekstem widocznym dla gracza.
// lifetimesystems ma 15 kopii Vollkorna, ale ani jednego pliku TTF, wiec nie ma
// tam z czego generowac glifow - pomijamy go swiadomie.
// Doprowadza wpis w katalogu Addressables do zgodnosci z plikiem lezacym na dysku.
// Mowi glosno, gdy cos poprawil - taki rozjazd zwykle znaczy, ze ktos przywrocil
// czesc plikow gry, i warto, zeby uzytkownik o tym wiedzial.
static void SyncReckoningCatalogWithFile(string catalogPath, string bundlePath, string bundleFileName)
{
    try
    {
        var hash = bundleFileName.Split('_').Last().Replace(".bundle", "");
        var size = new FileInfo(bundlePath).Length;
        PatchReckoningCatalogBundleOptions(catalogPath, hash, size, 0);
        Console.WriteLine($"  katalog Addressables zsynchronizowany ({size} B)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  UWAGA: nie udalo sie odswiezyc katalogu ({ex.Message}).");
    }
}

// Krok 3 instalacji: polskie znaki w czcionkach.
//
// Atlasy w grze maja 242 znaki i konczą sie na Latin-1, wiec brakuje w nich
// wszystkiego poza "o z kreska". TextMeshPro dobiera brakujace litery z czcionki
// zapasowej i w jednym slowie wychodza dwa kroje.
//
// Naprawa ma trzy czesci, wszystkie wymagane (kazda wyszla z komunikatu runtime'u,
// nie z domyslu):
//   1. atlas przechodzi w tryb dynamiczny i dostaje wskaznik na plik TTF,
//   2. tekstura atlasu dostaje m_IsReadable = 1,
//   3. piksele tekstury wracaja ze strumienia .resS do samego assetu - inaczej
//      Unity trzyma je tylko na GPU i flaga z punktu 2 nie ma czego udostepnic.
static int SetupReckoningPolishFonts(string gameRoot)
{
    var paths = GetReckoningPaths(gameRoot);
    var bundleDir = Path.GetDirectoryName(paths.LifetimeBundlePath)!;
    if (!Directory.Exists(bundleDir))
    {
        Console.WriteLine($"  UWAGA: brak katalogu bundli Addressables: {bundleDir}");
        return 1;
    }

    var prefixes = new[]
    {
        "ui_assets_all_",
        "mainmenusystems_assets_all_",
        "gameplaysystems_assets_all_",
    };

    var present = new List<string>();
    foreach (var prefix in prefixes)
    {
        var match = Directory.GetFiles(bundleDir, prefix + "*.bundle").FirstOrDefault();
        if (match != null)
            present.Add(Path.GetFileName(match));
    }

    // Vollkorn to czcionka dialogow - najbardziej rzuca sie w oczy, wiec dostaje
    // wlasny plik zrodlowy zamiast zastepczego Frauncesa. Musi to byc DOKLADNIE ten
    // plik, ktorego uzyli tworcy: asset TMP trzyma indeksy glifow, a nie kody znakow,
    // wiec inne wydanie tego samego kroju rysuje sasiednie litery ("niz" -> "nia").
    var vollkorn = FindInstallerResourceFile("fonts", "Vollkorn-Regular.ttf");
    var uiBundleName = present.FirstOrDefault(b => b.StartsWith("ui_assets_all_", StringComparison.OrdinalIgnoreCase));
    var uiBundle = uiBundleName != null ? Path.Combine(bundleDir, uiBundleName) : null;
    if (vollkorn is not null && uiBundle is not null && File.Exists(uiBundle))
    {
        var ids = FindReckoningFontInjectionTargets(uiBundle, paths.ManagedDir);
        if (ids is not null)
        {
            var r = PatchReckoningInjectFont(new[]
            {
                gameRoot, uiBundleName,
                ids.Value.orphanFontId.ToString(), vollkorn,
                ids.Value.sdfId.ToString(), "Vollkorn-Regular",
            });
            if (r != 0) Console.WriteLine("  UWAGA: nie udalo sie wstrzyknac Vollkorna, dialogi dostana zastepczy kroj.");
        }
    }
    else if (vollkorn is null)
    {
        Console.WriteLine("  UWAGA: brak fonts/Vollkorn-Regular.ttf w paczce - dialogi dostana zastepczy kroj.");
    }

    var total = 0;
    var done = 0;
    var wholeStart = DateTime.UtcNow;

    foreach (var bundle in present)
    {
        done++;
        var mb = new FileInfo(Path.Combine(bundleDir, bundle)).Length / 1024 / 1024;
        Console.WriteLine();
        Console.WriteLine($"  --- bundel {done}/{present.Count}: {bundle.Split('_')[0]} ({mb} MB) ---");
        if (PatchReckoningFontsPolish(new[] { gameRoot, bundle }) == 0) total++;
    }

    var mins = (DateTime.UtcNow - wholeStart).TotalMinutes;
    Console.WriteLine();
    Console.WriteLine($"Czcionki: przetworzono {total} z {present.Count} bundli w {mins:F1} min.");
    return 0;
}

// Szuka po nazwie, nie po zapisanym na sztywno PathId - te sa stabilne tylko
// w obrebie jednej wersji gry.
static (long orphanFontId, long sdfId)? FindReckoningFontInjectionTargets(string bundlePath, string managedDir)
{
    var manager = CreateManager(managedDir);
    try
    {
        var bundle = manager.LoadBundleFile(bundlePath, true);
        var inst = manager.LoadAssetsFileFromBundle(bundle, ResolveBundleAssetsFileName(bundle)!, false);
        long orphan = 0, sdf = 0;

        foreach (var info in inst.file.AssetInfos.Where(a => a.TypeId == 128))
        {
            var f = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
            // NotInter to jedyny asset Font, na ktory nie wskazuje zaden asset TMP -
            // wolne miejsce na nasz plik.
            if ((TryGetString(f, "m_Name") ?? "").StartsWith("NotInter", StringComparison.OrdinalIgnoreCase))
                orphan = info.PathId;
        }

        foreach (var info in inst.file.AssetInfos.Where(a => a.TypeId == 114))
        {
            AssetTypeValueField f;
            try { f = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!; }
            catch { continue; }
            if (TryGetString(f, "m_Name") == "Vollkorn-Regular SDF") sdf = info.PathId;
        }

        return (orphan != 0 && sdf != 0) ? (orphan, sdf) : null;
    }
    finally { manager.UnloadAll(true); }
}

// Bez tego pliku gra startuje DWA razy, gdy jest wstrzykniety BepInEx.
//
// GameAssembly.dll wola SteamAPI_RestartAppIfNecessary(2658720). Ta funkcja konczy
// proces i kaze Steamowi uruchomic gre ponownie, jesli uzna, ze nie zostala odpalona
// przez Steama. Obecnosc steam_appid.txt sprawia, ze zwraca "nie trzeba restartowac".
// Zweryfikowane na zywo 06.08.2026: bez pliku dwa procesy i dwa logi BepInEx
// (drugi nie mogl otworzyc LogOutput.log), z plikiem - jeden.
//
// Czemu wyzwala to dopiero Doorstop, nie wiadomo; bez BepInEx podwojnego startu nie ma.
static void EnsureReckoningSteamAppId(string gameRoot)
{
    const string appId = "2658720";
    var path = Path.Combine(gameRoot, "steam_appid.txt");
    try
    {
        if (File.Exists(path) && File.ReadAllText(path).Trim() == appId)
        {
            Console.WriteLine("  steam_appid.txt juz jest.");
            return;
        }

        // Bez BOM i bez konca linii - Steam czyta ten plik doslownie.
        File.WriteAllText(path, appId, new UTF8Encoding(false));
        Console.WriteLine($"  Zapisano steam_appid.txt ({appId}) - bez niego gra startuje dwa razy.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  UWAGA: nie udalo sie zapisac steam_appid.txt ({ex.Message}).");
        Console.WriteLine("  Gra bedzie dzialac, ale moze uruchamiac sie dwukrotnie.");
    }
}

static int ImportReckoningNativePlStrictAssets(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: import-reckoning-native-pl-strict-assets <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var translationDir = GetReckoningTranslationDir(gameRoot);
    var translations = LoadReckoningTranslations(translationDir, includeInstallerOverrides: false);
    if (translations.Count == 0)
    {
        Console.Error.WriteLine($"BLAD: Nie znaleziono polskich tlumaczen w: {translationDir}");
        return 1;
    }

    if (!File.Exists(paths.LifetimeBundlePath))
    {
        Console.WriteLine($"  [INFO] Nie znaleziono pliku lifetimesystems bundle ({paths.LifetimeBundlePath}). Krok 1 pominiety.");
        return 0;
    }

    var manager = CreateManager(paths.ManagedDir);
    try
    {
        var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
        var assetsName = ResolveBundleAssetsFileName(bundle) ?? paths.LifetimeAssetsName;
        var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
        var file = inst.file;
        var info = file.AssetInfos.FirstOrDefault(a => a.PathId == paths.I2LanguagesPathId);
        if (info == null)
        {
            foreach (var ai in file.AssetInfos.Where(a => a.TypeId == 114))
            {
                try
                {
                    var f = manager.GetExtAsset(inst, 0, ai.PathId, false, AssetReadFlags.None).baseField;
                    if (TryGetString(f, "m_Name") == "I2Languages")
                    {
                        info = ai;
                        break;
                    }
                }
                catch { }
            }
        }

        if (info == null)
        {
            Console.WriteLine("  [INFO] Nie znaleziono I2Languages w bundlu. Krok 1 pominiety.");
            return 0;
        }

        var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

        var languages = GetArrayChildren(root, "mSource", "mLanguages");
        if (languages.Count < 2)
        {
            Console.WriteLine("  [INFO] I2Languages ma za malo slotow. Krok 1 pominiety.");
            return 0;
        }

        var languageIndex = EnsureRonyPolishLanguageStrict(root);
        var normalized = NormalizeRonyTermLanguageArrays(root, languageIndex + 1, languageIndex);
        var applied = ApplyRonyPolishTranslations(root, languageIndex, translations);

        SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, assetsName);
        var lifetimeHash = Path.GetFileName(paths.LifetimeBundlePath).Split('_').Last().Replace(".bundle", "");
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, lifetimeHash, new FileInfo(paths.LifetimeBundlePath).Length, 0);

        Console.WriteLine($"Import jezykowy I2 zakonczony:");
        Console.WriteLine($"  [0] English/en");
        Console.WriteLine($"  [1] French/fr");
        Console.WriteLine($"  [{languageIndex}] Polski/pl");
        Console.WriteLine($"Znormalizowano {normalized} tablic termow I2 dla slotu polskiego.");
        Console.WriteLine($"Wgrano {applied} polskich termow do slotu I2.");
        return 0;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  [INFO] Modyfikacja assetu I2 pominieta ({ex.Message}). BepInEx dostarczy pelne tlumaczenie w runtime.");
        return 0;
    }
    finally
    {
        manager.UnloadAll(true);
    }
}

static int ImportReckoningNativePl(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: import-reckoning-native-pl <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var translationDir = GetReckoningTranslationDir(gameRoot);
    var translations = LoadReckoningTranslations(translationDir);
    if (translations.Count == 0)
    {
        Console.Error.WriteLine($"BLAD: Nie znaleziono polskich tlumaczen w: {translationDir}");
        return 1;
    }

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    // Reckoning exposes a `pl` enum/code, but the runtime does not activate the
    // added third I2 language correctly. Use the shipped French slot instead:
    // the game already applies it end-to-end, and the menu label is localized
    // to "Polski" through UI/Settings/Language_FR.
    var languageIndex = FindRonyLanguageIndex(root, "French", "fr");
    if (languageIndex < 0)
        throw new InvalidOperationException("I2Languages has no French language slot to reuse for Polish.");

    SetRonyLanguageSlotFields(root, languageIndex, "Polski", "fr", "PL");
    var applied = ApplyRonyPolishTranslations(root, languageIndex, translations);
    SetRonyTermLanguage(root, "UI/Settings/Language_FR", 0, "Polski");
    SetRonyTermLanguage(root, "UI/Settings/Language_FR", languageIndex, "Polski");

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    PatchReckoningUserSettingsLanguage("pl", "fr");
    PatchReckoningUserSettingsLanguage("en", "fr");
    Console.WriteLine($"Imported {applied} Polish terms into: {paths.LifetimeBundlePath}");
    Console.WriteLine("Skipped hardcoded Reckoning UI bundle patch to keep Addressables stable.");
    return 0;
}

static void PatchReckoningI2RuntimeLanguageNames(ReckoningPaths paths, bool restore)
{
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    var languages = GetArrayChildren(root, "mSource", "mLanguages");
    var englishIndex = FindRonyLanguageIndexByCode(root, "en");
    var frenchIndex = FindRonyLanguageIndexByCode(root, "fr");
    var polishIndex = FindRonyLanguageIndexByCode(root, "pl");
    if (englishIndex < 0 || frenchIndex < 0 || polishIndex < 0)
        throw new InvalidOperationException($"Expected en/fr/pl I2 language codes before patching runtime names. Found {languages.Count} language entries.");

    TrySetChildString(languages[englishIndex], "Name", restore ? "English" : "en");
    TrySetChildString(languages[frenchIndex], "Name", restore ? "French" : "fr");
    TrySetChildString(languages[polishIndex], "Name", restore ? "Polski" : "pl");

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);

    Console.WriteLine(restore
        ? "Restored I2 language names to English/French/Polski."
        : "Patched I2 language names to code-like en/fr/pl without changing language codes or term values.");
}

static int InspectReckoningNativePl(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: inspect-reckoning-native-pl <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);

    var i2Root = manager.GetExtAsset(inst, 0, paths.I2LanguagesPathId, false, AssetReadFlags.None).baseField!;
    var languages = GetArrayChildren(i2Root, "mSource", "mLanguages");
    var terms = GetArrayChildren(i2Root, "mSource", "mTerms");

    Console.WriteLine($"GameRoot: {gameRoot}");
    Console.WriteLine($"LifetimeBundleLength: {new FileInfo(paths.LifetimeBundlePath).Length}");
    Console.WriteLine($"I2LanguagesPathId: {paths.I2LanguagesPathId}");
    Console.WriteLine($"I2LanguageCount: {languages.Count}");
    for (var index = 0; index < languages.Count; index++)
    {
        var language = languages[index];
        var flags = TryFormatPrimitiveField(TryGetField(language, "Flags"));
        var compressed = TryFormatPrimitiveField(TryGetField(language, "Compressed"));
        Console.WriteLine(
            $"  [{index}] Name='{TryGetString(language, "Name")}' Code='{TryGetString(language, "Code")}' " +
            $"GoogleCode='{TryGetString(language, "GoogleCode")}' ShortName='{TryGetString(language, "ShortName")}' " +
            $"Flags='{flags}' Compressed='{compressed}'");
    }

    Console.WriteLine($"TermCount: {terms.Count}");
    PrintRonyArrayLengthDistribution(terms, "Languages");
    PrintRonyArrayLengthDistribution(terms, "Flags");
    PrintRonyArrayLengthDistribution(terms, "Languages_Touch");
    PrintRonyTermSummary(terms, "UI/Settings/Language_PL");
    PrintRonyTermSummary(terms, "UI/Settings/Language_FR");
    PrintRonyTermSummary(terms, "UI/Settings/Gameplay/Language/Title");
    PrintRonyTermSummary(terms, "UI/Settings/Gameplay/FontSize/Title");
    PrintRonyTermSummary(terms, "UI/MainMenu/Buttons/Exit");
    PrintRonyTermSummary(terms, "UI/MainMenu/Rony/CharacterSelect");
    PrintRonyTermSummary(terms, "UI/MainMenu/Rony/KaliDescription");
    PrintRonyTermSummary(terms, "UI/MainMenu/Rony/PadraicDescription");
    PrintRonyTermSummary(terms, "UI/MainMenu/Rony/AvailablePoints");
    PrintRonyTermSummary(terms, "UI/MainMenu/Rony/Disciplines");
    PrintRonyTermSummary(terms, "UI/MainMenu/Rony/StartGame");
    PrintRonyTermSummary(terms, "UI/Disciplines/AnimalismName");
    PrintRonyTermSummary(terms, "UI/Disciplines/AnimalismDescription");
    PrintRonyTermSummary(terms, "UI/NightsDefinitions/1/ChapterName");
    PrintRonyTermSummary(terms, "UI/NightsDefinitions/1/DisplayName");
    PrintRonyTermSummary(terms, "UI/NightsDefinitions/1/JournalDescription");
    PrintRonyTermSummary(terms, "UI/NightsDefinitions/1/JournalDescriptionOnAxis");
    PrintRonyTermSummary(terms, "UI/NightsDefinitions/1/JournalName");
    PrintRonyTermSummary(terms, "UI/LoremIpsum/Long");

    foreach (var pathId in new[] { 5147451715783859912L, -5265085704545341463L, 7210130396658174841L })
    {
        var info = inst.file.AssetInfos.FirstOrDefault(assetInfo => assetInfo.PathId == pathId);
        if (info is null)
            continue;

        var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField;
        Console.WriteLine($"AssetPathId: {pathId} Name='{TryGetString(root!, "m_Name")}'");
        if (pathId == 5147451715783859912L)
        {
            var allowed = GetArrayChildren(root!, "_allowedLanguages");
            Console.WriteLine($"  LocalizationSystem._allowedLanguages.Count={allowed.Count}");
        }
        else if (pathId == 7210130396658174841L)
        {
            Console.WriteLine($"  LanguageSetting._defaultValue={TryGetField(root!, "_defaultValue")?.AsInt.ToString() ?? "?"}");
            Console.WriteLine($"  LanguageSetting._useSystemLanguageAsDefault={TryGetField(root!, "_useSystemLanguageAsDefault")?.AsByte.ToString() ?? "?"}");
        }
    }

    var settingsConfigInfo = inst.file.AssetInfos.FirstOrDefault(assetInfo =>
    {
        try
        {
            var candidateRoot = manager.GetExtAsset(inst, 0, assetInfo.PathId, false, AssetReadFlags.None).baseField;
            return candidateRoot is not null && string.Equals(TryGetString(candidateRoot, "m_Name"), "SettingsConfig", StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    });

    if (settingsConfigInfo is not null)
    {
        var settingsConfigRoot = manager.GetExtAsset(inst, 0, settingsConfigInfo.PathId, false, AssetReadFlags.None).baseField!;
        var categories = GetArrayChildren(settingsConfigRoot, "_categories");
        Console.WriteLine($"SettingsConfig.PathId: {settingsConfigInfo.PathId}");
        for (var categoryIndex = 0; categoryIndex < categories.Count; categoryIndex++)
        {
            var category = categories[categoryIndex];
            var categoryName = TryGetField(category, "_name") is { } categoryNameField
                ? (TryGetString(categoryNameField, "_key") ?? string.Empty)
                : string.Empty;
            var settings = GetArrayChildren(category, "_settings");
            Console.WriteLine($"  Category[{categoryIndex}] Key='{categoryName}' Settings={settings.Count}");
            for (var settingIndex = 0; settingIndex < settings.Count; settingIndex++)
            {
                var container = settings[settingIndex];
                var objectField = TryGetField(container, "ObjectField");
                var description = objectField is null ? "<missing ObjectField>" : DescribeIntraFilePPtr(manager, inst, objectField);
                Console.WriteLine($"    Setting[{settingIndex}] {description}");
            }
        }
    }

    manager.UnloadAll(true);

    var switchSettings = new List<SwitchLanguageSettingScan>();
    var xboxSupportedLists = new List<XboxSupportedLanguageScan>();
    var scriptInstances = new List<MonoBehaviourScriptInstanceScan>();
    var languageHits = new List<LanguageAssetScan>();
    var translationManagers = new List<TranslationManagerAssetScan>();
    foreach (var assetPath in GetReckoningInspectionFiles(paths.DataDir))
    {
        ScanCoteriesLanguageAssetFile(
            paths.ManagedDir,
            assetPath,
            languageHits,
            translationManagers,
            switchSettings,
            xboxSupportedLists,
            scriptInstances);
    }

    Console.WriteLine("RuntimeAssetScan:");
    Console.WriteLine($"  ScannedFiles={string.Join(", ", GetReckoningInspectionFiles(paths.DataDir).Select(Path.GetFileName))}");
    Console.WriteLine($"  LanguageSO.Count={languageHits.Count}");
    Console.WriteLine($"  TranslationManager.Count={translationManagers.Count}");
    Console.WriteLine($"  SwitchLanguageSettings.Count={switchSettings.Count}");
    foreach (var hit in switchSettings.OrderBy(h => h.LanguageId).ThenBy(h => h.FileName).ThenBy(h => h.PathId))
    {
        Console.WriteLine($"    SwitchLanguageSettings File='{hit.FileName}' PathId={hit.PathId} LanguageId='{hit.LanguageId}' Title='{hit.TitleName}'");
    }

    Console.WriteLine($"  XboxSupportedLanguages.Count={xboxSupportedLists.Count}");
    foreach (var hit in xboxSupportedLists.OrderBy(h => h.FileName).ThenBy(h => h.PathId))
    {
        Console.WriteLine($"    XboxSupportedLanguages File='{hit.FileName}' PathId={hit.PathId} Name='{hit.Name}' Entries={hit.Entries.Count}");
        foreach (var entry in hit.Entries)
            Console.WriteLine($"      {entry}");
    }

    Console.WriteLine($"  ScriptInstances.Count={scriptInstances.Count}");
    foreach (var hit in scriptInstances.OrderBy(h => h.ScriptName).ThenBy(h => h.FileName).ThenBy(h => h.PathId))
    {
        Console.WriteLine($"    Script='{hit.ScriptName}' File='{hit.FileName}' PathId={hit.PathId} Assembly='{hit.ScriptAssembly}' ScriptAsset='{hit.ScriptAssetFile}'");
    }

    PrintReckoningLanguageSetterPatchState(paths);
    return 0;
}

static int InspectReckoningLanguageState(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: inspect-reckoning-language-state <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var settingsRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "AppData",
        "LocalLow",
        "DrawDistance",
        "VtM Reckoning of New York",
        "Steam");

    string? settingsPath = null;
    string? settingsLanguage = null;
    if (Directory.Exists(settingsRoot))
    {
        settingsPath = Directory
            .EnumerateFiles(settingsRoot, "Settings", SearchOption.AllDirectories)
            .FirstOrDefault(path => path.IndexOf($"{Path.DirectorySeparatorChar}Fullgame{Path.DirectorySeparatorChar}Common{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) >= 0);

        if (!string.IsNullOrWhiteSpace(settingsPath) && File.Exists(settingsPath))
            settingsLanguage = TryReadReckoningSettingsLanguage(settingsPath);
    }

    const string registryPath = @"Software\DrawDistance\VtM Reckoning of New York";
    string? registryValueName = null;
    string? registryLanguage = null;
    using (var key = Registry.CurrentUser.OpenSubKey(registryPath, false))
    {
        if (key is not null)
        {
            registryValueName = key.GetValueNames()
                .FirstOrDefault(name => name.StartsWith("I2 Language", StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(registryValueName))
                registryLanguage = DecodeRegistryString(key.GetValue(registryValueName));
        }
    }

    Console.WriteLine($"GameRoot: {gameRoot}");
    Console.WriteLine($"SettingsPath: {settingsPath ?? "<not found>"}");
    Console.WriteLine($"Settings.LanguageSetting.Value: {settingsLanguage ?? "<not found>"}");
    Console.WriteLine($"RegistryKey: HKCU\\{registryPath}");
    Console.WriteLine($"RegistryValue: {registryValueName ?? "<not found>"}");
    Console.WriteLine($"RegistryLanguage: {registryLanguage ?? "<not found>"}");
    return 0;
}

static int InspectReckoningUiScripts(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: inspect-reckoning-ui-scripts <reckoning-game-root> [script-filter] [gameobject-filter]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var scriptFilter = args.Length >= 2 ? args[1] : string.Empty;
    var gameObjectFilter = args.Length >= 3 ? args[2] : string.Empty;
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.UiBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.UiAssetsName, false);
    var monoScriptCache = new Dictionary<string, Dictionary<long, MonoScriptAssetScan>>(StringComparer.OrdinalIgnoreCase);

    foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            var scriptInfo = ResolveMonoScriptInfo(paths.ManagedDir, paths.UiBundlePath, inst, root, monoScriptCache);
            var scriptName = scriptInfo?.ClassName ?? string.Empty;
            var gameObjectName = ResolveGameObjectName(paths.ManagedDir, paths.UiBundlePath, inst, root, monoScriptCache);

            if (!string.IsNullOrWhiteSpace(scriptFilter) &&
                scriptName.IndexOf(scriptFilter, StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(gameObjectFilter) &&
                gameObjectName.IndexOf(gameObjectFilter, StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            Console.WriteLine($"{info.PathId}\tscript={scriptName}\tgameObject={gameObjectName}");
        }
        catch
        {
        }
    }

    manager.UnloadAll(true);
    return 0;
}

static int InspectReckoningUiComponent(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: inspect-reckoning-ui-component <reckoning-game-root> <path-id> [max-depth]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    if (!long.TryParse(args[1], out var pathId))
    {
        Console.Error.WriteLine("Invalid path id.");
        return 1;
    }

    var maxDepth = args.Length >= 3 && int.TryParse(args[2], out var parsedDepth) ? parsedDepth : 5;
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.UiBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.UiAssetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{paths.UiAssetsName}' from bundle '{paths.UiBundlePath}'.");
        return 1;
    }

    var assetInfo = inst.file.AssetInfos.FirstOrDefault(info => info.PathId == pathId);
    if (assetInfo is null)
    {
        Console.Error.WriteLine($"Path id {pathId} not found in UI assets.");
        manager.UnloadAll(true);
        return 1;
    }

    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField;
    if (root is null)
    {
        Console.Error.WriteLine($"Could not load asset {pathId}.");
        manager.UnloadAll(true);
        return 1;
    }

    var monoScripts = new Dictionary<long, (string Name, string ClassName, string AssemblyName)>();
    foreach (var info in inst.file.AssetInfos.Where(info => info.TypeId == 115))
    {
        try
        {
            var scriptRoot = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (scriptRoot is null)
                continue;

            monoScripts[info.PathId] = (
                TryGetString(scriptRoot, "m_Name") ?? string.Empty,
                TryGetString(scriptRoot, "m_ClassName") ?? string.Empty,
                TryGetString(scriptRoot, "m_AssemblyName") ?? string.Empty);
        }
        catch
        {
        }
    }

    var scriptPathId = TryGetField(TryGetField(root, "m_Script"), "m_PathID")?.AsLong ?? 0;
    monoScripts.TryGetValue(scriptPathId, out var scriptInfo);
    var gameObjectName = ResolveIntraFileGameObjectName(manager, inst, root);

    Console.WriteLine($"GameRoot: {gameRoot}");
    Console.WriteLine($"Bundle: {paths.UiBundlePath}");
    Console.WriteLine($"AssetsFile: {paths.UiAssetsName}");
    Console.WriteLine($"PathId: {pathId}");
    Console.WriteLine($"TypeId: {assetInfo.TypeId}");
    Console.WriteLine($"Script: {scriptInfo.ClassName} ({scriptInfo.AssemblyName})");
    Console.WriteLine($"GameObject: {gameObjectName}");
    DumpField(root, 0, maxDepth);
    manager.UnloadAll(true);
    return 0;
}

static int DumpReckoningUiAssetNames(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: dump-reckoning-ui-asset-names <reckoning-game-root> [name-filter]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var filter = args.Length >= 2 ? args[1] : string.Empty;
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.UiBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.UiAssetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{paths.UiAssetsName}' from bundle '{paths.UiBundlePath}'.");
        manager.UnloadAll(true);
        return 1;
    }

    Console.WriteLine($"GameRoot: {gameRoot}");
    Console.WriteLine($"Bundle: {paths.UiBundlePath}");
    Console.WriteLine($"AssetsFile: {paths.UiAssetsName}");
    DumpAssetNamesFromInstance(manager, inst, filter);
    manager.UnloadAll(true);
    return 0;
}

static int DumpReckoningLifetimeAssetNames(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: dump-reckoning-lifetime-asset-names <reckoning-game-root> [name-filter]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var filter = args.Length >= 2 ? args[1] : string.Empty;
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{paths.LifetimeAssetsName}' from bundle '{paths.LifetimeBundlePath}'.");
        manager.UnloadAll(true);
        return 1;
    }

    Console.WriteLine($"GameRoot: {gameRoot}");
    Console.WriteLine($"Bundle: {paths.LifetimeBundlePath}");
    Console.WriteLine($"AssetsFile: {paths.LifetimeAssetsName}");
    DumpAssetNamesFromInstance(manager, inst, filter);
    manager.UnloadAll(true);
    return 0;
}

static int InspectReckoningLifetimeAsset(string[] args)
{
    if (args.Length < 2)
    {
        Console.Error.WriteLine("Usage: inspect-reckoning-lifetime-asset <reckoning-game-root> <path-id> [max-depth]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    if (!long.TryParse(args[1], out var pathId))
    {
        Console.Error.WriteLine("Invalid path id.");
        return 1;
    }

    var maxDepth = args.Length >= 3 && int.TryParse(args[2], out var parsedDepth) ? parsedDepth : 5;
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    if (inst is null)
    {
        Console.Error.WriteLine($"Could not load assets file '{paths.LifetimeAssetsName}' from bundle '{paths.LifetimeBundlePath}'.");
        manager.UnloadAll(true);
        return 1;
    }

    var assetInfo = inst.file.AssetInfos.FirstOrDefault(info => info.PathId == pathId);
    if (assetInfo is null)
    {
        Console.Error.WriteLine($"Path id {pathId} not found in lifetime assets.");
        manager.UnloadAll(true);
        return 1;
    }

    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField;
    if (root is null)
    {
        Console.Error.WriteLine($"Could not load asset {pathId}.");
        manager.UnloadAll(true);
        return 1;
    }

    var monoScripts = new Dictionary<long, (string Name, string ClassName, string AssemblyName)>();
    foreach (var info in inst.file.AssetInfos.Where(info => info.TypeId == 115))
    {
        try
        {
            var scriptRoot = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (scriptRoot is null)
                continue;

            monoScripts[info.PathId] = (
                TryGetString(scriptRoot, "m_Name") ?? string.Empty,
                TryGetString(scriptRoot, "m_ClassName") ?? string.Empty,
                TryGetString(scriptRoot, "m_AssemblyName") ?? string.Empty);
        }
        catch
        {
        }
    }

    var scriptPathId = TryGetField(TryGetField(root, "m_Script"), "m_PathID")?.AsLong ?? 0;
    monoScripts.TryGetValue(scriptPathId, out var scriptInfo);
    var gameObjectName = ResolveIntraFileGameObjectName(manager, inst, root);

    Console.WriteLine($"GameRoot: {gameRoot}");
    Console.WriteLine($"Bundle: {paths.LifetimeBundlePath}");
    Console.WriteLine($"AssetsFile: {paths.LifetimeAssetsName}");
    Console.WriteLine($"PathId: {pathId}");
    Console.WriteLine($"TypeId: {assetInfo.TypeId}");
    Console.WriteLine($"Script: {scriptInfo.ClassName} ({scriptInfo.AssemblyName})");
    Console.WriteLine($"GameObject: {gameObjectName}");
    DumpField(root, 0, maxDepth);
    manager.UnloadAll(true);
    return 0;
}

static string? ResolveBundleAssetsFileName(BundleFileInstance bundle)
{
    foreach (var dirInfo in bundle.file.BlockAndDirInfo.DirectoryInfos)
    {
        var n = dirInfo.Name;
        if (string.IsNullOrEmpty(n)) continue;
        if (n.EndsWith(".resS", StringComparison.OrdinalIgnoreCase)) continue;
        if (n.EndsWith(".resource", StringComparison.OrdinalIgnoreCase)) continue;
        return n;
    }
    return null;
}

static int DumpReckoningBundleNames(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: dump-reckoning-bundle-names <reckoning-game-root> <bundle-filename> [name-filter]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlesDir = Path.GetDirectoryName(paths.LifetimeBundlePath)!;
    var bundleFile = args.Length >= 2 ? args[1] : string.Empty;
    var filter = args.Length >= 3 ? args[2] : string.Empty;
    var bundlePath = Path.Combine(bundlesDir, bundleFile);
    if (!File.Exists(bundlePath))
    {
        Console.Error.WriteLine($"Bundle not found: {bundlePath}");
        return 1;
    }

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var assetsName = ResolveBundleAssetsFileName(bundle);
    if (assetsName is null) { Console.Error.WriteLine("No assets file in bundle."); return 1; }
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
    Console.WriteLine($"Bundle: {bundlePath}");
    Console.WriteLine($"AssetsFile: {assetsName}");
    Console.WriteLine($"AssetCount: {inst.file.AssetInfos.Count}");
    DumpAssetNamesFromInstance(manager, inst, filter);
    manager.UnloadAll(true);
    return 0;
}

static int InspectReckoningBundleAsset(string[] args)
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: inspect-reckoning-bundle-asset <reckoning-game-root> <bundle-filename> <path-id> [max-depth]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlesDir = Path.GetDirectoryName(paths.LifetimeBundlePath)!;
    var bundlePath = Path.Combine(bundlesDir, args[1]);
    if (!long.TryParse(args[2], out var pathId)) { Console.Error.WriteLine("Invalid path id."); return 1; }
    var maxDepth = args.Length >= 4 && int.TryParse(args[3], out var d) ? d : 6;
    if (!File.Exists(bundlePath)) { Console.Error.WriteLine($"Bundle not found: {bundlePath}"); return 1; }

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var assetsName = ResolveBundleAssetsFileName(bundle);
    if (assetsName is null) { Console.Error.WriteLine("No assets file in bundle."); return 1; }
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);

    var monoScripts = new Dictionary<long, (string Name, string ClassName, string AssemblyName)>();
    foreach (var info in inst.file.AssetInfos.Where(info => info.TypeId == 115))
    {
        try
        {
            var sr = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (sr is null) continue;
            monoScripts[info.PathId] = (TryGetString(sr, "m_Name") ?? string.Empty, TryGetString(sr, "m_ClassName") ?? string.Empty, TryGetString(sr, "m_AssemblyName") ?? string.Empty);
        }
        catch { }
    }

    var assetInfo = inst.file.AssetInfos.FirstOrDefault(info => info.PathId == pathId);
    if (assetInfo is null) { Console.Error.WriteLine($"Path id {pathId} not found."); return 1; }
    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField;
    if (root is null) { Console.Error.WriteLine($"Could not load asset {pathId}."); return 1; }
    var scriptPathId = TryGetField(TryGetField(root, "m_Script"), "m_PathID")?.AsLong ?? 0;
    monoScripts.TryGetValue(scriptPathId, out var scriptInfo);
    Console.WriteLine($"Bundle: {bundlePath}");
    Console.WriteLine($"AssetsFile: {assetsName}");
    Console.WriteLine($"PathId: {pathId}  TypeId: {assetInfo.TypeId}");
    Console.WriteLine($"Script: {scriptInfo.ClassName} ({scriptInfo.AssemblyName})");
    DumpField(root, 0, maxDepth);
    manager.UnloadAll(true);
    return 0;
}

static void CollectStringsWithPrefix(AssetTypeValueField field, string prefix, HashSet<string> sink)
{
    if (field is null) return;
    try
    {
        if (field.Value is not null && field.Value.ValueType == AssetsTools.NET.AssetValueType.String)
        {
            var s = field.AsString;
            if (!string.IsNullOrEmpty(s) && s.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                sink.Add(s);
        }
    }
    catch { }
    foreach (var child in field.Children)
        CollectStringsWithPrefix(child, prefix, sink);
}

// Maps every dialogue line key to the actor who speaks it.
//
// The dialogue trees (DialogueTreeDesignScriptableObject, name "Tree") hold nodes of type
// DialogueNodeInstance. Each node's InputConnections ports carry plain strings, among them
// exactly one "ActorsDatabase/<Actor>" and one "Dialogue/<SCENE>/<LINE>". Pairing them per
// node is all it takes - no cross-asset lookup needed.
//
// This is what tells protagonist narration (ActorsDatabase/Actor_Narrator, whose display
// name is blank) apart from lines spoken by other characters. Without it the gender check
// cannot know whether "bylem" belongs to the protagonist or to an NPC.
static Dictionary<string, string> CollectRonyDialogueSpeakers(AssetsManager manager, AssetsFileInstance inst)
{
    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    void WalkNodes(AssetTypeValueField field)
    {
        if (field is null) return;

        if (string.Equals(field.TypeName, "TreeDesignObjectNode", StringComparison.Ordinal))
        {
            var nodeType = TryGetString(field, "NodeTypeName") ?? string.Empty;
            if (nodeType.Contains("Dialogue", StringComparison.OrdinalIgnoreCase))
            {
                var values = new HashSet<string>(StringComparer.Ordinal);
                CollectStringsWithPrefix(field, "ActorsDatabase/", values);
                CollectStringsWithPrefix(field, "Dialogue/", values);

                var actor = values.FirstOrDefault(v => v.StartsWith("ActorsDatabase/", StringComparison.OrdinalIgnoreCase));
                foreach (var line in values.Where(v => v.StartsWith("Dialogue/", StringComparison.OrdinalIgnoreCase)))
                    if (!string.IsNullOrEmpty(actor))
                        map[line] = actor;
            }
        }

        foreach (var child in field.Children)
            WalkNodes(child);
    }

    foreach (var info in inst.file.AssetInfos.Where(a => a.TypeId == 114))
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is not null)
                WalkNodes(root);
        }
        catch { }
    }

    return map;
}

// Exports the Polish translations as a flat key<TAB>value file for the BepInEx plugin to
// consume at runtime. Sourced from the Polish I2 slot in the lifetime bundle, falling back
// to the translation worksets when the bundle has no Polish slot.
static int ExportReckoningPlDictionary(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: export-reckoning-pl-dictionary <reckoning-game-root> [output-file]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var output = args.Length >= 2
        ? Path.GetFullPath(args[1])
        : Path.Combine(gameRoot, "BepInEx", "plugins", "reckoning_pl.txt");

    var map = new Dictionary<string, string>(StringComparer.Ordinal);

    var manager = CreateManager(paths.ManagedDir);
    try
    {
        if (File.Exists(paths.LifetimeBundlePath))
        {
            var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
            var assetsName = ResolveBundleAssetsFileName(bundle) ?? paths.LifetimeAssetsName;
            var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
            var info = inst.file.AssetInfos.FirstOrDefault(a => a.PathId == paths.I2LanguagesPathId);
            if (info != null)
            {
                var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
                var languages = GetArrayChildren(root, "mSource", "mLanguages");
                var plIndex = -1;
                for (var i = 0; i < languages.Count; i++)
                    if (string.Equals(TryGetString(languages[i], "Code"), "pl", StringComparison.OrdinalIgnoreCase))
                        plIndex = i;

                if (plIndex >= 0)
                {
                    foreach (var term in GetArrayChildren(root, "mSource", "mTerms"))
                    {
                        var key = TryGetString(term, "Term");
                        if (string.IsNullOrWhiteSpace(key)) continue;
                        var values = GetArrayChildren(term, "Languages");
                        if (plIndex >= values.Count) continue;
                        var pl = values[plIndex].AsString;
                        if (string.IsNullOrWhiteSpace(pl)) continue;
                        map[key] = pl;
                    }
                    Console.WriteLine($"Read {map.Count} Polish entries from the bundle's PL slot [{plIndex}].");
                }
                else
                {
                    Console.WriteLine("Bundle has no Polish slot; falling back to translation worksets.");
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  [INFO] Odczyt slotu z bundla pominiety ({ex.Message}). Uzycie roboczych plikow tlumaczen.");
    }
    finally { manager.UnloadAll(true); }

    if (map.Count == 0)
    {
        foreach (var kv in LoadReckoningTranslations(GetReckoningTranslationDir(gameRoot), includeInstallerOverrides: false))
            if (!string.IsNullOrWhiteSpace(kv.Value)) map[kv.Key] = kv.Value;
        Console.WriteLine($"Read {map.Count} Polish entries from worksets.");
    }

    Directory.CreateDirectory(Path.GetDirectoryName(output)!);
    using (var writer = new StreamWriter(output, false, new UTF8Encoding(false)))
        foreach (var kv in map.OrderBy(k => k.Key, StringComparer.Ordinal))
            writer.WriteLine(kv.Key + "\t" + kv.Value.Replace("\r", "").Replace("\n", "\\n"));

    Console.WriteLine($"Wrote {map.Count} entries to: {output}");
    return 0;
}

static int DiagnoseReckoningDialogueKeys(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: diagnose-reckoning-dialogue-keys <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var bundlesDir = Path.GetDirectoryName(paths.LifetimeBundlePath)!;
    var dialoguesPath = Path.Combine(bundlesDir, "dialogues_assets_all_513e7e48dd0cfc6c216466e8254b2f12.bundle");
    var manager = CreateManager(paths.ManagedDir);

    // 1. runtime keys referenced by dialogue tree nodes
    var runtimeKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var dBundle = manager.LoadBundleFile(dialoguesPath, true);
    var dName = ResolveBundleAssetsFileName(dBundle);
    var dInst = manager.LoadAssetsFileFromBundle(dBundle, dName, false);
    foreach (var info in dInst.file.AssetInfos.Where(a => a.TypeId == 114))
    {
        try
        {
            var root = manager.GetExtAsset(dInst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null) continue;
            CollectStringsWithPrefix(root, "Dialogue/", runtimeKeys);
        }
        catch { }
    }

    // 2. I2 db dialogue keys + which have Polish (index 2)
    var lBundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var lInst = manager.LoadAssetsFileFromBundle(lBundle, paths.LifetimeAssetsName, false);
    var i2Info = lInst.file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var i2Root = manager.GetExtAsset(lInst, 0, i2Info.PathId, false, AssetReadFlags.None).baseField!;
    var terms = GetArrayChildren(i2Root, "mSource", "mTerms");
    var i2DialogueKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var i2DialogueWithPolish = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var t in terms)
    {
        var k = TryGetString(t, "Term") ?? string.Empty;
        if (!k.StartsWith("Dialogue/", StringComparison.OrdinalIgnoreCase)) continue;
        i2DialogueKeys.Add(k);
        var langs = GetArrayChildren(t, "Languages");
        if (langs.Count > 2 && !string.IsNullOrWhiteSpace(langs[2].AsString))
            i2DialogueWithPolish.Add(k);
    }

    var matched = runtimeKeys.Where(i2DialogueKeys.Contains).ToList();
    var matchedWithPolish = runtimeKeys.Where(i2DialogueWithPolish.Contains).ToList();
    var unmatched = runtimeKeys.Where(k => !i2DialogueKeys.Contains(k)).ToList();

    Console.WriteLine($"RuntimeNodeDialogueKeys: {runtimeKeys.Count}");
    Console.WriteLine($"I2DialogueKeys: {i2DialogueKeys.Count}");
    Console.WriteLine($"I2DialogueKeysWithPolish: {i2DialogueWithPolish.Count}");
    Console.WriteLine($"RuntimeKeysFoundInI2: {matched.Count}");
    Console.WriteLine($"RuntimeKeysFoundInI2WithPolish: {matchedWithPolish.Count}");
    Console.WriteLine($"RuntimeKeysNotInI2: {unmatched.Count}");
    Console.WriteLine("--- sample runtime keys ---");
    foreach (var k in runtimeKeys.Take(8)) Console.WriteLine($"  R: {k}");
    Console.WriteLine("--- sample I2 dialogue keys ---");
    foreach (var k in i2DialogueKeys.Take(8)) Console.WriteLine($"  I2: {k}");
    Console.WriteLine("--- sample runtime keys NOT in I2 ---");
    foreach (var k in unmatched.Take(8)) Console.WriteLine($"  X: {k}");
    manager.UnloadAll(true);
    return 0;
}

static int PatchReckoningNativePlApplyIndex2ForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-native-pl-apply-index2-force-pl <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyApplyIndex2ForcePl(paths, restore);
    return 0;
}

static byte[] BuildReckoningApplyIndex2ForcePlCave(int caveRva, int getItemRva, int returnRva, int setCurrentLanguageRva)
{
    var b = new List<byte>
    {
        0x8B, 0x53, 0x44,       // mov edx,[rbx+44h]   (this._value for the language setting)
        0x83, 0xFA, 0x07,       // cmp edx,7           (Language.pl enum)
        0x74, 0x0F,             // je pl_path (+0x0F)
        0x83, 0xFA, 0x02,       // cmp edx,2           (or option index 2, if value is the index)
        0x74, 0x0A,             // je pl_path (+0x0A)
        0xE8                    // call get_Item  (original behaviour for en/fr)
    };
    var afterCall = caveRva + b.Count + 4;
    b.AddRange(BitConverter.GetBytes(getItemRva - afterCall));
    b.Add(0xE9);               // jmp return (back to 0x69EAE0)
    var afterJmpBack = caveRva + b.Count + 4;
    b.AddRange(BitConverter.GetBytes(returnRva - afterJmpBack));
    // pl_path: force enum 7 and run the function epilogue + tail-call SetCurrentLanguage
    b.AddRange(new byte[]
    {
        0xBA, 0x07, 0x00, 0x00, 0x00, // mov edx,7  (Language.pl)
        0x45, 0x33, 0xC0,             // xor r8d,r8d
        0x48, 0x8B, 0xCF,             // mov rcx,rdi  (LocalizationSystem)
        0x48, 0x8B, 0x5C, 0x24, 0x30, // mov rbx,[rsp+30h]
        0x48, 0x83, 0xC4, 0x20,       // add rsp,20h
        0x5F                          // pop rdi
    });
    b.Add(0xE9);               // jmp SetCurrentLanguage
    var afterJmpSet = caveRva + b.Count + 4;
    b.AddRange(BitConverter.GetBytes(setCurrentLanguageRva - afterJmpSet));
    return b.ToArray();
}

static void PatchReckoningGameAssemblyApplyIndex2ForcePl(ReckoningPaths paths, bool restore)
{
    // LanguageSetting.Apply does SetCurrentLanguage(GetLanguagesData()[this._value].Language).
    // GetLanguagesData() omits pl, so option index 2 (Polski) is out of range and the switch
    // fails. When the selected option index is 2, force enum Language.pl (7) and apply it.
    const long patchOffset = 0x69DAD8;
    const int patchRva = 0x69EAD8;
    const long caveOffset = 0x467E14;
    const int caveRva = 0x468A14;
    const int getItemRva = 0x161FD70;
    const int returnRva = 0x69EAE0;
    const int setCurrentLanguageRva = 0x5CE080;
    const int caveReserveLength = 64;

    ValidateReckoningFileOffsetRva("Apply index2 force-pl patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Apply index2 force-pl cave", caveOffset, caveRva);

    var original = new byte[] { 0x8B, 0x53, 0x44, 0xE8, 0x90, 0x12, 0xF8, 0x00 };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningApplyIndex2ForcePlCave(caveRva, getItemRva, returnRva, setCurrentLanguageRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-apply-index2-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);
    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at Apply index2 force-pl patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly Apply index2 force-pl patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave))
    {
        Console.WriteLine("GameAssembly Apply index2 force-pl patch already applied.");
        return;
    }
    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at Apply index2 force-pl patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly Apply index2 force-pl: {paths.GameAssemblyPath}");
    Console.WriteLine("LanguageSetting.Apply now forces Language.pl (7) when the selected language option index is 2.");
    Console.WriteLine($"Backup: {backupPath}");
}

static int PatchReckoningNativePlGetValueForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-native-pl-getvalue-force-pl <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyGetValueForcePl(paths, restore);
    return 0;
}

static void PatchReckoningGameAssemblyGetValueForcePl(ReckoningPaths paths, bool restore)
{
    // I2LocalizationDatabase.GetValue(key, Language) resolves the language index via
    // ToString(enum) -> I2 GetLanguageIndexFromCode(code). For Language.pl (7) this
    // returns the wrong index (English fallback). Force index 2 when the enum is pl,
    // so dialogue / categories / gameplay text driven by this path render Polish.
    const long patchOffset = 0x5CEB52;
    const int patchRva = 0x5CFB52;
    const long caveOffset = 0x467FD0;
    const int caveRva = 0x468BD0;
    const int returnRva = 0x5CFB59;
    const int caveReserveLength = 32;

    ValidateReckoningFileOffsetRva("GetValue force-pl patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("GetValue force-pl cave", caveOffset, caveRva);

    var original = new byte[] { 0x48, 0x8B, 0x4F, 0x18, 0x48, 0x63, 0xD8 };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);

    var caveList = new List<byte>
    {
        0x48, 0x8B, 0x4F, 0x18,       // mov rcx,[rdi+18h]
        0x48, 0x63, 0xD8,             // movsxd rbx,eax
        0x83, 0xFD, 0x07,             // cmp ebp,7  (ebp = Language enum)
        0x75, 0x05,                   // jne +5
        0xBB, 0x02, 0x00, 0x00, 0x00, // mov ebx,2
        0xE9                          // jmp returnRva
    };
    var nextAfterJumpRva = caveRva + caveList.Count + sizeof(int);
    caveList.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    var cave = caveList.ToArray();
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-getvalue-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);
    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GetValue force-pl patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly GetValue force-pl patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave))
    {
        Console.WriteLine("GameAssembly GetValue force-pl patch already applied.");
        return;
    }
    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GetValue force-pl patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly GetValue force-pl: {paths.GameAssemblyPath}");
    Console.WriteLine("I2LocalizationDatabase.GetValue now forces I2 index 2 when the language enum is Language.pl (7).");
    Console.WriteLine($"Backup: {backupPath}");
}

static int PatchReckoningNativePlLanguageSetterCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-native-pl-language-setter <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyPolishLanguageSetter(paths);
    return 0;
}

static int PatchReckoningNativePlPlOnlyLanguageSetterCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore
            ? "restore-reckoning-native-pl-pl-only-language-setter"
            : "patch-reckoning-native-pl-pl-only-language-setter";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyPlOnlyLanguageSetter(paths, restore);
    return 0;
}

static int PatchReckoningNativePlRuntimeWorkingMode(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore
            ? "restore-reckoning-native-pl-runtime-working-mode"
            : "patch-reckoning-native-pl-runtime-working-mode";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningI2RuntimeLanguageNames(paths, restore);

    if (restore)
    {
        RestoreReckoningGameAssemblyLanguageCodeSetter(paths);
        RestoreReckoningGameAssemblyForceLanguageRefresh(paths);
        RestoreReckoningGameAssemblyI2CodeGate(paths);
        RestoreReckoningGameAssemblyI2NameGate(paths);
        Console.WriteLine("Restored Reckoning runtime working mode to standard I2 names and original runtime patches.");
    }
    else
    {
        RestoreReckoningGameAssemblyLanguageCodeSetter(paths);
        PatchReckoningGameAssemblyPolishLanguageSetter(paths);
        PatchReckoningGameAssemblyForceLanguageRefresh(paths);
        PatchReckoningGameAssemblyI2CodeGate(paths);
        PatchReckoningGameAssemblyI2NameGate(paths);
        Console.WriteLine("Applied Reckoning runtime working mode: code-like I2 names plus the previously confirmed runtime switch patch set.");
    }

    return 0;
}

static int PatchReckoningNativePlSentinel(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-sentinel" : "patch-reckoning-native-pl-sentinel";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var polishIndex = FindRonyLanguageIndex(root, "Polski", "pl");
    if (polishIndex < 0)
        throw new InvalidOperationException("Could not find native Polish I2 language slot.");

    var values = restore
        ? new Dictionary<string, string>
        {
            ["UI/Settings/Gameplay/Language/Title"] = "Język",
            ["UI/Settings/Gameplay/FontSize/Title"] = "Rozmiar czcionki",
            ["UI/MainMenu/Buttons/Exit"] = "Wyjdź",
            ["UI/MainMenu/Buttons/Settings"] = "Ustawienia",
        }
        : new Dictionary<string, string>
        {
            ["UI/Settings/Gameplay/Language/Title"] = "PL_SLOT_SENTINEL_LANGUAGE",
            ["UI/Settings/Gameplay/FontSize/Title"] = "PL_SLOT_SENTINEL_FONT",
            ["UI/MainMenu/Buttons/Exit"] = "PL_SLOT_SENTINEL_EXIT",
            ["UI/MainMenu/Buttons/Settings"] = "PL_SLOT_SENTINEL_SETTINGS",
        };

    foreach (var pair in values)
        SetRonyTermLanguage(root, pair.Key, polishIndex, pair.Value);

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    Console.WriteLine(restore
        ? $"Restored Reckoning native Polish sentinel terms in slot {polishIndex}: {paths.LifetimeBundlePath}"
        : $"Patched Reckoning native Polish sentinel terms in slot {polishIndex}: {paths.LifetimeBundlePath}");
    foreach (var pair in values)
        Console.WriteLine($"  {pair.Key} -> {pair.Value}");
    return 0;
}

static int PatchReckoningLanguageSlotSentinels(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-language-slot-sentinels" : "patch-reckoning-language-slot-sentinels";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var backupPath = Path.Combine(GetReckoningTranslationDir(gameRoot), "language_slot_sentinels_backup.json");

    var languageMap = new Dictionary<int, string>
    {
        [0] = "EN",
        [1] = "FR",
    };

    var polishIndex = FindRonyLanguageIndex(root, "Polski", "pl");
    if (polishIndex < 0)
        throw new InvalidOperationException("Could not find native Polish I2 language slot.");
    languageMap[polishIndex] = "PL";

    var keys = new[]
    {
        "UI/Settings/Gameplay/Language/Title",
        "UI/Settings/Gameplay/FontSize/Title",
        "UI/MainMenu/Buttons/Exit",
        "UI/MainMenu/Buttons/Settings",
    };

    if (restore)
    {
        if (!File.Exists(backupPath))
            throw new FileNotFoundException("Language slot sentinel backup not found.", backupPath);

        var backup = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(File.ReadAllText(backupPath))
            ?? throw new InvalidOperationException("Could not parse language slot sentinel backup.");

        foreach (var entry in backup)
        {
            if (!int.TryParse(entry.Key, out var languageIndex))
                throw new InvalidOperationException($"Invalid language index in backup: {entry.Key}");

            foreach (var pair in entry.Value)
                SetRonyTermLanguage(root, pair.Key, languageIndex, pair.Value);
        }

        SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
        Console.WriteLine($"Restored Reckoning language slot sentinels from backup: {backupPath}");
        return 0;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
    var backupData = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);

    foreach (var pair in languageMap)
    {
        var perLanguage = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in keys)
            perLanguage[key] = GetRonyTermLanguage(root, key, pair.Key);
        backupData[pair.Key.ToString(CultureInfo.InvariantCulture)] = perLanguage;
    }

    File.WriteAllText(
        backupPath,
        JsonSerializer.Serialize(backupData, new JsonSerializerOptions { WriteIndented = true }));

    foreach (var pair in languageMap)
    {
        SetRonyTermLanguage(root, "UI/Settings/Gameplay/Language/Title", pair.Key, $"{pair.Value}_SLOT_LANGUAGE");
        SetRonyTermLanguage(root, "UI/Settings/Gameplay/FontSize/Title", pair.Key, $"{pair.Value}_SLOT_FONT");
        SetRonyTermLanguage(root, "UI/MainMenu/Buttons/Exit", pair.Key, $"{pair.Value}_SLOT_EXIT");
        SetRonyTermLanguage(root, "UI/MainMenu/Buttons/Settings", pair.Key, $"{pair.Value}_SLOT_SETTINGS");
    }

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    Console.WriteLine($"Patched Reckoning language slot sentinels. Backup: {backupPath}");
    foreach (var pair in languageMap.OrderBy(item => item.Key))
        Console.WriteLine($"  slot {pair.Key}: {pair.Value}");
    return 0;
}

static int PatchReckoningNativePlDefaultIndex(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-default-index" : "patch-reckoning-native-pl-default-index";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    const long languageSettingPathId = 7210130396658174841L;
    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == languageSettingPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    var defaultValue = TryGetField(root, "_defaultValue")
        ?? throw new InvalidOperationException("LanguageSetting._defaultValue not found.");
    var useSystemLanguage = TryGetField(root, "_useSystemLanguageAsDefault")
        ?? throw new InvalidOperationException("LanguageSetting._useSystemLanguageAsDefault not found.");

    defaultValue.AsInt = restore ? 0 : 2;
    useSystemLanguage.AsByte = restore ? (byte)1 : (byte)0;

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    Console.WriteLine(restore
        ? "Restored Reckoning LanguageSetting default index to English/system language."
        : "Patched Reckoning LanguageSetting default index to Polish slot 2 and disabled system-language default.");
    return 0;
}

static int PatchReckoningNativePlForceRefreshCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-native-pl-force-refresh <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyForceLanguageRefresh(paths);
    return 0;
}

static int PatchReckoningNativePlI2CodeGateCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-i2-code-gate" : "patch-reckoning-native-pl-i2-code-gate";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyI2CodeGate(paths);
    else
        PatchReckoningGameAssemblyI2CodeGate(paths);
    return 0;
}

static int PatchReckoningNativePlI2NameGateCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-i2-name-gate" : "patch-reckoning-native-pl-i2-name-gate";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyI2NameGate(paths);
    else
        PatchReckoningGameAssemblyI2NameGate(paths);
    return 0;
}

static int PatchReckoningNativePlApplyForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-apply-force-pl" : "patch-reckoning-native-pl-apply-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyApplyForcePl(paths);
    else
        PatchReckoningGameAssemblyApplyForcePl(paths);
    return 0;
}

static int PatchReckoningNativePlApplyIndexMapCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-apply-index-map" : "patch-reckoning-native-pl-apply-index-map";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyApplyIndexMap(paths);
    else
        PatchReckoningGameAssemblyApplyIndexMap(paths);
    return 0;
}

static int PatchReckoningNativePlApplyPreGetPlIndexCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-apply-preget-pl-index" : "patch-reckoning-native-pl-apply-preget-pl-index";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyApplyPreGetPlIndex(paths);
    else
        PatchReckoningGameAssemblyApplyPreGetPlIndex(paths);
    return 0;
}

static int PatchReckoningNativePlApplyUseSetLanguageDataCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-apply-use-set-language-data" : "patch-reckoning-native-pl-apply-use-set-language-data";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyApplyUseSetLanguageData(paths);
    else
        PatchReckoningGameAssemblyApplyUseSetLanguageData(paths);
    return 0;
}

static int PatchReckoningNativePlApplyPlVsNotProbeCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-apply-pl-vs-not-probe" : "patch-reckoning-native-pl-apply-pl-vs-not-probe";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyApplyPlVsNotProbe(paths);
    else
        PatchReckoningGameAssemblyApplyPlVsNotProbe(paths);
    return 0;
}

static int PatchReckoningNativePlApplyPreviewNameThenSetPlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-apply-preview-name-then-set-pl" : "patch-reckoning-native-pl-apply-preview-name-then-set-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    if (restore)
        RestoreReckoningGameAssemblyApplyPreviewNameThenSetPl(paths);
    else
        PatchReckoningGameAssemblyApplyPreviewNameThenSetPl(paths);
    return 0;
}

static int PatchReckoningNativePlIntSetterStorePlIndexCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-int-setter-store-pl-index" : "patch-reckoning-native-pl-int-setter-store-pl-index";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyIntSetterStorePlIndex(paths, restore);
    return 0;
}

static int PatchReckoningNativePlUiIntOnChangeReapplyPlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-ui-int-onchange-reapply-pl" : "patch-reckoning-native-pl-ui-int-onchange-reapply-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyUiIntOnChangeReapplyPl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlUiIntOnChangeRestorePlKeyCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-ui-int-onchange-restore-pl-key" : "patch-reckoning-native-pl-ui-int-onchange-restore-pl-key";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyUiIntOnChangeRestorePlKey(paths, restore);
    return 0;
}

static int PatchReckoningNativePlUiIntOnChangeReplaySelectedKeyCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-ui-int-onchange-replay-selected-key" : "patch-reckoning-native-pl-ui-int-onchange-replay-selected-key";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyUiIntOnChangeReplaySelectedKey(paths, restore);
    return 0;
}

static int PatchReckoningNativePlUiIntOnChangeRawValueProbeCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-ui-int-onchange-raw-value-probe" : "patch-reckoning-native-pl-ui-int-onchange-raw-value-probe";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyUiIntOnChangeRawValueProbe(paths, restore);
    return 0;
}

static int PatchReckoningNativePlSetLanguageEnumProbeCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-setlanguage-enum-probe" : "patch-reckoning-native-pl-setlanguage-enum-probe";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySetLanguageEnumProbe(paths, restore);
    return 0;
}

static int PatchReckoningNativePlSetLanguagePlVsNotProbeCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-setlanguage-pl-vs-not-probe" : "patch-reckoning-native-pl-setlanguage-pl-vs-not-probe";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySetLanguagePlVsNotProbe(paths, restore);
    return 0;
}

static int PatchReckoningHardcodedDisplayTextsCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-hardcoded-display-texts <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var patched = PatchReckoningDisplayTextFallbacks(paths);
    if (patched > 0)
    {
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "6a3f74c2edec7d71d354e294d337918d", new FileInfo(paths.UiBundlePath).Length, 0);
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "30415e5f443753d824389e2ebc3dac5e", new FileInfo(Path.Combine(paths.BundlesDir, "mainmenusystems_assets_all_30415e5f443753d824389e2ebc3dac5e.bundle")).Length, 0);
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "3bf324f56d9d5a7785b9a3810cd42ca5", new FileInfo(Path.Combine(paths.BundlesDir, "gameplaysystems_assets_all_3bf324f56d9d5a7785b9a3810cd42ca5.bundle")).Length, 0);
    }

    Console.WriteLine($"Patched {patched} Reckoning hardcoded display strings.");
    return 0;
}

static int PatchReckoningUiDisplayTextFallbacksCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-ui-display-text-fallbacks <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var replacements = BuildReckoningDisplayTextFallbackReplacements();
    var allowedFields = new HashSet<string>(StringComparer.Ordinal)
    {
        "m_text",
        "_displayName",
    };

    var patched = PatchReckoningBundleDisplayTextFallbacks(
        paths.ManagedDir,
        paths.UiBundlePath,
        paths.UiAssetsName,
        replacements,
        allowedFields);

    if (patched > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "6a3f74c2edec7d71d354e294d337918d", new FileInfo(paths.UiBundlePath).Length, 0);

    Console.WriteLine($"Patched {patched} Reckoning UI display fallback strings.");
    return 0;
}

static int PatchReckoningUiTargetedTextsCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-ui-targeted-texts <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var replacements = new Dictionary<long, string>
    {
        [6452082930317681823L] = "Animalizm pozwala Spokrewnionym komunikować się ze zwierzętami, kontrolować je i skuteczniej się na nich pożywiać.",
        [-929480305408904642L] = "Poziom trudności",
        [7852823458528580788L] = "Poziom trudności",
        [-8722085962746766187L] = "Głód",
        [-8198435309965184450L] = "Głód",
        [-2449742862023101890L] = "Zagrożenie łowców",
        [5451054817416926388L] = "Zagrożenie łowców",
        [7351205129822171710L] = "Wł.",
        [-7449985228892056396L] = "Wł.",
        [2204624825379148980L] = "Wył.",
        [-1392946082395098562L] = "Wył.",
        [-5156104071948176834L] = "Walcz ze swoją wewnętrzną Bestią, zarządzając ryzykiem związanym z Dyscyplinami.",
        [9178249184783848628L] = "Walcz ze swoją wewnętrzną Bestią, zarządzając ryzykiem związanym z Dyscyplinami.",
        [1438115294455144209L] = "Ustawienia",
        [499404966752889156L] = "Obraz",
        [774874817525649506L] = "Obraz",
        [8699965739443513155L] = "Naciśnij dowolny przycisk, aby kontynuować...",
        [-5504044992212579355L] = "Pomiń automatycznie",
        [1362779361001871353L] = "Pomiń",
        [3630272095344726112L] = "Pomiń",
        [-8468646608631743929L] = "Noc 1",
        [-8012955279956169750L] = "Noc 1",
        [-6848525971887003837L] = "Noc 1",
        [-440007128290597729L] = "Noc 1",
        [8682569286356229269L] = "Noc 1",
        [-2997212584506130900L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [-2341307195179112887L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [1176438606266525257L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [1182346833009731145L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [3058279720091346505L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [4467726724944651849L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [5762763498806142537L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [7542142635313948233L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [8134490056227186249L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        [8734640504963294793L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
    };

    var patched = PatchReckoningBundlePathIdTextFields(
        paths.ManagedDir,
        paths.UiBundlePath,
        paths.UiAssetsName,
        replacements);

    if (patched > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "6a3f74c2edec7d71d354e294d337918d", new FileInfo(paths.UiBundlePath).Length, 0);

    Console.WriteLine($"Patched {patched} targeted Reckoning UI text fields.");
    return 0;
}

static int PatchReckoningLifetimeTargetedTextsCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-lifetime-targeted-texts <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var replacements = new Dictionary<long, string>
    {
        [6145168422300214350L] = "Opis tej nocy nie został jeszcze przypisany do właściwego tekstu.",
        [6685359351417922638L] = "Naciśnij dowolny przycisk, aby kontynuować...",
    };

    var patched = PatchReckoningBundlePathIdTextFields(
        paths.ManagedDir,
        paths.LifetimeBundlePath,
        paths.LifetimeAssetsName,
        replacements);

    if (patched > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);

    Console.WriteLine($"Patched {patched} targeted Reckoning lifetime text fields.");
    return 0;
}

static int PatchReckoningGameplayTargetedTextsCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-gameplay-targeted-texts <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var textReplacements = new Dictionary<long, string>
    {
        [-7898893480018806605L] = "Dostępne punkty",
        [1189760078666496179L] = "Rozpocznij grę",
        [-7183220385527924557L] = "Dyscypliny",
        [6044979563583404211L] = "Animalizm",
        [6045372527003203763L] = "Animalizm",
        [6815732864360544435L] = "Animalizm",
        [-4866932330210953037L] = "Animalizm pozwala Spokrewnionym komunikować się ze zwierzętami, kontrolować je i skuteczniej się na nich pożywiać.",
    };
    var namedFieldReplacements = new Dictionary<long, (string FieldName, string Value)>
    {
        [-2014158726789574043L] = ("_displayName", "Noc 1"),
        [1418303099817546021L] = ("_displayName", "Noc 1"),
    };

    var gameplayBundlePath = Path.Combine(paths.BundlesDir, "gameplaysystems_assets_all_3bf324f56d9d5a7785b9a3810cd42ca5.bundle");
    var patched = PatchReckoningBundlePathIdTextFields(
        paths.ManagedDir,
        gameplayBundlePath,
        "CAB-90b51f4286e82361e53e1779af4c8158",
        textReplacements);
    patched += PatchReckoningBundlePathIdNamedStringFields(
        paths.ManagedDir,
        gameplayBundlePath,
        "CAB-90b51f4286e82361e53e1779af4c8158",
        namedFieldReplacements);

    if (patched > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "3bf324f56d9d5a7785b9a3810cd42ca5", new FileInfo(gameplayBundlePath).Length, 0);

    Console.WriteLine($"Patched {patched} targeted Reckoning gameplay text fields.");
    return 0;
}

static int PatchReckoningVisiblePolishFallbacksCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore
            ? "restore-reckoning-visible-polish-fallbacks"
            : "patch-reckoning-visible-polish-fallbacks";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    const string backupSuffix = ".visible-polish-fallbacks.bak";
    const string gameplayBundleName = "gameplaysystems_assets_all_3bf324f56d9d5a7785b9a3810cd42ca5.bundle";
    const string gameplayAssetsName = "CAB-90b51f4286e82361e53e1779af4c8158";
    var gameplayBundlePath = Path.Combine(paths.BundlesDir, gameplayBundleName);

    if (restore)
    {
        var restored = 0;
        if (RestoreBackupWithSuffix(paths.UiBundlePath, backupSuffix))
        {
            PatchReckoningCatalogBundleOptions(paths.CatalogPath, "6a3f74c2edec7d71d354e294d337918d", new FileInfo(paths.UiBundlePath).Length, 0);
            restored++;
        }

        if (RestoreBackupWithSuffix(paths.LifetimeBundlePath, backupSuffix))
        {
            PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
            restored++;
        }

        if (RestoreBackupWithSuffix(gameplayBundlePath, backupSuffix))
        {
            PatchReckoningCatalogBundleOptions(paths.CatalogPath, "3bf324f56d9d5a7785b9a3810cd42ca5", new FileInfo(gameplayBundlePath).Length, 0);
            restored++;
        }

        Console.WriteLine($"Restored {restored} visible Polish fallback bundle backup(s).");
        return 0;
    }

    var uiReplacements = new Dictionary<long, string>
    {
        [1438115294455144209L] = "Ustawienia",
        [499404966752889156L] = "Obraz",
        [774874817525649506L] = "Obraz",
        [-3075405417822919980L] = "Wstecz",
        [1428253823087856613L] = "Pauza/Wstecz",
        [7157505852313828312L] = "Wstecz",
        [7584810015235158683L] = "Wstecz",
        [8335261038378622737L] = "Wstecz",
        [8699965739443513155L] = "Naciśnij dowolny przycisk, aby kontynuować...",
        [-5504044992212579355L] = "Pomiń automatycznie",
        [1362779361001871353L] = "Pomiń",
        [3630272095344726112L] = "Pomiń",
        [-4702955262011346370L] = "Rozpocznij grę",
        [1891673378363626676L] = "Rozpocznij grę",
        [-8468646608631743929L] = "Noc 1",
        [-8012955279956169750L] = "Noc 1",
        [-6848525971887003837L] = "Noc 1",
        [-440007128290597729L] = "Noc 1",
        [8682569286356229269L] = "Noc 1",
        [-2997212584506130900L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [-2341307195179112887L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [1176438606266525257L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [1182346833009731145L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [3058279720091346505L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [4467726724944651849L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [5762763498806142537L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [7542142635313948233L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [8134490056227186249L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [8734640504963294793L] = "<b>Noc 1 - No Country For Odd Kin</b>\n(Ulice Nowego Jorku: Queens - 14.02.2024, 15:11)",
        [6452082930317681823L] = "Animalizm pozwala Spokrewnionym komunikować się ze zwierzętami, kontrolować je i skuteczniej się na nich pożywiać.",
        [-929480305408904642L] = "Poziom trudności",
        [7852823458528580788L] = "Poziom trudności",
        [-8722085962746766187L] = "Głód",
        [-8198435309965184450L] = "Głód",
        [-2449742862023101890L] = "Zagrożenie łowców",
        [5451054817416926388L] = "Zagrożenie łowców",
        [7351205129822171710L] = "Wł.",
        [-7449985228892056396L] = "Wł.",
        [2204624825379148980L] = "Wył.",
        [-1392946082395098562L] = "Wył.",
        [-5156104071948176834L] = "Walcz ze swoją wewnętrzną Bestią, zarządzając ryzykiem związanym z Dyscyplinami.",
        [9178249184783848628L] = "Walcz ze swoją wewnętrzną Bestią, zarządzając ryzykiem związanym z Dyscyplinami.",
    };

    var patchedUi = PatchReckoningBundlePathIdTextFields(
        paths.ManagedDir,
        paths.UiBundlePath,
        paths.UiAssetsName,
        uiReplacements,
        backupSuffix);
    if (patchedUi > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "6a3f74c2edec7d71d354e294d337918d", new FileInfo(paths.UiBundlePath).Length, 0);

    var lifetimeTextReplacements = new Dictionary<long, string>
    {
        [6145168422300214350L] = "<i>Wszyscy gramy o przetrwanie</i> - tak przynajmniej Reynard zawsze powtarzał naszej ekipie. Dlatego porozrzucaliśmy po mieście skrytki z zapasami. Jeśli ostrzeżenia D'Angelo mają sens, zabranie kilku rzeczy może się naprawdę przydać.",
        [6685359351417922638L] = "Naciśnij dowolny przycisk, aby kontynuować...",
    };

    var patchedLifetimeText = PatchReckoningBundlePathIdTextFields(
        paths.ManagedDir,
        paths.LifetimeBundlePath,
        paths.LifetimeAssetsName,
        lifetimeTextReplacements,
        backupSuffix);

    var termReplacements = new Dictionary<string, string>
    {
        ["Quest/MSQ/RAV_Q1_DESCRIPTION"] = "<i>Wszyscy gramy o przetrwanie</i> - tak przynajmniej Reynard zawsze powtarzał naszej ekipie. Dlatego porozrzucaliśmy po mieście skrytki z zapasami. Jeśli ostrzeżenia D'Angelo mają sens, zabranie kilku rzeczy może się naprawdę przydać.",
    };
    var patchedLifetimeTerms = PatchReckoningPolishI2Terms(paths, termReplacements, backupSuffix);
    if (patchedLifetimeText + patchedLifetimeTerms > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);

    var gameplayReplacements = new Dictionary<long, string>
    {
        [-7898893480018806605L] = "Dostępne punkty",
        [1189760078666496179L] = "Rozpocznij grę",
        [-7183220385527924557L] = "Dyscypliny",
        [6044979563583404211L] = "Animalizm",
        [6045372527003203763L] = "Animalizm",
        [6815732864360544435L] = "Animalizm",
        [-4866932330210953037L] = "Animalizm pozwala Spokrewnionym komunikować się ze zwierzętami, kontrolować je i skuteczniej się na nich pożywiać.",
    };

    var patchedGameplay = PatchReckoningBundlePathIdTextFields(
        paths.ManagedDir,
        gameplayBundlePath,
        gameplayAssetsName,
        gameplayReplacements,
        backupSuffix);
    if (patchedGameplay > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "3bf324f56d9d5a7785b9a3810cd42ca5", new FileInfo(gameplayBundlePath).Length, 0);

    Console.WriteLine($"Patched visible Polish fallbacks: ui={patchedUi}, lifetimeText={patchedLifetimeText}, lifetimeTerms={patchedLifetimeTerms}, gameplay={patchedGameplay}.");
    return 0;
}

static int PatchReckoningGameplayHardcodedDisplayTextsCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-gameplay-hardcoded-display-texts <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var patched = PatchReckoningGameplayDisplayTextFallbacks(paths);
    if (patched > 0)
        PatchReckoningCatalogBundleOptions(paths.CatalogPath, "3bf324f56d9d5a7785b9a3810cd42ca5", new FileInfo(Path.Combine(paths.BundlesDir, "gameplaysystems_assets_all_3bf324f56d9d5a7785b9a3810cd42ca5.bundle")).Length, 0);

    Console.WriteLine($"Patched {patched} Reckoning gameplay hardcoded display strings.");
    return 0;
}

static int RestoreReckoningHardcodedDisplayTextsCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: restore-reckoning-hardcoded-display-texts <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var mainMenuBundlePath = Path.Combine(paths.BundlesDir, "mainmenusystems_assets_all_30415e5f443753d824389e2ebc3dac5e.bundle");
    var gameplayBundlePath = Path.Combine(paths.BundlesDir, "gameplaysystems_assets_all_3bf324f56d9d5a7785b9a3810cd42ca5.bundle");

    RestoreBackup(paths.UiBundlePath, ".display-text-fallbacks.bak");
    RestoreBackup(mainMenuBundlePath, ".display-text-fallbacks.bak");
    RestoreBackup(gameplayBundlePath, ".display-text-fallbacks.bak");

    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "6a3f74c2edec7d71d354e294d337918d", new FileInfo(paths.UiBundlePath).Length, 0);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "30415e5f443753d824389e2ebc3dac5e", new FileInfo(mainMenuBundlePath).Length, 0);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "3bf324f56d9d5a7785b9a3810cd42ca5", new FileInfo(gameplayBundlePath).Length, 0);

    Console.WriteLine("Restored Reckoning hardcoded display text bundles from .display-text-fallbacks.bak backups.");
    return 0;
}

static int RepairReckoningCatalogLifetimeCommand(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: repair-reckoning-catalog-lifetime <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    return 0;
}

static void RestoreBackup(string targetPath, string backupSuffix)
{
    var backupPath = targetPath + backupSuffix;
    if (!File.Exists(backupPath))
        throw new FileNotFoundException($"Could not find backup: {backupPath}");

    File.Copy(backupPath, targetPath, overwrite: true);
    Console.WriteLine($"Restored backup: {targetPath}");
}

static int PatchReckoningNativePlSettingsSystemOnChangeForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-settingssystem-onchange-force-pl" : "patch-reckoning-native-pl-settingssystem-onchange-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySettingsSystemOnChangeForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlSettingsSystemOnChangeApplyConfigCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-settingssystem-onchange-apply-config" : "patch-reckoning-native-pl-settingssystem-onchange-apply-config";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySettingsSystemOnChangeApplyConfig(paths, restore);
    return 0;
}

static int PatchReckoningNativePlSaveDataVsValueProbeCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-savedata-vs-value-probe" : "patch-reckoning-native-pl-savedata-vs-value-probe";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySaveDataVsValueProbe(paths, restore);
    return 0;
}

static int PatchReckoningNativePlLanguagesDataCountProbeCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-languagesdata-count-probe" : "patch-reckoning-native-pl-languagesdata-count-probe";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyLanguagesDataCountProbe(paths, restore);
    return 0;
}

static int PatchReckoningNativePlProcessValueMapCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-process-value-map" : "patch-reckoning-native-pl-process-value-map";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyProcessValueMap(paths, restore);
    return 0;
}

static int PatchReckoningNativePlGetSaveDataForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-getsavedata-force-pl" : "patch-reckoning-native-pl-getsavedata-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyGetSaveDataForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlGetSaveDataKeyForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-getsavedata-key-force-pl" : "patch-reckoning-native-pl-getsavedata-key-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyGetSaveDataKeyForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlUiIntOnSettingChangedForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-ui-int-onsettingchanged-force-pl" : "patch-reckoning-native-pl-ui-int-onsettingchanged-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyUiIntOnSettingChangedForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlByteSetterForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-byte-setter-force-pl" : "patch-reckoning-native-pl-byte-setter-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyByteSetterForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlPreviewToCurrentLanguageCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-preview-to-current-language" : "patch-reckoning-native-pl-preview-to-current-language";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyPreviewToCurrentLanguage(paths, restore);
    return 0;
}

static int PatchReckoningNativePlSwitcherThirdOptionForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-switcher-third-option-force-pl" : "patch-reckoning-native-pl-switcher-third-option-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySwitcherThirdOptionForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlSwitcherLanguageTargetForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-switcher-language-target-force-pl" : "patch-reckoning-native-pl-switcher-language-target-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySwitcherLanguageTargetForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlSwitcherPostEventLanguageTargetCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-switcher-post-event-language-target" : "patch-reckoning-native-pl-switcher-post-event-language-target";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblySwitcherPostEventLanguageTarget(paths, restore);
    return 0;
}

static int PatchReckoningNativePlIntSetterForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-int-setter-force-pl" : "patch-reckoning-native-pl-int-setter-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyIntSetterForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlUiIntOnChangeForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore ? "restore-reckoning-native-pl-ui-int-onchange-force-pl" : "patch-reckoning-native-pl-ui-int-onchange-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyUiIntOnChangeForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlCreateLanguagesDataPlCodeMapCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore
            ? "restore-reckoning-native-pl-create-languagesdata-pl-code-map"
            : "patch-reckoning-native-pl-create-languagesdata-pl-code-map";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyCreateLanguagesDataPlCodeMap(paths, restore);
    return 0;
}

static int PatchReckoningNativePlIntSetterInputForcePlCommand(string[] args, bool restore)
{
    if (args.Length < 1)
    {
        var commandName = restore
            ? "restore-reckoning-native-pl-int-setter-input-force-pl"
            : "patch-reckoning-native-pl-int-setter-input-force-pl";
        Console.Error.WriteLine($"Usage: {commandName} <reckoning-game-root>");
        return 2;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    PatchReckoningGameAssemblyIntSetterInputForcePl(paths, restore);
    return 0;
}

static int PatchReckoningNativePlCodeNameExperiment(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: patch-reckoning-native-pl-code-name-experiment <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);
    var translationDir = GetReckoningTranslationDir(gameRoot);
    var translations = LoadReckoningTranslations(translationDir);
    if (translations.Count == 0)
        throw new InvalidOperationException($"No Reckoning translations found in: {translationDir}");

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    SetRonyLanguageSlotFields(root, 0, "English", "en", "EN");
    SetRonyLanguageSlotFields(root, 1, "French", "fr", "FR");
    var languageIndex = EnsureRonyPolishLanguage(root, "Polski", "pl");
    SetRonyLanguageFieldsWithShortName(GetArrayChildren(root, "mSource", "mLanguages")[languageIndex], "Polski", "pl", "PL");

    var normalized = NormalizeRonyTermLanguageArrays(root, languageIndex + 1, languageIndex);
    var applied = ApplyRonyPolishTranslations(root, languageIndex, translations);
    for (var index = 0; index <= languageIndex; index++)
        SetRonyTermLanguage(root, "UI/Settings/Language_PL", index, "Polski");

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    PatchReckoningGameAssemblyPolishLanguageSetter(paths);

    Console.WriteLine($"Code-name experiment applied. Normalized {normalized} arrays; imported {applied} Polish terms.");
    Console.WriteLine("I2 language names are now code-like: en/fr/pl. This pairs with the CurrentLanguage setter test.");
    return 0;
}

static int RestoreReckoningNativePlStandardNames(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: restore-reckoning-native-pl-standard-names <reckoning-game-root>");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var paths = GetReckoningPaths(gameRoot);

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    SetRonyLanguageSlotFields(root, 0, "English", "en", "EN");
    SetRonyLanguageSlotFields(root, 1, "French", "fr", "FR");

    var polishIndex = FindRonyLanguageIndex(root, "Polski", "pl");
    if (polishIndex >= 0)
        SetRonyLanguageSlotFields(root, polishIndex, "Polski", "pl", "PL");

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    RestoreReckoningGameAssemblyLanguageCodeSetter(paths);
    RestoreReckoningGameAssemblyForceLanguageRefresh(paths);
    RestoreReckoningGameAssemblyI2CodeGate(paths);
    RestoreReckoningGameAssemblyI2NameGate(paths);

    Console.WriteLine("Restored Reckoning standard I2 language names and original GameAssembly language-code setter.");
    return 0;
}

static void PrintReckoningLanguageSetterPatchState(ReckoningPaths paths)
{
    const long patchOffset = 0x5CDE3F;
    const int patchRva = 0x5CEE3F;
    const int plOnlyCaveRva = 0x468B20;
    var original = new byte[] { 0xE9, 0x4C, 0xD1, 0x1C, 0x01 };
    var patched = new byte[] { 0xE9, 0x2C, 0xD2, 0x1C, 0x01 };
    var plOnlyPatched = BuildRelativeJumpPatch(patchRva, plOnlyCaveRva, original.Length);

    if (!File.Exists(paths.GameAssemblyPath))
    {
        Console.WriteLine("GameAssemblyLanguageSetterPatch: <missing GameAssembly.dll>");
        return;
    }

    using var stream = File.OpenRead(paths.GameAssemblyPath);
    if (stream.Length < patchOffset + original.Length)
    {
        Console.WriteLine("GameAssemblyLanguageSetterPatch: <unexpected short GameAssembly.dll>");
        return;
    }

    stream.Position = patchOffset;
    var current = new byte[original.Length];
    _ = stream.Read(current, 0, current.Length);
    var state = current.SequenceEqual(plOnlyPatched)
        ? "pl-only"
        : current.SequenceEqual(patched)
            ? "patched"
            : current.SequenceEqual(original)
                ? "original"
                : $"unknown ({BytesToHex(current)})";
    Console.WriteLine($"GameAssemblyLanguageSetterPatch: {state}");
    PrintReckoningForceLanguageRefreshPatchState(paths);
}

static void RestoreReckoningGameAssemblyLanguageCodeSetter(ReckoningPaths paths)
{
    const long patchOffset = 0x5CDE3F;
    const int patchRva = 0x5CEE3F;
    const long plOnlyCaveOffset = 0x467F20;
    const int plOnlyCaveRva = 0x468B20;
    const int originalTargetRva = 0x179BF90;
    const int plTargetRva = 0x179C070;
    const int plOnlyCaveReserveLength = 64;
    var original = new byte[] { 0xE9, 0x4C, 0xD1, 0x1C, 0x01 };
    var patched = new byte[] { 0xE9, 0x2C, 0xD2, 0x1C, 0x01 };
    var plOnlyJump = BuildRelativeJumpPatch(patchRva, plOnlyCaveRva, original.Length);
    var plOnlyCave = BuildReckoningPlOnlyLanguageSetterCave(plOnlyCaveRva, originalTargetRva, plTargetRva);
    var plOnlyCaveReserve = new byte[plOnlyCaveReserveLength];
    Array.Copy(plOnlyCave, plOnlyCaveReserve, plOnlyCave.Length);

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    var current = ReadBytesAtOffset(paths.GameAssemblyPath, patchOffset, original.Length);

    if (current.SequenceEqual(original))
        return;

    if (!current.SequenceEqual(patched) && !current.SequenceEqual(plOnlyJump))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly language setter patch offset: {BytesToHex(current)}");

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < patchOffset + original.Length)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    if (current.SequenceEqual(plOnlyJump))
    {
        if (stream.Length < plOnlyCaveOffset + plOnlyCaveReserveLength)
            throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

        var currentCave = ReadBytesFromOpenStream(stream, plOnlyCaveOffset, plOnlyCaveReserveLength);
        if (!currentCave.SequenceEqual(plOnlyCaveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly PL-only language setter cave offset 0x{plOnlyCaveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, plOnlyCaveOffset, new byte[plOnlyCaveReserveLength]);
    }

    stream.Position = patchOffset;
    stream.Write(original, 0, original.Length);
    Console.WriteLine($"Restored GameAssembly language-code setter: {paths.GameAssemblyPath}");
}

static void PrintReckoningForceLanguageRefreshPatchState(ReckoningPaths paths)
{
    const long patchOffset = 0x5CD083;
    var original = new byte[] { 0x74, 0x08 };
    var patched = new byte[] { 0x90, 0x90 };

    if (!File.Exists(paths.GameAssemblyPath))
    {
        Console.WriteLine("GameAssemblyForceLanguageRefreshPatch: <missing GameAssembly.dll>");
        return;
    }

    using var stream = File.OpenRead(paths.GameAssemblyPath);
    if (stream.Length < patchOffset + original.Length)
    {
        Console.WriteLine("GameAssemblyForceLanguageRefreshPatch: <unexpected short GameAssembly.dll>");
        return;
    }

    stream.Position = patchOffset;
    var current = new byte[original.Length];
    _ = stream.Read(current, 0, current.Length);
    var state = current.SequenceEqual(patched)
        ? "patched"
        : current.SequenceEqual(original)
            ? "original"
            : $"unknown ({BytesToHex(current)})";
    Console.WriteLine($"GameAssemblyForceLanguageRefreshPatch: {state}");
    PrintReckoningI2CodeGatePatchState(paths);
}

static void RestoreReckoningGameAssemblyForceLanguageRefresh(ReckoningPaths paths)
{
    const long patchOffset = 0x5CD083;
    var original = new byte[] { 0x74, 0x08 };
    var patched = new byte[] { 0x90, 0x90 };

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    var current = ReadBytesAtOffset(paths.GameAssemblyPath, patchOffset, original.Length);

    if (!current.SequenceEqual(original) && !current.SequenceEqual(patched))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly force refresh patch offset: {BytesToHex(current)}");

    if (current.SequenceEqual(original))
    {
        Console.WriteLine("GameAssembly force language refresh patch already restored.");
        return;
    }

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < patchOffset + original.Length)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    stream.Position = patchOffset;
    stream.Write(original, 0, original.Length);
    Console.WriteLine($"Restored GameAssembly force language refresh patch: {paths.GameAssemblyPath}");
}

static void PatchReckoningGameAssemblyForceLanguageRefresh(ReckoningPaths paths)
{
    const long patchOffset = 0x5CD083;
    var original = new byte[] { 0x74, 0x08 };
    var patched = new byte[] { 0x90, 0x90 };
    var backupPath = paths.GameAssemblyPath + ".native-pl-force-refresh.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    var current = ReadBytesAtOffset(paths.GameAssemblyPath, patchOffset, original.Length);
    if (current.SequenceEqual(patched))
    {
        Console.WriteLine("GameAssembly force language refresh patch already applied.");
        return;
    }

    if (!current.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly force refresh patch offset: {BytesToHex(current)}");

    if (!File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < patchOffset + original.Length)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    stream.Position = patchOffset;
    current = new byte[original.Length];
    _ = stream.Read(current, 0, current.Length);
    if (current.SequenceEqual(patched))
    {
        Console.WriteLine("GameAssembly force language refresh patch already applied.");
        return;
    }

    if (!current.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly force refresh patch offset before write: {BytesToHex(current)}");

    stream.Position = patchOffset;
    stream.Write(patched, 0, patched.Length);
    Console.WriteLine($"Patched GameAssembly force language refresh: {paths.GameAssemblyPath}");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PrintReckoningI2CodeGatePatchState(ReckoningPaths paths)
{
    const long gateOffset = 0x179AFF0;
    const long forceOffset = 0x179B03F;
    var gateOriginal = new byte[] { 0x74, 0x6C };
    var gatePatched = new byte[] { 0x90, 0x90 };
    var forceOriginal = new byte[] { 0x45, 0x33, 0xC9 };
    var forcePatched = new byte[] { 0x41, 0xB1, 0x01 };

    if (!File.Exists(paths.GameAssemblyPath))
    {
        Console.WriteLine("GameAssemblyI2CodeGatePatch: <missing GameAssembly.dll>");
        return;
    }

    var gateCurrent = ReadBytesAtOffset(paths.GameAssemblyPath, gateOffset, gateOriginal.Length);
    var forceCurrent = ReadBytesAtOffset(paths.GameAssemblyPath, forceOffset, forceOriginal.Length);
    var state = gateCurrent.SequenceEqual(gatePatched) && forceCurrent.SequenceEqual(forcePatched)
        ? "patched"
        : gateCurrent.SequenceEqual(gateOriginal) && forceCurrent.SequenceEqual(forceOriginal)
            ? "original"
            : $"unknown (gate={BytesToHex(gateCurrent)}, force={BytesToHex(forceCurrent)})";
    Console.WriteLine($"GameAssemblyI2CodeGatePatch: {state}");
    PrintReckoningI2NameGatePatchState(paths);
}

static void RestoreReckoningGameAssemblyI2CodeGate(ReckoningPaths paths)
{
    const long gateOffset = 0x179AFF0;
    const long forceOffset = 0x179B03F;
    var gateOriginal = new byte[] { 0x74, 0x6C };
    var gatePatched = new byte[] { 0x90, 0x90 };
    var forceOriginal = new byte[] { 0x45, 0x33, 0xC9 };
    var forcePatched = new byte[] { 0x41, 0xB1, 0x01 };

    PatchGameAssemblyBytes(
        paths.GameAssemblyPath,
        paths.GameAssemblyPath + ".native-pl-i2-code-gate.bak",
        "GameAssembly I2 code gate",
        restore: true,
        (gateOffset, gateOriginal, gatePatched),
        (forceOffset, forceOriginal, forcePatched));
}

static void PatchReckoningGameAssemblyI2CodeGate(ReckoningPaths paths)
{
    const long gateOffset = 0x179AFF0;
    const long forceOffset = 0x179B03F;
    var gateOriginal = new byte[] { 0x74, 0x6C };
    var gatePatched = new byte[] { 0x90, 0x90 };
    var forceOriginal = new byte[] { 0x45, 0x33, 0xC9 };
    var forcePatched = new byte[] { 0x41, 0xB1, 0x01 };

    PatchGameAssemblyBytes(
        paths.GameAssemblyPath,
        paths.GameAssemblyPath + ".native-pl-i2-code-gate.bak",
        "GameAssembly I2 code gate",
        restore: false,
        (gateOffset, gateOriginal, gatePatched),
        (forceOffset, forceOriginal, forcePatched));
}

static void PrintReckoningI2NameGatePatchState(ReckoningPaths paths)
{
    const long supportedCallOffset = 0x179B0B9;
    const long nameListGateOffset = 0x179B105;
    var supportedCallOriginal = new byte[] { 0xE8, 0xE2, 0xC5, 0xFF, 0xFF, 0x33, 0xD2, 0x48, 0x8B, 0xC8, 0x48, 0x8B, 0xD8 };
    var supportedCallPatched = Enumerable.Repeat((byte)0x90, supportedCallOriginal.Length).ToArray();
    var nameListGateOriginal = new byte[] { 0x74, 0x39 };
    var nameListGatePatched = new byte[] { 0x90, 0x90 };

    if (!File.Exists(paths.GameAssemblyPath))
    {
        Console.WriteLine("GameAssemblyI2NameGatePatch: <missing GameAssembly.dll>");
        return;
    }

    var supportedCallCurrent = ReadBytesAtOffset(paths.GameAssemblyPath, supportedCallOffset, supportedCallOriginal.Length);
    var nameListGateCurrent = ReadBytesAtOffset(paths.GameAssemblyPath, nameListGateOffset, nameListGateOriginal.Length);
    var state = supportedCallCurrent.SequenceEqual(supportedCallPatched) && nameListGateCurrent.SequenceEqual(nameListGatePatched)
        ? "patched"
        : supportedCallCurrent.SequenceEqual(supportedCallOriginal) && nameListGateCurrent.SequenceEqual(nameListGateOriginal)
            ? "original"
            : $"unknown (supported={BytesToHex(supportedCallCurrent)}, nameList={BytesToHex(nameListGateCurrent)})";
    Console.WriteLine($"GameAssemblyI2NameGatePatch: {state}");
    PrintReckoningApplyForcePlPatchState(paths);
}

static void RestoreReckoningGameAssemblyI2NameGate(ReckoningPaths paths)
{
    const long supportedCallOffset = 0x179B0B9;
    const long nameListGateOffset = 0x179B105;
    var supportedCallOriginal = new byte[] { 0xE8, 0xE2, 0xC5, 0xFF, 0xFF, 0x33, 0xD2, 0x48, 0x8B, 0xC8, 0x48, 0x8B, 0xD8 };
    var supportedCallPatched = Enumerable.Repeat((byte)0x90, supportedCallOriginal.Length).ToArray();
    var nameListGateOriginal = new byte[] { 0x74, 0x39 };
    var nameListGatePatched = new byte[] { 0x90, 0x90 };

    PatchGameAssemblyBytes(
        paths.GameAssemblyPath,
        paths.GameAssemblyPath + ".native-pl-i2-name-gate.bak",
        "GameAssembly I2 name gate",
        restore: true,
        (supportedCallOffset, supportedCallOriginal, supportedCallPatched),
        (nameListGateOffset, nameListGateOriginal, nameListGatePatched));
}

static void PatchReckoningGameAssemblyI2NameGate(ReckoningPaths paths)
{
    const long supportedCallOffset = 0x179B0B9;
    const long nameListGateOffset = 0x179B105;
    var supportedCallOriginal = new byte[] { 0xE8, 0xE2, 0xC5, 0xFF, 0xFF, 0x33, 0xD2, 0x48, 0x8B, 0xC8, 0x48, 0x8B, 0xD8 };
    var supportedCallPatched = Enumerable.Repeat((byte)0x90, supportedCallOriginal.Length).ToArray();
    var nameListGateOriginal = new byte[] { 0x74, 0x39 };
    var nameListGatePatched = new byte[] { 0x90, 0x90 };

    PatchGameAssemblyBytes(
        paths.GameAssemblyPath,
        paths.GameAssemblyPath + ".native-pl-i2-name-gate.bak",
        "GameAssembly I2 name gate",
        restore: false,
        (supportedCallOffset, supportedCallOriginal, supportedCallPatched),
        (nameListGateOffset, nameListGateOriginal, nameListGatePatched));
}

static void PrintReckoningApplyForcePlPatchState(ReckoningPaths paths)
{
    const long patchOffset = 0x69DAEA;
    var original = new byte[] { 0x8B, 0x50, 0x20, 0x45, 0x33, 0xC0 };
    var patched = new byte[] { 0xBA, 0x07, 0x00, 0x00, 0x00, 0x90 };

    if (!File.Exists(paths.GameAssemblyPath))
    {
        Console.WriteLine("GameAssemblyApplyForcePlPatch: <missing GameAssembly.dll>");
        return;
    }

    var current = ReadBytesAtOffset(paths.GameAssemblyPath, patchOffset, original.Length);
    var state = current.SequenceEqual(patched)
        ? "patched"
        : current.SequenceEqual(original)
            ? "original"
            : $"unknown ({BytesToHex(current)})";
    Console.WriteLine($"GameAssemblyApplyForcePlPatch: {state}");
}

static void RestoreReckoningGameAssemblyApplyForcePl(ReckoningPaths paths)
{
    const long patchOffset = 0x69DAEA;
    var original = new byte[] { 0x8B, 0x50, 0x20, 0x45, 0x33, 0xC0 };
    var patched = new byte[] { 0xBA, 0x07, 0x00, 0x00, 0x00, 0x90 };

    PatchGameAssemblyBytes(
        paths.GameAssemblyPath,
        paths.GameAssemblyPath + ".native-pl-apply-force-pl.bak",
        "GameAssembly LanguageSetting.Apply force PL",
        restore: true,
        (patchOffset, original, patched));
}

static void PatchReckoningGameAssemblyApplyForcePl(ReckoningPaths paths)
{
    const long patchOffset = 0x69DAEA;
    var original = new byte[] { 0x8B, 0x50, 0x20, 0x45, 0x33, 0xC0 };
    var patched = new byte[] { 0xBA, 0x07, 0x00, 0x00, 0x00, 0x90 };

    PatchGameAssemblyBytes(
        paths.GameAssemblyPath,
        paths.GameAssemblyPath + ".native-pl-apply-force-pl.bak",
        "GameAssembly LanguageSetting.Apply force PL",
        restore: false,
        (patchOffset, original, patched));
}

static void RestoreReckoningGameAssemblyApplyIndexMap(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyIndexMapCore(paths, restore: true);
}

static void PatchReckoningGameAssemblyApplyIndexMap(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyIndexMapCore(paths, restore: false);
}

static void RestoreReckoningGameAssemblyApplyPreGetPlIndex(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyPreGetPlIndexCore(paths, restore: true);
}

static void PatchReckoningGameAssemblyApplyPreGetPlIndex(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyPreGetPlIndexCore(paths, restore: false);
}

static void PatchReckoningGameAssemblyProcessValueMap(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69E83B;
    const int patchRva = 0x69F83B;
    const long caveOffset = 0x467E14;
    const int caveRva = 0x468A14;
    const int returnRva = 0x69F848;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 96;

    ValidateReckoningFileOffsetRva("ProcessValue patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("ProcessValue code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0x17,                         // mov rdx,[rdi]
        0x48, 0x8B, 0xCF,                         // mov rcx,rdi
        0x48, 0x8B, 0x82, 0x68, 0x03, 0x00, 0x00  // mov rax,[rdx+368h]
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningProcessValueMapCave(caveRva, returnRva, languageSettingApplyVa, original);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-process-value-map.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly OptionSetting.ProcessValue PL map patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly ProcessValue patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly OptionSetting.ProcessValue PL map patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly OptionSetting.ProcessValue PL map patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly ProcessValue patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly OptionSetting.ProcessValue PL map: {paths.GameAssemblyPath}");
    Console.WriteLine("Mapping: only LanguageSetting raw value 7 returns option index 2 before normal range processing.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyGetSaveDataForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69E653;
    const int patchRva = 0x69F653;
    const long caveOffset = 0x467FA0;
    const int caveRva = 0x468BA0;
    const int setCurrentLanguageRva = 0x5CE080;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 192;

    ValidateReckoningFileOffsetRva("GetSaveData patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("GetSaveData code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0xC3,
        0x48, 0x8B, 0x5C, 0x24, 0x30,
        0x48, 0x83, 0xC4, 0x20,
        0x5F,
        0xC3
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningGetSaveDataForcePlCave(caveRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-getsavedata-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly GetSaveData force PL patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly GetSaveData patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly GetSaveData cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly GetSaveData force PL patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly GetSaveData force PL patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly GetSaveData patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly GetSaveData force PL path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when LanguageSetting.GetSaveData() sees runtime option index 2, force SetCurrentLanguage(pl) just before returning the saved option data.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyGetSaveDataKeyForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69E653;
    const int patchRva = 0x69F653;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int setCurrentLanguageRva = 0x5CE080;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 128;

    ValidateReckoningFileOffsetRva("GetSaveData key patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("GetSaveData key code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0xC3,
        0x48, 0x8B, 0x5C, 0x24, 0x30,
        0x48, 0x83, 0xC4, 0x20,
        0x5F,
        0xC3
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningGetSaveDataKeyForcePlCave(caveRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-getsavedata-key-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly GetSaveData key force PL patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly GetSaveData key patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly GetSaveData key cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly GetSaveData key force PL patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly GetSaveData key force PL patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly GetSaveData key patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly GetSaveData key force PL path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when LanguageSetting.GetSaveData() returns option key \"pl\", force SetCurrentLanguage(pl) just before returning the save-data object.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyUiIntOnSettingChangedForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC1FAB0;
    const int patchRva = 0xC20AB0;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int returnRva = 0xC20ABF;
    const int setCurrentLanguageRva = 0x5CE080;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 192;

    ValidateReckoningFileOffsetRva("UI int OnSettingChanged patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("UI int OnSettingChanged code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x89, 0x5C, 0x24, 0x08,
        0x48, 0x89, 0x74, 0x24, 0x10,
        0x57,
        0x48, 0x83, 0xEC, 0x20
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningUiIntOnSettingChangedForcePlCave(caveRva, returnRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-ui-int-onsettingchanged-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly UI int OnSettingChanged force PL patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int OnSettingChanged patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int OnSettingChanged cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly UI int OnSettingChanged force PL patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly UI int OnSettingChanged force PL patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int OnSettingChanged patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly UI int OnSettingChanged force PL path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when SettingUi<int>.OnSettingChanged receives value 2 for a bound LanguageSetting, force SetCurrentLanguage(pl) before the normal UI refresh path continues.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyByteSetterForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC22CE1;
    const int patchRva = 0xC23CE1;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int returnRva = 0xC23CF4;
    const int setCurrentLanguageRva = 0x5CE080;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 256;

    ValidateReckoningFileOffsetRva("Byte setter patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Byte setter code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x49, 0x8B, 0x06,
        0x49, 0x8B, 0xCE,
        0x48, 0x8B, 0x90, 0xF0, 0x02, 0x00, 0x00,
        0xFF, 0x90, 0xE8, 0x02, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningByteSetterForcePlCave(caveRva, returnRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-byte-setter-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly byte setter PL force patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly byte setter patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly byte setter PL force patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly byte setter PL force patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly byte setter patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly byte setter PL force path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when LanguageSetting byte value becomes 2 or 7, force SetCurrentLanguage(pl) after original Apply.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyPreviewToCurrentLanguage(ReckoningPaths paths, bool restore)
{
    const long previewLanguageOffset = 0x1798D80;
    const int previewLanguageRva = 0x1799D80;
    const int setCurrentLanguageRva = 0x179C070;

    ValidateReckoningFileOffsetRva("PreviewLanguage", previewLanguageOffset, previewLanguageRva);

    var original = new byte[] { 0x40, 0x53, 0x48, 0x83, 0xEC };
    var patched = BuildRelativeJumpPatch(previewLanguageRva, setCurrentLanguageRva, original.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-preview-to-current-language.bak";
    PatchGameAssemblyBytes(
        paths.GameAssemblyPath,
        backupPath,
        "Reckoning PreviewLanguage->CurrentLanguage",
        restore,
        (previewLanguageOffset, original, patched));
    Console.WriteLine(restore
        ? "Restored Reckoning PreviewLanguage to its original implementation."
        : "Patched Reckoning PreviewLanguage to jump directly to set_CurrentLanguage.");
}

static void PatchReckoningGameAssemblySwitcherThirdOptionForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x6B0A15;
    const int patchRva = 0x6B1A15;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int returnRva = 0x6B1A32;
    const int getInstanceRva = 0x5CE330;
    const int setCurrentLanguageRva = 0x5CE080;
    const int caveReserveLength = 256;

    ValidateReckoningFileOffsetRva("DdOptionSwitcher third-option patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("DdOptionSwitcher third-option cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0x83, 0x30, 0x01, 0x00, 0x00,
        0x48, 0x85, 0xC0,
        0x74, 0x11,
        0x4C, 0x8B, 0x40, 0x28,
        0x8B, 0x93, 0x08, 0x01, 0x00, 0x00,
        0x48, 0x8B, 0x48, 0x40,
        0xFF, 0x50, 0x18
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningSwitcherThirdOptionForcePlCave(caveRva, returnRva, getInstanceRva, setCurrentLanguageRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-switcher-third-option-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly DdOptionSwitcher third-option PL force patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at DdOptionSwitcher third-option patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly DdOptionSwitcher third-option PL force patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly DdOptionSwitcher third-option PL force patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at DdOptionSwitcher third-option patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly DdOptionSwitcher third-option PL force path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: if a DdOptionSwitcher with exactly 3 options lands on index 2, force SetCurrentLanguage(pl).");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblySwitcherLanguageTargetForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x6B0A15;
    const int patchRva = 0x6B1A15;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int returnRva = 0x6B1A32;
    const int setCurrentLanguageRva = 0x5CE080;
    const int getInstanceRva = 0x5CE330;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 160;

    ValidateReckoningFileOffsetRva("DdOptionSwitcher language-target patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("DdOptionSwitcher language-target cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0x83, 0x30, 0x01, 0x00, 0x00,
        0x48, 0x85, 0xC0,
        0x74, 0x11,
        0x4C, 0x8B, 0x40, 0x28,
        0x8B, 0x93, 0x08, 0x01, 0x00, 0x00,
        0x48, 0x8B, 0x48, 0x40,
        0xFF, 0x50, 0x18
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningSwitcherLanguageTargetForcePlCave(caveRva, returnRva, getInstanceRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-switcher-language-target-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly DdOptionSwitcher language-target PL force patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at DdOptionSwitcher language-target patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly DdOptionSwitcher language-target PL force patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly DdOptionSwitcher language-target PL force patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at DdOptionSwitcher language-target patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly DdOptionSwitcher language-target PL force path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: only the language-setting switcher forces SetCurrentLanguage(pl) on runtime index 2, and only when current runtime language is not already pl.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblySwitcherPostEventLanguageTarget(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x6B0A32;
    const int patchRva = 0x6B1A32;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int getInstanceRva = 0x5CE330;
    const int setCurrentLanguageRva = 0x5CE080;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 192;

    ValidateReckoningFileOffsetRva("DdOptionSwitcher post-event language-target patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("DdOptionSwitcher post-event language-target cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0x5C, 0x24, 0x30,
        0x48, 0x83, 0xC4, 0x20,
        0x5F,
        0xC3
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningSwitcherPostEventLanguageTargetCave(caveRva, getInstanceRva, setCurrentLanguageRva, languageSettingApplyVa, original);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-switcher-post-event-language-target.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly DdOptionSwitcher post-event language-target patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at DdOptionSwitcher post-event language-target patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly DdOptionSwitcher post-event language-target patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly DdOptionSwitcher post-event language-target patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at DdOptionSwitcher post-event language-target patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly DdOptionSwitcher post-event language-target path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: after the option switcher event, if the language-setting switcher is on index 2, force SetCurrentLanguage(pl).");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyIntSetterForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC229F5;
    const int patchRva = 0xC239F5;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int returnRva = 0xC23A08;
    const int setCurrentLanguageRva = 0x5CE080;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 192;

    ValidateReckoningFileOffsetRva("Int setter patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Int setter code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0x03,
        0x48, 0x8B, 0xCB,
        0x48, 0x8B, 0x90, 0xF0, 0x02, 0x00, 0x00,
        0xFF, 0x90, 0xE8, 0x02, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningIntSetterForcePlCave(caveRva, returnRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-int-setter-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly int setter PL force patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly int setter patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly int setter PL force patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly int setter PL force patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly int setter patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly int setter PL force path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when Setting<int>.set_Value applies LanguageSetting with index 2, force SetCurrentLanguage(pl) after original Apply.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyUiIntOnChangeForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC1FE50;
    const int patchRva = 0xC20E50;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int setCurrentLanguageRva = 0x5CE080;
    const int intSetterRva = 0xC238B0;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 160;

    ValidateReckoningFileOffsetRva("UI int onchange patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("UI int onchange code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x83, 0xEC, 0x28,
        0x48, 0x8B, 0x49, 0x38,
        0x48, 0x85, 0xC9,
        0x74, 0x1B,
        0x49, 0x8B, 0x40, 0x20,
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00,
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00,
        0x48, 0x83, 0xC4, 0x28,
        0xE9, 0x38, 0x2A, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningUiIntOnChangeForcePlCave(caveRva, intSetterRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-ui-int-onchange-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly UI int onchange PL force patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly UI int onchange PL force patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly UI int onchange PL force patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly UI int onchange PL force path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when SettingUi<int>.OnUiValueChanged sends LanguageSetting index 2, call Setting<int>.set_Value and then force SetCurrentLanguage(pl).");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyCreateLanguagesDataPlCodeMap(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x5CDCEF;
    const int patchRva = 0x5CECEF;
    const long caveOffset = 0x467E14;
    const int caveRva = 0x468A14;
    const int isAllowedLanguageRva = 0x5CFBD0;
    const int returnRva = 0x5CED0E;
    const int caveReserveLength = 192;

    ValidateReckoningFileOffsetRva("CreateLanguagesData PL code map patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("CreateLanguagesData PL code map cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x45, 0x33, 0xC0,
        0x48, 0x8B, 0x50, 0x18,
        0x49, 0x8B, 0xCD,
        0xE8, 0xD2, 0x07, 0x00, 0x00,
        0x44, 0x8B, 0xF8,
        0x45, 0x33, 0xC0,
        0x8B, 0xD0,
        0x49, 0x8B, 0xCD,
        0xE8, 0xC2, 0x0E, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningCreateLanguagesDataPlCodeMapCave(caveRva, isAllowedLanguageRva, returnRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-create-languagesdata-pl-code-map.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly CreateLanguagesData PL code map patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at CreateLanguagesData PL code map patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at CreateLanguagesData PL code map cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly CreateLanguagesData PL code map patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly CreateLanguagesData PL code map patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at CreateLanguagesData PL code map patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly CreateLanguagesData PL code map: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: while building runtime LanguageData list, source code 'pl' is forced to enum Language.pl before IsAllowedLanguage.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyIntSetterInputForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC229F5;
    const int patchRva = 0xC239F5;
    const long caveOffset = 0x467F20;
    const int caveRva = 0x468B20;
    const int returnRva = 0xC23A08;
    const int setCurrentLanguageRva = 0x5CE080;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 128;

    ValidateReckoningFileOffsetRva("Int setter input patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Int setter input code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x8B, 0x03,
        0x48, 0x8B, 0xCB,
        0x48, 0x8B, 0x90, 0xF0, 0x02, 0x00, 0x00,
        0xFF, 0x90, 0xE8, 0x02, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningIntSetterInputForcePlCave(caveRva, returnRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-int-setter-input-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly int setter input PL force patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly int setter input patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly int setter input PL force patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly int setter input PL force patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly int setter input patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly int setter input PL force path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when Setting<int>.set_Value receives UI input index 2 for LanguageSetting, force SetCurrentLanguage(pl) after original Apply.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyApplyPreGetPlIndexCore(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69DAD8;
    const int patchRva = 0x69EAD8;
    const long caveOffset = 0x467E14;
    const int caveRva = 0x468A14;
    const int getItemRva = 0x161FD70;
    const int returnRva = 0x69EAE0;
    const int caveReserveLength = 32;

    ValidateReckoningFileOffsetRva("Apply pre-get patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Apply pre-get code cave", caveOffset, caveRva);

    var original = new byte[] { 0x8B, 0x53, 0x44, 0xE8, 0x90, 0x12, 0xF8, 0x00 };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningApplyPreGetPlIndexCave(caveRva, getItemRva, returnRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-apply-preget-pl-index.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly LanguageSetting.Apply pre-get PL index patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply pre-get patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply pre-get cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly LanguageSetting.Apply pre-get PL index patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly LanguageSetting.Apply pre-get PL index patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply pre-get patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly LanguageSetting.Apply pre-get PL index: {paths.GameAssemblyPath}");
    Console.WriteLine("Mapping before option lookup: raw value 7 uses option index 2; other values stay unchanged.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void RestoreReckoningGameAssemblyApplyUseSetLanguageData(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyUseSetLanguageDataCore(paths, restore: true);
}

static void PatchReckoningGameAssemblyApplyUseSetLanguageData(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyUseSetLanguageDataCore(paths, restore: false);
}

static void RestoreReckoningGameAssemblyApplyPlVsNotProbe(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyPlVsNotProbeCore(paths, restore: true);
}

static void PatchReckoningGameAssemblyApplyPlVsNotProbe(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyPlVsNotProbeCore(paths, restore: false);
}

static void RestoreReckoningGameAssemblyApplyPreviewNameThenSetPl(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyPreviewNameThenSetPlCore(paths, restore: true);
}

static void PatchReckoningGameAssemblyApplyPreviewNameThenSetPl(ReckoningPaths paths)
{
    PatchReckoningGameAssemblyApplyPreviewNameThenSetPlCore(paths, restore: false);
}

static void PatchReckoningGameAssemblyApplyUseSetLanguageDataCore(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69DACE;
    const int patchRva = 0x69EACE;
    const long caveOffset = 0x467E14;
    const int caveRva = 0x468A14;
    const int getSetLanguageDataRva = 0x69F000;
    const int returnRva = 0x69EAE0;
    const int caveReserveLength = 32;

    ValidateReckoningFileOffsetRva("Apply use-set-language-data patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Apply use-set-language-data code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x4C, 0x8B, 0x05, 0xC3, 0x05, 0xEB, 0x02,
        0x48, 0x8B, 0xC8,
        0x8B, 0x53, 0x44,
        0xE8, 0x90, 0x12, 0xF8, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningApplyUseSetLanguageDataCave(caveRva, getSetLanguageDataRva, returnRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-apply-use-set-language-data.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly LanguageSetting.Apply use-set-language-data patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply use-set-language-data patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply use-set-language-data cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly LanguageSetting.Apply use-set-language-data patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly LanguageSetting.Apply use-set-language-data patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply use-set-language-data patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly LanguageSetting.Apply use-set-language-data path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: Apply resolves LanguageData via GetSetLanguageData() instead of list lookup by the stale runtime index.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyApplyPlVsNotProbeCore(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69DACE;
    const int patchRva = 0x69EACE;
    const long caveOffset = 0x467FD0;
    const int caveRva = 0x468BD0;
    const int getSetLanguageDataRva = 0x69F000;
    const int returnRva = 0x69EAED;
    const int failRva = 0x69EB02;
    const int caveReserveLength = 48;

    ValidateReckoningFileOffsetRva("Apply pl-vs-not probe patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Apply pl-vs-not probe code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x4C, 0x8B, 0x05, 0xC3, 0x05, 0xEB, 0x02,
        0x48, 0x8B, 0xC8,
        0x8B, 0x53, 0x44,
        0xE8, 0x90, 0x12, 0xF8, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningApplyPlVsNotProbeCave(caveRva, getSetLanguageDataRva, returnRva, failRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-apply-pl-vs-not-probe.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly LanguageSetting.Apply pl-vs-not probe already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply pl-vs-not probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply pl-vs-not probe cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly LanguageSetting.Apply pl-vs-not probe: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly LanguageSetting.Apply pl-vs-not probe already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply pl-vs-not probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly LanguageSetting.Apply pl-vs-not probe: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: if Apply sees Language.pl from GetSetLanguageData(), force EN; otherwise force FR.");
    Console.WriteLine("Interpretation: after choosing Polski, EN text means Apply saw pl; FR text means Apply stayed on stale/non-pl data.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyApplyPreviewNameThenSetPlCore(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69DACE;
    const int patchRva = 0x69EACE;
    const long caveOffset = 0x467E14;
    const int caveRva = 0x468A14;
    const int previewLanguageRva = 0x1799D80;
    const int setCurrentLanguageRva = 0x5CE080;
    const int getItemRva = 0x161FD70;
    const int optionItemMethodInfoRva = 0x354F098;
    const int returnRva = 0x69EAE0;
    const int caveReserveLength = 160;

    ValidateReckoningFileOffsetRva("Apply preview-name patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Apply preview-name code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x4C, 0x8B, 0x05, 0xC3, 0x05, 0xEB, 0x02,
        0x48, 0x8B, 0xC8,
        0x8B, 0x53, 0x44,
        0xE8, 0x90, 0x12, 0xF8, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningApplyPreviewNameThenSetPlCave(caveRva, previewLanguageRva, setCurrentLanguageRva, getItemRva, optionItemMethodInfoRva, returnRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-apply-preview-name-then-set-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly LanguageSetting.Apply preview-name-then-set-pl patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply preview-name patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply preview-name cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly LanguageSetting.Apply preview-name-then-set-pl patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly LanguageSetting.Apply preview-name-then-set-pl patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply preview-name patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly LanguageSetting.Apply preview-name-then-set-pl: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: if LanguageSetting index 2 is selected, preview the option name in I2 first and then tail-call LocalizationSystem.SetCurrentLanguage(pl).");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyIntSetterStorePlIndex(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC228EC;
    const int patchRva = 0xC238EC;
    const long caveOffset = 0x467FA0;
    const int caveRva = 0x468BA0;
    const int returnRva = 0xC238FA;
    const int nullTargetRva = 0xC23A4C;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 96;

    ValidateReckoningFileOffsetRva("Int setter store patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Int setter store code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x8B, 0xF0,
        0x89, 0x43, 0x44,
        0x48, 0x85, 0xFF,
        0x0F, 0x84, 0x52, 0x01, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningIntSetterStorePlIndexCave(caveRva, returnRva, nullTargetRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-int-setter-store-pl-index.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly int setter store PL index patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly int setter store patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly int setter store cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly int setter store PL index patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly int setter store PL index patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly int setter store patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly int setter store PL index path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: for LanguageSetting with incoming UI index 2, force the stored runtime index to 2 before Apply().");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyUiIntOnChangeReapplyPl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC1FE50;
    const int patchRva = 0xC20E50;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int intSetterRva = 0xC238B0;
    const int setCurrentLanguageRva = 0x5CE080;
    const int failThrowRva = 0x39BFB0;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 192;

    ValidateReckoningFileOffsetRva("UI int onchange reapply patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("UI int onchange reapply code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x83, 0xEC, 0x28,
        0x48, 0x8B, 0x49, 0x38,
        0x48, 0x85, 0xC9,
        0x74, 0x1B,
        0x49, 0x8B, 0x40, 0x20,
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00,
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00,
        0x48, 0x83, 0xC4, 0x28,
        0xE9, 0x38, 0x2A, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningUiIntOnChangeReapplyPlCave(caveRva, intSetterRva, setCurrentLanguageRva, failThrowRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-ui-int-onchange-reapply-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly UI int onchange reapply PL patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange reapply patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange reapply cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly UI int onchange reapply PL patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly UI int onchange reapply PL patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange reapply patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly UI int onchange reapply PL path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when the language UI sends index 2, call Setting<int>.set_Value() normally and then call LocalizationSystem.SetCurrentLanguage(pl).");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyUiIntOnChangeRestorePlKey(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC1FE50;
    const int patchRva = 0xC20E50;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int intSetterRva = 0xC238B0;
    const int getSaveDataRva = 0x69F590;
    const int getSettingValueFromRva = 0x69F670;
    const int failThrowRva = 0x39BFB0;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 320;

    ValidateReckoningFileOffsetRva("UI int onchange restore-pl-key patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("UI int onchange restore-pl-key code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x83, 0xEC, 0x28,
        0x48, 0x8B, 0x49, 0x38,
        0x48, 0x85, 0xC9,
        0x74, 0x1B,
        0x49, 0x8B, 0x40, 0x20,
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00,
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00,
        0x48, 0x83, 0xC4, 0x28,
        0xE9, 0x38, 0x2A, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningUiIntOnChangeRestorePlKeyCave(caveRva, intSetterRva, getSaveDataRva, getSettingValueFromRva, failThrowRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-ui-int-onchange-restore-pl-key.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly UI int onchange restore PL key patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange restore PL key patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange restore PL key cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly UI int onchange restore PL key patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly UI int onchange restore PL key patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange restore PL key patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly UI int onchange restore PL key path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when the language UI sends index 2, run the normal setter, then rebuild the value through GetSaveData()->overwrite key with the third option key->GetSettingValueFrom()->set_Value.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyUiIntOnChangeReplaySelectedKey(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC1FE50;
    const int patchRva = 0xC20E50;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int intSetterRva = 0xC238B0;
    const int getSaveDataRva = 0x69F590;
    const int getSettingValueFromRva = 0x69F670;
    const int failThrowRva = 0x39BFB0;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 352;

    ValidateReckoningFileOffsetRva("UI int onchange replay-selected-key patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("UI int onchange replay-selected-key code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x83, 0xEC, 0x28,
        0x48, 0x8B, 0x49, 0x38,
        0x48, 0x85, 0xC9,
        0x74, 0x1B,
        0x49, 0x8B, 0x40, 0x20,
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00,
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00,
        0x48, 0x83, 0xC4, 0x28,
        0xE9, 0x38, 0x2A, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningUiIntOnChangeReplaySelectedKeyCave(caveRva, intSetterRva, getSaveDataRva, getSettingValueFromRva, failThrowRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-ui-int-onchange-replay-selected-key.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly UI int onchange replay selected key patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange replay selected key patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange replay selected key cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly UI int onchange replay selected key patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly UI int onchange replay selected key patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange replay selected key patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly UI int onchange replay selected key path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: for LanguageSetting, run normal set_Value, then replay GetSaveData()->overwrite key with the UI-selected option key->GetSettingValueFrom()->set_Value for selected indices 0..2.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyUiIntOnChangeRawValueProbe(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0xC1FE50;
    const int patchRva = 0xC20E50;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int intSetterRva = 0xC238B0;
    const int setCurrentLanguageRva = 0x5CE080;
    const int failThrowRva = 0x39BFB0;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 192;

    ValidateReckoningFileOffsetRva("UI int onchange raw-value probe patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("UI int onchange raw-value probe code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x83, 0xEC, 0x28,
        0x48, 0x8B, 0x49, 0x38,
        0x48, 0x85, 0xC9,
        0x74, 0x1B,
        0x49, 0x8B, 0x40, 0x20,
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00,
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00,
        0x48, 0x83, 0xC4, 0x28,
        0xE9, 0x38, 0x2A, 0x00, 0x00
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningUiIntOnChangeRawValueProbeCave(caveRva, intSetterRva, setCurrentLanguageRva, failThrowRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-ui-int-onchange-raw-value-probe.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly UI int onchange raw-value probe patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange raw-value probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange raw-value probe cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly UI int onchange raw-value probe patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly UI int onchange raw-value probe patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly UI int onchange raw-value probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly UI int onchange raw-value probe path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping after normal set_Value: raw value 2 forces FR, raw value 7 forces PL, any other raw value forces EN.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblySetLanguageEnumProbe(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x5CD090;
    const int patchRva = 0x5CE090;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int returnRva = 0x5CE09A;
    const int caveReserveLength = 96;

    ValidateReckoningFileOffsetRva("SetLanguage enum probe patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("SetLanguage enum probe code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x89, 0x5C, 0x24, 0x08, // mov [rsp+8],rbx
        0x57,                         // push rdi
        0x48, 0x83, 0xEC, 0x20        // sub rsp,20h
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningSetLanguageEnumProbeCave(caveRva, returnRva, original);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-setlanguage-enum-probe.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly SetLanguage enum probe patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly SetLanguage enum probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly SetLanguage enum probe cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly SetLanguage enum probe patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly SetLanguage enum probe patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly SetLanguage enum probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly SetLanguage enum probe path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping at SetLanguageAndNotify: enum 1 keeps EN, enum 3 keeps FR, enum 7 keeps PL, enum 2 maps to FR, any other enum maps to EN.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblySetLanguagePlVsNotProbe(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x5CD090;
    const int patchRva = 0x5CE090;
    const long caveOffset = 0x467F50;
    const int caveRva = 0x468B50;
    const int returnRva = 0x5CE09A;
    const int caveReserveLength = 48;

    ValidateReckoningFileOffsetRva("SetLanguage pl-vs-not probe patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("SetLanguage pl-vs-not probe code cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x89, 0x5C, 0x24, 0x08,
        0x57,
        0x48, 0x83, 0xEC, 0x20
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningSetLanguagePlVsNotProbeCave(caveRva, returnRva, original);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-setlanguage-pl-vs-not-probe.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly SetLanguage pl-vs-not probe already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly SetLanguage pl-vs-not probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly SetLanguage pl-vs-not probe cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly SetLanguage pl-vs-not probe: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly SetLanguage pl-vs-not probe already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly SetLanguage pl-vs-not probe patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly SetLanguage pl-vs-not probe: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping at SetLanguageAndNotify entry: enum 7 forces EN, any other enum forces FR.");
    Console.WriteLine("Interpretation: after choosing Polski, EN means SetLanguageAndNotify received 7; FR means it received a non-7 enum.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblySettingsSystemOnChangeForcePl(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x6A5F9A;
    const int patchRva = 0x6A6F9A;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int getInstanceRva = 0x5CE330;
    const int setCurrentLanguageRva = 0x5CE080;
    const int caveReserveLength = 96;

    ValidateReckoningFileOffsetRva("SettingsSystem.OnSettingChanged force PL patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("SettingsSystem.OnSettingChanged force PL cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x81, 0xC4, 0x80, 0x00, 0x00, 0x00,
        0x5B,
        0xC3
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningSettingsSystemOnChangeForcePlCave(caveRva, getInstanceRva, setCurrentLanguageRva, original);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-settingssystem-onchange-force-pl.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly SettingsSystem.OnSettingChanged force PL patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at SettingsSystem.OnSettingChanged force PL patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly SettingsSystem.OnSettingChanged force PL patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly SettingsSystem.OnSettingChanged force PL patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at SettingsSystem.OnSettingChanged force PL patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly SettingsSystem.OnSettingChanged force PL path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: every settings change forces SetCurrentLanguage(pl) after SettingsSystem.OnSettingChanged work completes.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblySettingsSystemOnChangeApplyConfig(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x6A5F9A;
    const int patchRva = 0x6A6F9A;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int settingsConfigApplyRva = 0x6A5840;
    const int caveReserveLength = 96;

    ValidateReckoningFileOffsetRva("SettingsSystem.OnSettingChanged apply-config patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("SettingsSystem.OnSettingChanged apply-config cave", caveOffset, caveRva);

    var original = new byte[]
    {
        0x48, 0x81, 0xC4, 0x80, 0x00, 0x00, 0x00,
        0x5B,
        0xC3
    };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningSettingsSystemOnChangeApplyConfigCave(caveRva, settingsConfigApplyRva, original);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-settingssystem-onchange-apply-config.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly SettingsSystem.OnSettingChanged apply-config patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at SettingsSystem.OnSettingChanged apply-config patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly SettingsSystem.OnSettingChanged apply-config patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly SettingsSystem.OnSettingChanged apply-config patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at SettingsSystem.OnSettingChanged apply-config patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly SettingsSystem.OnSettingChanged apply-config path: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: after SettingsSystem.OnSettingChanged work completes, call SettingsConfig.Apply() so the current selected language follows the normal Apply path.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblySaveDataVsValueProbe(ReckoningPaths paths, bool restore)
{
    const long getSaveDataPatchOffset = 0x69E653;
    const int getSaveDataPatchRva = 0x69F653;
    const long onChangePatchOffset = 0x6A5F9A;
    const int onChangePatchRva = 0x6A6F9A;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int setCurrentLanguageRva = 0x5CE080;
    const int getInstanceRva = 0x5CE330;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 384;

    ValidateReckoningFileOffsetRva("SaveData vs value GetSaveData patch", getSaveDataPatchOffset, getSaveDataPatchRva);
    ValidateReckoningFileOffsetRva("SaveData vs value OnSettingChanged patch", onChangePatchOffset, onChangePatchRva);
    ValidateReckoningFileOffsetRva("SaveData vs value shared cave", caveOffset, caveRva);

    var getSaveDataOriginal = new byte[]
    {
        0x48, 0x8B, 0xC3,
        0x48, 0x8B, 0x5C, 0x24, 0x30,
        0x48, 0x83, 0xC4, 0x20,
        0x5F,
        0xC3
    };
    var onChangeOriginal = new byte[]
    {
        0x48, 0x81, 0xC4, 0x80, 0x00, 0x00, 0x00,
        0x5B,
        0xC3
    };
    var getSaveDataJump = BuildRelativeJumpPatch(getSaveDataPatchRva, caveRva + 0x20, getSaveDataOriginal.Length);
    var onChangeJump = BuildRelativeJumpPatch(onChangePatchRva, caveRva + 0x80, onChangeOriginal.Length);
    var cave = BuildReckoningSaveDataVsValueProbeCave(caveRva, getInstanceRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-savedata-vs-value-probe.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentGetSaveDataPatch = ReadBytesFromOpenStream(stream, getSaveDataPatchOffset, getSaveDataOriginal.Length);
    var currentOnChangePatch = ReadBytesFromOpenStream(stream, onChangePatchOffset, onChangeOriginal.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentGetSaveDataPatch.SequenceEqual(getSaveDataOriginal) &&
            currentOnChangePatch.SequenceEqual(onChangeOriginal) &&
            currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly saveData-vs-value probe already restored.");
            return;
        }

        if (!currentGetSaveDataPatch.SequenceEqual(getSaveDataJump))
            throw new InvalidOperationException($"Unexpected bytes at saveData-vs-value GetSaveData patch offset 0x{getSaveDataPatchOffset:X}: {BytesToHex(currentGetSaveDataPatch)}");
        if (!currentOnChangePatch.SequenceEqual(onChangeJump))
            throw new InvalidOperationException($"Unexpected bytes at saveData-vs-value OnSettingChanged patch offset 0x{onChangePatchOffset:X}: {BytesToHex(currentOnChangePatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at saveData-vs-value cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, getSaveDataPatchOffset, getSaveDataOriginal);
        WriteBytesToOpenStream(stream, onChangePatchOffset, onChangeOriginal);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly saveData-vs-value probe: {paths.GameAssemblyPath}");
        return;
    }

    if (currentGetSaveDataPatch.SequenceEqual(getSaveDataJump) &&
        currentOnChangePatch.SequenceEqual(onChangeJump) &&
        currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly saveData-vs-value probe already applied.");
        return;
    }

    if (!currentGetSaveDataPatch.SequenceEqual(getSaveDataOriginal))
        throw new InvalidOperationException($"Unexpected bytes at saveData-vs-value GetSaveData patch offset 0x{getSaveDataPatchOffset:X}: {BytesToHex(currentGetSaveDataPatch)}");
    if (!currentOnChangePatch.SequenceEqual(onChangeOriginal))
        throw new InvalidOperationException($"Unexpected bytes at saveData-vs-value OnSettingChanged patch offset 0x{onChangePatchOffset:X}: {BytesToHex(currentOnChangePatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, getSaveDataPatchOffset, getSaveDataJump);
    WriteBytesToOpenStream(stream, onChangePatchOffset, onChangeJump);
    Console.WriteLine($"Patched GameAssembly saveData-vs-value probe: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when LanguageSetting.GetSaveData() returns key \"pl\", late OnSettingChanged shows EN/FR/PL based on the saved runtime _value 0/1/2.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyLanguagesDataCountProbe(ReckoningPaths paths, bool restore)
{
    const long getSaveDataPatchOffset = 0x69E653;
    const int getSaveDataPatchRva = 0x69F653;
    const long getLanguagesDataPatchOffset = 0x5CE894;
    const int getLanguagesDataPatchRva = 0x5CF894;
    const long onChangePatchOffset = 0x6A5F9A;
    const int onChangePatchRva = 0x6A6F9A;
    const long caveOffset = 0x467E80;
    const int caveRva = 0x468A80;
    const int setCurrentLanguageRva = 0x5CE080;
    const int getInstanceRva = 0x5CE330;
    const ulong languageSettingApplyVa = 0x18069EA80;
    const int caveReserveLength = 352;

    ValidateReckoningFileOffsetRva("LanguagesData count GetSaveData patch", getSaveDataPatchOffset, getSaveDataPatchRva);
    ValidateReckoningFileOffsetRva("LanguagesData count GetLanguagesData patch", getLanguagesDataPatchOffset, getLanguagesDataPatchRva);
    ValidateReckoningFileOffsetRva("LanguagesData count OnSettingChanged patch", onChangePatchOffset, onChangePatchRva);
    ValidateReckoningFileOffsetRva("LanguagesData count shared cave", caveOffset, caveRva);

    var getSaveDataOriginal = new byte[]
    {
        0x48, 0x8B, 0xC3,
        0x48, 0x8B, 0x5C, 0x24, 0x30,
        0x48, 0x83, 0xC4, 0x20,
        0x5F,
        0xC3
    };
    var getLanguagesDataOriginal = new byte[]
    {
        0x48, 0x83, 0xC4, 0x20,
        0x5B,
        0xC3
    };
    var onChangeOriginal = new byte[]
    {
        0x48, 0x81, 0xC4, 0x80, 0x00, 0x00, 0x00,
        0x5B,
        0xC3
    };

    var getSaveDataJump = BuildRelativeJumpPatch(getSaveDataPatchRva, caveRva + 0x20, getSaveDataOriginal.Length);
    var getLanguagesDataJump = BuildRelativeJumpPatch(getLanguagesDataPatchRva, caveRva + 0x80, getLanguagesDataOriginal.Length);
    var onChangeJump = BuildRelativeJumpPatch(onChangePatchRva, caveRva + 0xC0, onChangeOriginal.Length);
    var cave = BuildReckoningLanguagesDataCountProbeCave(caveRva, getInstanceRva, setCurrentLanguageRva, languageSettingApplyVa);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-languagesdata-count-probe.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentGetSaveDataPatch = ReadBytesFromOpenStream(stream, getSaveDataPatchOffset, getSaveDataOriginal.Length);
    var currentGetLanguagesDataPatch = ReadBytesFromOpenStream(stream, getLanguagesDataPatchOffset, getLanguagesDataOriginal.Length);
    var currentOnChangePatch = ReadBytesFromOpenStream(stream, onChangePatchOffset, onChangeOriginal.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentGetSaveDataPatch.SequenceEqual(getSaveDataOriginal) &&
            currentGetLanguagesDataPatch.SequenceEqual(getLanguagesDataOriginal) &&
            currentOnChangePatch.SequenceEqual(onChangeOriginal) &&
            currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly languagesData-count probe already restored.");
            return;
        }

        if (!currentGetSaveDataPatch.SequenceEqual(getSaveDataJump))
            throw new InvalidOperationException($"Unexpected bytes at languagesData-count GetSaveData patch offset 0x{getSaveDataPatchOffset:X}: {BytesToHex(currentGetSaveDataPatch)}");
        if (!currentGetLanguagesDataPatch.SequenceEqual(getLanguagesDataJump))
            throw new InvalidOperationException($"Unexpected bytes at languagesData-count GetLanguagesData patch offset 0x{getLanguagesDataPatchOffset:X}: {BytesToHex(currentGetLanguagesDataPatch)}");
        if (!currentOnChangePatch.SequenceEqual(onChangeJump))
            throw new InvalidOperationException($"Unexpected bytes at languagesData-count OnSettingChanged patch offset 0x{onChangePatchOffset:X}: {BytesToHex(currentOnChangePatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at languagesData-count cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, getSaveDataPatchOffset, getSaveDataOriginal);
        WriteBytesToOpenStream(stream, getLanguagesDataPatchOffset, getLanguagesDataOriginal);
        WriteBytesToOpenStream(stream, onChangePatchOffset, onChangeOriginal);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly languagesData-count probe: {paths.GameAssemblyPath}");
        return;
    }

    if (currentGetSaveDataPatch.SequenceEqual(getSaveDataJump) &&
        currentGetLanguagesDataPatch.SequenceEqual(getLanguagesDataJump) &&
        currentOnChangePatch.SequenceEqual(onChangeJump) &&
        currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly languagesData-count probe already applied.");
        return;
    }

    if (!currentGetSaveDataPatch.SequenceEqual(getSaveDataOriginal))
        throw new InvalidOperationException($"Unexpected bytes at languagesData-count GetSaveData patch offset 0x{getSaveDataPatchOffset:X}: {BytesToHex(currentGetSaveDataPatch)}");
    if (!currentGetLanguagesDataPatch.SequenceEqual(getLanguagesDataOriginal))
        throw new InvalidOperationException($"Unexpected bytes at languagesData-count GetLanguagesData patch offset 0x{getLanguagesDataPatchOffset:X}: {BytesToHex(currentGetLanguagesDataPatch)}");
    if (!currentOnChangePatch.SequenceEqual(onChangeOriginal))
        throw new InvalidOperationException($"Unexpected bytes at languagesData-count OnSettingChanged patch offset 0x{onChangePatchOffset:X}: {BytesToHex(currentOnChangePatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, getSaveDataPatchOffset, getSaveDataJump);
    WriteBytesToOpenStream(stream, getLanguagesDataPatchOffset, getLanguagesDataJump);
    WriteBytesToOpenStream(stream, onChangePatchOffset, onChangeJump);
    Console.WriteLine($"Patched GameAssembly languagesData-count probe: {paths.GameAssemblyPath}");
    Console.WriteLine("Diagnostic mapping: when LanguageSetting.GetSaveData() returns key \"pl\", late OnSettingChanged shows EN for GetLanguagesData count 2, PL for count 3, FR for any other count.");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyApplyIndexMapCore(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x69DAEA;
    const int patchRva = 0x69EAEA;
    const long caveOffset = 0x467E14;
    const int caveRva = 0x468A14;
    const int returnRva = 0x69EAF0;
    const int caveReserveLength = 32;

    ValidateReckoningFileOffsetRva("Apply patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("Apply code cave", caveOffset, caveRva);

    var original = new byte[] { 0x8B, 0x50, 0x20, 0x45, 0x33, 0xC0 };
    var forcePl = new byte[] { 0xBA, 0x07, 0x00, 0x00, 0x00, 0x90 };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningApplyIndexMapCave(caveRva, returnRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-apply-index-map.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly LanguageSetting.Apply index-map patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply index-map patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply index-map cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly LanguageSetting.Apply index-map patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly LanguageSetting.Apply index-map patch already applied.");
        return;
    }

    if (!currentPatch.SequenceEqual(original) && !currentPatch.SequenceEqual(forcePl))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly Apply index-map patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly LanguageSetting.Apply index map: {paths.GameAssemblyPath}");
    Console.WriteLine("Mapping: option index 2 forces Language.pl; other options use the original LanguageData.Language.");
    Console.WriteLine($"Backup: {backupPath}");
}

static byte[] BuildReckoningApplyIndexMapCave(int caveRva, int returnRva)
{
    var bytes = new List<byte>
    {
        0x83, 0x7B, 0x44, 0x02,             // cmp dword ptr [rbx+44h],2
        0x75, 0x07,                         // jne fallback
        0xBA, 0x07, 0x00, 0x00, 0x00,       // mov edx,7
        0xEB, 0x03,                         // jmp after fallback
        0x8B, 0x50, 0x20,                   // fallback: mov edx,[rax+20h]
        0x45, 0x33, 0xC0,                   // xor r8d,r8d
        0xE9                                // jmp return
    };
    var nextRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningIntSetterStorePlIndexCave(int caveRva, int returnRva, int nullTargetRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>
    {
        0x8B, 0xF0,                               // mov esi,eax
        0x48, 0x8B, 0x03,                         // mov rax,[rbx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x48, 0x3B, 0xC1,                         // cmp rax,rcx
        0x75, 0x09,                               // jne store_original
        0x41, 0x83, 0xFF, 0x02,                   // cmp r15d,2
        0x75, 0x03,                               // jne store_original
        0xB8, 0x02, 0x00, 0x00, 0x00,             // mov eax,2
        0x8B, 0xF0,                               // mov esi,eax
        0x89, 0x43, 0x44,                         // store_original: mov [rbx+44h],eax
        0x48, 0x85, 0xFF,                         // test rdi,rdi
        0x0F, 0x84, 0, 0, 0, 0,                   // je nullTarget
        0xE9                                      // jmp return
    });

    var nullTargetDispOffset = bytes.Count - 5;
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));

    PatchRel32(bytes, caveRva, nullTargetDispOffset, nullTargetRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningUiIntOnChangeReapplyPlCave(int caveRva, int intSetterRva, int setCurrentLanguageRva, int failThrowRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();
    int EmitRel32Branch(byte op0, byte op1)
    {
        bytes.Add(op0);
        bytes.Add(op1);
        bytes.AddRange(new byte[4]);
        return bytes.Count - 4;
    }

    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xEC, 0x38,                   // sub rsp,38h
        0x48, 0x8B, 0x49, 0x38,                   // mov rcx,[rcx+38h]
        0x48, 0x85, 0xC9                          // test rcx,rcx
    });
    var jeFailDispOffset = EmitRel32Branch(0x0F, 0x84); // je fail
    bytes.AddRange(new byte[]
    {
        0x89, 0x54, 0x24, 0x20,                   // mov [rsp+20h],edx
        0x48, 0x89, 0x4C, 0x24, 0x28,             // mov [rsp+28h],rcx
        0x49, 0x8B, 0x40, 0x20,                   // mov rax,[r8+20h]
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rax+0C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+0E8h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var intSetterDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x8B, 0x54, 0x24, 0x20,                   // mov edx,[rsp+20h]
        0x83, 0xFA, 0x02                          // cmp edx,2
    });
    var jneDone1DispOffset = EmitRel32Branch(0x0F, 0x85); // jne done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x01,                         // mov rax,[rcx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x49, 0xBA                                // mov r10,imm64
    });
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x4C, 0x3B, 0xD0,                         // cmp r10,rax
    });
    var jneDone2DispOffset = EmitRel32Branch(0x0F, 0x85); // jne done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x49, 0x68,                   // mov rcx,[rcx+68h]
        0x48, 0x85, 0xC9                          // test rcx,rcx
    });
    var jeDone3DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var setCurrentDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    var doneLabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xC4, 0x38,                   // done: add rsp,38h
        0xC3,                                     // ret
    });
    var failLabelRva = caveRva + bytes.Count;
    bytes.Add(0xE8);                              // fail: call ThrowNull
    var failCallDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.Add(0xCC);                              // int3

    PatchRel32(bytes, caveRva, jeFailDispOffset, failLabelRva);
    PatchRel32(bytes, caveRva, intSetterDispOffset, intSetterRva);
    PatchRel32(bytes, caveRva, jneDone1DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jneDone2DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone3DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, setCurrentDispOffset, setCurrentLanguageRva);
    PatchRel32(bytes, caveRva, failCallDispOffset, failThrowRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningUiIntOnChangeRestorePlKeyCave(int caveRva, int intSetterRva, int getSaveDataRva, int getSettingValueFromRva, int failThrowRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();
    int EmitRel32Branch(byte op0, byte op1)
    {
        bytes.Add(op0);
        bytes.Add(op1);
        bytes.AddRange(new byte[4]);
        return bytes.Count - 4;
    }

    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xEC, 0x58,                   // sub rsp,58h
        0x48, 0x8B, 0x49, 0x38,                   // mov rcx,[rcx+38h]
        0x48, 0x85, 0xC9                          // test rcx,rcx
    });
    var jeFailDispOffset = EmitRel32Branch(0x0F, 0x84); // je fail
    bytes.AddRange(new byte[]
    {
        0x89, 0x54, 0x24, 0x20,                   // mov [rsp+20h],edx
        0x48, 0x89, 0x4C, 0x24, 0x28,             // mov [rsp+28h],rcx
        0x4C, 0x89, 0x44, 0x24, 0x30,             // mov [rsp+30h],r8
        0x49, 0x8B, 0x40, 0x20,                   // mov rax,[r8+20h]
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rax+0C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+0E8h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var intSetterDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x8B, 0x54, 0x24, 0x20,                   // mov edx,[rsp+20h]
        0x83, 0xFA, 0x02                          // cmp edx,2
    });
    var jneDone1DispOffset = EmitRel32Branch(0x0F, 0x85); // jne done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x01,                         // mov rax,[rcx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x49, 0xBA                                // mov r10,imm64
    });
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x4C, 0x3B, 0xD0                          // cmp r10,rax
    });
    var jneDone2DispOffset = EmitRel32Branch(0x0F, 0x85); // jne done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x41, 0x78,                   // mov rax,[rcx+78h]
        0x48, 0x85, 0xC0                          // test rax,rax
    });
    var jeDone3DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x83, 0x78, 0x18, 0x03                    // cmp dword ptr [rax+18h],3
    });
    var jlDone4DispOffset = EmitRel32Branch(0x0F, 0x8C); // jl done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x40, 0x10,                   // mov rax,[rax+10h]
        0x48, 0x85, 0xC0                          // test rax,rax
    });
    var jeDone5DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x58, 0x30,                   // mov rbx,[rax+30h] ; options[2]
        0x48, 0x85, 0xDB                          // test rbx,rbx
    });
    var jeDone6DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x53, 0x10,                   // mov rdx,[rbx+10h] ; option.Key
        0x48, 0x85, 0xD2                          // test rdx,rdx
    });
    var jeDone7DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x48, 0x89, 0x54, 0x24, 0x38,             // mov [rsp+38h],rdx
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0xE8                                      // call GetSaveData
    });
    var getSaveDataDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x48, 0x89, 0x44, 0x24, 0x40,             // mov [rsp+40h],rax
        0x48, 0x85, 0xC0                          // test rax,rax
    });
    var jeDone8DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x54, 0x24, 0x38,             // mov rdx,[rsp+38h]
        0x48, 0x89, 0x50, 0x10,                   // mov [rax+10h],rdx
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x54, 0x24, 0x40,             // mov rdx,[rsp+40h]
        0xE8                                      // call GetSettingValueFrom
    });
    var getSettingValueFromDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x89, 0x44, 0x24, 0x48,                   // mov [rsp+48h],eax
        0x48, 0x8B, 0x44, 0x24, 0x30,             // mov rax,[rsp+30h]
        0x48, 0x8B, 0x48, 0x20,                   // mov rcx,[rax+20h]
        0x4C, 0x8B, 0x81, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rcx+0C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+0E8h]
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x8B, 0x54, 0x24, 0x48,                   // mov edx,[rsp+48h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var intSetter2DispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);

    var doneLabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xC4, 0x58,                   // add rsp,58h
        0xC3                                      // ret
    });

    var failLabelRva = caveRva + bytes.Count;
    bytes.Add(0xE8);                              // call ThrowNull
    var failCallDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.Add(0xCC);                              // int3

    PatchRel32(bytes, caveRva, jeFailDispOffset, failLabelRva);
    PatchRel32(bytes, caveRva, intSetterDispOffset, intSetterRva);
    PatchRel32(bytes, caveRva, jneDone1DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jneDone2DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone3DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jlDone4DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone5DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone6DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone7DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, getSaveDataDispOffset, getSaveDataRva);
    PatchRel32(bytes, caveRva, jeDone8DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, getSettingValueFromDispOffset, getSettingValueFromRva);
    PatchRel32(bytes, caveRva, intSetter2DispOffset, intSetterRva);
    PatchRel32(bytes, caveRva, failCallDispOffset, failThrowRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningUiIntOnChangeReplaySelectedKeyCave(int caveRva, int intSetterRva, int getSaveDataRva, int getSettingValueFromRva, int failThrowRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();
    int EmitRel32Branch(byte op0, byte op1)
    {
        bytes.Add(op0);
        bytes.Add(op1);
        bytes.AddRange(new byte[4]);
        return bytes.Count - 4;
    }

    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xEC, 0x58,                   // sub rsp,58h
        0x48, 0x8B, 0x49, 0x38,                   // mov rcx,[rcx+38h]
        0x48, 0x85, 0xC9                          // test rcx,rcx
    });
    var jeFailDispOffset = EmitRel32Branch(0x0F, 0x84); // je fail
    bytes.AddRange(new byte[]
    {
        0x89, 0x54, 0x24, 0x20,                   // mov [rsp+20h],edx
        0x48, 0x89, 0x4C, 0x24, 0x28,             // mov [rsp+28h],rcx
        0x4C, 0x89, 0x44, 0x24, 0x30,             // mov [rsp+30h],r8
        0x49, 0x8B, 0x40, 0x20,                   // mov rax,[r8+20h]
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rax+0C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+0E8h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var intSetterDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x8B, 0x54, 0x24, 0x20,                   // mov edx,[rsp+20h]
        0x83, 0xFA, 0x02                          // cmp edx,2
    });
    var jgDone1DispOffset = EmitRel32Branch(0x0F, 0x8F); // jg done
    bytes.AddRange(new byte[]
    {
        0x85, 0xD2                                // test edx,edx
    });
    var jlDone2DispOffset = EmitRel32Branch(0x0F, 0x8C); // jl done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x01,                         // mov rax,[rcx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x49, 0xBA                                // mov r10,imm64
    });
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x4C, 0x3B, 0xD0                          // cmp r10,rax
    });
    var jneDone3DispOffset = EmitRel32Branch(0x0F, 0x85); // jne done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x41, 0x78,                   // mov rax,[rcx+78h]
        0x48, 0x85, 0xC0                          // test rax,rax
    });
    var jeDone4DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x8B, 0x4C, 0x24, 0x20,                   // mov ecx,[rsp+20h]
        0x39, 0x48, 0x18                          // cmp [rax+18h],ecx
    });
    var jleDone5DispOffset = EmitRel32Branch(0x0F, 0x8E); // jle done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x40, 0x10,                   // mov rax,[rax+10h]
        0x48, 0x85, 0xC0                          // test rax,rax
    });
    var jeDone6DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x8B, 0x54, 0x24, 0x20,                   // mov edx,[rsp+20h]
        0x48, 0x63, 0xD2,                         // movsxd rdx,edx
        0x48, 0x8B, 0x5C, 0xD0, 0x20,             // mov rbx,[rax+rdx*8+20h]
        0x48, 0x85, 0xDB                          // test rbx,rbx
    });
    var jeDone7DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x53, 0x10,                   // mov rdx,[rbx+10h] ; option.Key
        0x48, 0x85, 0xD2                          // test rdx,rdx
    });
    var jeDone8DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x48, 0x89, 0x54, 0x24, 0x38,             // mov [rsp+38h],rdx
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0xE8                                      // call GetSaveData
    });
    var getSaveDataDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x48, 0x89, 0x44, 0x24, 0x40,             // mov [rsp+40h],rax
        0x48, 0x85, 0xC0                          // test rax,rax
    });
    var jeDone9DispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x54, 0x24, 0x38,             // mov rdx,[rsp+38h]
        0x48, 0x89, 0x50, 0x10,                   // mov [rax+10h],rdx
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x54, 0x24, 0x40,             // mov rdx,[rsp+40h]
        0xE8                                      // call GetSettingValueFrom
    });
    var getSettingValueFromDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x89, 0x44, 0x24, 0x48,                   // mov [rsp+48h],eax
        0x48, 0x8B, 0x44, 0x24, 0x30,             // mov rax,[rsp+30h]
        0x48, 0x8B, 0x48, 0x20,                   // mov rcx,[rax+20h]
        0x4C, 0x8B, 0x81, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rcx+0C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+0E8h]
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x8B, 0x54, 0x24, 0x48,                   // mov edx,[rsp+48h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var intSetter2DispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);

    var doneLabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xC4, 0x58,                   // add rsp,58h
        0xC3                                      // ret
    });

    var failLabelRva = caveRva + bytes.Count;
    bytes.Add(0xE8);
    var failCallDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.Add(0xCC);

    PatchRel32(bytes, caveRva, jeFailDispOffset, failLabelRva);
    PatchRel32(bytes, caveRva, intSetterDispOffset, intSetterRva);
    PatchRel32(bytes, caveRva, jgDone1DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jlDone2DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jneDone3DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone4DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jleDone5DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone6DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone7DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDone8DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, getSaveDataDispOffset, getSaveDataRva);
    PatchRel32(bytes, caveRva, jeDone9DispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, getSettingValueFromDispOffset, getSettingValueFromRva);
    PatchRel32(bytes, caveRva, intSetter2DispOffset, intSetterRva);
    PatchRel32(bytes, caveRva, failCallDispOffset, failThrowRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningUiIntOnChangeRawValueProbeCave(int caveRva, int intSetterRva, int setCurrentLanguageRva, int failThrowRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();
    int EmitRel32Branch(byte op0, byte op1)
    {
        bytes.Add(op0);
        bytes.Add(op1);
        bytes.AddRange(new byte[4]);
        return bytes.Count - 4;
    }

    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xEC, 0x38,                   // sub rsp,38h
        0x48, 0x8B, 0x49, 0x38,                   // mov rcx,[rcx+38h]
        0x48, 0x85, 0xC9                          // test rcx,rcx
    });
    var jeFailDispOffset = EmitRel32Branch(0x0F, 0x84); // je fail
    bytes.AddRange(new byte[]
    {
        0x89, 0x54, 0x24, 0x20,                   // mov [rsp+20h],edx
        0x48, 0x89, 0x4C, 0x24, 0x28,             // mov [rsp+28h],rcx
        0x49, 0x8B, 0x40, 0x20,                   // mov rax,[r8+20h]
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rax+0C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+0E8h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var intSetterDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x28,             // mov rcx,[rsp+28h]
        0x48, 0x8B, 0x01,                         // mov rax,[rcx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x49, 0xBA                                // mov r10,imm64
    });
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x4C, 0x3B, 0xD0                          // cmp r10,rax
    });
    var jneDoneDispOffset = EmitRel32Branch(0x0F, 0x85); // jne done
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x49, 0x68,                   // mov rcx,[rcx+68h]
        0x48, 0x85, 0xC9                          // test rcx,rcx
    });
    var jeDoneDispOffset = EmitRel32Branch(0x0F, 0x84); // je done
    bytes.AddRange(new byte[]
    {
        0x8B, 0x54, 0x24, 0x20,                   // mov edx,[rsp+20h]
        0x83, 0xFA, 0x02                          // cmp edx,2
    });
    var jeRaw2DispOffset = EmitRel32Branch(0x0F, 0x84); // je raw2
    bytes.AddRange(new byte[]
    {
        0x83, 0xFA, 0x07                          // cmp edx,7
    });
    var jeRaw7DispOffset = EmitRel32Branch(0x0F, 0x84); // je raw7
    bytes.AddRange(new byte[]
    {
        0xBA, 0x01, 0x00, 0x00, 0x00              // mov edx,1 ; EN for any other raw value
    });
    var jmpCallDispOffset = EmitRel32Branch(0xE9, 0x00); // patched below as E9 rel32
    bytes[jmpCallDispOffset - 2] = 0xE9;
    bytes.RemoveAt(jmpCallDispOffset - 1);
    jmpCallDispOffset--;

    var raw2LabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0xBA, 0x03, 0x00, 0x00, 0x00              // mov edx,3 ; FR when raw input is 2
    });
    var jmpCall2DispOffset = EmitRel32Branch(0xE9, 0x00);
    bytes[jmpCall2DispOffset - 2] = 0xE9;
    bytes.RemoveAt(jmpCall2DispOffset - 1);
    jmpCall2DispOffset--;

    var raw7LabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0xBA, 0x07, 0x00, 0x00, 0x00              // mov edx,7 ; PL when raw input is 7
    });

    var callLabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xE8                                      // call SetCurrentLanguage
    });
    var setCurrentLanguageDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);

    var doneLabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xC4, 0x38,                   // add rsp,38h
        0xC3                                      // ret
    });

    var failLabelRva = caveRva + bytes.Count;
    bytes.Add(0xE8);
    var failCallDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.Add(0xCC);

    PatchRel32(bytes, caveRva, jeFailDispOffset, failLabelRva);
    PatchRel32(bytes, caveRva, intSetterDispOffset, intSetterRva);
    PatchRel32(bytes, caveRva, jneDoneDispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDoneDispOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeRaw2DispOffset, raw2LabelRva);
    PatchRel32(bytes, caveRva, jeRaw7DispOffset, raw7LabelRva);
    PatchRel32(bytes, caveRva, jmpCallDispOffset, callLabelRva);
    PatchRel32(bytes, caveRva, jmpCall2DispOffset, callLabelRva);
    PatchRel32(bytes, caveRva, setCurrentLanguageDispOffset, setCurrentLanguageRva);
    PatchRel32(bytes, caveRva, failCallDispOffset, failThrowRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningSetLanguageEnumProbeCave(int caveRva, int returnRva, byte[] original)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitRel32Branch(byte op0, byte op1)
    {
        Emit(op0, op1, 0, 0, 0, 0);
        return bytes.Count - 4;
    }
    int EmitJmpRel32()
    {
        Emit(0xE9, 0, 0, 0, 0);
        return bytes.Count - 4;
    }

    Emit(0x83, 0xFA, 0x07);                       // cmp edx,7
    var jeKeep7 = EmitRel32Branch(0x0F, 0x84);    // je keep
    Emit(0x83, 0xFA, 0x03);                       // cmp edx,3
    var jeKeep3 = EmitRel32Branch(0x0F, 0x84);    // je keep
    Emit(0x83, 0xFA, 0x01);                       // cmp edx,1
    var jeKeep1 = EmitRel32Branch(0x0F, 0x84);    // je keep
    Emit(0x83, 0xFA, 0x02);                       // cmp edx,2
    var jneOther = EmitRel32Branch(0x0F, 0x85);   // jne other
    Emit(0xBA, 0x03, 0x00, 0x00, 0x00);           // mov edx,3
    var jmpKeepFromRaw2 = EmitJmpRel32();

    var otherLabelRva = caveRva + bytes.Count;
    Emit(0xBA, 0x01, 0x00, 0x00, 0x00);           // mov edx,1

    var keepLabelRva = caveRva + bytes.Count;
    bytes.AddRange(original);
    var jmpReturn = EmitJmpRel32();

    PatchRel32(bytes, caveRva, jeKeep7, keepLabelRva);
    PatchRel32(bytes, caveRva, jeKeep3, keepLabelRva);
    PatchRel32(bytes, caveRva, jeKeep1, keepLabelRva);
    PatchRel32(bytes, caveRva, jneOther, otherLabelRva);
    PatchRel32(bytes, caveRva, jmpKeepFromRaw2, keepLabelRva);
    PatchRel32(bytes, caveRva, jmpReturn, returnRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningSetLanguagePlVsNotProbeCave(int caveRva, int returnRva, byte[] original)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitJmpRel32()
    {
        Emit(0xE9, 0, 0, 0, 0);
        return bytes.Count - 4;
    }

    Emit(0x83, 0xFA, 0x07);                       // cmp edx,7
    Emit(0x75, 0x05);                             // jne not-pl
    Emit(0xBA, 0x01, 0x00, 0x00, 0x00);           // mov edx,1
    var jmpKeepFromPl = EmitJmpRel32();
    var notPlLabelRva = caveRva + bytes.Count;
    Emit(0xBA, 0x03, 0x00, 0x00, 0x00);           // mov edx,3
    var keepLabelRva = caveRva + bytes.Count;
    bytes.AddRange(original);
    var jmpReturn = EmitJmpRel32();

    PatchRel32(bytes, caveRva, jmpKeepFromPl, keepLabelRva);
    PatchRel32(bytes, caveRva, jmpReturn, returnRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningSettingsSystemOnChangeForcePlCave(int caveRva, int getInstanceRva, int setCurrentLanguageRva, byte[] originalEpilogue)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitRel32Branch(byte op0, byte op1)
    {
        Emit(op0, op1, 0, 0, 0, 0);
        return bytes.Count - sizeof(int);
    }

    Emit(0xE8, 0, 0, 0, 0);                         // call get_Instance
    var getInstanceCallDispOffset = bytes.Count - sizeof(int);
    Emit(0x48, 0x85, 0xC0);                         // test rax,rax
    var jeDoneNoInstance = EmitRel32Branch(0x0F, 0x84);
    Emit(0x83, 0x78, 0x50, 0x07);                   // cmp dword ptr [rax+50h],7
    var jeDoneAlreadyPl = EmitRel32Branch(0x0F, 0x84);
    Emit(0x48, 0x8B, 0xC8);                         // mov rcx,rax
    Emit(0x45, 0x33, 0xC0);                         // xor r8d,r8d
    Emit(0xBA, 0x07, 0x00, 0x00, 0x00);             // mov edx,7
    Emit(0xE8, 0, 0, 0, 0);                         // call SetCurrentLanguage
    var setCurrentLanguageCallDispOffset = bytes.Count - sizeof(int);

    var doneLabelRva = caveRva + bytes.Count;
    bytes.AddRange(originalEpilogue);

    PatchRel32(bytes, caveRva, getInstanceCallDispOffset, getInstanceRva);
    PatchRel32(bytes, caveRva, jeDoneNoInstance, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDoneAlreadyPl, doneLabelRva);
    PatchRel32(bytes, caveRva, setCurrentLanguageCallDispOffset, setCurrentLanguageRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningSettingsSystemOnChangeApplyConfigCave(int caveRva, int settingsConfigApplyRva, byte[] originalEpilogue)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitRel32Branch(byte op0, byte op1)
    {
        Emit(op0, op1, 0, 0, 0, 0);
        return bytes.Count - sizeof(int);
    }

    Emit(0x48, 0x8B, 0x4B, 0x30);                   // mov rcx,[rbx+30h] ; SettingsSystem._settingsConfig
    Emit(0x48, 0x85, 0xC9);                         // test rcx,rcx
    var jeDoneNoConfig = EmitRel32Branch(0x0F, 0x84);
    Emit(0xE8, 0, 0, 0, 0);                         // call SettingsConfig.Apply
    var applyCallDispOffset = bytes.Count - sizeof(int);

    var doneLabelRva = caveRva + bytes.Count;
    bytes.AddRange(originalEpilogue);

    PatchRel32(bytes, caveRva, jeDoneNoConfig, doneLabelRva);
    PatchRel32(bytes, caveRva, applyCallDispOffset, settingsConfigApplyRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningSaveDataVsValueProbeCave(int caveRva, int getInstanceRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitRel32Branch(byte op0, byte op1)
    {
        Emit(op0, op1, 0, 0, 0, 0);
        return bytes.Count - sizeof(int);
    }
    void EmitCodePaddingTo(int targetOffset)
    {
        while (bytes.Count < targetOffset)
            bytes.Add(0);
    }

    // Shared data block:
    // +0 valid flag
    // +1 key_is_pl flag
    // +4 saved _value dword
    Emit(new byte[0x20]);

    var getSaveDataCodeRva = caveRva + 0x20;
    Emit(
        0x48, 0x8B, 0x07,                         // mov rax,[rdi]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    );
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    Emit(0x48, 0x3B, 0xC1);                       // cmp rax,rcx
    var jneGetSaveDataDone = EmitRel32Branch(0x0F, 0x85);

    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x01);           // mov byte ptr [data.valid],1
    var dataValidDispOffset = bytes.Count - 5;
    Emit(0x8B, 0x47, 0x44);                       // mov eax,[rdi+44h]
    Emit(0x89, 0x05, 0, 0, 0, 0);                 // mov [data.value],eax
    var dataValueDispOffset = bytes.Count - 4;
    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x00);           // mov byte ptr [data.key_is_pl],0
    var dataKeyResetDispOffset = bytes.Count - 5;
    Emit(0x48, 0x8B, 0x53, 0x10);                 // mov rdx,[rbx+10h]
    Emit(0x48, 0x85, 0xD2);                       // test rdx,rdx
    var jeGetSaveDataDone = EmitRel32Branch(0x0F, 0x84);
    Emit(0x83, 0x7A, 0x10, 0x02);                 // cmp dword ptr [rdx+10h],2
    var jneGetSaveDataDone2 = EmitRel32Branch(0x0F, 0x85);
    Emit(0x66, 0x81, 0x7A, 0x14, 0x70, 0x00);     // cmp word ptr [rdx+14h],'p'
    var jneGetSaveDataDone3 = EmitRel32Branch(0x0F, 0x85);
    Emit(0x66, 0x81, 0x7A, 0x16, 0x6C, 0x00);     // cmp word ptr [rdx+16h],'l'
    var jneGetSaveDataDone4 = EmitRel32Branch(0x0F, 0x85);
    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x01);           // mov byte ptr [data.key_is_pl],1
    var dataKeySetDispOffset = bytes.Count - 5;

    var getSaveDataDoneRva = getSaveDataCodeRva + bytes.Count - 0x20;
    Emit(
        0x48, 0x8B, 0xC3,                         // mov rax,rbx
        0x48, 0x8B, 0x5C, 0x24, 0x30,             // mov rbx,[rsp+30h]
        0x48, 0x83, 0xC4, 0x20,                   // add rsp,20h
        0x5F,                                     // pop rdi
        0xC3                                      // ret
    );

    EmitCodePaddingTo(0x80);

    var onChangeCodeRva = caveRva + 0x80;
    Emit(0x80, 0x3D, 0, 0, 0, 0, 0x00);           // cmp byte ptr [data.valid],0
    var dataValidReadDispOffset = bytes.Count - 5;
    var jeOnChangeDone1 = EmitRel32Branch(0x0F, 0x84);
    Emit(0x80, 0x3D, 0, 0, 0, 0, 0x00);           // cmp byte ptr [data.key_is_pl],0
    var dataKeyReadDispOffset = bytes.Count - 5;
    var jeOnChangeDone2 = EmitRel32Branch(0x0F, 0x84);
    Emit(0x8B, 0x15, 0, 0, 0, 0);                 // mov edx,[data.value]
    var dataValueReadDispOffset = bytes.Count - 4;
    Emit(0x83, 0xFA, 0x02);                       // cmp edx,2
    var jeMapPl = EmitRel32Branch(0x0F, 0x84);
    Emit(0x83, 0xFA, 0x01);                       // cmp edx,1
    var jeMapFr = EmitRel32Branch(0x0F, 0x84);
    Emit(0xBA, 0x01, 0x00, 0x00, 0x00);           // mov edx,1
    var jmpCall = EmitRel32Branch(0xE9, 0x00);
    bytes[jmpCall - 2] = 0xE9;
    bytes.RemoveAt(jmpCall - 1);
    jmpCall--;

    var mapFrRva = onChangeCodeRva + bytes.Count - 0x80;
    Emit(0xBA, 0x03, 0x00, 0x00, 0x00);           // mov edx,3
    var jmpCallFr = EmitRel32Branch(0xE9, 0x00);
    bytes[jmpCallFr - 2] = 0xE9;
    bytes.RemoveAt(jmpCallFr - 1);
    jmpCallFr--;

    var mapPlRva = onChangeCodeRva + bytes.Count - 0x80;
    Emit(0xBA, 0x07, 0x00, 0x00, 0x00);           // mov edx,7

    var callLabelRva = onChangeCodeRva + bytes.Count - 0x80;
    Emit(0xE8, 0, 0, 0, 0);                       // call get_Instance
    var getInstanceCallDispOffset = bytes.Count - 4;
    Emit(0x48, 0x85, 0xC0);                       // test rax,rax
    var jeOnChangeDone3 = EmitRel32Branch(0x0F, 0x84);
    Emit(0x48, 0x8B, 0xC8);                       // mov rcx,rax
    Emit(0x45, 0x33, 0xC0);                       // xor r8d,r8d
    Emit(0xE8, 0, 0, 0, 0);                       // call SetCurrentLanguage
    var setCurrentLanguageDispOffset = bytes.Count - 4;

    var onChangeDoneRva = onChangeCodeRva + bytes.Count - 0x80;
    Emit(
        0x48, 0x81, 0xC4, 0x80, 0x00, 0x00, 0x00, // add rsp,80h
        0x5B,                                     // pop rbx
        0xC3                                      // ret
    );

    PatchRel32(bytes, caveRva, jneGetSaveDataDone, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jeGetSaveDataDone, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jneGetSaveDataDone2, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jneGetSaveDataDone3, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jneGetSaveDataDone4, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, dataValidDispOffset, caveRva);
    PatchRel32(bytes, caveRva, dataValueDispOffset, caveRva + 4);
    PatchRel32(bytes, caveRva, dataKeyResetDispOffset, caveRva + 1);
    PatchRel32(bytes, caveRva, dataKeySetDispOffset, caveRva + 1);

    PatchRel32(bytes, caveRva, dataValidReadDispOffset, caveRva);
    PatchRel32(bytes, caveRva, jeOnChangeDone1, onChangeDoneRva);
    PatchRel32(bytes, caveRva, dataKeyReadDispOffset, caveRva + 1);
    PatchRel32(bytes, caveRva, jeOnChangeDone2, onChangeDoneRva);
    PatchRel32(bytes, caveRva, dataValueReadDispOffset, caveRva + 4);
    PatchRel32(bytes, caveRva, jeMapPl, mapPlRva);
    PatchRel32(bytes, caveRva, jeMapFr, mapFrRva);
    PatchRel32(bytes, caveRva, jmpCall, callLabelRva);
    PatchRel32(bytes, caveRva, jmpCallFr, callLabelRva);
    PatchRel32(bytes, caveRva, getInstanceCallDispOffset, getInstanceRva);
    PatchRel32(bytes, caveRva, jeOnChangeDone3, onChangeDoneRva);
    PatchRel32(bytes, caveRva, setCurrentLanguageDispOffset, setCurrentLanguageRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningLanguagesDataCountProbeCave(int caveRva, int getInstanceRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitRel32Branch(byte op0, byte op1)
    {
        Emit(op0, op1, 0, 0, 0, 0);
        return bytes.Count - sizeof(int);
    }
    void EmitCodePaddingTo(int targetOffset)
    {
        while (bytes.Count < targetOffset)
            bytes.Add(0);
    }

    // Shared data block:
    // +0 key_is_pl flag
    // +1 count_valid flag
    // +4 languagesData count dword
    Emit(new byte[0x20]);

    var getSaveDataCodeRva = caveRva + 0x20;
    Emit(
        0x48, 0x8B, 0x07,                         // mov rax,[rdi]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    );
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    Emit(0x48, 0x3B, 0xC1);                       // cmp rax,rcx
    var jneGetSaveDataDone = EmitRel32Branch(0x0F, 0x85);

    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x00);           // mov byte ptr [data.key_is_pl],0
    var dataKeyResetDispOffset = bytes.Count - 5;
    Emit(0x48, 0x8B, 0x53, 0x10);                 // mov rdx,[rbx+10h]
    Emit(0x48, 0x85, 0xD2);                       // test rdx,rdx
    var jeGetSaveDataDone = EmitRel32Branch(0x0F, 0x84);
    Emit(0x83, 0x7A, 0x10, 0x02);                 // cmp dword ptr [rdx+10h],2
    var jneGetSaveDataDone2 = EmitRel32Branch(0x0F, 0x85);
    Emit(0x66, 0x81, 0x7A, 0x14, 0x70, 0x00);     // cmp word ptr [rdx+14h],'p'
    var jneGetSaveDataDone3 = EmitRel32Branch(0x0F, 0x85);
    Emit(0x66, 0x81, 0x7A, 0x16, 0x6C, 0x00);     // cmp word ptr [rdx+16h],'l'
    var jneGetSaveDataDone4 = EmitRel32Branch(0x0F, 0x85);
    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x01);           // mov byte ptr [data.key_is_pl],1
    var dataKeySetDispOffset = bytes.Count - 5;

    var getSaveDataDoneRva = getSaveDataCodeRva + bytes.Count - 0x20;
    Emit(
        0x48, 0x8B, 0xC3,                         // mov rax,rbx
        0x48, 0x8B, 0x5C, 0x24, 0x30,             // mov rbx,[rsp+30h]
        0x48, 0x83, 0xC4, 0x20,                   // add rsp,20h
        0x5F,                                     // pop rdi
        0xC3                                      // ret
    );

    EmitCodePaddingTo(0x80);

    var getLanguagesDataCodeRva = caveRva + 0x80;
    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x00);           // mov byte ptr [data.count_valid],0
    var dataCountResetDispOffset = bytes.Count - 5;
    Emit(0x48, 0x85, 0xC0);                       // test rax,rax
    var jeGetLanguagesDataDone = EmitRel32Branch(0x0F, 0x84);
    Emit(0x8B, 0x40, 0x18);                       // mov eax,[rax+18h]
    Emit(0x89, 0x05, 0, 0, 0, 0);                 // mov [data.count],eax
    var dataCountDispOffset = bytes.Count - 4;
    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x01);           // mov byte ptr [data.count_valid],1
    var dataCountValidDispOffset = bytes.Count - 5;

    var getLanguagesDataDoneRva = getLanguagesDataCodeRva + bytes.Count - 0x80;
    Emit(
        0x48, 0x83, 0xC4, 0x20,                   // add rsp,20h
        0x5B,                                     // pop rbx
        0xC3                                      // ret
    );

    EmitCodePaddingTo(0xC0);

    var onChangeCodeRva = caveRva + 0xC0;
    Emit(0x80, 0x3D, 0, 0, 0, 0, 0x00);           // cmp byte ptr [data.key_is_pl],0
    var dataKeyReadDispOffset = bytes.Count - 5;
    var jeOnChangeDone1 = EmitRel32Branch(0x0F, 0x84);
    Emit(0x80, 0x3D, 0, 0, 0, 0, 0x00);           // cmp byte ptr [data.count_valid],0
    var dataCountValidReadDispOffset = bytes.Count - 5;
    var jeOnChangeDone2 = EmitRel32Branch(0x0F, 0x84);
    Emit(0x8B, 0x15, 0, 0, 0, 0);                 // mov edx,[data.count]
    var dataCountReadDispOffset = bytes.Count - 4;
    Emit(0x83, 0xFA, 0x03);                       // cmp edx,3
    var jeMapPl = EmitRel32Branch(0x0F, 0x84);
    Emit(0x83, 0xFA, 0x02);                       // cmp edx,2
    var jeMapEn = EmitRel32Branch(0x0F, 0x84);
    Emit(0xBA, 0x03, 0x00, 0x00, 0x00);           // mov edx,3
    var jmpCallFr = EmitRel32Branch(0xE9, 0x00);
    bytes[jmpCallFr - 2] = 0xE9;
    bytes.RemoveAt(jmpCallFr - 1);
    jmpCallFr--;

    var mapEnRva = onChangeCodeRva + bytes.Count - 0xC0;
    Emit(0xBA, 0x01, 0x00, 0x00, 0x00);           // mov edx,1
    var jmpCallEn = EmitRel32Branch(0xE9, 0x00);
    bytes[jmpCallEn - 2] = 0xE9;
    bytes.RemoveAt(jmpCallEn - 1);
    jmpCallEn--;

    var mapPlRva = onChangeCodeRva + bytes.Count - 0xC0;
    Emit(0xBA, 0x07, 0x00, 0x00, 0x00);           // mov edx,7

    var callLabelRva = onChangeCodeRva + bytes.Count - 0xC0;
    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x00);           // mov byte ptr [data.key_is_pl],0
    var dataKeyClearDispOffset = bytes.Count - 5;
    Emit(0xC6, 0x05, 0, 0, 0, 0, 0x00);           // mov byte ptr [data.count_valid],0
    var dataCountClearDispOffset = bytes.Count - 5;
    Emit(0xE8, 0, 0, 0, 0);                       // call get_Instance
    var getInstanceCallDispOffset = bytes.Count - 4;
    Emit(0x48, 0x85, 0xC0);                       // test rax,rax
    var jeOnChangeDone3 = EmitRel32Branch(0x0F, 0x84);
    Emit(0x48, 0x8B, 0xC8);                       // mov rcx,rax
    Emit(0x45, 0x33, 0xC0);                       // xor r8d,r8d
    Emit(0xE8, 0, 0, 0, 0);                       // call SetCurrentLanguage
    var setCurrentLanguageDispOffset = bytes.Count - 4;

    var onChangeDoneRva = onChangeCodeRva + bytes.Count - 0xC0;
    Emit(
        0x48, 0x81, 0xC4, 0x80, 0x00, 0x00, 0x00, // add rsp,80h
        0x5B,                                     // pop rbx
        0xC3                                      // ret
    );

    PatchRel32(bytes, caveRva, dataKeyResetDispOffset, caveRva);
    PatchRel32(bytes, caveRva, jneGetSaveDataDone, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jeGetSaveDataDone, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jneGetSaveDataDone2, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jneGetSaveDataDone3, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, jneGetSaveDataDone4, getSaveDataDoneRva);
    PatchRel32(bytes, caveRva, dataKeySetDispOffset, caveRva);

    PatchRel32(bytes, caveRva, dataCountResetDispOffset, caveRva + 1);
    PatchRel32(bytes, caveRva, jeGetLanguagesDataDone, getLanguagesDataDoneRva);
    PatchRel32(bytes, caveRva, dataCountDispOffset, caveRva + 4);
    PatchRel32(bytes, caveRva, dataCountValidDispOffset, caveRva + 1);

    PatchRel32(bytes, caveRva, dataKeyReadDispOffset, caveRva);
    PatchRel32(bytes, caveRva, jeOnChangeDone1, onChangeDoneRva);
    PatchRel32(bytes, caveRva, dataCountValidReadDispOffset, caveRva + 1);
    PatchRel32(bytes, caveRva, jeOnChangeDone2, onChangeDoneRva);
    PatchRel32(bytes, caveRva, dataCountReadDispOffset, caveRva + 4);
    PatchRel32(bytes, caveRva, jeMapPl, mapPlRva);
    PatchRel32(bytes, caveRva, jeMapEn, mapEnRva);
    PatchRel32(bytes, caveRva, jmpCallFr, callLabelRva);
    PatchRel32(bytes, caveRva, jmpCallEn, callLabelRva);
    PatchRel32(bytes, caveRva, dataKeyClearDispOffset, caveRva);
    PatchRel32(bytes, caveRva, dataCountClearDispOffset, caveRva + 1);
    PatchRel32(bytes, caveRva, getInstanceCallDispOffset, getInstanceRva);
    PatchRel32(bytes, caveRva, jeOnChangeDone3, onChangeDoneRva);
    PatchRel32(bytes, caveRva, setCurrentLanguageDispOffset, setCurrentLanguageRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningApplyPreGetPlIndexCave(int caveRva, int getItemRva, int returnRva)
{
    var bytes = new List<byte>
    {
        0x8B, 0x53, 0x44,                   // mov edx,[rbx+44h]
        0x83, 0xFA, 0x07,                   // cmp edx,7
        0x75, 0x05,                         // jne call get_Item
        0xBA, 0x02, 0x00, 0x00, 0x00,       // mov edx,2
        0xE8                                // call get_Item
    };
    var nextAfterCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(getItemRva - nextAfterCallRva));
    bytes.Add(0xE9);                        // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningApplyUseSetLanguageDataCave(int caveRva, int getSetLanguageDataRva, int returnRva)
{
    var bytes = new List<byte>
    {
        0x48, 0x8B, 0xCB,                   // mov rcx,rbx
        0xE8                                // call GetSetLanguageData
    };
    var nextAfterCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(getSetLanguageDataRva - nextAfterCallRva));
    bytes.Add(0xE9);                        // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningApplyPlVsNotProbeCave(int caveRva, int getSetLanguageDataRva, int returnRva, int failRva)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitShortJump(byte opcode)
    {
        Emit(opcode, 0);
        return bytes.Count - 1;
    }

    Emit(0x48, 0x8B, 0xCB);               // mov rcx,rbx
    Emit(0xE8, 0, 0, 0, 0);               // call GetSetLanguageData
    var getSetLanguageDataDispOffset = bytes.Count - 4;
    Emit(0x48, 0x85, 0xC0);               // test rax,rax
    var jeFail1Offset = EmitShortJump(0x74);
    Emit(0x48, 0x85, 0xFF);               // test rdi,rdi
    var jeFail2Offset = EmitShortJump(0x74);
    Emit(0x8B, 0x50, 0x20);               // mov edx,[rax+20h]
    Emit(0x83, 0xFA, 0x07);               // cmp edx,7
    var jneNotPlOffset = EmitShortJump(0x75);
    Emit(0xBA, 0x01, 0x00, 0x00, 0x00);   // mov edx,1
    var jmpDoneOffset = EmitShortJump(0xEB);
    var notPlLabelOffset = bytes.Count;
    Emit(0xBA, 0x03, 0x00, 0x00, 0x00);   // mov edx,3
    var doneLabelOffset = bytes.Count;
    Emit(0xE9, 0, 0, 0, 0);               // jmp return
    var returnDispOffset = bytes.Count - 4;
    var failLabelOffset = bytes.Count;
    Emit(0xE9, 0, 0, 0, 0);               // jmp fail
    var failDispOffset = bytes.Count - 4;

    bytes[jeFail1Offset] = checked((byte)(failLabelOffset - (jeFail1Offset + 1)));
    bytes[jeFail2Offset] = checked((byte)(failLabelOffset - (jeFail2Offset + 1)));
    bytes[jneNotPlOffset] = checked((byte)(notPlLabelOffset - (jneNotPlOffset + 1)));
    bytes[jmpDoneOffset] = checked((byte)(doneLabelOffset - (jmpDoneOffset + 1)));

    PatchRel32(bytes, caveRva, getSetLanguageDataDispOffset, getSetLanguageDataRva);
    PatchRel32(bytes, caveRva, returnDispOffset, returnRva);
    PatchRel32(bytes, caveRva, failDispOffset, failRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningApplyPreviewNameThenSetPlCave(int caveRva, int previewLanguageRva, int setCurrentLanguageRva, int getItemRva, int optionItemMethodInfoRva, int returnRva)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitRel32Branch(byte op0, byte op1)
    {
        Emit(op0, op1, 0, 0, 0, 0);
        return bytes.Count - 4;
    }

    Emit(0x49, 0x89, 0xC2);                               // mov r10,rax
    Emit(0x83, 0x7B, 0x44, 0x02);                         // cmp dword ptr [rbx+44h],2
    var jneFallback1 = EmitRel32Branch(0x0F, 0x85);      // jne fallback
    Emit(0x48, 0x8B, 0x43, 0x78);                         // mov rax,[rbx+78h]
    Emit(0x48, 0x85, 0xC0);                               // test rax,rax
    var jeFallback1 = EmitRel32Branch(0x0F, 0x84);       // je fallback
    Emit(0x83, 0x78, 0x18, 0x03);                         // cmp dword ptr [rax+18h],3
    var jlFallback = EmitRel32Branch(0x0F, 0x8C);        // jl fallback
    Emit(0x48, 0x8B, 0x40, 0x10);                         // mov rax,[rax+10h]
    Emit(0x48, 0x85, 0xC0);                               // test rax,rax
    var jeFallback2 = EmitRel32Branch(0x0F, 0x84);       // je fallback
    Emit(0x48, 0x8B, 0x40, 0x30);                         // mov rax,[rax+30h]
    Emit(0x48, 0x85, 0xC0);                               // test rax,rax
    var jeFallback3 = EmitRel32Branch(0x0F, 0x84);       // je fallback
    Emit(0x48, 0x8B, 0x48, 0x18);                         // mov rcx,[rax+18h]
    Emit(0x48, 0x85, 0xC9);                               // test rcx,rcx
    var jeFallback4 = EmitRel32Branch(0x0F, 0x84);       // je fallback
    Emit(0xE8, 0, 0, 0, 0);                               // call PreviewLanguage
    var previewCallDispOffset = bytes.Count - 4;
    Emit(0x48, 0x85, 0xFF);                               // test rdi,rdi
    var jeFallback5 = EmitRel32Branch(0x0F, 0x84);       // je fallback
    Emit(0xBA, 0x07, 0x00, 0x00, 0x00);                   // mov edx,7
    Emit(0x45, 0x33, 0xC0);                               // xor r8d,r8d
    Emit(0x48, 0x8B, 0xCF);                               // mov rcx,rdi
    Emit(0x48, 0x8B, 0x5C, 0x24, 0x30);                   // mov rbx,[rsp+30h]
    Emit(0x48, 0x83, 0xC4, 0x20);                         // add rsp,20h
    Emit(0x5F);                                           // pop rdi
    Emit(0xE9, 0, 0, 0, 0);                               // jmp SetCurrentLanguage
    var setCurrentJumpDispOffset = bytes.Count - 4;

    var fallbackRva = caveRva + bytes.Count;
    Emit(0x4C, 0x8B, 0x05, 0, 0, 0, 0);                   // mov r8,[rip+optionItemMethodInfo]
    var methodInfoDispOffset = bytes.Count - 4;
    Emit(0x49, 0x8B, 0xCA);                               // mov rcx,r10
    Emit(0x8B, 0x53, 0x44);                               // mov edx,[rbx+44h]
    Emit(0xE8, 0, 0, 0, 0);                               // call get_Item
    var getItemCallDispOffset = bytes.Count - 4;
    Emit(0xE9, 0, 0, 0, 0);                               // jmp return
    var returnJumpDispOffset = bytes.Count - 4;

    PatchRel32(bytes, caveRva, jneFallback1, fallbackRva);
    PatchRel32(bytes, caveRva, jeFallback1, fallbackRva);
    PatchRel32(bytes, caveRva, jlFallback, fallbackRva);
    PatchRel32(bytes, caveRva, jeFallback2, fallbackRva);
    PatchRel32(bytes, caveRva, jeFallback3, fallbackRva);
    PatchRel32(bytes, caveRva, jeFallback4, fallbackRva);
    PatchRel32(bytes, caveRva, jeFallback5, fallbackRva);
    PatchRel32(bytes, caveRva, previewCallDispOffset, previewLanguageRva);
    PatchRel32(bytes, caveRva, setCurrentJumpDispOffset, setCurrentLanguageRva);
    PatchRel32(bytes, caveRva, methodInfoDispOffset, optionItemMethodInfoRva);
    PatchRel32(bytes, caveRva, getItemCallDispOffset, getItemRva);
    PatchRel32(bytes, caveRva, returnJumpDispOffset, returnRva);

    return bytes.ToArray();
}

static byte[] BuildReckoningCreateLanguagesDataPlCodeMapCave(int caveRva, int isAllowedLanguageRva, int returnRva)
{
    var bytes = new List<byte>
    {
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0x48, 0x8B, 0x50, 0x18,                   // mov rdx,[rax+18h]
        0x49, 0x8B, 0xCD,                         // mov rcx,r13
        0xE8                                      // call GetLanguageFromCode
    };
    var nextAfterGetLanguageFromCodeCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(0x5CF4D0 - nextAfterGetLanguageFromCodeCallRva));
    bytes.AddRange(new byte[]
    {
        0x44, 0x8B, 0xF8,                         // mov r15d,eax
        0x48, 0x8B, 0x46, 0x18,                   // mov rax,[rsi+18h]
        0x48, 0x85, 0xC0,                         // test rax,rax
        0x74, 0x13,                               // je skip_pl_fix
        0x83, 0x78, 0x10, 0x02,                   // cmp dword ptr [rax+10h],2
        0x75, 0x0C,                               // jne skip_pl_fix
        0x66, 0x83, 0x78, 0x14, 0x70,             // cmp word ptr [rax+14h],70h
        0x75, 0x05,                               // jne skip_pl_fix
        0x66, 0x83, 0x78, 0x16, 0x6C,             // cmp word ptr [rax+16h],6Ch
        0x75, 0x00                                // jne skip_pl_assign (patched below)
    });

    var jneToSkipPlAssignIndex = bytes.Count - 1;
    bytes.AddRange(new byte[]
    {
        0x41, 0xBF, 0x07, 0x00, 0x00, 0x00,       // mov r15d,7
        0x45, 0x33, 0xC0,                         // skip_pl_fix: xor r8d,r8d
        0x41, 0x8B, 0xD7,                         // mov edx,r15d
        0x49, 0x8B, 0xCD,                         // mov rcx,r13
        0xE8                                      // call IsAllowedLanguage
    });
    bytes[jneToSkipPlAssignIndex] = 0x06;

    var nextAfterIsAllowedLanguageCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(isAllowedLanguageRva - nextAfterIsAllowedLanguageCallRva));
    bytes.Add(0xE9);                              // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningProcessValueMapCave(int caveRva, int returnRva, ulong languageSettingApplyVa, byte[] original)
{
    var bytes = new List<byte>
    {
        0x48, 0x8B, 0x07,                         // mov rax,[rdi]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x48, 0x3B, 0xC1,                         // cmp rax,rcx
        0x75, 0x17,                               // jne original
        0x85, 0xDB,                               // test ebx,ebx
        0x74, 0x12,                               // je original
        0x83, 0xFB, 0x01,                         // cmp ebx,1
        0x74, 0x0D,                               // je original
        0xB8, 0x02, 0x00, 0x00, 0x00,             // mov eax,2
        0x48, 0x8B, 0x5C, 0x24, 0x30,             // mov rbx,[rsp+30h]
        0x48, 0x83, 0xC4, 0x20,                   // add rsp,20h
        0x5F,                                     // pop rdi
        0xC3                                      // ret
    });
    bytes.AddRange(original);
    bytes.Add(0xE9);                              // jmp return
    var nextRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningGetSaveDataForcePlCave(int caveRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>
    {
        0x48, 0x8B, 0x07,                         // mov rax,[rdi]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x48, 0x3B, 0xC1,                         // cmp rax,rcx
        0x75, 0x1C,                               // jne skip
        0x83, 0x7F, 0x44, 0x02,                   // cmp dword ptr [rdi+44h],2
        0x75, 0x15,                               // jne skip
        0x48, 0x8B, 0x4F, 0x68,                   // mov rcx,[rdi+68h]
        0x48, 0x85, 0xC9,                         // test rcx,rcx
        0x74, 0x0C,                               // je skip
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var setCurrentDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0xC3,                         // mov rax,rbx
        0x48, 0x8B, 0x5C, 0x24, 0x30,             // mov rbx,[rsp+30h]
        0x48, 0x83, 0xC4, 0x20,                   // add rsp,20h
        0x5F,                                     // pop rdi
        0xC3                                      // ret
    });

    PatchRel32(bytes, caveRva, setCurrentDispOffset, setCurrentLanguageRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningGetSaveDataKeyForcePlCave(int caveRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>
    {
        0x48, 0x8B, 0x07,                         // mov rax,[rdi]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x48, 0x3B, 0xC1,                         // cmp rax,rcx
        0x75, 0x2F,                               // jne skip
        0x48, 0x8B, 0x53, 0x10,                   // mov rdx,[rbx+10h]   ; saved option key string
        0x48, 0x85, 0xD2,                         // test rdx,rdx
        0x74, 0x26,                               // je skip
        0x83, 0x7A, 0x10, 0x02,                   // cmp dword ptr [rdx+10h],2
        0x75, 0x1F,                               // jne skip
        0x66, 0x81, 0x7A, 0x14, 0x70, 0x00,       // cmp word ptr [rdx+14h],'p'
        0x75, 0x16,                               // jne skip
        0x66, 0x81, 0x7A, 0x16, 0x6C, 0x00,       // cmp word ptr [rdx+16h],'l'
        0x75, 0x0D,                               // jne skip
        0x48, 0x8B, 0x4F, 0x68,                   // mov rcx,[rdi+68h]
        0x48, 0x85, 0xC9,                         // test rcx,rcx
        0x74, 0x04,                               // je skip
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var setCurrentDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0xC3,                         // mov rax,rbx
        0x48, 0x8B, 0x5C, 0x24, 0x30,             // mov rbx,[rsp+30h]
        0x48, 0x83, 0xC4, 0x20,                   // add rsp,20h
        0x5F,                                     // pop rdi
        0xC3                                      // ret
    });

    PatchRel32(bytes, caveRva, setCurrentDispOffset, setCurrentLanguageRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningUiIntOnSettingChangedForcePlCave(int caveRva, int returnRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();
    int EmitRel32Branch(byte op0, byte op1)
    {
        bytes.Add(op0);
        bytes.Add(op1);
        bytes.AddRange(new byte[4]);
        return bytes.Count - 4;
    }

    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xEC, 0x28,                   // sub rsp,28h
        0x4C, 0x89, 0x44, 0x24, 0x20,             // mov [rsp+20h],r8
        0x48, 0x89, 0x54, 0x24, 0x18,             // mov [rsp+18h],rdx
        0x48, 0x89, 0x4C, 0x24, 0x10,             // mov [rsp+10h],rcx
        0x83, 0xFA, 0x02                          // cmp edx,2
    });
    var jneSkip1DispOffset = EmitRel32Branch(0x0F, 0x85); // jne skip
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x41, 0x38,                   // mov rax,[rcx+38h]
        0x48, 0x85, 0xC0                          // test rax,rax
    });
    var jeSkip2DispOffset = EmitRel32Branch(0x0F, 0x84); // je skip
    bytes.AddRange(new byte[]
    {
        0x4C, 0x8B, 0x00,                         // mov r8,[rax]
        0x4D, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov r8,[r8+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    });
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x49, 0x3B, 0xC8,                         // cmp rcx,r8
    });
    var jneSkip3DispOffset = EmitRel32Branch(0x0F, 0x85); // jne skip
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x48, 0x68,                   // mov rcx,[rax+68h]
        0x48, 0x85, 0xC9                          // test rcx,rcx
    });
    var jeSkip4DispOffset = EmitRel32Branch(0x0F, 0x84); // je skip
    bytes.AddRange(new byte[]
    {
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var setCurrentDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);

    var skipLabelRva = caveRva + bytes.Count;
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x10,             // mov rcx,[rsp+10h]
        0x48, 0x8B, 0x54, 0x24, 0x18,             // mov rdx,[rsp+18h]
        0x4C, 0x8B, 0x44, 0x24, 0x20,             // mov r8,[rsp+20h]
        0x48, 0x83, 0xC4, 0x28,                   // add rsp,28h
        0x48, 0x89, 0x5C, 0x24, 0x08,             // mov [rsp+8],rbx
        0x48, 0x89, 0x74, 0x24, 0x10,             // mov [rsp+10],rsi
        0x57,                                     // push rdi
        0x48, 0x83, 0xEC, 0x20,                   // sub rsp,20h
        0xE9                                      // jmp return
    });
    var returnDispOffset = bytes.Count;
    bytes.AddRange(new byte[4]);

    PatchRel32(bytes, caveRva, jneSkip1DispOffset, skipLabelRva);
    PatchRel32(bytes, caveRva, jeSkip2DispOffset, skipLabelRva);
    PatchRel32(bytes, caveRva, jneSkip3DispOffset, skipLabelRva);
    PatchRel32(bytes, caveRva, jeSkip4DispOffset, skipLabelRva);
    PatchRel32(bytes, caveRva, setCurrentDispOffset, setCurrentLanguageRva);
    PatchRel32(bytes, caveRva, returnDispOffset, returnRva);
    return bytes.ToArray();
}

static byte[] BuildReckoningByteSetterForcePlCave(int caveRva, int returnRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>
    {
        0x49, 0x8B, 0x06,                         // mov rax,[r14]
        0x49, 0x8B, 0xCE,                         // mov rcx,r14
        0x48, 0x8B, 0x90, 0xF0, 0x02, 0x00, 0x00, // mov rdx,[rax+2F0h]
        0xFF, 0x90, 0xE8, 0x02, 0x00, 0x00,       // call [rax+2E8h]
        0x49, 0x8B, 0x06,                         // mov rax,[r14]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x48, 0x3B, 0xC1,                         // cmp rax,rcx
        0x75, 0x22,                               // jne continue
        0x41, 0x0F, 0xB6, 0x56, 0x44,             // movzx edx,byte ptr [r14+44h]
        0x85, 0xD2,                               // test edx,edx
        0x74, 0x13,                               // je continue
        0x83, 0xFA, 0x01,                         // cmp edx,1
        0x74, 0x0E,                               // je continue
        0x49, 0x8B, 0x4E, 0x68,                   // mov rcx,[r14+68h]
        0x48, 0x85, 0xC9,                         // test rcx,rcx
        0x74, 0x0D,                               // je continue
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var nextAfterCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(setCurrentLanguageRva - nextAfterCallRva));
    bytes.Add(0xE9);                              // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningIntSetterInputForcePlCave(int caveRva, int returnRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>
    {
        0x48, 0x8B, 0x03,                         // mov rax,[rbx]
        0x48, 0x8B, 0xCB,                         // mov rcx,rbx
        0x48, 0x8B, 0x90, 0xF0, 0x02, 0x00, 0x00, // mov rdx,[rax+2F0h]
        0xFF, 0x90, 0xE8, 0x02, 0x00, 0x00,       // call [rax+2E8h]
        0x48, 0x8B, 0x03,                         // mov rax,[rbx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x48, 0x3B, 0xC1,                         // cmp rax,rcx
        0x75, 0x22,                               // jne continue
        0x41, 0x83, 0xFF, 0x02,                   // cmp r15d,2
        0x75, 0x1C,                               // jne continue
        0x48, 0x8B, 0x4B, 0x68,                   // mov rcx,[rbx+68h]
        0x48, 0x85, 0xC9,                         // test rcx,rcx
        0x74, 0x13,                               // je continue
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var nextAfterCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(setCurrentLanguageRva - nextAfterCallRva));
    bytes.Add(0xE9);                              // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningSwitcherThirdOptionForcePlCave(int caveRva, int returnRva, int getInstanceRva, int setCurrentLanguageRva)
{
    var bytes = new List<byte>
    {
        0x48, 0x8B, 0x83, 0x30, 0x01, 0x00, 0x00, // mov rax,[rbx+130h]
        0x48, 0x85, 0xC0,                         // test rax,rax
        0x74, 0x11,                               // je skipEvent
        0x4C, 0x8B, 0x40, 0x28,                   // mov r8,[rax+28h]
        0x8B, 0x93, 0x08, 0x01, 0x00, 0x00,       // mov edx,[rbx+108h]
        0x48, 0x8B, 0x48, 0x40,                   // mov rcx,[rax+40h]
        0xFF, 0x50, 0x18,                         // call [rax+18h]
        0x48, 0x8B, 0x83, 0x10, 0x01, 0x00, 0x00, // skipEvent: mov rax,[rbx+110h]
        0x48, 0x85, 0xC0,                         // test rax,rax
        0x74, 0x1D,                               // je done
        0x83, 0x78, 0x18, 0x03,                   // cmp dword ptr [rax+18h],3
        0x75, 0x17,                               // jne done
        0x83, 0xBB, 0x08, 0x01, 0x00, 0x00, 0x02, // cmp dword ptr [rbx+108h],2
        0x75, 0x0C,                               // jne done
        0xE8                                      // call get_Instance
    };
    var nextAfterGetInstanceCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(getInstanceRva - nextAfterGetInstanceCallRva));
    bytes.AddRange(new byte[]
    {
        0x48, 0x85, 0xC0,                         // test rax,rax
        0x74, 0x07,                               // je done
        0x48, 0x8B, 0xC8,                         // mov rcx,rax
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var nextAfterSetLanguageCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(setCurrentLanguageRva - nextAfterSetLanguageCallRva));
    bytes.Add(0xE9);                              // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningSwitcherLanguageTargetForcePlCave(int caveRva, int returnRva, int getInstanceRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>();
    static int AddRel32Jump(List<byte> target, byte firstOpcode, byte secondOpcode)
    {
        target.Add(firstOpcode);
        target.Add(secondOpcode);
        var dispOffset = target.Count;
        target.AddRange(new byte[sizeof(int)]);
        return dispOffset;
    }

    bytes.AddRange(new byte[] { 0x48, 0x8B, 0x83, 0x30, 0x01, 0x00, 0x00 }); // mov rax,[rbx+130h]
    bytes.AddRange(new byte[] { 0x48, 0x85, 0xC0 });                         // test rax,rax
    var jeNoDelegateOffset = AddRel32Jump(bytes, 0x0F, 0x84);               // je done
    bytes.AddRange(new byte[] { 0x4C, 0x8B, 0x50, 0x40 });                   // mov r10,[rax+40h]
    bytes.AddRange(new byte[] { 0x4C, 0x8B, 0x40, 0x28 });                   // mov r8,[rax+28h]
    bytes.AddRange(new byte[] { 0x8B, 0x93, 0x08, 0x01, 0x00, 0x00 });       // mov edx,[rbx+108h]
    bytes.AddRange(new byte[] { 0x49, 0x8B, 0xCA });                         // mov rcx,r10
    bytes.AddRange(new byte[] { 0xFF, 0x50, 0x18 });                         // call [rax+18h]
    bytes.AddRange(new byte[] { 0x4D, 0x85, 0xD2 });                         // test r10,r10
    var jeNoTargetOffset = AddRel32Jump(bytes, 0x0F, 0x84);                 // je done
    bytes.AddRange(new byte[] { 0x83, 0xBB, 0x08, 0x01, 0x00, 0x00, 0x02 }); // cmp dword ptr [rbx+108h],2
    var jneNotPolishIndexOffset = AddRel32Jump(bytes, 0x0F, 0x85);         // jne done
    bytes.AddRange(new byte[] { 0x49, 0x8B, 0x4A, 0x38 });                   // mov rcx,[r10+38h]
    bytes.AddRange(new byte[] { 0x48, 0x85, 0xC9 });                         // test rcx,rcx
    var jeNoSettingOffset = AddRel32Jump(bytes, 0x0F, 0x84);                // je done
    bytes.AddRange(new byte[] { 0x48, 0x8B, 0x01 });                         // mov rax,[rcx]
    bytes.AddRange(new byte[] { 0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00 }); // mov rax,[rax+2E8h]
    bytes.AddRange(new byte[] { 0x49, 0xBB });                               // mov r11,imm64
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[] { 0x4C, 0x3B, 0xD8 });                         // cmp r11,rax
    var jneWrongSettingOffset = AddRel32Jump(bytes, 0x0F, 0x85);           // jne done
    bytes.Add(0xE8);                                                         // call get_Instance
    var nextAfterGetInstanceCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(getInstanceRva - nextAfterGetInstanceCallRva));
    bytes.AddRange(new byte[] { 0x48, 0x85, 0xC0 });                         // test rax,rax
    var jeNoInstanceOffset = AddRel32Jump(bytes, 0x0F, 0x84);              // je done
    bytes.AddRange(new byte[] { 0x83, 0x78, 0x50, 0x07 });                   // cmp dword ptr [rax+50h],7
    var jeAlreadyPolishOffset = AddRel32Jump(bytes, 0x0F, 0x84);           // je done
    bytes.AddRange(new byte[] { 0x48, 0x8B, 0xC8 });                         // mov rcx,rax
    bytes.AddRange(new byte[] { 0x45, 0x33, 0xC0 });                         // xor r8d,r8d
    bytes.AddRange(new byte[] { 0xBA, 0x07, 0x00, 0x00, 0x00 });             // mov edx,7
    bytes.Add(0xE8);                                                         // call SetCurrentLanguage
    var nextAfterSetCurrentLanguageCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(setCurrentLanguageRva - nextAfterSetCurrentLanguageCallRva));
    var doneLabelRva = caveRva + bytes.Count;
    PatchRel32(bytes, caveRva, jeNoDelegateOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeNoTargetOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jneNotPolishIndexOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeNoSettingOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jneWrongSettingOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeNoInstanceOffset, doneLabelRva);
    PatchRel32(bytes, caveRva, jeAlreadyPolishOffset, doneLabelRva);
    bytes.Add(0xE9);                              // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningSwitcherPostEventLanguageTargetCave(int caveRva, int getInstanceRva, int setCurrentLanguageRva, ulong languageSettingApplyVa, byte[] originalEpilogue)
{
    var bytes = new List<byte>();

    void Emit(params byte[] chunk) => bytes.AddRange(chunk);
    int EmitRel32Branch(byte op0, byte op1)
    {
        Emit(op0, op1, 0, 0, 0, 0);
        return bytes.Count - sizeof(int);
    }

    Emit(0x83, 0xBB, 0x08, 0x01, 0x00, 0x00, 0x02); // cmp dword ptr [rbx+108h],2
    var jneDoneIndex = EmitRel32Branch(0x0F, 0x85);
    Emit(0x48, 0x8B, 0x83, 0x30, 0x01, 0x00, 0x00); // mov rax,[rbx+130h]
    Emit(0x48, 0x85, 0xC0);                         // test rax,rax
    var jeDoneDelegate = EmitRel32Branch(0x0F, 0x84);
    Emit(0x48, 0x8B, 0x40, 0x40);                   // mov rax,[rax+40h]
    Emit(0x48, 0x85, 0xC0);                         // test rax,rax
    var jeDoneTarget = EmitRel32Branch(0x0F, 0x84);
    Emit(0x48, 0x8B, 0x48, 0x38);                   // mov rcx,[rax+38h]
    Emit(0x48, 0x85, 0xC9);                         // test rcx,rcx
    var jeDoneSetting = EmitRel32Branch(0x0F, 0x84);
    Emit(0x48, 0x8B, 0x01);                         // mov rax,[rcx]
    Emit(0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00); // mov rax,[rax+2E8h]
    Emit(0x49, 0xBB);                               // mov r11,imm64
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    Emit(0x4C, 0x3B, 0xD8);                         // cmp r11,rax
    var jneDoneWrongSetting = EmitRel32Branch(0x0F, 0x85);
    Emit(0xE8, 0, 0, 0, 0);                         // call get_Instance
    var getInstanceCallDispOffset = bytes.Count - sizeof(int);
    Emit(0x48, 0x85, 0xC0);                         // test rax,rax
    var jeDoneInstance = EmitRel32Branch(0x0F, 0x84);
    Emit(0x83, 0x78, 0x50, 0x07);                   // cmp dword ptr [rax+50h],7
    var jeDoneAlreadyPl = EmitRel32Branch(0x0F, 0x84);
    Emit(0x48, 0x8B, 0xC8);                         // mov rcx,rax
    Emit(0x45, 0x33, 0xC0);                         // xor r8d,r8d
    Emit(0xBA, 0x07, 0x00, 0x00, 0x00);             // mov edx,7
    Emit(0xE8, 0, 0, 0, 0);                         // call SetCurrentLanguage
    var setCurrentLanguageDispOffset = bytes.Count - sizeof(int);

    var doneLabelRva = caveRva + bytes.Count;
    bytes.AddRange(originalEpilogue);

    PatchRel32(bytes, caveRva, jneDoneIndex, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDoneDelegate, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDoneTarget, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDoneSetting, doneLabelRva);
    PatchRel32(bytes, caveRva, jneDoneWrongSetting, doneLabelRva);
    PatchRel32(bytes, caveRva, getInstanceCallDispOffset, getInstanceRva);
    PatchRel32(bytes, caveRva, jeDoneInstance, doneLabelRva);
    PatchRel32(bytes, caveRva, jeDoneAlreadyPl, doneLabelRva);
    PatchRel32(bytes, caveRva, setCurrentLanguageDispOffset, setCurrentLanguageRva);
    return bytes.ToArray();
}

static void PatchRel32(List<byte> bytes, int baseRva, int dispOffset, int targetRva)
{
    var nextRva = baseRva + dispOffset + sizeof(int);
    var rel32 = targetRva - nextRva;
    var encoded = BitConverter.GetBytes(rel32);
    for (var index = 0; index < encoded.Length; index++)
        bytes[dispOffset + index] = encoded[index];
}

static byte[] BuildReckoningIntSetterForcePlCave(int caveRva, int returnRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>
    {
        0x48, 0x8B, 0x03,                         // mov rax,[rbx]
        0x48, 0x8B, 0xCB,                         // mov rcx,rbx
        0x48, 0x8B, 0x90, 0xF0, 0x02, 0x00, 0x00, // mov rdx,[rax+2F0h]
        0xFF, 0x90, 0xE8, 0x02, 0x00, 0x00,       // call [rax+2E8h]
        0x48, 0x8B, 0x03,                         // mov rax,[rbx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x48, 0xB9                                // mov rcx,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x48, 0x3B, 0xC1,                         // cmp rax,rcx
        0x75, 0x18,                               // jne continue
        0x8B, 0x53, 0x44,                         // mov edx,[rbx+44h]
        0x83, 0xFA, 0x02,                         // cmp edx,2
        0x75, 0x11,                               // jne continue
        0x48, 0x8B, 0x4B, 0x68,                   // mov rcx,[rbx+68h]
        0x48, 0x85, 0xC9,                         // test rcx,rcx
        0x74, 0x08,                               // je continue
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var nextAfterCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(setCurrentLanguageRva - nextAfterCallRva));
    bytes.Add(0xE9);                              // jmp return
    var nextAfterJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(returnRva - nextAfterJumpRva));
    return bytes.ToArray();
}

static byte[] BuildReckoningUiIntOnChangeForcePlCave(int caveRva, int intSetterRva, int setCurrentLanguageRva, ulong languageSettingApplyVa)
{
    var bytes = new List<byte>
    {
        0x48, 0x83, 0xEC, 0x28,                   // sub rsp,28h
        0x48, 0x8B, 0x49, 0x38,                   // mov rcx,[rcx+38h]
        0x48, 0x85, 0xC9,                         // test rcx,rcx
        0x74, 0x49,                               // je tailcall original setter
        0x48, 0x89, 0x4C, 0x24, 0x20,             // mov [rsp+20h],rcx
        0x83, 0xFA, 0x02,                         // cmp edx,2
        0x75, 0x2B,                               // jne normal
        0x48, 0x8B, 0x01,                         // mov rax,[rcx]
        0x48, 0x8B, 0x80, 0xE8, 0x02, 0x00, 0x00, // mov rax,[rax+2E8h]
        0x49, 0xB9                                // mov r9,imm64
    };
    bytes.AddRange(BitConverter.GetBytes(languageSettingApplyVa));
    bytes.AddRange(new byte[]
    {
        0x4C, 0x3B, 0xC8,                         // cmp r9,rax
        0x75, 0x17,                               // jne normal
        0x49, 0x8B, 0x40, 0x20,                   // mov rax,[r8+20h]
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rax+C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+E8h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var nextAfterSetterCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(intSetterRva - nextAfterSetterCallRva));
    bytes.AddRange(new byte[]
    {
        0x48, 0x8B, 0x4C, 0x24, 0x20,             // mov rcx,[rsp+20h]
        0x48, 0x8B, 0x49, 0x68,                   // mov rcx,[rcx+68h]
        0x48, 0x85, 0xC9,                         // test rcx,rcx
        0x74, 0x16,                               // je ret
        0x45, 0x33, 0xC0,                         // xor r8d,r8d
        0xBA, 0x07, 0x00, 0x00, 0x00,             // mov edx,7
        0xE8                                      // call SetCurrentLanguage
    });
    var nextAfterSetLanguageCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(setCurrentLanguageRva - nextAfterSetLanguageCallRva));
    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xC4, 0x28,                   // add rsp,28h
        0xC3,                                     // ret
        0x49, 0x8B, 0x40, 0x20,                   // normal: mov rax,[r8+20h]
        0x4C, 0x8B, 0x80, 0xC0, 0x00, 0x00, 0x00, // mov r8,[rax+C0h]
        0x4D, 0x8B, 0x80, 0xE8, 0x00, 0x00, 0x00, // mov r8,[r8+E8h]
        0xE8                                      // call Setting<int>.set_Value
    });
    var nextAfterNormalCallRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(intSetterRva - nextAfterNormalCallRva));
    bytes.AddRange(new byte[]
    {
        0x48, 0x83, 0xC4, 0x28,                   // add rsp,28h
        0xC3,                                     // ret
        0x48, 0x83, 0xC4, 0x28,                   // tailcall: add rsp,28h
        0xE9                                      // jmp Setting<int>.set_Value
    });
    var nextAfterTailJumpRva = caveRva + bytes.Count + sizeof(int);
    bytes.AddRange(BitConverter.GetBytes(intSetterRva - nextAfterTailJumpRva));
    return bytes.ToArray();
}

static byte[] BuildRelativeJumpPatch(int sourceRva, int targetRva, int patchLength)
{
    if (patchLength < 5)
        throw new ArgumentOutOfRangeException(nameof(patchLength));

    var bytes = Enumerable.Repeat((byte)0x90, patchLength).ToArray();
    bytes[0] = 0xE9;
    var rel32 = targetRva - (sourceRva + 5);
    Array.Copy(BitConverter.GetBytes(rel32), 0, bytes, 1, sizeof(int));
    return bytes;
}

static void ValidateReckoningFileOffsetRva(string label, long fileOffset, int rva)
{
    var expectedRva = fileOffset switch
    {
        >= 0x400 and < 0x468000 => checked((int)(fileOffset - 0x400 + 0x1000)),
        >= 0x468000 and < 0x2A47800 => checked((int)(fileOffset - 0x468000 + 0x469000)),
        _ => rva
    };
    if (expectedRva != rva)
        throw new InvalidOperationException($"{label} RVA mismatch: offset 0x{fileOffset:X} should map to RVA 0x{expectedRva:X}, got 0x{rva:X}.");
}

static byte[] ReadBytesFromOpenStream(FileStream stream, long offset, int count)
{
    stream.Position = offset;
    var bytes = new byte[count];
    _ = stream.Read(bytes, 0, bytes.Length);
    return bytes;
}

static void WriteBytesToOpenStream(FileStream stream, long offset, byte[] bytes)
{
    stream.Position = offset;
    stream.Write(bytes, 0, bytes.Length);
}

static void PatchGameAssemblyBytes(
    string gameAssemblyPath,
    string backupPath,
    string label,
    bool restore,
    params (long Offset, byte[] Original, byte[] Patched)[] patches)
{
    if (!File.Exists(gameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", gameAssemblyPath);

    var expectedCurrent = restore ? patches.Select(patch => patch.Patched).ToArray() : patches.Select(patch => patch.Original).ToArray();
    var expectedTarget = restore ? patches.Select(patch => patch.Original).ToArray() : patches.Select(patch => patch.Patched).ToArray();

    var allAlreadyDone = true;
    for (var index = 0; index < patches.Length; index++)
    {
        var patch = patches[index];
        var current = ReadBytesAtOffset(gameAssemblyPath, patch.Offset, patch.Original.Length);
        if (current.SequenceEqual(expectedTarget[index]))
            continue;

        allAlreadyDone = false;
        if (!current.SequenceEqual(expectedCurrent[index]))
            throw new InvalidOperationException($"Unexpected bytes at {label} offset 0x{patch.Offset:X}: {BytesToHex(current)}");
    }

    if (allAlreadyDone)
    {
        Console.WriteLine($"{label} patch already {(restore ? "restored" : "applied")}.");
        return;
    }

    if (!restore && !File.Exists(backupPath))
        File.Copy(gameAssemblyPath, backupPath);

    using var stream = File.Open(gameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    foreach (var patch in patches)
    {
        if (stream.Length < patch.Offset + patch.Original.Length)
            throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {gameAssemblyPath}");

        stream.Position = patch.Offset;
        var current = new byte[patch.Original.Length];
        _ = stream.Read(current, 0, current.Length);
        var expected = restore ? patch.Patched : patch.Original;
        var target = restore ? patch.Original : patch.Patched;
        if (!current.SequenceEqual(expected) && !current.SequenceEqual(target))
            throw new InvalidOperationException($"Unexpected bytes at {label} offset 0x{patch.Offset:X} before write: {BytesToHex(current)}");

        stream.Position = patch.Offset;
        stream.Write(target, 0, target.Length);
    }

    Console.WriteLine($"{(restore ? "Restored" : "Patched")} {label}: {gameAssemblyPath}");
    if (!restore)
        Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyPolishLanguageSetter(ReckoningPaths paths)
{
    const long patchOffset = 0x5CDE3F;
    var original = new byte[] { 0xE9, 0x4C, 0xD1, 0x1C, 0x01 };
    var patched = new byte[] { 0xE9, 0x2C, 0xD2, 0x1C, 0x01 };
    var backupPath = paths.GameAssemblyPath + ".native-pl-switch.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    var current = ReadBytesAtOffset(paths.GameAssemblyPath, patchOffset, original.Length);
    if (current.SequenceEqual(patched))
    {
        Console.WriteLine("GameAssembly language setter patch already applied.");
        return;
    }

    if (!current.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly language setter patch offset: {BytesToHex(current)}");

    if (!File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < patchOffset + original.Length)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    stream.Position = patchOffset;
    current = new byte[original.Length];
    _ = stream.Read(current, 0, current.Length);
    if (current.SequenceEqual(patched))
    {
        Console.WriteLine("GameAssembly language setter patch already applied.");
        return;
    }

    if (!current.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly language setter patch offset before write: {BytesToHex(current)}");

    stream.Position = patchOffset;
    stream.Write(patched, 0, patched.Length);
    Console.WriteLine($"Patched GameAssembly Polish language setter: {paths.GameAssemblyPath}");
    Console.WriteLine($"Backup: {backupPath}");
}

static void PatchReckoningGameAssemblyPlOnlyLanguageSetter(ReckoningPaths paths, bool restore)
{
    const long patchOffset = 0x5CDE3F;
    const int patchRva = 0x5CEE3F;
    const long caveOffset = 0x467F20;
    const int caveRva = 0x468B20;
    const int originalTargetRva = 0x179BF90;
    const int plTargetRva = 0x179C070;
    const int caveReserveLength = 64;

    ValidateReckoningFileOffsetRva("PL-only language setter patch", patchOffset, patchRva);
    ValidateReckoningFileOffsetRva("PL-only language setter cave", caveOffset, caveRva);

    var original = new byte[] { 0xE9, 0x4C, 0xD1, 0x1C, 0x01 };
    var globalPatched = new byte[] { 0xE9, 0x2C, 0xD2, 0x1C, 0x01 };
    var jumpToCave = BuildRelativeJumpPatch(patchRva, caveRva, original.Length);
    var cave = BuildReckoningPlOnlyLanguageSetterCave(caveRva, originalTargetRva, plTargetRva);
    var caveReserve = new byte[caveReserveLength];
    Array.Copy(cave, caveReserve, cave.Length);
    var backupPath = paths.GameAssemblyPath + ".native-pl-pl-only-switch.bak";

    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    if (!restore && !File.Exists(backupPath))
        File.Copy(paths.GameAssemblyPath, backupPath);

    using var stream = File.Open(paths.GameAssemblyPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    if (stream.Length < caveOffset + caveReserveLength)
        throw new InvalidOperationException($"Unexpected short GameAssembly.dll: {paths.GameAssemblyPath}");

    var currentPatch = ReadBytesFromOpenStream(stream, patchOffset, original.Length);
    var currentCave = ReadBytesFromOpenStream(stream, caveOffset, caveReserveLength);

    if (restore)
    {
        if (currentPatch.SequenceEqual(original) && currentCave.All(value => value == 0))
        {
            Console.WriteLine("GameAssembly PL-only language setter patch already restored.");
            return;
        }

        if (!currentPatch.SequenceEqual(jumpToCave))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly PL-only language setter patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
        if (!currentCave.SequenceEqual(caveReserve))
            throw new InvalidOperationException($"Unexpected bytes at GameAssembly PL-only language setter cave offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

        WriteBytesToOpenStream(stream, patchOffset, original);
        WriteBytesToOpenStream(stream, caveOffset, new byte[caveReserveLength]);
        Console.WriteLine($"Restored GameAssembly PL-only language setter patch: {paths.GameAssemblyPath}");
        return;
    }

    if (currentPatch.SequenceEqual(jumpToCave) && currentCave.SequenceEqual(caveReserve))
    {
        Console.WriteLine("GameAssembly PL-only language setter patch already applied.");
        return;
    }

    if (currentPatch.SequenceEqual(globalPatched))
        throw new InvalidOperationException("Global GameAssembly language setter patch is present; restore it before applying the PL-only language setter patch.");
    if (!currentPatch.SequenceEqual(original))
        throw new InvalidOperationException($"Unexpected bytes at GameAssembly PL-only language setter patch offset 0x{patchOffset:X}: {BytesToHex(currentPatch)}");
    if (!currentCave.All(value => value == 0))
        throw new InvalidOperationException($"Code cave is not empty at GameAssembly offset 0x{caveOffset:X}: {BytesToHex(currentCave)}");

    WriteBytesToOpenStream(stream, caveOffset, caveReserve);
    WriteBytesToOpenStream(stream, patchOffset, jumpToCave);
    Console.WriteLine($"Patched GameAssembly PL-only language setter: {paths.GameAssemblyPath}");
    Console.WriteLine("Language setter routing: en/fr keep the original target; pl uses the alternate I2 target.");
    Console.WriteLine($"Backup: {backupPath}");
}

static byte[] BuildReckoningPlOnlyLanguageSetterCave(int caveRva, int originalTargetRva, int plTargetRva)
{
    var bytes = new List<byte>
    {
        0x48, 0x85, 0xC9,       // test rcx,rcx
        0x0F, 0x84              // je original
    };
    var jeNullDispOffset = bytes.Count;
    bytes.AddRange(new byte[sizeof(int)]);

    bytes.AddRange(new byte[]
    {
        0x83, 0x79, 0x10, 0x02, // cmp dword ptr [rcx+10h],2
        0x0F, 0x85              // jne original
    });
    var jneLengthDispOffset = bytes.Count;
    bytes.AddRange(new byte[sizeof(int)]);

    bytes.AddRange(new byte[]
    {
        0x66, 0x83, 0x79, 0x14, 0x70, // cmp word ptr [rcx+14h],70h
        0x0F, 0x85                    // jne original
    });
    var jneFirstCharDispOffset = bytes.Count;
    bytes.AddRange(new byte[sizeof(int)]);

    bytes.AddRange(new byte[]
    {
        0x66, 0x83, 0x79, 0x16, 0x6C, // cmp word ptr [rcx+16h],6Ch
        0x0F, 0x85                    // jne original
    });
    var jneSecondCharDispOffset = bytes.Count;
    bytes.AddRange(new byte[sizeof(int)]);

    bytes.Add(0xE9); // jmp PL target
    var jmpPlDispOffset = bytes.Count;
    bytes.AddRange(new byte[sizeof(int)]);

    var originalLabelRva = caveRva + bytes.Count;
    bytes.Add(0xE9); // jmp original target
    var jmpOriginalDispOffset = bytes.Count;
    bytes.AddRange(new byte[sizeof(int)]);

    PatchRel32(bytes, caveRva, jeNullDispOffset, originalLabelRva);
    PatchRel32(bytes, caveRva, jneLengthDispOffset, originalLabelRva);
    PatchRel32(bytes, caveRva, jneFirstCharDispOffset, originalLabelRva);
    PatchRel32(bytes, caveRva, jneSecondCharDispOffset, originalLabelRva);
    PatchRel32(bytes, caveRva, jmpPlDispOffset, plTargetRva);
    PatchRel32(bytes, caveRva, jmpOriginalDispOffset, originalTargetRva);
    return bytes.ToArray();
}

static byte[] ReadBytesAtOffset(string path, long offset, int count)
{
    using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    if (stream.Length < offset + count)
        throw new InvalidOperationException($"Unexpected short file: {path}");

    stream.Position = offset;
    var bytes = new byte[count];
    _ = stream.Read(bytes, 0, bytes.Length);
    return bytes;
}

static string BytesToHex(IEnumerable<byte> bytes)
{
    return string.Join(" ", bytes.Select(value => value.ToString("X2")));
}

static void PrintRonyArrayLengthDistribution(IEnumerable<AssetTypeValueField> terms, string arrayFieldName)
{
    var distribution = new SortedDictionary<int, int>();
    foreach (var term in terms)
    {
        var field = TryGetField(term, arrayFieldName);
        var count = field is null ? -1 : field.Get("Array").Children.Count;
        distribution[count] = distribution.TryGetValue(count, out var current) ? current + 1 : 1;
    }

    Console.WriteLine($"{arrayFieldName}LengthDistribution: {string.Join(", ", distribution.Select(pair => $"{pair.Key}:{pair.Value}"))}");
}

static void PrintRonyTermSummary(IEnumerable<AssetTypeValueField> terms, string termKey)
{
    foreach (var term in terms)
    {
        var key = TryGetString(term, "Term");
        if (!string.Equals(key, termKey, StringComparison.OrdinalIgnoreCase))
            continue;

        Console.WriteLine($"Term '{termKey}':");
        var values = GetArrayChildren(term, "Languages");
        for (var index = 0; index < values.Count; index++)
            Console.WriteLine($"  Languages[{index}]='{TryGetInlineString(values[index])}'");
        return;
    }

    Console.WriteLine($"Term '{termKey}': <missing>");
}

static int ImportReckoningNativePlThirdSlot(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: import-reckoning-native-pl-third-slot <reckoning-game-root> [--set-user-language] [--patch-hardcoded-ui] [--asset-only]");
        return 1;
    }

    var gameRoot = TryResolveReckoningGameRoot(args[0]) ?? Path.GetFullPath(args[0]);
    var updateUserSettings = args.Contains("--set-user-language", StringComparer.OrdinalIgnoreCase);
    var patchHardcodedUi = args.Contains("--patch-hardcoded-ui", StringComparer.OrdinalIgnoreCase);
    var assetOnly = args.Contains("--asset-only", StringComparer.OrdinalIgnoreCase);
    var paths = GetReckoningPaths(gameRoot);
    var translationDir = GetReckoningTranslationDir(gameRoot);
    var translations = LoadReckoningTranslations(translationDir);
    if (translations.Count == 0)
        throw new InvalidOperationException($"No Reckoning translations found in: {translationDir}");

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    SetRonyLanguageSlotFields(root, 0, "en", "en", "EN");
    SetRonyLanguageSlotFields(root, 1, "fr", "fr", "FR");
    var languageIndex = EnsureRonyPolishLanguage(root, "pl", "pl");
    SetRonyLanguageFieldsWithShortName(GetArrayChildren(root, "mSource", "mLanguages")[languageIndex], "Polski", "pl", "PL");
    var normalized = NormalizeRonyTermLanguageArrays(root, languageIndex + 1, languageIndex);
    var applied = ApplyRonyPolishTranslations(root, languageIndex, translations);
    for (var index = 0; index <= languageIndex; index++)
        SetRonyTermLanguage(root, "UI/Settings/Language_PL", index, "Polski");

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName);
    PatchReckoningCatalogBundleOptions(paths.CatalogPath, "de0d313fd467608f2da69af5093d8335", new FileInfo(paths.LifetimeBundlePath).Length, 0);
    var hardcodedUi = 0;
    if (patchHardcodedUi)
    {
        hardcodedUi = PatchReckoningUiHardcodedTexts(paths);
        if (hardcodedUi > 0)
            PatchReckoningCatalogBundleOptions(paths.CatalogPath, "6a3f74c2edec7d71d354e294d337918d", new FileInfo(paths.UiBundlePath).Length, 0);
    }
    else
    {
        Console.WriteLine("Skipped Reckoning hardcoded UI bundle patch (safe native language mode).");
    }

    if (assetOnly)
    {
        Console.WriteLine("Skipped all GameAssembly runtime patches (--asset-only).");
    }
    else
    {
        PatchReckoningGameAssemblyPolishLanguageSetter(paths);
        PatchReckoningGameAssemblyForceLanguageRefresh(paths);
        PatchReckoningGameAssemblyI2CodeGate(paths);
        PatchReckoningGameAssemblyI2NameGate(paths);
    }

    if (updateUserSettings)
    {
        PatchReckoningUserSettingsLanguage("fr", "pl");
        PatchReckoningUserSettingsLanguage("en", "pl");
    }
    else
    {
        Console.WriteLine("Skipped Reckoning user Settings update. Select Polish manually in game settings.");
    }
    Console.WriteLine($"Normalized {normalized} I2 term arrays for native Polish slot.");
    Console.WriteLine($"Imported {applied} Polish terms into third I2 language slot: {paths.LifetimeBundlePath}");
    if (assetOnly)
        Console.WriteLine("Left GameAssembly unchanged; only bundle/catalog/user-settings state was updated.");
    else
        Console.WriteLine("Patched I2 language names to code-like en/fr/pl, switched DrawDistance setter to the working I2 path, enabled forced I2 refresh, and bypassed I2 code/name gates for native Polish.");
    if (hardcodedUi > 0)
        Console.WriteLine($"Patched {hardcodedUi} hardcoded Reckoning UI strings in: {paths.UiBundlePath}");
    return 0;
}

static int NormalizeRonyTermLanguageArrays(AssetTypeValueField root, int languageCount, int newLanguageIndex)
{
    var terms = GetArrayChildren(root, "mSource", "mTerms");
    var languageTemplate = FindRonyArrayElementTemplate(terms, "Languages");
    var languageTouchTemplate = FindRonyArrayElementTemplate(terms, "Languages_Touch");
    var flagTemplate = FindRonyArrayElementTemplate(terms, "Flags");
    var normalized = 0;

    foreach (var termData in terms)
    {
        var languageValues = GetArrayChildren(termData, "Languages");
        var fallback = languageValues.Count > 0 ? TryGetInlineString(languageValues[0]) : string.Empty;
        var before = languageValues.Count;
        EnsureArraySize(languageValues, languageCount, fallback, languageTemplate);
        if (newLanguageIndex >= 0 && newLanguageIndex < languageValues.Count && string.IsNullOrWhiteSpace(TryGetInlineString(languageValues[newLanguageIndex])))
            languageValues[newLanguageIndex].AsString = fallback;
        normalized += Math.Max(0, languageValues.Count - before);

        var languageTouch = TryGetField(termData, "Languages_Touch");
        if (languageTouch is not null)
        {
            var languageTouchValues = languageTouch.Get("Array").Children;
            if (languageTouchValues.Count > 0)
            {
                before = languageTouchValues.Count;
                EnsureArraySize(languageTouchValues, languageCount, fallback, languageTouchTemplate);
                normalized += Math.Max(0, languageTouchValues.Count - before);
            }
        }

        var flags = TryGetField(termData, "Flags");
        if (flags is not null)
        {
            var flagValues = flags.Get("Array").Children;
            if (flagValues.Count > 0)
            {
                before = flagValues.Count;
                EnsureArraySize(flagValues, languageCount, 0, flagTemplate);
                normalized += Math.Max(0, flagValues.Count - before);
            }
        }
    }

    return normalized;
}

static int FindRonyLanguageIndex(AssetTypeValueField root, string languageName, string languageCode)
{
    var languages = GetArrayChildren(root, "mSource", "mLanguages");
    for (var index = 0; index < languages.Count; index++)
    {
        var name = TryGetString(languages[index], "Name");
        var code = TryGetString(languages[index], "Code");
        if (string.Equals(name, languageName, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(code, languageCode, StringComparison.OrdinalIgnoreCase))
        {
            return index;
        }
    }

    return -1;
}

static int FindRonyLanguageIndexByCode(AssetTypeValueField root, string languageCode)
{
    var languages = GetArrayChildren(root, "mSource", "mLanguages");
    for (var index = 0; index < languages.Count; index++)
    {
        var code = TryGetString(languages[index], "Code");
        if (string.Equals(code, languageCode, StringComparison.OrdinalIgnoreCase))
            return index;
    }

    return -1;
}

static int EnsureRonyPolishLanguage(AssetTypeValueField root, string languageName, string languageCode)
{
    var languages = GetArrayChildren(root, "mSource", "mLanguages");
    for (var index = 0; index < languages.Count; index++)
    {
        var name = TryGetString(languages[index], "Name");
        var code = TryGetString(languages[index], "Code");
        if (string.Equals(name, languageName, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(code, languageCode, StringComparison.OrdinalIgnoreCase))
        {
            SetRonyLanguageFields(languages[index], languageName, languageCode);
            return index;
        }
    }

    if (languages.Count == 0)
        throw new InvalidOperationException("I2Languages has no base language definitions to clone.");

    var clone = CloneFieldTree(languages[0]);
    SetRonyLanguageFields(clone, languageName, languageCode);
    languages.Add(clone);
    return languages.Count - 1;
}

static int EnsureRonyPolishLanguageStrict(AssetTypeValueField root)
{
    var languages = GetArrayChildren(root, "mSource", "mLanguages");
    for (var index = 0; index < languages.Count; index++)
    {
        var name = TryGetString(languages[index], "Name");
        var code = TryGetString(languages[index], "Code");
        if (string.Equals(code, "pl", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(name, "Polski", StringComparison.OrdinalIgnoreCase))
        {
            SetRonyLanguageFieldsWithShortName(languages[index], "Polski", "pl", "PL");
            return index;
        }
    }

    if (languages.Count < 2)
        throw new InvalidOperationException("I2Languages has no original language definition to clone.");

    var clone = CloneFieldTree(languages[0]);
    SetRonyLanguageFieldsWithShortName(clone, "Polski", "pl", "PL");
    languages.Add(clone);
    return languages.Count - 1;
}

static void ValidateRonyLanguageSlot(AssetTypeValueField root, int languageIndex, string expectedName, string expectedCode)
{
    var languages = GetArrayChildren(root, "mSource", "mLanguages");
    if (languageIndex < 0 || languageIndex >= languages.Count)
        throw new InvalidOperationException($"I2Languages slot {languageIndex} is missing.");

    var language = languages[languageIndex];
    var name = TryGetString(language, "Name") ?? string.Empty;
    var code = TryGetString(language, "Code") ?? string.Empty;
    if (!string.Equals(name, expectedName, StringComparison.Ordinal) ||
        !string.Equals(code, expectedCode, StringComparison.Ordinal))
    {
        throw new InvalidOperationException(
            $"Strict import expected language slot {languageIndex} to be '{expectedName}/{expectedCode}', got '{name}/{code}'. Restore original game files first.");
    }
}

static void ValidateReckoningStrictBaseline(ReckoningPaths paths)
{
    if (!File.Exists(paths.LifetimeBundlePath))
        throw new FileNotFoundException("Reckoning lifetime bundle not found.", paths.LifetimeBundlePath);
    if (!File.Exists(paths.CatalogPath))
        throw new FileNotFoundException("Reckoning Addressables catalog not found.", paths.CatalogPath);
    if (!File.Exists(paths.GameAssemblyPath))
        throw new FileNotFoundException("GameAssembly.dll not found.", paths.GameAssemblyPath);

    AssertReckoningPatchBytes(paths.GameAssemblyPath, "language setter", 0x5CDE3F, new byte[] { 0xE9, 0x4C, 0xD1, 0x1C, 0x01 });
    AssertReckoningPatchBytes(paths.GameAssemblyPath, "force refresh", 0x5CD083, new byte[] { 0x74, 0x08 });
    AssertReckoningPatchBytes(paths.GameAssemblyPath, "I2 code gate", 0x179AFF0, new byte[] { 0x74, 0x6C });
    AssertReckoningPatchBytes(paths.GameAssemblyPath, "I2 code force flag", 0x179B03F, new byte[] { 0x45, 0x33, 0xC9 });
    AssertReckoningPatchBytes(paths.GameAssemblyPath, "I2 name supported call", 0x179B0B9, new byte[] { 0xE8, 0xE2, 0xC5, 0xFF, 0xFF, 0x33, 0xD2, 0x48, 0x8B, 0xC8, 0x48, 0x8B, 0xD8 });
    AssertReckoningPatchBytes(paths.GameAssemblyPath, "I2 name list gate", 0x179B105, new byte[] { 0x74, 0x39 });
    AssertReckoningPatchBytes(paths.GameAssemblyPath, "Apply force PL", 0x69DAEA, new byte[] { 0x8B, 0x50, 0x20, 0x45, 0x33, 0xC0 });
}

static void AssertReckoningPatchBytes(string path, string label, long offset, byte[] expected)
{
    var current = ReadBytesAtOffset(path, offset, expected.Length);
    if (!current.SequenceEqual(expected))
        throw new InvalidOperationException($"Strict import found non-original bytes for {label} at 0x{offset:X}: {BytesToHex(current)}");
}

static void SetRonyLanguageFields(AssetTypeValueField language, string languageName, string languageCode)
{
    SetRonyLanguageFieldsWithShortName(language, languageName, languageCode, "PL");
}

static void SetRonyLanguageFieldsWithShortName(AssetTypeValueField language, string languageName, string languageCode, string shortName)
{
    TrySetChildString(language, "Name", languageName);
    TrySetChildString(language, "Code", languageCode);
    TrySetChildString(language, "GoogleCode", languageCode);
    TrySetChildString(language, "ShortName", shortName);
}

static void SetRonyLanguageSlotFields(AssetTypeValueField root, int languageIndex, string languageName, string languageCode, string shortName)
{
    var languages = GetArrayChildren(root, "mSource", "mLanguages");
    if (languageIndex < 0 || languageIndex >= languages.Count)
        throw new InvalidOperationException($"I2Languages slot index is out of range: {languageIndex}.");

    SetRonyLanguageFieldsWithShortName(languages[languageIndex], languageName, languageCode, shortName);
}

static bool TrySetChildString(AssetTypeValueField field, string childName, string value)
{
    var child = TryGetField(field, childName);
    if (child is null || child.TypeName != "string")
        return false;

    child.AsString = value;
    return true;
}

static int ApplyRonyPolishTranslations(AssetTypeValueField root, int languageIndex, IReadOnlyDictionary<string, string> translations)
{
    var terms = GetArrayChildren(root, "mSource", "mTerms");
    var languageTemplate = FindRonyArrayElementTemplate(terms, "Languages");
    var languageTouchTemplate = FindRonyArrayElementTemplate(terms, "Languages_Touch");
    var flagTemplate = FindRonyArrayElementTemplate(terms, "Flags");
    var applied = 0;
    foreach (var termData in terms)
    {
        var term = TryGetString(termData, "Term");
        if (string.IsNullOrWhiteSpace(term) || !translations.TryGetValue(term, out var polish) || string.IsNullOrWhiteSpace(polish))
            continue;

        var languageValues = GetArrayChildren(termData, "Languages");
        EnsureArraySize(languageValues, languageIndex + 1, string.Empty, languageTemplate);
        languageValues[languageIndex].AsString = polish;

        var languageTouch = TryGetField(termData, "Languages_Touch");
        if (languageTouch is not null)
        {
            var languageTouchValues = languageTouch.Get("Array").Children;
            if (languageTouchValues.Count > 0 || languageTouchTemplate is not null)
            {
                EnsureArraySize(languageTouchValues, languageIndex + 1, string.Empty, languageTouchTemplate);
                languageTouchValues[languageIndex].AsString = polish;
            }
        }

        applied++;

        var flags = TryGetField(termData, "Flags");
        if (flags is not null)
        {
            var flagValues = flags.Get("Array").Children;
            if (flagValues.Count > 0 || flagTemplate is not null)
                EnsureArraySize(flagValues, languageIndex + 1, 0, flagTemplate);
        }
    }

    return applied;
}

static bool SetRonyTermLanguage(AssetTypeValueField root, string termKey, int languageIndex, string value)
{
    var terms = GetArrayChildren(root, "mSource", "mTerms");
    var languageTemplate = FindRonyArrayElementTemplate(terms, "Languages");
    foreach (var termData in terms)
    {
        var term = TryGetString(termData, "Term");
        if (!string.Equals(term, termKey, StringComparison.OrdinalIgnoreCase))
            continue;

        var languageValues = GetArrayChildren(termData, "Languages");
        EnsureArraySize(languageValues, languageIndex + 1, string.Empty, languageTemplate);
        languageValues[languageIndex].AsString = value;
        return true;
    }

    return false;
}

static string GetRonyTermLanguage(AssetTypeValueField root, string termKey, int languageIndex)
{
    var terms = GetArrayChildren(root, "mSource", "mTerms");
    foreach (var termData in terms)
    {
        var term = TryGetString(termData, "Term");
        if (!string.Equals(term, termKey, StringComparison.OrdinalIgnoreCase))
            continue;

        var languageValues = GetArrayChildren(termData, "Languages");
        if (languageIndex < 0 || languageIndex >= languageValues.Count)
            return string.Empty;

        return languageValues[languageIndex].AsString;
    }

    throw new InvalidOperationException($"Could not find RONY term: {termKey}");
}

static int PatchReckoningDisplayTextFallbacks(ReckoningPaths paths)
{
    var replacements = BuildReckoningDisplayTextFallbackReplacements();

    var allowedFields = new HashSet<string>(StringComparer.Ordinal)
    {
        "m_text",
        "_displayName",
    };

    var patched = PatchReckoningBundleDisplayTextFallbacks(paths.ManagedDir, paths.UiBundlePath, paths.UiAssetsName, replacements, allowedFields);

    const string mainMenuBundleName = "mainmenusystems_assets_all_30415e5f443753d824389e2ebc3dac5e.bundle";
    const string mainMenuAssetsName = "CAB-a0831570b0fa2f744a6a33d822bf6e72";
    patched += PatchReckoningBundleDisplayTextFallbacks(
        paths.ManagedDir,
        Path.Combine(paths.BundlesDir, mainMenuBundleName),
        mainMenuAssetsName,
        replacements,
        allowedFields);

    patched += PatchReckoningGameplayDisplayTextFallbacksCore(paths, replacements, allowedFields);

    return patched;
}

static int PatchReckoningGameplayDisplayTextFallbacks(ReckoningPaths paths)
{
    var replacements = BuildReckoningDisplayTextFallbackReplacements();

    var allowedFields = new HashSet<string>(StringComparer.Ordinal)
    {
        "m_text",
        "_displayName",
    };

    return PatchReckoningGameplayDisplayTextFallbacksCore(paths, replacements, allowedFields);
}

static Dictionary<string, string> BuildReckoningDisplayTextFallbackReplacements()
{
    return new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Settings"] = "Ustawienia",
        ["New Game"] = "Nowa gra",
        ["Load Game"] = "Wczytaj grę",
        ["Select Chapter"] = "Wybierz rozdział",
        ["Credits"] = "Twórcy",
        ["Exit"] = "Wyjdź",
        ["Back"] = "Wstecz",
        ["Retour"] = "Wstecz",
        ["Pause/Retour"] = "Pauza/Wstecz",
        ["Language"] = "Język",
        ["Font Size"] = "Rozmiar czcionki",
        ["Auto-advance Speed"] = "Prędkość auto-przewijania",
        ["Polish"] = "Polski",
        ["Choose Character"] = "Wybierz postać",
        ["Choisir un personnage"] = "Wybierz postać",
        ["Difficulty"] = "Poziom trudności",
        ["Available Points"] = "Dostępne punkty",
        ["Start Game"] = "Rozpocznij grę",
        ["Disciplines"] = "Dyscypliny",
        ["Animalism"] = "Animalizm",
        ["Hunger"] = "Głód",
        ["Hunter Threat"] = "Zagrożenie łowców",
        ["On"] = "Wł.",
        ["Off"] = "Wył.",
        ["Paramètres"] = "Ustawienia",
        ["Video"] = "Obraz",
        ["elko"] = "Walcz ze swoją wewnętrzną Bestią, zarządzając ryzykiem związanym z Dyscyplinami.",
        ["Passer"] = "Pomiń",
        ["Passer automatiquement"] = "Pomiń automatycznie",
        ["Press any button to continue..."] = "Naciśnij dowolny przycisk, aby kontynuować...",
        ["Night 1"] = "Noc 1",
        ["<b>Night 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)"] = "<b>Noc 1 - No Country For Odd Kin</b>\n(NYC Streets: Queens - 14.02.2024, 15:11)",
        ["UI/MainMenu/Rony/PadraicDescription"] = "Nigdy nie byłem tak blisko zrozumienia natury moich wewnętrznych głosów. Odpowiedź jest niemal w zasięgu ręki. A jednak nie potrafię przestać pytać: kiedy stawka jest najwyższa, czy naprawdę zdołam ponieść tę cenę?",
        ["My sire's gone AWOL and I've got no clue why. It sucks, but hey, I'm a Raven - when things get dicey, I go with my gut. And right now it's telling me to just keep searching. It hasn't let me down so far, and it won't start now. Right?"] = "Mój stwórca zapadł się pod ziemię, a ja nie mam pojęcia dlaczego. Beznadzieja, ale cóż, jestem Ravnoską. Kiedy robi się gorąco, ufam instynktowi. A ten każe mi szukać dalej. Do tej pory mnie nie zawiódł, więc czemu miałby zacząć teraz? Prawda?",
        ["My sire's gone AWOL and I've got no clue why. It sucks, but hey, I'm a Raven - when things get dicey, I go with my gut. And right now it's telling me to just keep searching. It hasn’t let me down so far, and it won't start now. Right?"] = "Mój stwórca zapadł się pod ziemię, a ja nie mam pojęcia dlaczego. Beznadzieja, ale cóż, jestem Ravnoską. Kiedy robi się gorąco, ufam instynktowi. A ten każe mi szukać dalej. Do tej pory mnie nie zawiódł, więc czemu miałby zacząć teraz? Prawda?",
        ["Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s,"] = "Animalizm pozwala Spokrewnionym komunikować się ze zwierzętami, kontrolować je i skuteczniej się na nich pożywiać.",
        ["Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua."] = "Animalizm pozwala Spokrewnionym komunikować się ze zwierzętami, kontrolować je i skuteczniej się na nich pożywiać.",
    };
}

static int PatchReckoningGameplayDisplayTextFallbacksCore(
    ReckoningPaths paths,
    IReadOnlyDictionary<string, string> replacements,
    IReadOnlySet<string> allowedFields)
{
    const string gameplayBundleName = "gameplaysystems_assets_all_3bf324f56d9d5a7785b9a3810cd42ca5.bundle";
    const string gameplayAssetsName = "CAB-90b51f4286e82361e53e1779af4c8158";
    return PatchReckoningBundleDisplayTextFallbacks(
        paths.ManagedDir,
        Path.Combine(paths.BundlesDir, gameplayBundleName),
        gameplayAssetsName,
        replacements,
        allowedFields);
}

static int PatchReckoningBundleDisplayTextFallbacks(
    string managedDir,
    string bundlePath,
    string assetsName,
    IReadOnlyDictionary<string, string> replacements,
    IReadOnlySet<string> allowedFields)
{
    var manager = CreateManager(managedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
    var file = inst.file;
    var replacers = new List<AssetsReplacer>();
    var applied = 0;

    foreach (var info in file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
    {
        AssetTypeValueField? root;
        try
        {
            root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
        }
        catch
        {
            continue;
        }

        if (root is null)
            continue;

        if (!ReplaceMatchingDisplayTextFieldsRecursive(root, replacements, allowedFields, ref applied))
            continue;

        replacers.Add(new AssetsReplacerFromMemory(file, info, root));
    }

    if (replacers.Count == 0)
    {
        manager.UnloadAll(true);
        return 0;
    }

    var backupPath = bundlePath + ".display-text-fallbacks.bak";
    if (!File.Exists(backupPath))
        File.Copy(bundlePath, backupPath);

    var tempPath = bundlePath + ".tmp";
    var bundleIndex = bundle.file.GetFileIndex(assetsName);
    var bundleReplacers = new List<BundleReplacer>
    {
        new BundleReplacerFromAssets(assetsName, assetsName, file, replacers, bundleIndex, manager.ClassDatabase)
    };

    WriteBundleWithOriginalCompression(bundle.file, bundleReplacers, manager.ClassDatabase, tempPath);

    manager.UnloadAll(true);
    File.Copy(tempPath, bundlePath, true);
    File.Delete(tempPath);
    return applied;
}

static int PatchReckoningBundlePathIdTextFields(
    string managedDir,
    string bundlePath,
    string assetsName,
    IReadOnlyDictionary<long, string> replacements,
    string backupSuffix = ".targeted-texts.bak")
{
    var manager = CreateManager(managedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
    var file = inst.file;
    var replacers = new List<AssetsReplacer>();
    var applied = 0;

    foreach (var pair in replacements)
    {
        var info = file.AssetInfos.FirstOrDefault(assetInfo => assetInfo.PathId == pair.Key);
        if (info is null)
            continue;

        AssetTypeValueField? root;
        try
        {
            root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
        }
        catch
        {
            continue;
        }

        if (root is null)
            continue;

        var textField = TryGetField(root, "m_text");
        if (textField is null || textField.TypeName != "string")
            continue;

        if (string.Equals(textField.AsString, pair.Value, StringComparison.Ordinal))
            continue;

        textField.AsString = pair.Value;
        applied++;
        replacers.Add(new AssetsReplacerFromMemory(file, info, root));
    }

    if (replacers.Count == 0)
    {
        manager.UnloadAll(true);
        return 0;
    }

    var backupPath = bundlePath + backupSuffix;
    if (!File.Exists(backupPath))
        File.Copy(bundlePath, backupPath);

    var tempPath = bundlePath + ".tmp";
    var bundleIndex = bundle.file.GetFileIndex(assetsName);
    var bundleReplacers = new List<BundleReplacer>
    {
        new BundleReplacerFromAssets(assetsName, assetsName, file, replacers, bundleIndex, manager.ClassDatabase)
    };

    WriteBundleWithOriginalCompression(bundle.file, bundleReplacers, manager.ClassDatabase, tempPath);

    manager.UnloadAll(true);
    File.Copy(tempPath, bundlePath, true);
    File.Delete(tempPath);
    return applied;
}

static bool RestoreBackupWithSuffix(string path, string backupSuffix)
{
    var backupPath = path + backupSuffix;
    if (!File.Exists(backupPath))
        return false;

    File.Copy(backupPath, path, true);
    return true;
}

static int PatchReckoningPolishI2Terms(
    ReckoningPaths paths,
    IReadOnlyDictionary<string, string> replacements,
    string backupSuffix)
{
    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.LifetimeBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.LifetimeAssetsName, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == paths.I2LanguagesPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;
    var polishIndex = FindRonyLanguageIndexByCode(root, "pl");
    if (polishIndex < 0)
        throw new InvalidOperationException("I2Languages has no Polish language slot with code 'pl'.");

    var patched = 0;
    foreach (var pair in replacements)
    {
        string current;
        try
        {
            current = GetRonyTermLanguage(root, pair.Key, polishIndex);
        }
        catch (InvalidOperationException)
        {
            continue;
        }

        if (string.Equals(current, pair.Value, StringComparison.Ordinal))
            continue;

        if (SetRonyTermLanguage(root, pair.Key, polishIndex, pair.Value))
            patched++;
    }

    if (patched == 0)
    {
        manager.UnloadAll(true);
        return 0;
    }

    SaveModifiedBundleAsset(manager, bundle, file, info, root, paths.LifetimeBundlePath, paths.LifetimeAssetsName, backupSuffix);
    return patched;
}

static int PatchReckoningBundlePathIdNamedStringFields(
    string managedDir,
    string bundlePath,
    string assetsName,
    IReadOnlyDictionary<long, (string FieldName, string Value)> replacements)
{
    var manager = CreateManager(managedDir);
    var bundle = manager.LoadBundleFile(bundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, assetsName, false);
    var file = inst.file;
    var replacers = new List<AssetsReplacer>();
    var applied = 0;

    foreach (var pair in replacements)
    {
        var info = file.AssetInfos.FirstOrDefault(assetInfo => assetInfo.PathId == pair.Key);
        if (info is null)
            continue;

        AssetTypeValueField? root;
        try
        {
            root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
        }
        catch
        {
            continue;
        }

        if (root is null)
            continue;

        var textField = TryGetField(root, pair.Value.FieldName);
        if (textField is null || textField.TypeName != "string")
            continue;

        if (string.Equals(textField.AsString, pair.Value.Value, StringComparison.Ordinal))
            continue;

        textField.AsString = pair.Value.Value;
        applied++;
        replacers.Add(new AssetsReplacerFromMemory(file, info, root));
    }

    if (replacers.Count == 0)
    {
        manager.UnloadAll(true);
        return 0;
    }

    var backupPath = bundlePath + ".targeted-texts.bak";
    if (!File.Exists(backupPath))
        File.Copy(bundlePath, backupPath);

    var tempPath = bundlePath + ".tmp";
    var bundleIndex = bundle.file.GetFileIndex(assetsName);
    var bundleReplacers = new List<BundleReplacer>
    {
        new BundleReplacerFromAssets(assetsName, assetsName, file, replacers, bundleIndex, manager.ClassDatabase)
    };

    WriteBundleWithOriginalCompression(bundle.file, bundleReplacers, manager.ClassDatabase, tempPath);

    manager.UnloadAll(true);
    File.Copy(tempPath, bundlePath, true);
    File.Delete(tempPath);
    return applied;
}

static bool ReplaceMatchingDisplayTextFieldsRecursive(
    AssetTypeValueField field,
    IReadOnlyDictionary<string, string> replacements,
    IReadOnlySet<string> allowedFields,
    ref int applied)
{
    var changed = false;
    if (field.TypeName == "string" &&
        allowedFields.Contains(field.FieldName) &&
        replacements.TryGetValue(field.AsString, out var updated) &&
        !string.Equals(field.AsString, updated, StringComparison.Ordinal))
    {
        field.AsString = updated;
        applied++;
        changed = true;
    }

    foreach (var child in field.Children)
    {
        if (ReplaceMatchingDisplayTextFieldsRecursive(child, replacements, allowedFields, ref applied))
            changed = true;
    }

    return changed;
}

static int PatchReckoningUiHardcodedTexts(ReckoningPaths paths)
{
    var replacements = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Settings"] = "Ustawienia",
        ["Audio"] = "Dźwięk",
        ["Back"] = "Wstecz",
        ["Language"] = "Język",
        ["Font Size"] = "Rozmiar czcionki",
        ["Auto-advance Speed"] = "Prędkość auto-przewijania",
        ["Polish"] = "Polski",
        ["Paramètres"] = "Ustawienia",
        ["Texte"] = "Tekst",
        ["Text"] = "Tekst",
        ["Vidéo"] = "Obraz",
        ["Video"] = "Obraz",
        ["Commandes"] = "Sterowanie",
        ["Controls"] = "Sterowanie",
        ["Accessibilité"] = "Dostępność",
        ["Accessibility"] = "Dostępność",
        ["Retour"] = "Wróć",
        ["Pause/Retour"] = "Pauza/Wróć",
    };

    var manager = CreateManager(paths.ManagedDir);
    var bundle = manager.LoadBundleFile(paths.UiBundlePath, true);
    var inst = manager.LoadAssetsFileFromBundle(bundle, paths.UiAssetsName, false);
    var file = inst.file;
    var replacers = new List<AssetsReplacer>();
    var applied = 0;
    replacements["Accessibility"] = "Dostępność";
    replacements["Retour"] = "Wstecz";
    replacements["Pause/Retour"] = "Pauza/Wstecz";

    foreach (var info in file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
    {
        AssetTypeValueField? root;
        try
        {
            root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
        }
        catch
        {
            continue;
        }

        if (root is null)
            continue;

        if (!ReplaceMatchingStringsRecursive(root, replacements, ref applied))
            continue;

        replacers.Add(new AssetsReplacerFromMemory(file, info, root));
    }

    if (replacers.Count == 0)
    {
        manager.UnloadAll(true);
        return 0;
    }

    var backupPath = paths.UiBundlePath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(paths.UiBundlePath, backupPath);

    var tempPath = paths.UiBundlePath + ".tmp";
    var bundleIndex = bundle.file.GetFileIndex(paths.UiAssetsName);
    var bundleReplacers = new List<BundleReplacer>
    {
        new BundleReplacerFromAssets(paths.UiAssetsName, paths.UiAssetsName, file, replacers, bundleIndex, manager.ClassDatabase)
    };

    WriteBundleWithOriginalCompression(bundle.file, bundleReplacers, manager.ClassDatabase, tempPath);

    manager.UnloadAll(true);
    File.Copy(tempPath, paths.UiBundlePath, true);
    File.Delete(tempPath);
    return applied;
}

static bool ReplaceMatchingStringsRecursive(
    AssetTypeValueField field,
    IReadOnlyDictionary<string, string> replacements,
    ref int applied)
{
    var changed = false;
    if (field.TypeName == "string")
    {
        var current = field.AsString;
        if (!string.IsNullOrEmpty(current) && replacements.TryGetValue(current, out var updated) && !string.Equals(current, updated, StringComparison.Ordinal))
        {
            field.AsString = updated;
            applied++;
            changed = true;
        }
    }

    foreach (var child in field.Children)
    {
        if (ReplaceMatchingStringsRecursive(child, replacements, ref applied))
            changed = true;
    }

    return changed;
}

static AssetTypeValueField? FindRonyArrayElementTemplate(IEnumerable<AssetTypeValueField> terms, string arrayFieldName)
{
    foreach (var termData in terms)
    {
        var field = TryGetField(termData, arrayFieldName);
        if (field is null)
            continue;

        var children = field.Get("Array").Children;
        if (children.Count > 0)
            return children[0];
    }

    return null;
}

static void EnsureArraySize(List<AssetTypeValueField> children, int size, object defaultValue, AssetTypeValueField? templateFallback = null)
{
    if (children.Count >= size)
        return;

    var template = children.Count > 0 ? children[0] : templateFallback;
    if (template is null)
        throw new InvalidOperationException("Cannot grow an empty serialized array without a template field.");

    while (children.Count < size)
    {
        var clone = CloneFieldTree(template);
        if (defaultValue is string stringValue)
            clone.AsString = stringValue;
        else if (defaultValue is int intValue)
            clone.AsInt = intValue;

        children.Add(clone);
    }
}

static Dictionary<string, string> LoadReckoningTranslations(string translationDir, bool includeInstallerOverrides = true)
{
    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    var worksetsDir = Path.Combine(translationDir, "worksets");
    if (!Directory.Exists(worksetsDir))
        return map;

    foreach (var csvPath in Directory.EnumerateFiles(worksetsDir, "*.csv"))
    {
        // Windows dopasowuje "*.csv" takze do "plik.csv.bak_*", wiec kopie zapasowe
        // wchodzilyby do importu i - zaleznie od kolejnosci plikow - nadpisywaly
        // aktualne teksty stanem sprzed poprawek. Odsiewamy kazda kopie, nie tylko
        // ten jeden sufiks, ktory zdarzylo sie zauwazyc.
        if (Path.GetFileName(csvPath).Contains(".bak", StringComparison.OrdinalIgnoreCase))
            continue;

        LoadGenericTermPolishCsv(csvPath, map);
        LoadReckoningGlossaryCsv(csvPath, map);
        LoadReckoningJournalCsv(csvPath, map);
        LoadReckoningContactsCsv(csvPath, map);
        LoadReckoningSharedReviewCsv(csvPath, map);
    }

    if (!includeInstallerOverrides)
        return map;

    map["UI/Settings/Language_FR"] = "Polski";
    map["UI/Settings/Language_PL"] = "Polski";
    map["UI/Controls/Back"] = "Wstecz";
    map["UI/Settings/Video/Title"] = "Obraz";
    map["UI/Settings/Controls/Title"] = "Sterowanie";
    map["UI/Settings/Audio/Title"] = "Dźwięk";
    map["UI/Settings/Accessibility/Title"] = "Dostępność";
    map["UI/Settings/Categories/SettingCategory_Text"] = "Tekst";
    map["UI/LoremIpsum/Long"] = "Opis tego ekranu nie został jeszcze przypisany do właściwego tekstu.";
    return map;
}

static void PatchReckoningUserSettingsLanguage(string oldCode, string newCode)
{
    var localLow = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        .Replace("AppData\\Local", "AppData\\LocalLow", StringComparison.OrdinalIgnoreCase);
    var settingsRoot = Path.Combine(localLow, "DrawDistance", "VtM Reckoning of New York");
    if (!Directory.Exists(settingsRoot))
        return;

    foreach (var settingsPath in Directory.EnumerateFiles(settingsRoot, "Settings", SearchOption.AllDirectories))
    {
        try
        {
            var rawJson = File.ReadAllText(settingsPath, Encoding.UTF8).TrimStart('\uFEFF');
            var json = TryExtractFirstJsonObject(rawJson) ?? rawJson;
            var root = JsonNode.Parse(json)?.AsObject();
            var data = root?["_data"]?.AsArray();
            if (data is null)
                continue;

            var changed = json.Length != rawJson.Length;
            foreach (var item in data.OfType<JsonObject>())
            {
                var type = item["Key"]?["Type"]?.GetValue<string>() ?? string.Empty;
                if (!type.Contains("LanguageSetting", StringComparison.Ordinal))
                    continue;

                if (item["Value"] is not JsonObject valueObject)
                    continue;

                var valueNode = valueObject["Value"];
                var value = valueNode?.GetValue<string>();
                if (string.Equals(value, oldCode, StringComparison.OrdinalIgnoreCase))
                {
                    valueObject["Value"] = newCode;
                    changed = true;
                }
            }

            if (changed)
            {
                var jsonOptions = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                File.WriteAllText(settingsPath, root!.ToJsonString(jsonOptions), new UTF8Encoding(false));
                Console.WriteLine($"Updated Reckoning saved language setting: {settingsPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"OSTRZEZENIE: Nie udalo sie zaktualizowac ustawien jezyka w {settingsPath}: {ex.Message}");
        }
    }
}

static string? TryExtractFirstJsonObject(string text)
{
    var depth = 0;
    var inString = false;
    var escaping = false;
    for (var index = 0; index < text.Length; index++)
    {
        var current = text[index];
        if (inString)
        {
            if (escaping)
            {
                escaping = false;
                continue;
            }

            if (current == '\\')
            {
                escaping = true;
                continue;
            }

            if (current == '"')
                inString = false;

            continue;
        }

        if (current == '"')
        {
            inString = true;
            continue;
        }

        if (current == '{')
        {
            depth++;
            continue;
        }

        if (current != '}')
            continue;

        depth--;
        if (depth == 0)
            return text[..(index + 1)];
    }

    return null;
}

static void LoadGenericTermPolishCsv(string csvPath, Dictionary<string, string> map)
{
    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0)
        return;

    var header = records[0];
    var termIndex = FindCsvColumn(header, "Term");
    var polishIndex = FindCsvColumn(header, "Polish");
    if (termIndex < 0 || polishIndex < 0)
        return;

    foreach (var row in records.Skip(1))
        AddRonyTranslation(map, row, termIndex, polishIndex);
}

static void LoadReckoningSharedReviewCsv(string csvPath, Dictionary<string, string> map)
{
    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0)
        return;

    var header = records[0];
    var termIndex = FindCsvColumn(header, "Term");
    var neutralIndex = FindCsvColumn(header, "NeutralCandidate");
    if (termIndex < 0 || neutralIndex < 0)
        return;

    foreach (var row in records.Skip(1))
        AddRonyTranslation(map, row, termIndex, neutralIndex);
}

static void LoadReckoningGlossaryCsv(string csvPath, Dictionary<string, string> map)
{
    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0 || FindCsvColumn(records[0], "EntryKey") < 0)
        return;

    var header = records[0];
    foreach (var row in records.Skip(1))
    {
        AddRonyTranslation(map, row, FindCsvColumn(header, "NameLocKey"), FindCsvColumn(header, "PolishLabel"));
        AddRonyTranslation(map, row, FindCsvColumn(header, "ShortDescriptionLocKey"), FindCsvColumn(header, "PolishShort"));
        AddRonyTranslation(map, row, FindCsvColumn(header, "LongDescriptionLocKey"), FindCsvColumn(header, "PolishLong"));
    }
}

static void LoadReckoningJournalCsv(string csvPath, Dictionary<string, string> map)
{
    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0)
        return;

    var header = records[0];
    var locIndex = FindCsvColumn(header, "EntryLocKey");
    var polishIndex = FindCsvColumn(header, "Polish");
    if (locIndex < 0 || polishIndex < 0)
        return;

    foreach (var row in records.Skip(1))
        AddRonyTranslation(map, row, locIndex, polishIndex);
}

static void LoadReckoningContactsCsv(string csvPath, Dictionary<string, string> map)
{
    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0 || FindCsvColumn(records[0], "ContactKey") < 0)
        return;

    var header = records[0];
    foreach (var row in records.Skip(1))
    {
        AddRonyTranslation(map, row, FindCsvColumn(header, "NameLocKey"), FindCsvColumn(header, "PolishName"));
        AddRonyTranslation(map, row, FindCsvColumn(header, "SubNameLocKey"), FindCsvColumn(header, "PolishSubName"));
        AddRonyTranslation(map, row, FindCsvColumn(header, "DescriptionLocKey"), FindCsvColumn(header, "PolishDescription"));
    }
}

static int FindCsvColumn(IReadOnlyList<string> header, string name)
{
    for (var index = 0; index < header.Count; index++)
    {
        if (string.Equals(NormalizeTsvCell(header[index]), name, StringComparison.OrdinalIgnoreCase))
            return index;
    }

    return -1;
}

static void AddRonyTranslation(Dictionary<string, string> map, IReadOnlyList<string> row, int termIndex, int polishIndex)
{
    if (termIndex < 0 || polishIndex < 0 || row.Count <= Math.Max(termIndex, polishIndex))
        return;

    var term = row[termIndex].Trim();
    var polish = row[polishIndex].Trim();
    if (string.IsNullOrWhiteSpace(term) || string.IsNullOrWhiteSpace(polish) || term == "-")
        return;

    var normalizedPolish = polish.Replace("\\n", "\n").Replace("\\r", "\r");
    map[term] = normalizedPolish;
    foreach (var alias in GetRonyTermAliases(term))
        map[alias] = normalizedPolish;
}

static IEnumerable<string> GetRonyTermAliases(string term)
{
    if (term.StartsWith("Dialogue/", StringComparison.OrdinalIgnoreCase) &&
        term.Contains("/LINE", StringComparison.OrdinalIgnoreCase))
    {
        yield return Regex.Replace(term, "/LINE", string.Empty, RegexOptions.IgnoreCase);
    }
}

static void SaveModifiedBundleAsset(
    AssetsManager manager,
    BundleFileInstance bundle,
    AssetsFile file,
    AssetFileInfo info,
    AssetTypeValueField root,
    string bundlePath,
    string assetsName,
    string backupSuffix = ".bak")
{
    var backupPath = bundlePath + backupSuffix;
    if (!File.Exists(backupPath))
        File.Copy(bundlePath, backupPath);

    var tempPath = bundlePath + ".tmp";
    var assetsReplacers = new List<AssetsReplacer>
    {
        new AssetsReplacerFromMemory(file, info, root)
    };
    var bundleIndex = bundle.file.GetFileIndex(assetsName);
    var bundleReplacers = new List<BundleReplacer>
    {
        new BundleReplacerFromAssets(assetsName, assetsName, file, assetsReplacers, bundleIndex, manager.ClassDatabase)
    };

    WriteBundleWithOriginalCompression(bundle.file, bundleReplacers, manager.ClassDatabase, tempPath);

    manager.UnloadAll(true);
    File.Copy(tempPath, bundlePath, true);
    File.Delete(tempPath);
}

static void WriteBundleWithOriginalCompression(
    AssetBundleFile bundleFile,
    List<BundleReplacer> bundleReplacers,
    ClassDatabaseFile? classDatabase,
    string outputPath)
{
    var unpackedTempPath = outputPath + ".unpacked";
    AssetsManager? repackManager = null;
    // Przepakowanie duzego bundla (ui ma 50 MB) trwa dziesiatki sekund i nie da sie
    // tego przyspieszyc - kompresja idzie w jednym watku w AssetsTools. Bez tych
    // komunikatow uzytkownik widzi zamarznieta konsole i mysli, ze instalator zawisl.
    var started = DateTime.UtcNow;
    void Step(string what)
        => Console.WriteLine($"      [{(DateTime.UtcNow - started).TotalSeconds,5:F0} s] {what}");
    try
    {
        Step("rozpakowywanie i zapis zmian...");
        using (var unpackedWriter = new AssetsFileWriter(unpackedTempPath))
        {
            bundleFile.Write(unpackedWriter, bundleReplacers, classDatabase);
        }

        var compressionType = bundleFile.GetCompressionType(bundleFile.BlockAndDirInfo.BlockInfos);
        var blockDirAtEnd = (bundleFile.Header.FileStreamHeader.Flags & AssetBundleFSHeaderFlags.BlockAndDirAtEnd) != 0;
        repackManager = CreateManager();
        var unpackedBundle = repackManager.LoadBundleFile(unpackedTempPath, true);
        var mb = new FileInfo(unpackedTempPath).Length / 1024 / 1024;
        Step($"kompresja {mb} MB ({compressionType}) - to najdluzszy etap...");
        using (var packedWriter = new AssetsFileWriter(outputPath))
        {
            unpackedBundle.file.Pack(unpackedBundle.file.DataReader, packedWriter, compressionType, blockDirAtEnd, null);
        }
        repackManager.UnloadAll(true);
        repackManager = null;
        Step("gotowe.");
    }
    finally
    {
        if (repackManager is not null)
            repackManager.UnloadAll(true);
        if (File.Exists(unpackedTempPath))
            File.Delete(unpackedTempPath);
    }
}

static void PatchReckoningCatalogBundleOptions(string catalogPath, string bundleHash, long bundleSize, uint crc)
{
    if (!File.Exists(catalogPath))
        throw new FileNotFoundException($"Could not find Addressables catalog: {catalogPath}");

    var catalogText = File.ReadAllText(catalogPath, Encoding.UTF8);
    var catalog = JsonNode.Parse(catalogText)?.AsObject()
        ?? throw new InvalidOperationException($"Could not parse Addressables catalog: {catalogPath}");

    var extraDataString = catalog["m_ExtraDataString"]?.GetValue<string>();
    if (string.IsNullOrWhiteSpace(extraDataString))
        throw new InvalidOperationException("Addressables catalog has no m_ExtraDataString.");

    var raw = Convert.FromBase64String(extraDataString);
    var jsonNeedle = Encoding.Unicode.GetBytes($"{{\"m_Hash\":\"{bundleHash}\"");
    var jsonStart = IndexOfBytes(raw, jsonNeedle);
    if (jsonStart < 4)
        throw new InvalidOperationException($"Could not find bundle options for hash '{bundleHash}' in catalog.");

    var jsonLength = BitConverter.ToInt32(raw, jsonStart - 4);
    if (jsonLength <= 0 || jsonStart + jsonLength > raw.Length)
        throw new InvalidOperationException("Invalid bundle options length in Addressables catalog.");

    var optionsJson = Encoding.Unicode.GetString(raw, jsonStart, jsonLength);
    var options = JsonNode.Parse(optionsJson)?.AsObject()
        ?? throw new InvalidOperationException("Could not parse bundle options JSON in Addressables catalog.");

    var updatedOptionsJson = PatchReckoningBundleOptionsJsonInPlace(optionsJson, bundleSize);
    var updatedJsonBytes = Encoding.Unicode.GetBytes(updatedOptionsJson);
    byte[] updatedRaw;
    if (updatedJsonBytes.Length == jsonLength)
    {
        updatedRaw = raw.ToArray();
        Buffer.BlockCopy(updatedJsonBytes, 0, updatedRaw, jsonStart, updatedJsonBytes.Length);
    }
    else
    {
        var prefixLength = jsonStart - 4;
        var suffixStart = jsonStart + jsonLength;
        updatedRaw = new byte[prefixLength + 4 + updatedJsonBytes.Length + (raw.Length - suffixStart)];
        Buffer.BlockCopy(raw, 0, updatedRaw, 0, prefixLength);
        Buffer.BlockCopy(BitConverter.GetBytes(updatedJsonBytes.Length), 0, updatedRaw, prefixLength, 4);
        Buffer.BlockCopy(updatedJsonBytes, 0, updatedRaw, prefixLength + 4, updatedJsonBytes.Length);
        Buffer.BlockCopy(raw, suffixStart, updatedRaw, prefixLength + 4 + updatedJsonBytes.Length, raw.Length - suffixStart);
    }

    var updatedExtraDataString = Convert.ToBase64String(updatedRaw);

    var backupPath = catalogPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(catalogPath, backupPath);

    var updatedCatalogText = ReplaceJsonStringPropertyValue(catalogText, "m_ExtraDataString", updatedExtraDataString);
    File.WriteAllText(catalogPath, updatedCatalogText, new UTF8Encoding(false));
    Console.WriteLine($"Updated Addressables catalog for bundle hash {bundleHash}: size={bundleSize}, crc disabled in-place.");
}

static string ReplaceJsonStringPropertyValue(string json, string propertyName, string value)
{
    var pattern = $@"""{Regex.Escape(propertyName)}""\s*:\s*""[^""]*""";
    var replacement = $@"""{propertyName}"":""{value}""";
    var updated = Regex.Replace(json, pattern, replacement, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5));
    if (!Regex.IsMatch(json, pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5)))
        throw new InvalidOperationException($"Could not replace JSON property '{propertyName}'.");

    return updated;
}

static string PatchReckoningBundleOptionsJsonInPlace(string optionsJson, long bundleSize)
{
    var updated = Regex.Replace(
        optionsJson,
        @"""m_BundleSize"":(\d+)",
        match =>
        {
            var replacement = bundleSize.ToString(CultureInfo.InvariantCulture);
            return $@"""m_BundleSize"":{replacement}";
        });

    // Zerujemy CRC niezaleznie od liczby cyfr, dopelniajac spacjami do tej samej
    // dlugosci - blok m_ExtraDataString to sklejka wpisow z prefiksem dlugosci,
    // wiec zmiana rozmiaru rozjezdza kolejne. Wczesniejszy wzorzec wymagal dokladnie
    // 10 cyfr i cicho przepuszczal krotsze CRC (mainmenusystems: 332432405),
    // przez co gra odrzucala bundel z bledem "CRC Mismatch".
    updated = Regex.Replace(
        updated,
        @"""m_Crc"":(\d+)",
        m => @"""m_Crc"":0" + new string(' ', m.Groups[1].Value.Length - 1));

    updated = updated.Replace(
        @"""m_UseCrcForCachedBundles"":true",
        @"""m_UseCrcForCachedBundles"":false",
        StringComparison.Ordinal);

    // Compensate for true->false length growth so the binary catalog payload keeps identical layout.
    updated = updated.Replace(
        @"""m_ClearOtherCachedVersionsWhenLoaded"":false",
        @"""m_ClearOtherCachedVersionsWhenLoaded"":true",
        StringComparison.Ordinal);

    return updated;
}

static int IndexOfBytes(byte[] haystack, byte[] needle)
{
    if (needle.Length == 0 || haystack.Length < needle.Length)
        return -1;

    for (var index = 0; index <= haystack.Length - needle.Length; index++)
    {
        var matched = true;
        for (var offset = 0; offset < needle.Length; offset++)
        {
            if (haystack[index + offset] == needle[offset])
                continue;

            matched = false;
            break;
        }

        if (matched)
            return index;
    }

    return -1;
}

static int PrepareRonyProject(string[] args)
{
    if (args.Length < 1)
    {
        Console.Error.WriteLine("Usage: prepare-rony-project <rony-game-root> [output-dir]");
        return 1;
    }

    var gameRoot = Path.GetFullPath(args[0]);
    var dataDir = Path.Combine(gameRoot, "VtM Reckoning of New York_Data");
    var bundlesDir = Path.Combine(dataDir, "StreamingAssets", "aa", "StandaloneWindows64");
    if (!Directory.Exists(bundlesDir))
    {
        Console.Error.WriteLine($"Missing Reckoning data directory: {bundlesDir}");
        return 1;
    }

    var outputDir = args.Length >= 2
        ? Path.GetFullPath(args[1])
        : Path.Combine(Environment.CurrentDirectory, "translation_work", "reckoning_of_new_york");
    var exportsDir = Path.Combine(outputDir, "exports");
    var notesDir = Path.Combine(outputDir, "notes");

    Directory.CreateDirectory(outputDir);
    Directory.CreateDirectory(exportsDir);
    Directory.CreateDirectory(notesDir);

    const string dialoguesBundleName = "dialogues_assets_all_513e7e48dd0cfc6c216466e8254b2f12.bundle";
    const string dialoguesAssetsName = "CAB-38dc590e2ffca1512e94b8ec35f79334";
    const string questsBundleName = "quests_assets_all_a269e828920a819ca737fca10e57dace.bundle";
      const string questsAssetsName = "CAB-57d9b515e0e826ba5f76d2e8cee7bc6a";
      const string gameplayBundleName = "gameplaysystems_assets_all_3bf324f56d9d5a7785b9a3810cd42ca5.bundle";
      const string gameplayAssetsName = "CAB-90b51f4286e82361e53e1779af4c8158";
      const string lifetimeBundleName = "lifetimesystems_assets_all_de0d313fd467608f2da69af5093d8335.bundle";
      const string lifetimeAssetsName = "CAB-1337a86ca1a175fe7ef3c6248118d2ef";
      const string uiBundleName = "ui_assets_all_6a3f74c2edec7d71d354e294d337918d.bundle";
      const string mainMenuBundleName = "mainmenusystems_assets_all_30415e5f443753d824389e2ebc3dac5e.bundle";

    const long ronyCharactersDatabasePathId = 6180842675267489478;
    const long ronyGlossaryDatabasePathId = 672447349522002597;
    const long ronyJournalDatabasePathId = 4737472601691588410;

    var manager = CreateManager();

    try
    {
        var dialoguesBundlePath = Path.Combine(bundlesDir, dialoguesBundleName);
          var questsBundlePath = Path.Combine(bundlesDir, questsBundleName);
          var gameplayBundlePath = Path.Combine(bundlesDir, gameplayBundleName);
          var lifetimeBundlePath = Path.Combine(bundlesDir, lifetimeBundleName);
          var uiBundlePath = Path.Combine(bundlesDir, uiBundleName);
          var mainMenuBundlePath = Path.Combine(bundlesDir, mainMenuBundleName);

        var dialoguesBundle = manager.LoadBundleFile(dialoguesBundlePath, true);
        var dialoguesInst = manager.LoadAssetsFileFromBundle(dialoguesBundle, dialoguesAssetsName, false);
          var questsBundle = manager.LoadBundleFile(questsBundlePath, true);
          var questsInst = manager.LoadAssetsFileFromBundle(questsBundle, questsAssetsName, false);
          var gameplayBundle = manager.LoadBundleFile(gameplayBundlePath, true);
          var gameplayInst = manager.LoadAssetsFileFromBundle(gameplayBundle, gameplayAssetsName, false);
          var lifetimeBundle = manager.LoadBundleFile(lifetimeBundlePath, true);
          var lifetimeInst = manager.LoadAssetsFileFromBundle(lifetimeBundle, lifetimeAssetsName, false);
          var localization = LoadRonyLocalizationMap(manager, lifetimeInst, "I2Languages");

          WriteRonyDialogueManifest(manager, dialoguesInst, Path.Combine(exportsDir, "dialogue_asset_manifest.csv"));
          WriteRonyQuestManifest(manager, questsInst, Path.Combine(exportsDir, "quest_asset_manifest.csv"));
          WriteRonyCharacters(manager, gameplayInst, ronyCharactersDatabasePathId, Path.Combine(exportsDir, "characters.csv"));
          WriteRonyGlossary(manager, gameplayInst, ronyGlossaryDatabasePathId, Path.Combine(exportsDir, "glossary_keys.csv"));
          WriteRonyJournal(manager, gameplayInst, ronyJournalDatabasePathId, Path.Combine(exportsDir, "journal_logbook_keys.csv"), Path.Combine(exportsDir, "journal_contacts.csv"));
          WriteRonyAllTerms(localization, Path.Combine(exportsDir, "i2_all_terms_full.csv"));
          var dialogueSpeakers = CollectRonyDialogueSpeakers(manager, dialoguesInst);
          Console.WriteLine($"Resolved speakers for {dialogueSpeakers.Count} dialogue lines.");
          WriteRonyDialogueTerms(localization, Path.Combine(exportsDir, "dialogue_lines_full.csv"), dialogueSpeakers);
          WriteRonyUiTerms(localization, Path.Combine(exportsDir, "ui_terms_full.csv"));
          WriteRonyCharactersLocalized(manager, gameplayInst, ronyCharactersDatabasePathId, localization, Path.Combine(exportsDir, "characters_full.csv"));
          WriteRonyGlossaryLocalized(manager, gameplayInst, ronyGlossaryDatabasePathId, localization, Path.Combine(exportsDir, "glossary_entries_full.csv"));
          WriteRonyJournalLocalized(manager, gameplayInst, ronyJournalDatabasePathId, localization, Path.Combine(exportsDir, "journal_logbook_full.csv"), Path.Combine(exportsDir, "journal_contacts_full.csv"));

        var uiTerms = CollectRonyLocalizationTerms(uiBundlePath)
            .Select(term => ("ui", term))
            .Concat(CollectRonyLocalizationTerms(mainMenuBundlePath).Select(term => ("mainmenu", term)))
            .Concat(CollectRonyLocalizationTerms(gameplayBundlePath).Select(term => ("gameplay", term)))
            .Distinct()
            .OrderBy(item => item.Item2, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Item1, StringComparer.OrdinalIgnoreCase)
            .ToList();

        using (var writer = new StreamWriter(Path.Combine(exportsDir, "ui_loc_terms.csv"), false, new UTF8Encoding(true)))
        {
            WriteCsvRow(writer, "Bundle", "Term", "Polish", "Notes");
            foreach (var (bundle, term) in uiTerms)
                WriteCsvRow(writer, bundle, term, string.Empty, string.Empty);
        }

          File.WriteAllText(
              Path.Combine(notesDir, "analysis.md"),
              BuildRonyAnalysisMarkdown(gameRoot, outputDir, uiTerms.Count, localization.Count),
              new UTF8Encoding(true));

          File.WriteAllText(
              Path.Combine(outputDir, "README.md"),
              BuildRonyReadmeMarkdown(localization.Count),
              new UTF8Encoding(true));

        Console.WriteLine($"Prepared Reckoning project in: {outputDir}");
        return 0;
    }
    finally
    {
        manager.UnloadAll(true);
    }
}

static void DumpAssetNamesFromInstance(AssetsManager manager, AssetsFileInstance inst, string filter)
{
    var file = inst.file;

    foreach (var info in file.AssetInfos)
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            if (root is null)
                continue;

            var name = TryGetString(root, "m_Name") ?? TryGetString(root, "name");
            if (string.IsNullOrWhiteSpace(name))
                continue;

            if (!string.IsNullOrWhiteSpace(filter) &&
                name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            Console.WriteLine($"{info.PathId}\t{info.TypeId}\t{name}");
        }
        catch
        {
        }
    }
}

static void DumpAssetFieldsFromInstance(AssetsManager manager, AssetsFileInstance inst, long pathId, int maxDepth)
{
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == pathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    DumpField(root, 0, maxDepth);
}

static void ListAssetInfoFromInstance(AssetsFileInstance inst)
{
    foreach (var info in inst.file.AssetInfos)
    {
        if (info is null)
            continue;

        Console.WriteLine($"{info.PathId}\t{info.TypeId}");
    }
}

static void WriteRonyDialogueManifest(AssetsManager manager, AssetsFileInstance inst, string outputPath)
{
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "TrackCode", "TrackName", "Clan", "Night", "AssetName", "PathId", "Polish", "Notes");

    foreach (var row in EnumerateRonyFlowAssets(manager, inst, "_dialogueDefinition"))
    {
        WriteCsvRow(writer, row.TrackCode, row.TrackName, row.Clan, row.Night, row.AssetName, row.PathId.ToString(), string.Empty, string.Empty);
    }
}

static void WriteRonyQuestManifest(AssetsManager manager, AssetsFileInstance inst, string outputPath)
{
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "TrackCode", "TrackName", "Clan", "Night", "AssetName", "PathId", "Polish", "Notes");

    foreach (var row in EnumerateRonyFlowAssets(manager, inst, "_questDefinition"))
    {
        WriteCsvRow(writer, row.TrackCode, row.TrackName, row.Clan, row.Night, row.AssetName, row.PathId.ToString(), string.Empty, string.Empty);
    }
}

static IEnumerable<RonyFlowAssetRow> EnumerateRonyFlowAssets(AssetsManager manager, AssetsFileInstance inst, string markerFieldName)
{
    foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
    {
        AssetTypeValueField? root;
        try
        {
            root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
        }
        catch
        {
            continue;
        }

        if (root is null || TryGetField(root, markerFieldName) is null)
            continue;

        var assetName = TryGetString(root, "m_Name") ?? string.Empty;
        if (!TryResolveRonyTrack(assetName, out var trackCode, out var trackName, out var clan))
            continue;

        yield return new RonyFlowAssetRow(
            trackCode,
            trackName,
            clan,
            ExtractRonyNight(assetName),
            assetName,
            info.PathId);
    }
}

static void WriteRonyCharacters(AssetsManager manager, AssetsFileInstance inst, long pathId, string outputPath)
{
    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField!;
    var keys = GetArrayChildren(root, "_charactersData", "keys");
    var values = GetArrayChildren(root, "_charactersData", "values");

    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "CharacterId", "TrackName", "Clan", "CharacterNameTerm", "CharacterClanTerm", "Notes");

    for (var index = 0; index < Math.Min(keys.Count, values.Count); index++)
    {
        var id = keys[index].AsInt;
        var value = values[index];
        var nameTerm = TryGetString(value, "_characterNameTerm") ?? string.Empty;
        var clanTerm = TryGetString(value, "_characterClanTerm") ?? string.Empty;
        var trackName = id switch
        {
            0 => "Kali",
            1 => "Padraic",
            _ => string.Empty
        };
        var clan = id switch
        {
            0 => "Ravnos",
            1 => "Malkavian",
            _ => string.Empty
        };

        WriteCsvRow(writer, id.ToString(), trackName, clan, nameTerm, clanTerm, string.Empty);
    }
}

static void WriteRonyGlossary(AssetsManager manager, AssetsFileInstance inst, long pathId, string outputPath)
{
    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField!;
    var keys = GetArrayChildren(root, "_glossaryEntryDefinitions", "keys");
    var values = GetArrayChildren(root, "_glossaryEntryDefinitions", "values");

    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "EntryKey", "NameLocKey", "ShortDescriptionLocKey", "LongDescriptionLocKey", "PolishLabel", "PolishShort", "PolishLong", "Notes");

    for (var index = 0; index < Math.Min(keys.Count, values.Count); index++)
    {
        var entryKey = keys[index].AsString;
        var value = values[index];
        WriteCsvRow(
            writer,
            entryKey,
            TryGetString(value, "_nameLocKey") ?? string.Empty,
            TryGetString(value, "_shortDescriptionLocKey") ?? string.Empty,
            TryGetString(value, "_longDescriptionLocKey") ?? string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);
    }
}

static void WriteRonyJournal(AssetsManager manager, AssetsFileInstance inst, long pathId, string logbookOutputPath, string contactsOutputPath)
{
    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField!;

    var logbookKeys = GetArrayChildren(root, "_logbookDictionary", "keys");
    var logbookValues = GetArrayChildren(root, "_logbookDictionary", "values");
    using (var writer = new StreamWriter(logbookOutputPath, false, new UTF8Encoding(true)))
    {
        WriteCsvRow(writer, "RouteGroup", "LogbookKey", "EntryLocKey", "Polish", "Notes");

        for (var index = 0; index < Math.Min(logbookKeys.Count, logbookValues.Count); index++)
        {
            var entryKey = logbookKeys[index].AsString;
            var value = logbookValues[index];
            WriteCsvRow(
                writer,
                InferRonyRouteGroup(entryKey),
                entryKey,
                TryGetString(value, "_entryLocKey") ?? string.Empty,
                string.Empty,
                string.Empty);
        }
    }

    var contactKeys = GetArrayChildren(root, "_contactsDictionary", "keys");
    var contactValues = GetArrayChildren(root, "_contactsDictionary", "values");
    using var contactWriter = new StreamWriter(contactsOutputPath, false, new UTF8Encoding(true));
    WriteCsvRow(contactWriter, "ContactKey", "NameLocKey", "SubNameLocKey", "DescriptionLocKey", "ClanLabelKey", "PolishName", "PolishSubName", "PolishDescription", "Notes");

    for (var index = 0; index < Math.Min(contactKeys.Count, contactValues.Count); index++)
    {
        var entryKey = contactKeys[index].AsString;
        var value = contactValues[index];
        WriteCsvRow(
            contactWriter,
            entryKey,
            TryGetString(value, "_nameLocKey") ?? string.Empty,
            TryGetString(value, "_subNameLocKey") ?? string.Empty,
            TryGetString(value, "_descriptionLocKey") ?? string.Empty,
            TryGetString(value, "_clanName") ?? string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);
    }
}

static Dictionary<string, RonyLocalizationEntry> LoadRonyLocalizationMap(AssetsManager manager, AssetsFileInstance inst, string assetName)
{
    var pathId = FindAssetPathIdByName(manager, inst, assetName);
    if (pathId == 0)
        throw new InvalidOperationException($"Could not find localization asset '{assetName}'.");

    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField!;
    var languageDefs = GetArrayChildren(root, "mSource", "mLanguages");
    var termDefs = GetArrayChildren(root, "mSource", "mTerms");

    var languageNames = new List<string>();
    for (var index = 0; index < languageDefs.Count; index++)
    {
        var languageName = TryGetString(languageDefs[index], "Name");
        languageNames.Add(string.IsNullOrWhiteSpace(languageName) ? $"Language{index}" : languageName);
    }

    var entries = new Dictionary<string, RonyLocalizationEntry>(StringComparer.OrdinalIgnoreCase);
    foreach (var termDef in termDefs)
    {
        var term = TryGetString(termDef, "Term") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(term))
            continue;

        var languageValues = GetArrayChildren(termDef, "Languages");
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < languageNames.Count; index++)
        {
            var value = index < languageValues.Count ? TryGetInlineString(languageValues[index]) : string.Empty;
            values[languageNames[index]] = value;
        }

        entries[term] = new RonyLocalizationEntry(term, InferRonyTermCategory(term), values);
    }

    return entries;
}

static long FindAssetPathIdByName(AssetsManager manager, AssetsFileInstance inst, string assetName)
{
    foreach (var info in inst.file.AssetInfos.Where(assetInfo => assetInfo.TypeId == 114))
    {
        try
        {
            var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField;
            var name = root is null ? null : TryGetString(root, "m_Name");
            if (string.Equals(name, assetName, StringComparison.OrdinalIgnoreCase))
                return info.PathId;
        }
        catch
        {
        }
    }

    return 0;
}

static void WriteRonyAllTerms(IReadOnlyDictionary<string, RonyLocalizationEntry> localization, string outputPath)
{
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "Category", "Term", "English", "French", "Polish", "Notes");

    foreach (var entry in localization.Values.OrderBy(item => item.Category, StringComparer.OrdinalIgnoreCase).ThenBy(item => item.Term, StringComparer.OrdinalIgnoreCase))
    {
        WriteCsvRow(
            writer,
            entry.Category,
            entry.Term,
            entry.GetValue("English"),
            entry.GetValue("French"),
            string.Empty,
            string.Empty);
    }
}

static void WriteRonyDialogueTerms(
    IReadOnlyDictionary<string, RonyLocalizationEntry> localization,
    string outputPath,
    IReadOnlyDictionary<string, string>? speakers = null)
{
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "TrackCode", "TrackName", "Clan", "Night", "SceneKey", "LineKey", "Term",
        "SpeakerKey", "Speaker", "English", "French", "Polish", "Notes");

    // Two key shapes ship in the same database: Dialogue/SCENE/LINE-12 and the flat
    // Dialogue/SCENE-12 used by 17 scenes (Nights 1, 4, 5, 8 and the endings).
    // Requiring a second slash here silently dropped 2023 lines from every export.
    foreach (var entry in localization.Values
        .Where(item => item.Term.StartsWith("Dialogue/", StringComparison.OrdinalIgnoreCase) &&
                       item.Term.Length > "Dialogue/".Length)
        .OrderBy(item => item.Term, StringComparer.OrdinalIgnoreCase))
    {
        DescribeRonyDialogueTerm(entry.Term, out var trackCode, out var trackName, out var clan, out var night, out var sceneKey, out var lineKey);

        var speakerKey = string.Empty;
        var speakerName = string.Empty;
        if (speakers is not null && speakers.TryGetValue(entry.Term, out var actorTerm))
        {
            speakerKey = actorTerm;
            // Actor_Narrator renders as a blank name in game - that IS the protagonist's
            // narration, so label it explicitly instead of leaving the column empty.
            var actorName = ResolveLocalizedValue(localization, actorTerm, "English").Trim();
            speakerName = actorName.Length > 0
                ? actorName
                : (actorTerm.EndsWith("Actor_Narrator", StringComparison.OrdinalIgnoreCase) ? "NARRATOR" : string.Empty);
        }

        WriteCsvRow(
            writer,
            trackCode,
            trackName,
            clan,
            night,
            sceneKey,
            lineKey,
            entry.Term,
            speakerKey,
            speakerName,
            entry.GetValue("English"),
            entry.GetValue("French"),
            string.Empty,
            string.Empty);
    }
}

static void WriteRonyUiTerms(IReadOnlyDictionary<string, RonyLocalizationEntry> localization, string outputPath)
{
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "Term", "English", "French", "Polish", "Notes");

    foreach (var entry in localization.Values
        .Where(item => item.Term.StartsWith("UI/", StringComparison.OrdinalIgnoreCase) && item.Term.Length > "UI/".Length)
        .OrderBy(item => item.Term, StringComparer.OrdinalIgnoreCase))
        WriteCsvRow(writer, entry.Term, entry.GetValue("English"), entry.GetValue("French"), string.Empty, string.Empty);
}

static void WriteRonyCharactersLocalized(AssetsManager manager, AssetsFileInstance inst, long pathId, IReadOnlyDictionary<string, RonyLocalizationEntry> localization, string outputPath)
{
    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField!;
    var keys = GetArrayChildren(root, "_charactersData", "keys");
    var values = GetArrayChildren(root, "_charactersData", "values");

    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "CharacterId", "TrackName", "Clan", "CharacterNameTerm", "CharacterNameEnglish", "CharacterNameFrench", "CharacterClanTerm", "CharacterClanEnglish", "CharacterClanFrench", "Notes");

    for (var index = 0; index < Math.Min(keys.Count, values.Count); index++)
    {
        var id = keys[index].AsInt;
        var value = values[index];
        var nameTerm = TryGetString(value, "_characterNameTerm") ?? string.Empty;
        var clanTerm = TryGetString(value, "_characterClanTerm") ?? string.Empty;
        var trackName = id switch
        {
            0 => "Kali",
            1 => "Padraic",
            _ => string.Empty
        };
        var clan = id switch
        {
            0 => "Ravnos",
            1 => "Malkavian",
            _ => string.Empty
        };

        WriteCsvRow(
            writer,
            id.ToString(),
            trackName,
            clan,
            nameTerm,
            ResolveLocalizedValue(localization, nameTerm, "English"),
            ResolveLocalizedValue(localization, nameTerm, "French"),
            clanTerm,
            ResolveLocalizedValue(localization, clanTerm, "English"),
            ResolveLocalizedValue(localization, clanTerm, "French"),
            string.Empty);
    }
}

static void WriteRonyGlossaryLocalized(AssetsManager manager, AssetsFileInstance inst, long pathId, IReadOnlyDictionary<string, RonyLocalizationEntry> localization, string outputPath)
{
    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField!;
    var keys = GetArrayChildren(root, "_glossaryEntryDefinitions", "keys");
    var values = GetArrayChildren(root, "_glossaryEntryDefinitions", "values");

    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(true));
    WriteCsvRow(writer, "EntryKey", "NameLocKey", "NameEnglish", "NameFrench", "ShortDescriptionLocKey", "ShortEnglish", "ShortFrench", "LongDescriptionLocKey", "LongEnglish", "LongFrench", "PolishLabel", "PolishShort", "PolishLong", "Notes");

    for (var index = 0; index < Math.Min(keys.Count, values.Count); index++)
    {
        var entryKey = keys[index].AsString;
        var value = values[index];
        var nameKey = TryGetString(value, "_nameLocKey") ?? string.Empty;
        var shortKey = TryGetString(value, "_shortDescriptionLocKey") ?? string.Empty;
        var longKey = TryGetString(value, "_longDescriptionLocKey") ?? string.Empty;

        WriteCsvRow(
            writer,
            entryKey,
            nameKey,
            ResolveLocalizedValue(localization, nameKey, "English"),
            ResolveLocalizedValue(localization, nameKey, "French"),
            shortKey,
            ResolveLocalizedValue(localization, shortKey, "English"),
            ResolveLocalizedValue(localization, shortKey, "French"),
            longKey,
            ResolveLocalizedValue(localization, longKey, "English"),
            ResolveLocalizedValue(localization, longKey, "French"),
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);
    }
}

static void WriteRonyJournalLocalized(AssetsManager manager, AssetsFileInstance inst, long pathId, IReadOnlyDictionary<string, RonyLocalizationEntry> localization, string logbookOutputPath, string contactsOutputPath)
{
    var root = manager.GetExtAsset(inst, 0, pathId, false, AssetReadFlags.None).baseField!;

    var logbookKeys = GetArrayChildren(root, "_logbookDictionary", "keys");
    var logbookValues = GetArrayChildren(root, "_logbookDictionary", "values");
    using (var writer = new StreamWriter(logbookOutputPath, false, new UTF8Encoding(true)))
    {
        WriteCsvRow(writer, "RouteGroup", "LogbookKey", "EntryLocKey", "EntryEnglish", "EntryFrench", "Polish", "Notes");

        for (var index = 0; index < Math.Min(logbookKeys.Count, logbookValues.Count); index++)
        {
            var entryKey = logbookKeys[index].AsString;
            var value = logbookValues[index];
            var locKey = TryGetString(value, "_entryLocKey") ?? string.Empty;
            WriteCsvRow(
                writer,
                InferRonyRouteGroup(entryKey),
                entryKey,
                locKey,
                ResolveLocalizedValue(localization, locKey, "English"),
                ResolveLocalizedValue(localization, locKey, "French"),
                string.Empty,
                string.Empty);
        }
    }

    var contactKeys = GetArrayChildren(root, "_contactsDictionary", "keys");
    var contactValues = GetArrayChildren(root, "_contactsDictionary", "values");
    using var contactWriter = new StreamWriter(contactsOutputPath, false, new UTF8Encoding(true));
    WriteCsvRow(contactWriter, "ContactKey", "NameLocKey", "NameEnglish", "NameFrench", "SubNameLocKey", "SubNameEnglish", "SubNameFrench", "DescriptionLocKey", "DescriptionEnglish", "DescriptionFrench", "ClanLabelKey", "ClanLabelEnglish", "ClanLabelFrench", "PolishName", "PolishSubName", "PolishDescription", "Notes");

    for (var index = 0; index < Math.Min(contactKeys.Count, contactValues.Count); index++)
    {
        var entryKey = contactKeys[index].AsString;
        var value = contactValues[index];
        var nameKey = TryGetString(value, "_nameLocKey") ?? string.Empty;
        var subNameKey = TryGetString(value, "_subNameLocKey") ?? string.Empty;
        var descriptionKey = TryGetString(value, "_descriptionLocKey") ?? string.Empty;
        var clanKey = TryGetString(value, "_clanName") ?? string.Empty;

        WriteCsvRow(
            contactWriter,
            entryKey,
            nameKey,
            ResolveLocalizedValue(localization, nameKey, "English"),
            ResolveLocalizedValue(localization, nameKey, "French"),
            subNameKey,
            ResolveLocalizedValue(localization, subNameKey, "English"),
            ResolveLocalizedValue(localization, subNameKey, "French"),
            descriptionKey,
            ResolveLocalizedValue(localization, descriptionKey, "English"),
            ResolveLocalizedValue(localization, descriptionKey, "French"),
            clanKey,
            ResolveLocalizedValue(localization, clanKey, "English"),
            ResolveLocalizedValue(localization, clanKey, "French"),
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);
    }
}

static string ResolveLocalizedValue(IReadOnlyDictionary<string, RonyLocalizationEntry> localization, string term, string languageName)
{
    return localization.TryGetValue(term, out var entry) ? entry.GetValue(languageName) : string.Empty;
}

static string InferRonyTermCategory(string term)
{
    if (string.IsNullOrWhiteSpace(term))
        return "Misc";

    var separatorIndex = term.IndexOf('/');
    return separatorIndex > 0 ? term[..separatorIndex] : "Misc";
}

static void DescribeRonyDialogueTerm(string term, out string trackCode, out string trackName, out string clan, out string night, out string sceneKey, out string lineKey)
{
    trackCode = string.Empty;
    trackName = string.Empty;
    clan = string.Empty;
    night = string.Empty;
    sceneKey = string.Empty;
    lineKey = string.Empty;

    if (!term.StartsWith("Dialogue/", StringComparison.OrdinalIgnoreCase))
        return;

    var body = term.Substring("Dialogue/".Length);
    if (body.Length == 0)
        return;

    var slash = body.IndexOf('/');
    if (slash > 0)
    {
        sceneKey = body.Substring(0, slash);
        lineKey = body.Substring(slash + 1);
    }
    else
    {
        // Flat shape Dialogue/SCENE-12. Scene names only ever use underscores, so
        // the first hyphen is where the line key starts.
        var hyphen = body.IndexOf('-');
        if (hyphen <= 0)
            return;

        sceneKey = body.Substring(0, hyphen);
        lineKey = body.Substring(hyphen + 1);
    }

    if (!TryResolveRonyTrack(sceneKey, out trackCode, out trackName, out clan) &&
        sceneKey.StartsWith("FO_", StringComparison.OrdinalIgnoreCase))
    {
        trackCode = "FO";
        trackName = "Shared";
    }

    // Both NIGHT4 and NIGHT_4 occur; without the optional underscore every
    // R_NIGHT_n scene reported an empty Night column.
    var nightMatch = Regex.Match(sceneKey, @"(NIGHT_?\d+|INTERMISSION_\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    if (nightMatch.Success)
        night = nightMatch.Groups[1].Value.ToUpperInvariant().Replace("NIGHT_", "NIGHT");
}

static string TryGetInlineString(AssetTypeValueField field)
{
    try
    {
        return field.AsString;
    }
    catch
    {
        return string.Empty;
    }
}

static string TryFormatPrimitiveField(AssetTypeValueField? field)
{
    if (field is null)
        return "?";

    try
    {
        return field.TypeName switch
        {
            "string" => field.AsString,
            "int" => field.AsInt.ToString(CultureInfo.InvariantCulture),
            "SInt32" => field.AsInt.ToString(CultureInfo.InvariantCulture),
            "UInt8" => field.AsByte.ToString(CultureInfo.InvariantCulture),
            "bool" => field.AsBool.ToString(CultureInfo.InvariantCulture),
            _ => field.Value?.AsString ?? string.Empty,
        };
    }
    catch
    {
        return $"<{field.TypeName}>";
    }
}

static List<AssetTypeValueField> GetArrayChildren(AssetTypeValueField root, params string[] pathSegments)
{
    var current = root;
    foreach (var segment in pathSegments)
    {
        current = current.Get(segment);
    }

    return current.Get("Array").Children;
}

static bool TryResolveRonyTrack(string assetName, out string trackCode, out string trackName, out string clan)
{
    if (assetName.StartsWith("M_", StringComparison.OrdinalIgnoreCase))
    {
        trackCode = "M";
        trackName = "Padraic";
        clan = "Malkavian";
        return true;
    }

    if (assetName.StartsWith("R_", StringComparison.OrdinalIgnoreCase))
    {
        trackCode = "R";
        trackName = "Kali";
        clan = "Ravnos";
        return true;
    }

    trackCode = string.Empty;
    trackName = string.Empty;
    clan = string.Empty;
    return false;
}

static string ExtractRonyNight(string assetName)
{
    var match = Regex.Match(assetName, @"_(Night[A-Za-z0-9]+)_", RegexOptions.CultureInvariant);
    return match.Success ? match.Groups[1].Value : string.Empty;
}

static string InferRonyRouteGroup(string entryKey)
{
    if (entryKey.Contains("-MSQ2-", StringComparison.OrdinalIgnoreCase))
        return "MSQ2";

    if (entryKey.Contains("-MSQ-", StringComparison.OrdinalIgnoreCase))
        return "MSQ";

    return string.Empty;
}

static IEnumerable<string> CollectRonyLocalizationTerms(string bundlePath)
{
    var content = Encoding.ASCII.GetString(File.ReadAllBytes(bundlePath));
    var patterns = new[]
    {
        @"(?<![A-Za-z0-9_/\-])(?:UI|Menu|MainMenu|Journal|Glossary|Notifications|Controls|Dialogues|NightsDefinitions|Codex|Clues|Status|Prompt|Challenge|Map|Misc|NewGame|Contacts|WorldMapView)/(?:[A-Za-z0-9_\-]+/)*[A-Za-z0-9_\-]{2,}(?![A-Za-z0-9_/\-])",
        @"I2\.Loc",
        @"LocalizeTarget_[A-Za-z0-9_]+"
    };

    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var pattern in patterns)
    {
        foreach (Match match in Regex.Matches(content, pattern, RegexOptions.CultureInvariant))
        {
            if (seen.Add(match.Value))
                yield return match.Value;
        }
    }
}

static string BuildRonyAnalysisMarkdown(string gameRoot, string outputDir, int uiTermCount, int localizationCount)
{
    var builder = new StringBuilder();
    builder.AppendLine("# Reckoning of New York: analiza projektu tłumaczeniowego");
    builder.AppendLine();
    builder.AppendLine($"- Źródło gry: `{gameRoot}`");
    builder.AppendLine($"- Projekt roboczy: `{outputDir}`");
    builder.AppendLine("- Silnik: Unity IL2CPP z Addressables i asset bundle’ami.");
    builder.AppendLine("- Lokalizacja UI: I2 Localization (`LanguageSourceAsset` występuje w katalogu typów addressables).");
    builder.AppendLine("- Główne teksty gameplayowe siedzą w bundle’ach `dialogues`, `quests`, `gameplaysystems`, `mainmenusystems`, `ui`.");
    builder.AppendLine();
    builder.AppendLine("## Rozróżnienie ścieżek postaci");
    builder.AppendLine();
    builder.AppendLine("- To nie wygląda jak jeden system `male/female` w ramach wspólnego wiersza.");
    builder.AppendLine("- Gra ma dwie osobne ścieżki protagonisty:");
    builder.AppendLine("  - `M_` = Padraic / Malkavian");
    builder.AppendLine("  - `R_` = Kali / Ravnos");
    builder.AppendLine("- W polskim trzeba to traktować jako dwa rozdzielne strumienie treści, bo forma gramatyczna i część zawartości zależy od wybranej postaci.");
    builder.AppendLine();
    builder.AppendLine("## Co wyeksportowano");
    builder.AppendLine();
    builder.AppendLine("- `exports/dialogue_asset_manifest.csv`");
    builder.AppendLine("- `exports/quest_asset_manifest.csv`");
    builder.AppendLine("- `exports/characters.csv`");
    builder.AppendLine("- `exports/glossary_keys.csv`");
    builder.AppendLine("- `exports/journal_logbook_keys.csv`");
    builder.AppendLine("- `exports/journal_contacts.csv`");
    builder.AppendLine($"- `exports/ui_loc_terms.csv` ({uiTermCount} wykrytych terminów/kluczy)");
    builder.AppendLine();
    builder.AppendLine("## Stan");
    builder.AppendLine();
    builder.AppendLine("- Słownik, dziennik, kontakty i inwentarz ścieżek są gotowe do dalszej pracy terminologicznej.");
    builder.AppendLine("- Centralne źródło angielskich wartości UI i pełnych linii dialogowych wymaga jeszcze namierzenia konkretnego `LanguageSourceAsset` lub surowego payloadu drzew dialogowych.");
    builder.AppendLine("- Mimo tego obecny projekt już rozdziela materiał pod dwie ścieżki i przygotowuje bazę do spójnego tłumaczenia.");
    return builder.ToString();
}

static string BuildRonyReadmeMarkdown(int localizationCount)
{
    var builder = new StringBuilder();
    builder.AppendLine("# Reckoning of New York");
    builder.AppendLine();
    builder.AppendLine("Folder roboczy dla polonizacji `Vampire: The Masquerade - Reckoning of New York`.");
    builder.AppendLine();
    builder.AppendLine("## Zawartość");
    builder.AppendLine();
    builder.AppendLine("- `exports/`");
    builder.AppendLine("  - pliki CSV z inwentarzem ścieżek, słownika i dziennika");
    builder.AppendLine("- `notes/analysis.md`");
    builder.AppendLine("  - aktualny opis struktury gry, ścieżek protagonisty i ograniczeń eksportu");
    builder.AppendLine();
    builder.AppendLine("## Reguła robocza");
    builder.AppendLine();
    builder.AppendLine("- Traktować `M_` i `R_` jako dwa osobne strumienie tłumaczeniowe.");
    builder.AppendLine("- Nie mieszać form Padraica i Kali w jednym zestawie decyzji gramatycznych.");
    return builder.ToString();
}

static void DumpField(AssetTypeValueField field, int depth, int maxDepth)
{
    var indent = new string(' ', depth * 2);
    var valueSuffix = TryDescribeValue(field);
    Console.WriteLine($"{indent}{field.FieldName} ({field.TypeName}){valueSuffix}");

    if (depth >= maxDepth)
        return;

    foreach (var child in field.Children)
    {
        DumpField(child, depth + 1, maxDepth);
    }
}

static void SearchFieldRecursive(
    AssetTypeValueField field,
    string path,
    string pattern,
    List<(string Path, string Preview)> matches,
    int remainingHits)
{
    if (remainingHits <= 0)
        return;

    if (!string.IsNullOrWhiteSpace(field.FieldName) &&
        field.FieldName.IndexOf(pattern, StringComparison.OrdinalIgnoreCase) >= 0)
    {
        matches.Add((path, $"field:{field.FieldName}"));
        remainingHits--;
    }

    if (remainingHits > 0)
    {
        var preview = TryGetSearchPreview(field, pattern);
        if (preview is not null)
        {
            matches.Add((path, preview));
            remainingHits--;
        }
    }

    if (remainingHits <= 0)
        return;

    foreach (var child in field.Children)
    {
        var childPath = string.IsNullOrEmpty(path) ? child.FieldName : $"{path}.{child.FieldName}";
        SearchFieldRecursive(child, childPath, pattern, matches, remainingHits - matches.Count);
        if (matches.Count >= remainingHits)
            return;
    }
}

static string TryDescribeValue(AssetTypeValueField field)
{
    try
    {
        return field.TypeName switch
        {
            "string" => $" = {field.AsString}",
            "int" => $" = {field.AsInt}",
            "unsigned int" => $" = {field.AsUInt}",
            "SInt64" => $" = {field.AsLong}",
            "UInt8" => $" = {field.AsByte}",
            "float" => $" = {field.AsFloat}",
            _ when field.FieldName is "m_FileID" => $" = {field.AsInt}",
            _ when field.FieldName is "m_PathID" => $" = {field.AsLong}",
            _ => string.Empty
        };
    }
    catch
    {
        return string.Empty;
    }
}

static string? TryGetSearchPreview(AssetTypeValueField field, string pattern)
{
    try
    {
        if (field.TypeName != "string")
            return null;

        var value = field.AsString;
        if (string.IsNullOrWhiteSpace(value) ||
            value.IndexOf(pattern, StringComparison.OrdinalIgnoreCase) < 0)
        {
            return null;
        }

        value = value.Replace("\r", "\\r").Replace("\n", "\\n");
        if (value.Length > 140)
            value = value[..140] + "...";

        return $"value:{value}";
    }
    catch
    {
        return null;
    }
}

static string? TryGetString(AssetTypeValueField field, string childName)
{
    try
    {
        return field.Get(childName).AsString;
    }
    catch
    {
        return null;
    }
}

static int RunPlayerEngine(GameDef game, string gameRoot)
{
    // Coteries i Shadows: osobny jezyk "Polski" obok wbudowanych (tak jak robil
    // dotychczasowy launcher Coteries). Stara sciezka install-coteries podmieniala
    // francuski i nie moze byc uruchamiana z dwukliku.
    if (game == PlayerInstaller.Coteries) return SetupCoteriesNativePl(new[] { gameRoot });
    if (game == PlayerInstaller.Shadows) return SetupShadowsNativePl(new[] { gameRoot });
    if (game == PlayerInstaller.Reckoning) return SetupReckoningNativePl(new[] { gameRoot });
    Console.Error.WriteLine($"Nieznana gra: {game.Key}");
    return 1;
}

static int FinishInstaller(int exitCode, params string[] messageLines)
{
    Console.WriteLine("\n-------------------------------------------");
    foreach (var line in messageLines)
    {
        if (!string.IsNullOrWhiteSpace(line))
            Console.WriteLine(line);
    }

    if (InstallerSession.SuppressPause)
        return exitCode;

    Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
    if (!Console.IsInputRedirected)
        Console.ReadKey();

    return exitCode;
}

static IReadOnlyList<string> EnumerateInstallerResourceRoots()
{
    var results = new List<string>();
    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    void AddCandidate(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        var fullPath = Path.GetFullPath(path);
        if (!Directory.Exists(fullPath))
            return;

        if (seen.Add(fullPath))
            results.Add(fullPath);
    }

    // "dane" to nazwa uzywana w paczce dla gracza - obok pliku .exe ma stac katalog,
    // ktory nie kusi do klikania. "installer" zostaje dla starszych paczek Coteries
    // i Shadows, ktore tak maja ulozone pliki.
    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
    AddCandidate(baseDir);
    AddCandidate(Path.Combine(baseDir, "dane"));
    AddCandidate(Path.Combine(baseDir, "installer"));
    AddCandidate(Environment.CurrentDirectory);
    AddCandidate(Path.Combine(Environment.CurrentDirectory, "dane"));
    AddCandidate(Path.Combine(Environment.CurrentDirectory, "installer"));

    return results;
}

static string? FindInstallerResourceDirectory(params string[] relativeSegments)
{
    foreach (var root in EnumerateInstallerResourceRoots())
    {
        var candidate = root;
        foreach (var segment in relativeSegments)
            candidate = Path.Combine(candidate, segment);

        if (Directory.Exists(candidate))
            return candidate;
    }

    return null;
}

static string? FindInstallerResourceFile(params string[] relativeSegments)
{
    foreach (var root in EnumerateInstallerResourceRoots())
    {
        var candidate = root;
        foreach (var segment in relativeSegments)
            candidate = Path.Combine(candidate, segment);

        if (File.Exists(candidate))
            return candidate;
    }

    return null;
}

static string? TryResolveCoteriesGameRoot(string startPath)
{
    foreach (var candidate in EnumerateCandidateGameRoots(startPath, GetSupportedCoteriesRootDirectoryNames()))
    {
        if (Directory.Exists(Path.Combine(candidate, CoteriesDataDirName)))
            return candidate;
    }

    foreach (var candidate in GetRegistryInstallLocations("Coteries of New York"))
    {
        if (Directory.Exists(Path.Combine(candidate, CoteriesDataDirName)))
            return candidate;
    }

    return null;
}

static string? TryResolveShadowsGameRoot(string startPath)
{
    foreach (var candidate in EnumerateCandidateShadowsGameRoots(startPath))
    {
        if (IsValidShadowsGameRoot(candidate))
            return candidate;
    }

    foreach (var candidate in GetRegistryInstallLocations("Shadows of New York"))
    {
        if (IsValidShadowsGameRoot(candidate))
            return candidate;
    }

    return null;
}

static string? TryResolveReckoningGameRoot(string startPath)
{
    foreach (var candidate in EnumerateCandidateGameRoots(startPath, GetSupportedReckoningRootDirectoryNames()))
    {
        if (IsValidReckoningGameRoot(candidate))
            return candidate;
    }

    foreach (var candidate in GetRegistryInstallLocations("Reckoning of New York"))
    {
        if (IsValidReckoningGameRoot(candidate))
            return candidate;
    }

    return null;
}

static IEnumerable<string> GetRegistryInstallLocations(string titlePart)
{
    if (!OperatingSystem.IsWindows()) yield break;
    
    var knownAppIds = new List<string>();
    if (titlePart.Contains("Coteries", StringComparison.OrdinalIgnoreCase)) knownAppIds.Add("1096410");
    if (titlePart.Contains("Shadows", StringComparison.OrdinalIgnoreCase)) knownAppIds.Add("1279630");
    if (titlePart.Contains("Reckoning", StringComparison.OrdinalIgnoreCase)) knownAppIds.Add("2658720");

    var views = new[] { RegistryView.Registry32, RegistryView.Registry64 };
    foreach (var view in views)
    {
        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
        using var uninstallKey = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
        if (uninstallKey == null) continue;
        
        foreach (var subKeyName in uninstallKey.GetSubKeyNames())
        {
            using var appKey = uninstallKey.OpenSubKey(subKeyName);
            if (appKey == null) continue;
            
            var isTargetAppId = knownAppIds.Exists(id => subKeyName.Equals("Steam App " + id, StringComparison.OrdinalIgnoreCase));
            var displayName = appKey.GetValue("DisplayName") as string;
            var matchesName = !string.IsNullOrWhiteSpace(displayName) && displayName.Contains(titlePart, StringComparison.OrdinalIgnoreCase);
            
            if (isTargetAppId || matchesName)
            {
                var installLocation = appKey.GetValue("InstallLocation") as string;
                if (!string.IsNullOrWhiteSpace(installLocation))
                    yield return installLocation;
            }
        }
    }
}

static IReadOnlyList<string> EnumerateCandidateShadowsGameRoots(string startPath)
{
    var results = new List<string>();
    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    void AddCandidate(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        var fullPath = Path.GetFullPath(path);
        if (!Directory.Exists(fullPath))
            return;

        if (seen.Add(fullPath))
            results.Add(fullPath);
    }

    var current = Path.GetFullPath(startPath);
    AddCandidate(current);
    AddCandidate(Path.GetDirectoryName(current));

    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
    AddCandidate(baseDir);
    AddCandidate(Path.Combine(baseDir, "installer"));

    return results;
}

static bool IsValidShadowsGameRoot(string? candidate)
{
    if (string.IsNullOrWhiteSpace(candidate))
        return false;

    var fullPath = Path.GetFullPath(candidate);
    return File.Exists(Path.Combine(fullPath, ShadowsExeName)) &&
           Directory.Exists(Path.Combine(fullPath, ShadowsDataDirName));
}

static bool IsValidReckoningGameRoot(string? candidate)
{
    if (string.IsNullOrWhiteSpace(candidate))
        return false;

    var fullPath = Path.GetFullPath(candidate);
    if (!Directory.Exists(Path.Combine(fullPath, ReckoningDataDirName)))
        return false;

    // Nazwa pliku wykonywalnego bywa zapisana roznie wielkoscia liter, a przy
    // instalacjach z innych sklepow niz Steam potrafi sie roznic. Katalog _Data
    // juz potwierdzil, ze to Reckoning, wiec wystarczy JAKIKOLWIEK plik .exe
    // obok - inaczej odrzucalibysmy poprawna instalacje przez sama nazwe.
    if (File.Exists(Path.Combine(fullPath, ReckoningExeName)))
        return true;

    try
    {
        return Directory.EnumerateFiles(fullPath, "*.exe").Any();
    }
    catch (UnauthorizedAccessException) { return false; }
    catch (IOException) { return false; }
}

static IReadOnlyList<string> GetSupportedCoteriesRootDirectoryNames()
{
    return new[]
    {
        "Vampire The Masquerade - Coteries of New York",
        "Vampire The Masquerade Coteries of New York",
        "VtM Coteries of New York",
    };
}

static IReadOnlyList<string> GetSupportedReckoningRootDirectoryNames()
{
    return new[]
    {
        "Vampire The Masquerade - Reckoning of New York",
        "Vampire The Masquerade Reckoning of New York",
        "VtM Reckoning of New York",
    };
}

static IReadOnlyList<string> EnumerateCandidateGameRoots(string startPath, IReadOnlyList<string> knownDirectoryNames)
{
    var results = new List<string>();
    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    void AddCandidate(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        var fullPath = Path.GetFullPath(path);
        if (!Directory.Exists(fullPath))
            return;

        if (seen.Add(fullPath))
            results.Add(fullPath);
    }

    // Kolejnosc ma znaczenie: najpierw miejsca najblizsze, potem coraz dalsze.
    // Uzytkownik moze wrzucic paczke gdziekolwiek w drzewie katalogu gry
    // ("<gra>\Mody\Spolszczenie\"), wiec idziemy w gore az do korzenia dysku,
    // a nie tylko o jeden poziom. Kazdy kandydat i tak przechodzi pelna walidacje
    // (plik .exe gry + katalog _Data), wiec falszywe trafienie jest niemozliwe.
    var current = Path.GetFullPath(startPath);

    var ancestors = new List<string>();
    for (var dir = current; !string.IsNullOrWhiteSpace(dir); dir = Path.GetDirectoryName(dir))
        ancestors.Add(dir);

    foreach (var dir in ancestors)
    {
        AddCandidate(dir);
        foreach (var knownDirectoryName in knownDirectoryNames)
            AddCandidate(Path.Combine(dir, knownDirectoryName));
    }

    // Paczka moze tez lezec OBOK katalogu gry, ktory ktos przemianowal - wtedy
    // nazwa z listy nie pomoze. Zagladamy o jeden poziom w dol, w katalogu startowym
    // i u jego rodzica. Limit chroni przed katalogiem z tysiacami podfolderow.
    foreach (var dir in ancestors.Take(2))
    {
        try
        {
            foreach (var sub in Directory.EnumerateDirectories(dir).Take(300))
                AddCandidate(sub);
        }
        catch (UnauthorizedAccessException) { }
        catch (IOException) { }
    }

    return results;
}

static CoteriesPaths GetCoteriesPaths(string gameRootArg)
{
    var gameRoot = TryResolveCoteriesGameRoot(gameRootArg) ?? Path.GetFullPath(gameRootArg);
    var dataDir = Path.Combine(gameRoot, CoteriesDataDirName);
    var managedDir = Path.Combine(dataDir, "Managed");
    return new CoteriesPaths(
        gameRoot,
        dataDir,
        managedDir,
        Path.Combine(dataDir, "sharedassets0.assets"),
        Path.Combine(dataDir, "sharedassets1.assets"),
        Path.Combine(dataDir, "sharedassets2.assets"),
        Path.Combine(dataDir, "sharedassets3.assets"),
        Path.Combine(managedDir, "Assembly-CSharp-firstpass.dll"));
}

static ShadowsPaths GetShadowsPaths(string gameRootArg)
{
    var gameRoot = TryResolveShadowsGameRoot(gameRootArg) ?? Path.GetFullPath(gameRootArg);
    var dataDir = Path.Combine(gameRoot, ShadowsDataDirName);
    var managedDir = Path.Combine(dataDir, "Managed");
    return new ShadowsPaths(
        gameRoot,
        dataDir,
        managedDir,
        Path.Combine(dataDir, "sharedassets0.assets"),
        Path.Combine(dataDir, "sharedassets1.assets"),
        Path.Combine(dataDir, "sharedassets3.assets"),
        Path.Combine(managedDir, "Assembly-CSharp-firstpass.dll"));
}

static ReckoningPaths GetReckoningPaths(string gameRootArg)
{
    var gameRoot = TryResolveReckoningGameRoot(gameRootArg) ?? Path.GetFullPath(gameRootArg);
    var dataDir = Path.Combine(gameRoot, ReckoningDataDirName);
    var managedDir = Path.Combine(dataDir, "Managed");
    var bundlesDir = Path.Combine(dataDir, "StreamingAssets", "aa", "StandaloneWindows64");

    string? lifetimeBundlePath = null;
    string? uiBundlePath = null;
    if (Directory.Exists(bundlesDir))
    {
        lifetimeBundlePath = Directory.GetFiles(bundlesDir, "lifetimesystems_assets_all_*.bundle").FirstOrDefault();
        uiBundlePath = Directory.GetFiles(bundlesDir, "ui_assets_all_*.bundle").FirstOrDefault();
    }

    const string defaultLifetimeBundleName = "lifetimesystems_assets_all_de0d313fd467608f2da69af5093d8335.bundle";
    const string defaultUiBundleName = "ui_assets_all_6a3f74c2edec7d71d354e294d337918d.bundle";

    lifetimeBundlePath ??= Path.Combine(bundlesDir, defaultLifetimeBundleName);
    uiBundlePath ??= Path.Combine(bundlesDir, defaultUiBundleName);

    const string lifetimeAssetsName = "CAB-1337a86ca1a175fe7ef3c6248118d2ef";
    const string uiAssetsName = "CAB-d5810762ed36e61a0b864b6f1d9ac83f";
    const long i2LanguagesPathId = -5062665368034195929;

    return new ReckoningPaths(
        gameRoot,
        dataDir,
        managedDir,
        Path.Combine(gameRoot, "GameAssembly.dll"),
        bundlesDir,
        lifetimeBundlePath,
        uiBundlePath,
        Path.Combine(dataDir, "StreamingAssets", "aa", "catalog.json"),
        lifetimeAssetsName,
        uiAssetsName,
        i2LanguagesPathId);
}

static AssetsManager CreateManager(string? managedDir = null)
{
    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
    var manager = new AssetsManager();
    
    var tpkPath = FindInstallerResourceFile(".tools", "uabea", "classdata.tpk")
        ?? Path.Combine(baseDir, ".tools", "uabea", "classdata.tpk");

    using var tpkStream = File.OpenRead(tpkPath);
    manager.LoadClassPackage(tpkStream);
    manager.LoadClassDatabaseFromPackage("2019.4.2f1");
    manager.MonoTempGenerator = new MonoCecilTempGenerator(managedDir ?? Path.Combine(Environment.CurrentDirectory, ShadowsDataDirName, "Managed"));
    return manager;
}

static int ApplyTranslation(
    int conversationId,
    int entryId,
    string fieldKind,
    AssetTypeValueField fieldsArray,
    IReadOnlyDictionary<TranslationKey, string> translations)
{
    var applied = 0;
    applied += TryApply(fieldKind, "fr[Female]");
    applied += TryApply($"{fieldKind}-menu", "Menu Text fr[Female]");
    return applied;

    int TryApply(string keyKind, string targetFieldTitle)
    {
        var key = new TranslationKey(conversationId, entryId, keyKind);
        if (!translations.TryGetValue(key, out var polish) || string.IsNullOrWhiteSpace(polish))
            return 0;

        foreach (var field in fieldsArray.Children)
        {
            if (!field.Get("title").AsString.Equals(targetFieldTitle, StringComparison.OrdinalIgnoreCase))
                continue;

            field.Get("value").AsString = polish;
            return 1;
        }

        return 0;
    }
}

static Dictionary<TranslationKey, string> LoadTranslations(string csvPath)
{
    var map = new Dictionary<TranslationKey, string>();
    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0 ||
        !TryResolveTranslationCsvColumns(records[0], out var conversationIdIndex, out var entryIdIndex, out var fieldKindIndex, out _, out var polishIndex))
    {
        return map;
    }

    var requiredColumnIndex = Math.Max(Math.Max(conversationIdIndex, entryIdIndex), Math.Max(fieldKindIndex, polishIndex));
    foreach (var columns in records.Skip(1))
    {
        if (columns.Count <= requiredColumnIndex)
            continue;

        if (!int.TryParse(columns[conversationIdIndex], out var conversationId) ||
            !int.TryParse(columns[entryIdIndex], out var entryId))
        {
            continue;
        }

        var fieldKind = columns[fieldKindIndex];
        var polish = columns[polishIndex];
        if (string.IsNullOrWhiteSpace(polish))
            continue;

        map[new TranslationKey(conversationId, entryId, fieldKind)] = polish;
    }

    return map;
}

static List<TranslationCandidate> LoadTranslationCandidatesFromCsv(string csvPath)
{
    var rows = new List<TranslationCandidate>();
    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0 ||
        !TryResolveTranslationCsvColumns(records[0], out var conversationIdIndex, out var entryIdIndex, out var fieldKindIndex, out var englishIndex, out var polishIndex))
    {
        return rows;
    }

    var requiredColumnIndex = new[] { conversationIdIndex, entryIdIndex, fieldKindIndex, polishIndex }.Max();
    foreach (var columns in records.Skip(1))
    {
        if (columns.Count <= requiredColumnIndex ||
            !int.TryParse(columns[conversationIdIndex], out var conversationId) ||
            !int.TryParse(columns[entryIdIndex], out var entryId))
        {
            continue;
        }

        var fieldKind = columns[fieldKindIndex];
        if (string.IsNullOrWhiteSpace(fieldKind))
            continue;

        var english = englishIndex >= 0 && englishIndex < columns.Count ? columns[englishIndex] : string.Empty;
        var polish = columns[polishIndex];

        rows.Add(new TranslationCandidate(conversationId, entryId, fieldKind, english, polish));
    }

    return rows;
}

static Dictionary<TranslationKey, string> LoadScopedTranslations(string tsvPath)
{
    var map = new Dictionary<TranslationKey, string>();
    if (!File.Exists(tsvPath))
        return map;

    var lines = File.ReadLines(tsvPath, Encoding.UTF8)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .ToList();
    if (lines.Count == 0)
        return map;

    var header = ParseSimpleTsv(lines[0])
        .Select(NormalizeTsvCell)
        .ToArray();
    var conversationIdIndex = Array.FindIndex(header, value => string.Equals(value, "ConvID", StringComparison.OrdinalIgnoreCase));
    var entryIdIndex = Array.FindIndex(header, value => string.Equals(value, "EntryID", StringComparison.OrdinalIgnoreCase));
    var fieldKindIndex = Array.FindIndex(header, value => string.Equals(value, "FieldKind", StringComparison.OrdinalIgnoreCase));
    var keyIndex = Array.FindIndex(header, value => string.Equals(value, "klucz", StringComparison.OrdinalIgnoreCase));
    var polishIndex = Array.FindIndex(header, value => string.Equals(value, "Polish", StringComparison.OrdinalIgnoreCase));
    if ((conversationIdIndex < 0 || entryIdIndex < 0 || fieldKindIndex < 0) && keyIndex < 0)
        return map;
    if (polishIndex < 0)
        return map;

    var requiredColumnIndex = keyIndex >= 0
        ? Math.Max(keyIndex, polishIndex)
        : new[] { conversationIdIndex, entryIdIndex, fieldKindIndex, polishIndex }.Max();
    foreach (var line in lines.Skip(1))
    {
        var parts = ParseSimpleTsv(line);
        if (parts.Length <= requiredColumnIndex)
        {
            continue;
        }

        int conversationId;
        int entryId;
        string fieldKind;

        if (keyIndex >= 0)
        {
            if (!TryParseTranslationKey(parts[keyIndex], out conversationId, out entryId, out fieldKind))
                continue;
        }
        else
        {
            if (!int.TryParse(parts[conversationIdIndex], out conversationId) ||
                !int.TryParse(parts[entryIdIndex], out entryId))
            {
                continue;
            }

            fieldKind = NormalizeTsvCell(parts[fieldKindIndex]);
        }

        var polish = parts[polishIndex].Replace("\\n", "\n");
        if (string.IsNullOrWhiteSpace(fieldKind) || string.IsNullOrWhiteSpace(polish))
            continue;

        map[new TranslationKey(conversationId, entryId, fieldKind)] = polish;
    }

    return map;
}

static bool TryResolveTranslationCsvColumns(
    List<string> header,
    out int conversationIdIndex,
    out int entryIdIndex,
    out int fieldKindIndex,
    out int englishIndex,
    out int polishIndex)
{
    conversationIdIndex = Array.FindIndex(header.ToArray(), value => string.Equals(NormalizeTsvCell(value), "ConvID", StringComparison.OrdinalIgnoreCase));
    entryIdIndex = Array.FindIndex(header.ToArray(), value => string.Equals(NormalizeTsvCell(value), "EntryID", StringComparison.OrdinalIgnoreCase));
    fieldKindIndex = Array.FindIndex(header.ToArray(), value => string.Equals(NormalizeTsvCell(value), "FieldKind", StringComparison.OrdinalIgnoreCase));
    englishIndex = Array.FindIndex(header.ToArray(), value => string.Equals(NormalizeTsvCell(value), "English", StringComparison.OrdinalIgnoreCase));
    polishIndex = Array.FindIndex(header.ToArray(), value => string.Equals(NormalizeTsvCell(value), "Polish", StringComparison.OrdinalIgnoreCase));

    if (conversationIdIndex < 0) conversationIdIndex = 0;
    if (entryIdIndex < 0) entryIdIndex = 1;
    if (fieldKindIndex < 0) fieldKindIndex = 2;
    if (polishIndex < 0) polishIndex = header.Count >= 5 ? 4 : 3;

    return conversationIdIndex >= 0 &&
           entryIdIndex >= 0 &&
           fieldKindIndex >= 0 &&
           polishIndex >= 0;
}

static bool TryParseTranslationKey(string rawValue, out int conversationId, out int entryId, out string fieldKind)
{
    conversationId = -1;
    entryId = -1;
    fieldKind = string.Empty;

    var parts = NormalizeTsvCell(rawValue).Split(':', 3, StringSplitOptions.None);
    if (parts.Length != 3 ||
        !int.TryParse(parts[0], out conversationId) ||
        !int.TryParse(parts[1], out entryId))
    {
        return false;
    }

    fieldKind = parts[2];
    return !string.IsNullOrWhiteSpace(fieldKind);
}

static HashSet<TranslationKey> LoadOverrideKeys(string overridesPath)
{
    var set = new HashSet<TranslationKey>();
    if (!File.Exists(overridesPath))
        return set;

    foreach (var rawLine in File.ReadLines(overridesPath, Encoding.UTF8))
    {
        if (string.IsNullOrWhiteSpace(rawLine) || rawLine.StartsWith('#'))
            continue;

        var parts = rawLine.Split('\t', 4);
        if (parts.Length < 4 ||
            !int.TryParse(parts[0], out var conversationId) ||
            !int.TryParse(parts[1], out var entryId))
        {
            continue;
        }

        set.Add(new TranslationKey(conversationId, entryId, parts[2]));
    }

    return set;
}

static void MergeOverrideTranslations(Dictionary<TranslationKey, string> translations, string overridesPath)
{
    if (!File.Exists(overridesPath))
        return;

    foreach (var rawLine in File.ReadLines(overridesPath, Encoding.UTF8))
    {
        if (string.IsNullOrWhiteSpace(rawLine) || rawLine.StartsWith('#'))
            continue;

        var parts = rawLine.Split('\t');
        if (parts.Length < 4)
            continue;

        if (!int.TryParse(parts[0], out var conversationId) ||
            !int.TryParse(parts[1], out var entryId))
        {
            continue;
        }

        var fieldKind = parts[2];
        var polish = UnescapeOverrideText(parts[3]);
        if (string.IsNullOrWhiteSpace(polish))
            continue;

        translations[new TranslationKey(conversationId, entryId, fieldKind)] = polish;
    }
}

static Dictionary<string, string> BuildTranslationMemory(string csvPath, string overridesPath)
{
    var memory = new Dictionary<string, string>(StringComparer.Ordinal);

    foreach (var row in LoadMergedTranslations(csvPath, overridesPath))
    {
        var normalizedEnglish = NormalizeComparableText(row.English);
        var normalizedPolish = NormalizeComparableText(row.Polish);
        if (string.IsNullOrWhiteSpace(normalizedEnglish) || string.IsNullOrWhiteSpace(normalizedPolish))
            continue;

        memory[normalizedEnglish] = row.Polish;
    }

    return memory;
}

static List<ResolvedTranslation> LoadMergedTranslations(string csvPath, string overridesPath)
{
    var translations = LoadTranslations(csvPath);
    MergeOverrideTranslations(translations, overridesPath);
    var rows = new List<ResolvedTranslation>();

    foreach (var row in LoadTranslationCandidatesFromCsv(csvPath))
    {
        translations.TryGetValue(new TranslationKey(row.ConversationId, row.EntryId, row.FieldKind), out var polish);
        polish ??= row.Polish;

        if (!HasRealPolishTranslation(row.English, polish))
            continue;

        rows.Add(new ResolvedTranslation(row.ConversationId, row.EntryId, row.FieldKind, row.English, polish));
    }

    return rows;
}

static Dictionary<string, string> LoadLexiconMap(string lexiconPath)
{
    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    if (!File.Exists(lexiconPath))
        return map;

    foreach (var rawLine in File.ReadLines(lexiconPath, Encoding.UTF8))
    {
        var line = rawLine.Trim();
        if (!line.StartsWith('|') || !line.EndsWith('|'))
            continue;

        var cells = line.Split('|')
            .Select(cell => cell.Trim())
            .Where((_, index) => index > 0)
            .ToArray();

        if (cells.Length < 3)
            continue;

        var source = StripMarkdown(cells[0]);
        var target = StripMarkdown(cells[1]);
        if (string.IsNullOrWhiteSpace(source) ||
            string.IsNullOrWhiteSpace(target) ||
            source.StartsWith("---", StringComparison.Ordinal) ||
            source.Equals("Oryginał", StringComparison.OrdinalIgnoreCase) ||
            source.Equals("Termin / forma", StringComparison.OrdinalIgnoreCase) ||
            source.Equals("Element", StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        if (!map.ContainsKey(source))
            map[source] = target;
    }

    return map;
}

static string SuggestTranslation(
    string english,
    IReadOnlyDictionary<string, string> translationMemory,
    IReadOnlyDictionary<string, string> lexicon)
{
    var normalized = NormalizeComparableText(english);
    if (translationMemory.TryGetValue(normalized, out var exact))
        return exact;

    var suggestion = english;
    foreach (var pair in lexicon.OrderByDescending(item => item.Key.Length))
    {
        suggestion = ReplaceWholeWordCaseInsensitive(suggestion, pair.Key, pair.Value);
    }

    return NormalizeComparableText(suggestion).Equals(normalized, StringComparison.Ordinal) ? string.Empty : suggestion;
}

static string ReplaceWholeWordCaseInsensitive(string input, string source, string replacement)
{
    if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(source))
        return input;

    return Regex.Replace(
        input,
        $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(source)}(?![\p{{L}}\p{{N}}])",
        replacement,
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}

static bool ContainsWholeWord(string input, string term)
{
    if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(term))
        return false;

    return Regex.IsMatch(
        input,
        $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(term)}(?![\p{{L}}\p{{N}}])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}

static string StripMarkdown(string value)
{
    return value
        .Replace("`", string.Empty)
        .Trim();
}

static List<List<string>> ReadCsvRecords(string csvPath)
{
    using var reader = new StreamReader(csvPath, Encoding.UTF8, true);
    var records = new List<List<string>>();
    var currentRecord = new List<string>();
    var currentValue = new StringBuilder();
    var inQuotes = false;

    while (true)
    {
        var raw = reader.Read();
        if (raw == -1)
            break;

        var c = (char)raw;
        if (c == '"')
        {
            if (inQuotes && reader.Peek() == '"')
            {
                currentValue.Append('"');
                reader.Read();
            }
            else
            {
                inQuotes = !inQuotes;
            }
        }
        else if (c == ',' && !inQuotes)
        {
            currentRecord.Add(currentValue.ToString());
            currentValue.Clear();
        }
        else if ((c == '\n' || c == '\r') && !inQuotes)
        {
            if (c == '\r' && reader.Peek() == '\n')
                reader.Read();

            currentRecord.Add(currentValue.ToString());
            currentValue.Clear();

            if (currentRecord.Count > 1 || currentRecord[0].Length > 0)
                records.Add(currentRecord);

            currentRecord = new List<string>();
        }
        else
        {
            currentValue.Append(c);
        }
    }

    if (inQuotes)
        throw new InvalidDataException("CSV ended inside a quoted field.");

    if (currentValue.Length > 0 || currentRecord.Count > 0)
    {
        currentRecord.Add(currentValue.ToString());
        records.Add(currentRecord);
    }

    return records;
}

static int ApplyCoteriesTranslation(
    int conversationId,
    int entryId,
    string fieldKind,
    AssetTypeValueField fieldsArray,
    IReadOnlyDictionary<TranslationKey, string> translations,
    IReadOnlyDictionary<TranslationKey, string> maleVariantTranslations,
    IReadOnlyDictionary<TranslationKey, string> femaleVariantTranslations,
    bool mirrorFrenchSlot)
{
    var applied = 0;
    if (mirrorFrenchSlot)
    {
        // Legacy installer path: Polish rides on the French option, so keep FR and PL in sync using gendered splits.
        applied += TryApplyGendered(fieldKind, "fr[Female]", "fr[Male]", "fr");
        applied += TryApplyGendered($"{fieldKind}-menu", "Menu Text fr[Female]", "Menu Text fr[Male]", "Menu Text fr");
        applied += TryApplyGendered(fieldKind, "pl[Female]", "pl[Male]", "pl");
        applied += TryApplyGendered($"{fieldKind}-menu", "Menu Text pl[Female]", "Menu Text pl[Male]", "Menu Text pl");
    }
    else
    {
        // Native PL path: fill PL base plus gendered variants driven by protagonist scope files.
        applied += TryApplyGendered(fieldKind, "pl[Female]", "pl[Male]", "pl");
        applied += TryApplyGendered($"{fieldKind}-menu", "Menu Text pl[Female]", "Menu Text pl[Male]", "Menu Text pl");
    }

    return applied;

    int TryApply(string keyKind, params string[] targetFieldTitles)
    {
        var key = new TranslationKey(conversationId, entryId, keyKind);
        if (!translations.TryGetValue(key, out var polish) || string.IsNullOrWhiteSpace(polish))
            return 0;

        var updated = false;
        foreach (var targetFieldTitle in targetFieldTitles)
            updated |= TrySetFieldValue(fieldsArray, targetFieldTitle, polish);

        return updated ? 1 : 0;
    }

    int TryApplyGendered(string keyKind, string femaleFieldTitle, string maleFieldTitle, string fallbackFieldTitle)
    {
        var key = new TranslationKey(conversationId, entryId, keyKind);
        translations.TryGetValue(key, out var basePolish);
        femaleVariantTranslations.TryGetValue(key, out var femalePolish);
        maleVariantTranslations.TryGetValue(key, out var malePolish);

        if (string.IsNullOrWhiteSpace(femalePolish))
            femalePolish = basePolish;
        if (string.IsNullOrWhiteSpace(malePolish))
            malePolish = basePolish;

        var fallbackPolish = basePolish;
        if (string.IsNullOrWhiteSpace(fallbackPolish))
            fallbackPolish = !string.IsNullOrWhiteSpace(malePolish) ? malePolish : femalePolish;

        if (string.IsNullOrWhiteSpace(fallbackPolish) &&
            string.IsNullOrWhiteSpace(femalePolish) &&
            string.IsNullOrWhiteSpace(malePolish))
        {
            return 0;
        }

        var updated = false;
        if (!string.IsNullOrWhiteSpace(femalePolish))
            updated |= TrySetFieldValue(fieldsArray, femaleFieldTitle, femalePolish);
        if (!string.IsNullOrWhiteSpace(malePolish))
            updated |= TrySetFieldValue(fieldsArray, maleFieldTitle, malePolish);
        if (!string.IsNullOrWhiteSpace(fallbackPolish))
            updated |= TrySetFieldValue(fieldsArray, fallbackFieldTitle, fallbackPolish);

        return updated ? 1 : 0;
    }
}

static int ApplyShadowsTranslationNativePl(
    int conversationId,
    int entryId,
    string fieldKind,
    AssetTypeValueField fieldsArray,
    IReadOnlyDictionary<TranslationKey, string> translations)
{
    var applied = 0;
    applied += TryApplyFemaleOnly(fieldKind, "pl[Female]", "pl", "fr[Female]", "en-us");
    applied += TryApplyFemaleOnly($"{fieldKind}-menu", "Menu Text pl[Female]", "Menu Text pl", "Menu Text fr[Female]", "Menu Text en-us");
    return applied;

    int TryApplyFemaleOnly(string keyKind, string femaleFieldTitle, string fallbackFieldTitle, params string[] templateFieldTitles)
    {
        var key = new TranslationKey(conversationId, entryId, keyKind);
        if (!translations.TryGetValue(key, out var polish) || string.IsNullOrWhiteSpace(polish))
            return 0;

        var updated = false;
        updated |= TrySetOrAddFieldValue(fieldsArray, femaleFieldTitle, polish, templateFieldTitles);
        updated |= TrySetOrAddFieldValue(fieldsArray, fallbackFieldTitle, polish, templateFieldTitles);
        return updated ? 1 : 0;
    }
}

static int PatchCoteriesNativePlFonts(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-coteries-native-pl-fonts <coteries-game-root>");
        return 1;
    }

    var paths = GetCoteriesPaths(args[0]);
    ApplyCoteriesPolishFontSupport(paths);
    return 0;
}

static int InspectCoteriesCredits(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: inspect-coteries-credits <coteries-game-root>");
        return 1;
    }

    var paths = GetCoteriesPaths(args[0]);
    var levelPath = Path.Combine(paths.DataDir, "level6");
    if (!TryFindCoteriesCreditsText(levelPath, out _, out var currentText))
    {
        Console.Error.WriteLine("Could not find Coteries credits text in level6.");
        return 1;
    }

    var preview = string.Join(
        Environment.NewLine,
        currentText.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').Take(20));
    Console.WriteLine(preview);
    return 0;
}

static int PatchCoteriesCredits(string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: patch-coteries-credits <coteries-game-root>");
        return 1;
    }

    var paths = GetCoteriesPaths(args[0]);
    var translationDir = GetCoteriesTranslationDir(args[0]);
    var creditsPath = Path.Combine(translationDir, "coteries_credits_pl.txt");
    if (!File.Exists(creditsPath))
    {
        Console.Error.WriteLine($"Missing credits payload: {creditsPath}");
        return 1;
    }

    var replacementText = File.ReadAllText(creditsPath, Encoding.UTF8);
    var levelPath = Path.Combine(paths.DataDir, "level6");
    if (!TryPatchCoteriesCreditsText(levelPath, replacementText))
    {
        Console.Error.WriteLine("Could not patch Coteries credits text in level6.");
        return 1;
    }

    Console.WriteLine($"Updated Coteries credits in: {levelPath}");
    return 0;
}

static bool TryFindCoteriesCreditsText(
    string levelPath,
    out long pathId,
    out string currentText)
{
    pathId = 0;
    currentText = string.Empty;

    var bytes = File.ReadAllBytes(levelPath);
    if (!TryLocateCoteriesCreditsBlock(bytes, out var start, out var length))
        return false;

    pathId = start;
    currentText = Encoding.UTF8.GetString(bytes, start, length);
    return true;
}

static bool TryPatchCoteriesCreditsText(string levelPath, string replacementText)
{
    var bytes = File.ReadAllBytes(levelPath);
    if (!TryLocateCoteriesCreditsBlock(bytes, out var start, out var length))
        return false;

    var replacementBytes = Encoding.UTF8.GetBytes(replacementText);
    if (replacementBytes.Length > length)
    {
        Console.Error.WriteLine(
            $"Credits payload is too large for level6 block: {replacementBytes.Length} bytes > {length} bytes.");
        return false;
    }

    Buffer.BlockCopy(replacementBytes, 0, bytes, start, replacementBytes.Length);

    var padLength = length - replacementBytes.Length;
    if (padLength > 0)
    {
        var padBytes = BuildCreditsPadding(padLength);
        Buffer.BlockCopy(padBytes, 0, bytes, start + replacementBytes.Length, padLength);
    }

    // Kopia oryginalu tylko raz - nadpisanie przy ponownym uruchomieniu zapisaloby
    // w .bak juz zalatany plik i odebralo mozliwosc powrotu do oryginalu.
    if (!File.Exists(levelPath + ".bak"))
        File.Copy(levelPath, levelPath + ".bak");
    File.WriteAllBytes(levelPath, bytes);
    return true;
}

static bool TryLocateCoteriesCreditsBlock(byte[] bytes, out int start, out int length)
{
    start = -1;
    length = 0;

    var marker = Encoding.UTF8.GetBytes("VAMPIRE: THE MASQUERADE - COTERIES OF NEW YORK");
    start = FindBytes(bytes, marker);
    if (start < 0)
        return false;

    var end = start;
    while (end < bytes.Length && bytes[end] != 0)
        end++;

    length = end - start;
    return length > 0;
}

static int FindBytes(byte[] haystack, byte[] needle)
{
    if (needle.Length == 0 || haystack.Length < needle.Length)
        return -1;

    for (var i = 0; i <= haystack.Length - needle.Length; i++)
    {
        var matched = true;
        for (var j = 0; j < needle.Length; j++)
        {
            if (haystack[i + j] == needle[j])
                continue;

            matched = false;
            break;
        }

        if (matched)
            return i;
    }

    return -1;
}

static byte[] BuildCreditsPadding(int length)
{
    var padding = new byte[length];
    for (var i = 0; i < length; i++)
        padding[i] = (byte)' ';

    return padding;
}

static void ApplyCoteriesPolishFontSupport(CoteriesPaths paths)
{
    RepairTmpFontSource(paths.SharedAssets0Path, CoteriesPtSansRegularSdfPathId, CoteriesPtSansRegularFontPathId, true, paths.ManagedDir);
    RepairTmpFontSource(paths.SharedAssets0Path, CoteriesOrkneyLightSdfPathId, CoteriesOrkneyLightFontPathId, true, paths.ManagedDir);
    AddTmpFontFallback(paths.SharedAssets0Path, CoteriesOrkneyLightSdfPathId, CoteriesOrkneyLightFontPathId, CoteriesPtSansRegularSdfPathId, paths.ManagedDir);
    PatchFontSet(paths.SharedAssets0Path, CoteriesGandhiRegularFontSetPathId, CoteriesPtSansRegularFontPathId, CoteriesPtSansRegularSdfPathId, paths.ManagedDir);
    PatchFontSet(paths.SharedAssets0Path, CoteriesFontsSetShadowsOrkneyRegularPathId, CoteriesPtSansRegularFontPathId, CoteriesPtSansRegularSdfPathId, paths.ManagedDir);
    PatchTmpComponentFont(paths.SharedAssets1Path, CoteriesResponseButtonLabelPathId, CoteriesPtSansRegularSdfPathId, paths.ManagedDir);
}

static bool TrySetFieldValue(AssetTypeValueField fieldsArray, string targetFieldTitle, string value)
{
    foreach (var field in fieldsArray.Children)
    {
        if (!field.Get("title").AsString.Equals(targetFieldTitle, StringComparison.OrdinalIgnoreCase))
            continue;

        field.Get("value").AsString = value;
        return true;
    }

    return false;
}

static bool TrySetOrAddFieldValue(
    AssetTypeValueField fieldsArray,
    string targetFieldTitle,
    string value,
    params string[] templateFieldTitles)
{
    if (TrySetFieldValue(fieldsArray, targetFieldTitle, value))
        return true;

    var templateField = fieldsArray.Children.FirstOrDefault(field =>
    {
        var title = field.Get("title").AsString;
        return templateFieldTitles.Any(template => title.Equals(template, StringComparison.OrdinalIgnoreCase));
    });

    if (templateField is null)
        return false;

    var insertedField = CreateLocalizedDialogueField(templateField, targetFieldTitle, value);
    var templateIndex = fieldsArray.Children.IndexOf(templateField);
    if (templateIndex >= 0)
        fieldsArray.Children.Insert(templateIndex + 1, insertedField);
    else
        fieldsArray.Children.Add(insertedField);

    return true;
}

static AssetTypeValueField CreateLocalizedDialogueField(AssetTypeValueField templateField, string title, string value)
{
    var clone = CloneFieldTree(templateField);
    clone.Get("title").AsString = title;
    clone.Get("value").AsString = value;
    return clone;
}

static AssetTypeValueField CloneFieldTree(AssetTypeValueField sourceField)
{
    if (sourceField.Children.Count == 0)
        return CreatePrimitiveClone(sourceField);

    return new AssetTypeValueField
    {
        TemplateField = sourceField.TemplateField,
        Value = new AssetTypeValue(false),
        Children = sourceField.Children.Select(CloneFieldTree).ToList(),
        IsDummy = sourceField.IsDummy
    };
}

static AssetTypeValueField CreatePrimitiveClone(AssetTypeValueField sourceField)
{
    return sourceField.TypeName switch
    {
        "string" => CreatePrimitiveField(sourceField.TemplateField, sourceField.AsString),
        "int" => CreatePrimitiveField(sourceField.TemplateField, sourceField.AsInt),
        "unsigned int" => CreatePrimitiveField(sourceField.TemplateField, sourceField.AsUInt),
        "SInt64" => CreatePrimitiveField(sourceField.TemplateField, sourceField.AsLong),
        "UInt8" => CreatePrimitiveField(sourceField.TemplateField, sourceField.AsByte),
        "float" => CreatePrimitiveField(sourceField.TemplateField, sourceField.AsFloat),
        _ => CreatePrimitiveField(sourceField.TemplateField, sourceField.Value?.AsString ?? string.Empty)
    };
}

static AssetTypeValueField CreatePrimitiveField(AssetTypeTemplateField templateField, object value)
{
    return new AssetTypeValueField
    {
        TemplateField = templateField,
        Value = value switch
        {
            int intValue => new AssetTypeValue(intValue),
            uint uintValue => new AssetTypeValue(uintValue),
            long longValue => new AssetTypeValue(longValue),
            byte byteValue => new AssetTypeValue(byteValue),
            bool boolValue => new AssetTypeValue(boolValue),
            float floatValue => new AssetTypeValue(floatValue),
            string stringValue => new AssetTypeValue(stringValue),
            _ => new AssetTypeValue(value.ToString() ?? string.Empty)
        },
        Children = new List<AssetTypeValueField>(),
        IsDummy = false
    };
}

static void PatchAssetStringField(string assetPath, long pathId, string fieldName, string value, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == pathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get(fieldName).AsString = value;

    SaveModifiedAsset(manager, file, info, root, assetPath);
}

static HashSet<TranslationKey> LoadTranslatedKeysFromCsv(string csvPath)
{
    var set = new HashSet<TranslationKey>();
    if (!File.Exists(csvPath))
        return set;

    var records = ReadCsvRecords(csvPath);
    if (records.Count == 0 ||
        !TryResolveTranslationCsvColumns(records[0], out var conversationIdIndex, out var entryIdIndex, out var fieldKindIndex, out var englishIndex, out var polishIndex))
    {
        return set;
    }

    var requiredColumnIndex = Math.Max(Math.Max(conversationIdIndex, entryIdIndex), Math.Max(fieldKindIndex, polishIndex));
    foreach (var columns in records.Skip(1))
    {
        if (columns.Count <= requiredColumnIndex)
            continue;

        if (!int.TryParse(columns[conversationIdIndex], out var conversationId) ||
            !int.TryParse(columns[entryIdIndex], out var entryId))
        {
            continue;
        }

        var polish = columns[polishIndex];
        if (string.IsNullOrWhiteSpace(polish))
            continue;

        if (englishIndex >= 0 && englishIndex < columns.Count &&
            !string.IsNullOrWhiteSpace(columns[englishIndex]) &&
            !HasRealPolishTranslation(columns[englishIndex], polish))
        {
            continue;
        }

        set.Add(new TranslationKey(conversationId, entryId, columns[fieldKindIndex]));
    }

    return set;
}

static void RenameLanguageAsset(string assetPath, long languagePathId, string assetName, string optionName, string languageTag, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == languagePathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    if (TryGetField(root, "m_Name") is { } unityName)
        unityName.AsString = assetName;
    else if (TryGetField(root, "name") is { } plainName)
        plainName.AsString = assetName;

    root.Get("languageOptionName").AsString = optionName;
    root.Get("languageTag").AsString = languageTag;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Updated language asset in: {assetPath}");
}



static void RepairTmpFontSource(string assetPath, long fontAssetPathId, long sourceFontPathId, bool makeDynamic, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == fontAssetPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
    root.Get("m_SourceFontFile").Get("m_PathID").AsLong = sourceFontPathId;
    if (makeDynamic)
        root.Get("m_AtlasPopulationMode").AsInt = 1;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Repaired TMP source font {fontAssetPathId} in: {assetPath}");
}

static void AddTmpFontFallback(string assetPath, long fontAssetPathId, long sourceFontPathId, long fallbackFontPathId, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == fontAssetPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_SourceFontFile").Get("m_FileID").AsInt = 0;
    root.Get("m_SourceFontFile").Get("m_PathID").AsLong = sourceFontPathId;
    root.Get("m_FallbackFontAssetTable").Get("Array").Children = new List<AssetTypeValueField>
    {
        CreateTmpFontPPtr(fallbackFontPathId)
    };
    root.Get("fallbackFontAssets").Get("Array").Children = new List<AssetTypeValueField>
    {
        CreateTmpFontPPtr(fallbackFontPathId)
    };

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Added fallback font {fallbackFontPathId} to TMP asset {fontAssetPathId} in: {assetPath}");
}

static void AddLegacyFontFallback(string assetPath, long fontPathId, long fallbackFontPathId)
{
    var manager = CreateManager();
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == fontPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_FallbackFonts").Get("Array").Children = new List<AssetTypeValueField>
    {
        CreateFontPPtr(fallbackFontPathId)
    };

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Added fallback font {fallbackFontPathId} to legacy font {fontPathId} in: {assetPath}");
}

static void PatchFontSet(string assetPath, long fontSetPathId, long euFontPathId, long euTmpFontPathId, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == fontSetPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("fontSet").Get("euFont").Get("m_FileID").AsInt = 0;
    root.Get("fontSet").Get("euFont").Get("m_PathID").AsLong = euFontPathId;
    root.Get("fontSet").Get("euTMPFont").Get("m_FileID").AsInt = 0;
    root.Get("fontSet").Get("euTMPFont").Get("m_PathID").AsLong = euTmpFontPathId;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched font set {fontSetPathId} in: {assetPath}");
}

static void PatchTmpComponentFont(string assetPath, long componentPathId, long fontAssetPathId, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == componentPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_fontAsset").Get("m_FileID").AsInt = 4;
    root.Get("m_fontAsset").Get("m_PathID").AsLong = fontAssetPathId;
    root.Get("m_sharedMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_sharedMaterial").Get("m_PathID").AsLong = 0;
    root.Get("m_fontMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_fontMaterial").Get("m_PathID").AsLong = 0;
    root.Get("m_baseMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_baseMaterial").Get("m_PathID").AsLong = 0;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched TMP component {componentPathId} in: {assetPath}");
}

static void PatchTmpComponentFontExternal(string assetPath, long componentPathId, int fileId, long fontAssetPathId, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == componentPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_fontAsset").Get("m_FileID").AsInt = fileId;
    root.Get("m_fontAsset").Get("m_PathID").AsLong = fontAssetPathId;
    root.Get("m_sharedMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_sharedMaterial").Get("m_PathID").AsLong = 0;
    root.Get("m_fontMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_fontMaterial").Get("m_PathID").AsLong = 0;
    root.Get("m_baseMaterial").Get("m_FileID").AsInt = 0;
    root.Get("m_baseMaterial").Get("m_PathID").AsLong = 0;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched TMP component {componentPathId} to external font in: {assetPath}");
}

static void PatchLegacyTextComponentFont(string assetPath, long componentPathId, long fontPathId, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == componentPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_FontData").Get("m_Font").Get("m_FileID").AsInt = 4;
    root.Get("m_FontData").Get("m_Font").Get("m_PathID").AsLong = fontPathId;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched legacy Text component {componentPathId} in: {assetPath}");
}

static void PatchLegacyTextComponentFontExternal(string assetPath, long componentPathId, int fileId, long fontPathId, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == componentPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get("m_FontData").Get("m_Font").Get("m_FileID").AsInt = fileId;
    root.Get("m_FontData").Get("m_Font").Get("m_PathID").AsLong = fontPathId;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched legacy Text component {componentPathId} to external file {fileId}:{fontPathId} in: {assetPath}");
}

static void PatchIntField(string assetPath, long componentPathId, string fieldName, int value, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == componentPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get(fieldName).AsInt = value;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched int field {fieldName} on {componentPathId} in: {assetPath}");
}

static void PatchByteField(string assetPath, long componentPathId, string fieldName, byte value, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == componentPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    root.Get(fieldName).AsByte = value;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched byte field {fieldName} on {componentPathId} in: {assetPath}");
}

static void PatchRectTransformAnchoredX(string assetPath, long componentPathId, float anchoredX, string managedDir)
{
    var manager = CreateManager(managedDir);
    var inst = manager.LoadAssetsFile(assetPath, false);
    var file = inst.file;
    var info = file.AssetInfos.First(a => a.PathId == componentPathId);
    var root = manager.GetExtAsset(inst, 0, info.PathId, false, AssetReadFlags.None).baseField!;

    var anchoredPosition = root.Get("m_AnchoredPosition");
    var localPosition = root.Get("m_LocalPosition");
    var currentAnchoredX = anchoredPosition.Get("x").AsFloat;
    var delta = anchoredX - currentAnchoredX;

    anchoredPosition.Get("x").AsFloat = anchoredX;
    localPosition.Get("x").AsFloat += delta;

    SaveModifiedAsset(manager, file, info, root, assetPath);
    Console.WriteLine($"Patched RectTransform {componentPathId} anchored X to {anchoredX} in: {assetPath}");
}

static AssetTypeValueField? TryGetField(AssetTypeValueField root, string fieldName)
{
    try
    {
        return root.Get(fieldName);
    }
    catch
    {
        return null;
    }
}

static void SaveModifiedAsset(
    AssetsManager manager,
    AssetsFile file,
    AssetFileInfo info,
    AssetTypeValueField root,
    string assetPath)
{
    var backupPath = assetPath + ".bak";
    if (!File.Exists(backupPath))
        File.Copy(assetPath, backupPath);

    var tempPath = assetPath + ".tmp";
    using (var writer = new AssetsFileWriter(tempPath))
    {
        file.Write(writer, 0, new List<AssetsReplacer>
        {
            new AssetsReplacerFromMemory(file, info, root)
        }, manager.ClassDatabase);
    }

    manager.UnloadAll(true);
    File.Copy(tempPath, assetPath, true);
    File.Delete(tempPath);
}

static void WriteCsvRow(StreamWriter writer, params string[] values)
{
    writer.WriteLine(string.Join(",", values.Select(EscapeCsv)));
}

static bool HasRealPolishTranslation(string english, string polish)
{
    if (string.IsNullOrWhiteSpace(polish))
        return false;

    return !NormalizeComparableText(english).Equals(NormalizeComparableText(polish), StringComparison.Ordinal);
}

static string NormalizeComparableText(string value)
{
    return value.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
}

static string UnescapeOverrideText(string value)
{
    return value
        .Replace("\\r", "\r")
        .Replace("\\n", "\n");
}

static string EscapeCsv(string value)
{
    if (value.Contains('"'))
        value = value.Replace("\"", "\"\"");

    if (value.IndexOfAny([',', '"', '\r', '\n']) >= 0)
        return $"\"{value}\"";

    return value;
}

static string SanitizeFileName(string value)
{
    var invalidChars = Path.GetInvalidFileNameChars();
    return string.Concat(value.Select(c => invalidChars.Contains(c) ? '_' : c));
}

static int UnknownCommand(string command)
{
    Console.Error.WriteLine($"Unknown command: {command}");
    PrintUsage();
    return 1;
}

static void PrintUsage()
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- export-sony");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- install-shadows [shadows-game-root]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- setup-shadows-native-pl <shadows-game-root> [option-name]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- export-coteries <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- init-coteries-polish <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- add-coteries-polish-option <coteries-game-root> [option-name] [content-source]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- enable-coteries-native-pl-option <coteries-game-root> [native-pl-option-name] [legacy-fr-option-name]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- setup-coteries-native-pl <coteries-game-root> [option-name]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-optionpicker-runtime-options <game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- inspect-coteries-settings-menu <coteries-game-root> [output-md]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- import-coteries <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- import-coteries-native-pl <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- missing-coteries [ConvID] [Limit]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- next-batch-coteries [Limit] [ConversationCount] [OutputTsv]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- validate-coteries-lexicon [Limit] [OutputTsv]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- checkpoint-coteries <coteries-game-root> [Label]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-coteries-hardcoded-ui <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-coteries-sharedassets2-fallbacks <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-coteries-menu-ui-pl <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-coteries-google2u-pl <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- inspect-coteries-credits <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-coteries-credits <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-coteries-native-pl-fonts <coteries-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- rename-french");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- swap-response-font");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-shadows-menu-ui-fr [shadows-game-root]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-shadows-menu-ui-pl <shadows-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-shadows-google2u-fr [shadows-game-root]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-shadows-google2u-pl <shadows-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-shadows-journal-fonts");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-shadows-journal-components");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- patch-shadows-journal-receiver");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- import-sony");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- import-sony-native-pl <shadows-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- setup-reckoning-native-pl <reckoning-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- import-reckoning-native-pl <reckoning-game-root>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- missing-sony [ConvID] [Limit]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- dump-asset-names <asset-file> [name-filter]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- dump-asset-fields <asset-file> <path-id>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- dump-enum-values <assembly-path> <enum-name-fragment>");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- inspect-coteries-language-setup <coteries-game-root> [output-md]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- prepare-rony-project <rony-game-root> [output-dir]");
    Console.WriteLine("  dotnet run --project tools\\LocalizationTool -- search-bundle-asset-fields <bundle-file> <assets-file-in-bundle> <pattern> [max-hits]");
}

internal sealed record LocalizationField(string Title, string Value);
internal sealed record TranslationKey(int ConversationId, int EntryId, string FieldKind);
internal sealed record TranslationRow(int ConversationId, int EntryId, string FieldKind, string English);
internal sealed record TranslationCandidate(int ConversationId, int EntryId, string FieldKind, string English, string Polish);
internal sealed record ResolvedTranslation(int ConversationId, int EntryId, string FieldKind, string English, string Polish);
internal sealed record BatchSuggestion(int ConversationId, int EntryId, string FieldKind, string English, string SuggestedPolish, string Notes);
internal sealed record LexiconWarning(int ConversationId, int EntryId, string FieldKind, string SourceTerm, string PreferredPolish, string English, string Polish);
internal sealed record RonyLocalizationEntry(string Term, string Category, IReadOnlyDictionary<string, string> Values)
{
    public string GetValue(string languageName) => Values.TryGetValue(languageName, out var value) ? value : string.Empty;
}
internal sealed record CoteriesLanguageCodeInfo(
    IReadOnlyList<string> EnumValues,
    IReadOnlyList<string> FixedLanguageFields,
    IReadOnlyList<string> GetLanguagesOrder,
    IReadOnlyList<string> SystemLanguageStrings,
    bool HasGetTextPl,
    bool HandlesPolishSystemLanguage);
internal sealed record LanguageAssetScan(string FileName, long PathId, string Name, string OptionName, string Tag, string EnumValue, string Gendered);
internal sealed record TranslationManagerAssetScan(
    string FileName,
    long PathId,
    string CurrentSelectedLanguage,
    IReadOnlyList<string> SerializedLanguages,
    IReadOnlyList<string> TopLevelFields,
    IReadOnlyList<string> FixedLanguageRefs);
internal sealed record SwitchLanguageSettingScan(string FileName, long PathId, string LanguageId, string TitleName);
internal sealed record XboxSupportedLanguageScan(string FileName, long PathId, string Name, IReadOnlyList<string> Entries);
internal sealed record MonoScriptAssetScan(long PathId, string AssetFileName, string Name, string ClassName, string AssemblyName);
internal sealed record MonoBehaviourScriptInstanceScan(string FileName, long PathId, string ScriptName, string ScriptAssembly, string ScriptAssetFile);
internal sealed record RonyFlowAssetRow(string TrackCode, string TrackName, string Clan, string Night, string AssetName, long PathId);
internal sealed record SettingsMenuInspection(string AssetFileName, long PathId, string GameObjectName, IReadOnlyList<SettingsMenuPickerInspection> Pickers);
internal sealed record SettingsMenuPickerInspection(
    string FieldName,
    string Reference,
    string TargetGameObject,
    string TargetScript,
    string OptionsCount,
    string TextIdCount,
    string Sample,
    string TextLabelReference,
    string TextLabelObject,
    string HighlightReference,
    string CurrentOption);
internal sealed record CoteriesPaths(string GameRoot, string DataDir, string ManagedDir, string SharedAssets0Path, string SharedAssets1Path, string SharedAssets2Path, string SharedAssets3Path, string FirstpassAssemblyPath);
internal sealed record ShadowsPaths(string GameRoot, string DataDir, string ManagedDir, string SharedAssets0Path, string SharedAssets1Path, string SharedAssets3Path, string FirstpassAssemblyPath);
internal sealed record ReckoningPaths(string GameRoot, string DataDir, string ManagedDir, string GameAssemblyPath, string BundlesDir, string LifetimeBundlePath, string UiBundlePath, string CatalogPath, string LifetimeAssetsName, string UiAssetsName, long I2LanguagesPathId);
