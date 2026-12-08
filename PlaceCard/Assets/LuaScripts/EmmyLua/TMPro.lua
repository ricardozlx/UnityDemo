--[[
    EmmyLua 类型存根：TextMeshPro。
    仅用于 IDE 补全，不参与运行。

    本项目文本组件统一使用 TMP，GoTable 里别名 text 会优先生成：
        ---@field text_title TMPro.TextMeshProUGUI
    因此这里声明了 TMP_Text / TextMeshProUGUI 的常用字段与方法。
]]

-- =====================================================================
-- 枚举
-- =====================================================================

---@class TMPro.TextAlignmentOptions
local TextAlignmentOptions = {}
TextAlignmentOptions.TopLeft = 257
TextAlignmentOptions.Top = 258
TextAlignmentOptions.TopRight = 260
TextAlignmentOptions.TopJustified = 264
TextAlignmentOptions.Left = 513
TextAlignmentOptions.Center = 514
TextAlignmentOptions.Right = 516
TextAlignmentOptions.Justified = 520
TextAlignmentOptions.BottomLeft = 1025
TextAlignmentOptions.Bottom = 1026
TextAlignmentOptions.BottomRight = 1028
TextAlignmentOptions.BottomJustified = 1032
TextAlignmentOptions.BaselineLeft = 2049
TextAlignmentOptions.Baseline = 2050
TextAlignmentOptions.BaselineRight = 2052
TextAlignmentOptions.BaselineJustified = 2056
TextAlignmentOptions.MidlineLeft = 4097
TextAlignmentOptions.Midline = 4098
TextAlignmentOptions.MidlineRight = 4100
TextAlignmentOptions.MidlineJustified = 4104
TextAlignmentOptions.CaplineLeft = 8193
TextAlignmentOptions.Capline = 8194
TextAlignmentOptions.CaplineRight = 8196
TextAlignmentOptions.CaplineJustified = 8200

---@class TMPro.FontStyles
local FontStyles = {}
FontStyles.Normal = 0
FontStyles.Bold = 1
FontStyles.Italic = 2
FontStyles.Underline = 4
FontStyles.LowerCase = 8
FontStyles.UpperCase = 16
FontStyles.SmallCaps = 32
FontStyles.Strikethrough = 64
FontStyles.Superscript = 128
FontStyles.Subscript = 256
FontStyles.Highlight = 512

---@class TMPro.TextOverflowModes
local TextOverflowModes = {}
TextOverflowModes.Overflow = 0
TextOverflowModes.Ellipsis = 1
TextOverflowModes.Masking = 2
TextOverflowModes.Truncate = 3
TextOverflowModes.ScrollRect = 4
TextOverflowModes.Page = 5
TextOverflowModes.Linked = 6

---@class TMPro.TextWrappingModes
local TextWrappingModes = {}
TextWrappingModes.NoWrap = 0
TextWrappingModes.Normal = 1
TextWrappingModes.PreserveWhitespace = 2
TextWrappingModes.PreserveWhitespaceNoWrap = 3

-- =====================================================================
-- 字体资源
-- =====================================================================

---@class TMPro.TMP_Asset: UnityEngine.Object
local TMP_Asset = {}

---@class TMPro.TMP_FontAsset: TMPro.TMP_Asset
---@field material UnityEngine.Material
---@field atlasTexture UnityEngine.Texture2D
---@field atlasTextures UnityEngine.Texture2D[]
---@field faceInfo any
---@field materialShader any
local TMP_FontAsset = {}

---@class TMPro.TMP_SpriteAsset: TMPro.TMP_Asset
---@field material UnityEngine.Material
local TMP_SpriteAsset = {}

---@class TMPro.TMP_TextInfo
---@field characterCount int
---@field lineCount int
---@field wordCount int
---@field characterInfo any
---@field lineInfo any
local TMP_TextInfo = {}

-- =====================================================================
-- 文本
-- =====================================================================

---@class TMPro.TMP_Text: UnityEngine.UI.MaskableGraphic
---@field text string
---@field textInfo TMPro.TMP_TextInfo
---@field font TMPro.TMP_FontAsset
---@field fontSharedMaterial UnityEngine.Material
---@field fontSharedMaterials UnityEngine.Material[]
---@field fontMaterial UnityEngine.Material
---@field fontMaterials UnityEngine.Material[]
---@field fontSize number
---@field fontStyle TMPro.FontStyles
---@field alignment TMPro.TextAlignmentOptions
---@field characterSpacing number
---@field wordSpacing number
---@field lineSpacing number
---@field paragraphSpacing number
---@field enableWordWrapping boolean
---@field wordWrappingRatios number
---@field overflowMode TMPro.TextOverflowModes
---@field enableKerning boolean
---@field extraPadding boolean
---@field richText boolean
---@field parseCtrlCharacters boolean
---@field isOverflowing boolean
---@field isTextOverflowing boolean
---@field firstOverflowCharacterIndex int
---@field maxVisibleCharacters int
---@field maxVisibleWords int
---@field maxVisibleLines int
---@field firstVisibleCharacter int
---@field characterCount int
---@field preferredWidth number
---@field preferredHeight number
---@field renderedWidth number
---@field renderedHeight number
---@field bounds UnityEngine.Bounds
---@field margin UnityEngine.Vector4
---@field alpha number
---@field raycastTarget boolean
---@field enableAutoSizing boolean
---@field fontSizeMin number
---@field fontSizeMax number
---@field spriteAsset TMPro.TMP_SpriteAsset
local TMP_Text = {}

---@param text string
---@param arg0 boolean
function TMP_Text:SetText(text, arg0) end

---@param sourceText any
function TMP_Text:SetCharArray(sourceText) end

---@param ignoreActiveState boolean
---@param forceTextReparsing boolean
function TMP_Text:ForceMeshUpdate(ignoreActiveState, forceTextReparsing) end

function TMP_Text:UpdateMeshPadding() end

---@return UnityEngine.Vector2
function TMP_Text:GetPreferredValues() end

---@return UnityEngine.Vector2
function TMP_Text:GetRenderedValues() end

---@param text string
---@return UnityEngine.Vector2
function TMP_Text:GetPreferredValues(text) end

---@param width number
---@param height number
---@return UnityEngine.Vector2
function TMP_Text:GetPreferredValues(width, height) end

---@param alpha number
---@param duration number
---@param ignoreTimeScale boolean
function TMP_Text:CrossFadeAlpha(alpha, duration, ignoreTimeScale) end

---@param targetColor UnityEngine.Color
---@param duration number
---@param ignoreTimeScale boolean
---@param useAlpha boolean
function TMP_Text:CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha) end

---@class TMPro.TextMeshProUGUI: TMPro.TMP_Text
---@field autoSizeTextContainer boolean
local TextMeshProUGUI = {}

---@class TMPro.TextMeshPro: TMPro.TMP_Text
---@field autoSizeTextContainer boolean
local TextMeshPro = {}

-- =====================================================================
-- 输入框
-- =====================================================================

---@class TMPro.TMP_InputField.ContentType
local TMPInputContentType = {}
TMPInputContentType.Standard = 0
TMPInputContentType.Autocorrected = 1
TMPInputContentType.IntegerNumber = 2
TMPInputContentType.DecimalNumber = 3
TMPInputContentType.Alphanumeric = 4
TMPInputContentType.Name = 5
TMPInputContentType.EmailAddress = 6
TMPInputContentType.Password = 7
TMPInputContentType.Pin = 8
TMPInputContentType.Custom = 9

---@class TMPro.TMP_InputField.LineType
local TMPInputLineType = {}
TMPInputLineType.SingleLine = 0
TMPInputLineType.MultiLineSubmit = 1
TMPInputLineType.MultiLineNewline = 2

---@class TMPro.TMP_InputField.CharacterValidation
local TMPCharacterValidation = {}
TMPCharacterValidation.None = 0
TMPCharacterValidation.Digit = 1
TMPCharacterValidation.Integer = 2
TMPCharacterValidation.Decimal = 3
TMPCharacterValidation.Alphanumeric = 4
TMPCharacterValidation.Name = 5
TMPCharacterValidation.Regex = 6
TMPCharacterValidation.EmailAddress = 7
TMPCharacterValidation.CustomValidator = 8

---@class TMPro.TMP_InputField.InputType
local TMPInputType = {}
TMPInputType.Standard = 0
TMPInputType.AutoCorrect = 1
TMPInputType.Password = 2

---@class TMPro.TMP_InputField.SubmitEvent: UnityEngine.Events.UnityEvent
local TMPSubmitEvent = {}

---@class TMPro.TMP_InputField.OnChangeEvent: UnityEngine.Events.UnityEvent
local TMPOnChangeEvent = {}

---@class TMPro.TMP_InputField.SelectionEvent: UnityEngine.Events.UnityEvent
local TMPSelectionEvent = {}

---@class TMPro.TMP_InputField: UnityEngine.UI.Selectable
---@field text string
---@field textComponent TMPro.TMP_Text
---@field placeholder UnityEngine.UI.Graphic
---@field characterLimit int
---@field contentType TMPro.TMP_InputField.ContentType
---@field lineType TMPro.TMP_InputField.LineType
---@field inputType TMPro.TMP_InputField.InputType
---@field characterValidation TMPro.TMP_InputField.CharacterValidation
---@field readOnly boolean
---@field isFocused boolean
---@field caretBlinkRate number
---@field caretWidth number
---@field caretColor UnityEngine.Color
---@field selectionColor UnityEngine.Color
---@field shouldHideMobileInput boolean
---@field shouldActivateOnSelect boolean
---@field restoreOriginalTextOnEscape boolean
---@field scrollSensitivity number
---@field onValueChanged TMPro.TMP_InputField.OnChangeEvent
---@field onEndEdit TMPro.TMP_InputField.SubmitEvent
---@field onSubmit TMPro.TMP_InputField.SubmitEvent
---@field onSelect TMPro.TMP_InputField.SelectionEvent
---@field onDeselect TMPro.TMP_InputField.SelectionEvent
local TMP_InputField = {}

function TMP_InputField:ActivateInputField() end
function TMP_InputField:DeactivateInputField() end

---@param value string
function TMP_InputField:SetTextWithoutNotify(value) end

function TMP_InputField:ForceLabelUpdate() end

---@param value boolean
function TMP_InputField:MoveTextEnd(value) end

---@param value boolean
function TMP_InputField:MoveTextStart(value) end

-- =====================================================================
-- 下拉框
-- =====================================================================

---@class TMPro.TMP_Dropdown.OptionData
---@field text string
---@field image UnityEngine.Sprite
local TMPOptionData = {}

---@class TMPro.TMP_Dropdown.DropdownEvent: UnityEngine.Events.UnityEvent
local TMPDropdownEvent = {}

---@class TMPro.TMP_Dropdown: UnityEngine.UI.Selectable
---@field options TMPro.TMP_Dropdown.OptionData[]
---@field value int
---@field captionText TMPro.TMP_Text
---@field itemText TMPro.TMP_Text
---@field template UnityEngine.RectTransform
---@field captionImage UnityEngine.UI.Image
---@field itemImage UnityEngine.UI.Image
---@field alphaFadeSpeed number
---@field onValueChanged TMPro.TMP_Dropdown.DropdownEvent
local TMP_Dropdown = {}

---@param value int
function TMP_Dropdown:SetValueWithoutNotify(value) end

function TMP_Dropdown:RefreshShownValue() end
