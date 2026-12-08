--[[
    EmmyLua 类型存根：UnityEngine.UI（UGUI）。
    仅用于 IDE 补全，不参与运行。

    GoTable 生成出来的字段会标注成这里的具体类型，例如：
        ---@field text_title TMPro.TextMeshProUGUI
        ---@field image_icon UnityEngine.UI.Image
    于是 view.text_title. 能补出 text/fontSize/color/SetText 等，
    view.image_icon. 能补出 sprite/color/SetNativeSize 等。
]]

-- =====================================================================
-- 基类
-- =====================================================================

---@class UnityEngine.UI.Graphic: UnityEngine.EventSystems.UIBehaviour
---@field color UnityEngine.Color
---@field raycastTarget boolean
---@field raycastPadding UnityEngine.Vector4
---@field material UnityEngine.Material
---@field materialForRendering UnityEngine.Material
---@field mainTexture UnityEngine.Texture
---@field canvas UnityEngine.Canvas
---@field canvasRenderer UnityEngine.CanvasRenderer
---@field rectTransform UnityEngine.RectTransform
---@field depth int
---@field defaultMaterial UnityEngine.Material
local Graphic = {}

function Graphic:SetAllDirty() end
function Graphic:SetLayoutDirty() end
function Graphic:SetVerticesDirty() end
function Graphic:SetMaterialDirty() end
function Graphic:SetNativeSize() end

---@param targetColor UnityEngine.Color
---@param duration number
---@param ignoreTimeScale boolean
---@param useAlpha boolean
function Graphic:CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha) end

---@param alpha number
---@param duration number
---@param ignoreTimeScale boolean
function Graphic:CrossFadeAlpha(alpha, duration, ignoreTimeScale) end

---@param sp UnityEngine.Vector2
---@param camera UnityEngine.Camera
---@return boolean
function Graphic:Raycast(sp, camera) end

function Graphic:Rebuild(update) end

---@class UnityEngine.UI.MaskableGraphic: UnityEngine.UI.Graphic
---@field maskable boolean
local MaskableGraphic = {}

-- =====================================================================
-- 文本 / 图片
-- =====================================================================

---@class UnityEngine.UI.Text: UnityEngine.UI.MaskableGraphic
---@field text string
---@field font UnityEngine.Font
---@field fontSize int
---@field fontStyle UnityEngine.FontStyle
---@field alignment UnityEngine.TextAnchor
---@field alignByGeometry boolean
---@field supportRichText boolean
---@field resizeTextForBestFit boolean
---@field resizeTextMinSize int
---@field resizeTextMaxSize int
---@field horizontalOverflow UnityEngine.HorizontalWrapMode
---@field verticalOverflow UnityEngine.VerticalWrapMode
---@field lineSpacing number
---@field preferredWidth number
---@field preferredHeight number
local Text = {}

---@class UnityEngine.UI.Image.Type
local ImageType = {}
ImageType.Simple = 0
ImageType.Sliced = 1
ImageType.Tiled = 2
ImageType.Filled = 3

---@class UnityEngine.UI.Image.FillMethod
local ImageFillMethod = {}
ImageFillMethod.Horizontal = 0
ImageFillMethod.Vertical = 1
ImageFillMethod.Radial90 = 2
ImageFillMethod.Radial180 = 3
ImageFillMethod.Radial360 = 4

---@class UnityEngine.UI.Image: UnityEngine.UI.MaskableGraphic
---@field sprite UnityEngine.Sprite
---@field overrideSprite UnityEngine.Sprite
---@field type UnityEngine.UI.Image.Type
---@field preserveAspect boolean
---@field fillCenter boolean
---@field fillMethod UnityEngine.UI.Image.FillMethod
---@field fillAmount number
---@field fillClockwise boolean
---@field fillOrigin int
---@field alphaHitTestMinimumThreshold number
---@field useSpriteMesh boolean
---@field pixelsPerUnitMultiplier number
local Image = {}

function Image:SetNativeSize() end

---@class UnityEngine.UI.RawImage: UnityEngine.UI.MaskableGraphic
---@field texture UnityEngine.Texture
---@field uvRect UnityEngine.Rect
local RawImage = {}

function RawImage:SetNativeSize() end

-- =====================================================================
-- Selectable / 按钮 / 开关 / 滑动
-- =====================================================================

---@class UnityEngine.UI.Selectable.Transition
local SelectableTransition = {}
SelectableTransition.None = 0
SelectableTransition.ColorTint = 1
SelectableTransition.SpriteSwap = 2
SelectableTransition.Animation = 3

---@class UnityEngine.UI.ColorBlock
---@field normalColor UnityEngine.Color
---@field highlightedColor UnityEngine.Color
---@field pressedColor UnityEngine.Color
---@field selectedColor UnityEngine.Color
---@field disabledColor UnityEngine.Color
---@field colorMultiplier number
---@field fadeDuration number
local ColorBlock = {}

---@class UnityEngine.UI.SpriteState
---@field highlightedSprite UnityEngine.Sprite
---@field pressedSprite UnityEngine.Sprite
---@field selectedSprite UnityEngine.Sprite
---@field disabledSprite UnityEngine.Sprite
local SpriteState = {}

---@class UnityEngine.UI.AnimationTriggers
---@field normalTrigger string
---@field highlightedTrigger string
---@field pressedTrigger string
---@field selectedTrigger string
---@field disabledTrigger string
local AnimationTriggers = {}

---@class UnityEngine.UI.Navigation
---@field mode int
local Navigation = {}

---@class UnityEngine.UI.Selectable: UnityEngine.EventSystems.UIBehaviour
---@field interactable boolean
---@field transition UnityEngine.UI.Selectable.Transition
---@field colors UnityEngine.UI.ColorBlock
---@field spriteState UnityEngine.UI.SpriteState
---@field animationTriggers UnityEngine.UI.AnimationTriggers
---@field targetGraphic UnityEngine.UI.Graphic
---@field image UnityEngine.UI.Image
---@field animator UnityEngine.Animator
---@field navigation UnityEngine.UI.Navigation
local Selectable = {}

---@return boolean
function Selectable:IsInteractable() end

function Selectable:Select() end

---@param eventData UnityEngine.EventSystems.BaseEventData
function Selectable:OnPointerEnter(eventData) end

---@param eventData UnityEngine.EventSystems.BaseEventData
function Selectable:OnPointerExit(eventData) end

---@class UnityEngine.UI.Button.ButtonClickedEvent: UnityEngine.Events.UnityEvent
local ButtonClickedEvent = {}

---@class UnityEngine.UI.Button: UnityEngine.UI.Selectable
---@field onClick UnityEngine.UI.Button.ButtonClickedEvent
local Button = {}

---@class UnityEngine.UI.Toggle.ToggleEvent: UnityEngine.Events.UnityEvent
local ToggleEvent = {}

---@class UnityEngine.UI.Toggle.ToggleTransition
local ToggleTransition = {}
ToggleTransition.None = 0
ToggleTransition.Fade = 1

---@class UnityEngine.UI.Toggle: UnityEngine.UI.Selectable
---@field isOn boolean
---@field group UnityEngine.UI.ToggleGroup
---@field graphic UnityEngine.UI.Graphic
---@field toggleTransition UnityEngine.UI.Toggle.ToggleTransition
---@field onValueChanged UnityEngine.UI.Toggle.ToggleEvent
local Toggle = {}

---@param value boolean
function Toggle:SetIsOnWithoutNotify(value) end

---@class UnityEngine.UI.ToggleGroup: UnityEngine.EventSystems.UIBehaviour
---@field allowSwitchOff boolean
local ToggleGroup = {}

---@param toggle UnityEngine.UI.Toggle
function ToggleGroup:NotifyToggleOn(toggle) end

---@param toggle UnityEngine.UI.Toggle
---@param sendCallback boolean
function ToggleGroup:RegisterToggle(toggle, sendCallback) end

---@class UnityEngine.UI.Slider.Direction
local SliderDirection = {}
SliderDirection.LeftToRight = 0
SliderDirection.RightToLeft = 1
SliderDirection.BottomToTop = 2
SliderDirection.TopToBottom = 3

---@class UnityEngine.UI.Slider.SliderEvent: UnityEngine.Events.UnityEvent
local SliderEvent = {}

---@class UnityEngine.UI.Slider: UnityEngine.UI.Selectable
---@field value number
---@field minValue number
---@field maxValue number
---@field wholeNumbers boolean
---@field direction UnityEngine.UI.Slider.Direction
---@field fillRect UnityEngine.RectTransform
---@field handleRect UnityEngine.RectTransform
---@field onValueChanged UnityEngine.UI.Slider.SliderEvent
local Slider = {}

---@param value number
function Slider:SetValueWithoutNotify(value) end

---@class UnityEngine.UI.Scrollbar.Direction
local ScrollbarDirection = {}
ScrollbarDirection.LeftToRight = 0
ScrollbarDirection.RightToLeft = 1
ScrollbarDirection.BottomToTop = 2
ScrollbarDirection.TopToBottom = 3

---@class UnityEngine.UI.Scrollbar.ScrollEvent: UnityEngine.Events.UnityEvent
local ScrollEvent = {}

---@class UnityEngine.UI.Scrollbar: UnityEngine.UI.Selectable
---@field value number
---@field size number
---@field numberOfSteps int
---@field direction UnityEngine.UI.Scrollbar.Direction
---@field handleRect UnityEngine.RectTransform
---@field onValueChanged UnityEngine.UI.Scrollbar.ScrollEvent
local Scrollbar = {}

---@param value number
function Scrollbar:SetValueWithoutNotify(value) end

-- =====================================================================
-- 滚动视图
-- =====================================================================

---@class UnityEngine.UI.ScrollRect.MovementType
local MovementType = {}
MovementType.Unrestricted = 0
MovementType.Elastic = 1
MovementType.Clamped = 2

---@class UnityEngine.UI.ScrollRect.ScrollbarVisibility
local ScrollbarVisibility = {}
ScrollbarVisibility.Permanent = 0
ScrollbarVisibility.AutoHide = 1
ScrollbarVisibility.AutoHideAndExpandViewport = 2

---@class UnityEngine.UI.ScrollRect.ScrollRectEvent: UnityEngine.Events.UnityEvent
local ScrollRectEvent = {}

---@class UnityEngine.UI.ScrollRect: UnityEngine.EventSystems.UIBehaviour
---@field content UnityEngine.RectTransform
---@field viewport UnityEngine.RectTransform
---@field horizontal boolean
---@field vertical boolean
---@field movementType UnityEngine.UI.ScrollRect.MovementType
---@field elasticity number
---@field inertia boolean
---@field decelerationRate number
---@field scrollSensitivity number
---@field horizontalScrollbar UnityEngine.UI.Scrollbar
---@field verticalScrollbar UnityEngine.UI.Scrollbar
---@field horizontalScrollbarVisibility UnityEngine.UI.ScrollRect.ScrollbarVisibility
---@field verticalScrollbarVisibility UnityEngine.UI.ScrollRect.ScrollbarVisibility
---@field horizontalScrollbarSpacing number
---@field verticalScrollbarSpacing number
---@field onValueChanged UnityEngine.UI.ScrollRect.ScrollRectEvent
---@field normalizedPosition UnityEngine.Vector2
---@field horizontalNormalizedPosition number
---@field verticalNormalizedPosition number
---@field velocity UnityEngine.Vector2
local ScrollRect = {}

function ScrollRect:StopMovement() end

function ScrollRect:Rebuild(executing) end

-- =====================================================================
-- 输入框 / 下拉框（旧版 UGUI）
-- =====================================================================

---@class UnityEngine.UI.InputField.ContentType
local InputContentType = {}
InputContentType.Standard = 0
InputContentType.Autocorrected = 1
InputContentType.IntegerNumber = 2
InputContentType.DecimalNumber = 3
InputContentType.Alphanumeric = 4
InputContentType.Name = 5
InputContentType.EmailAddress = 6
InputContentType.Password = 7
InputContentType.Pin = 8
InputContentType.Custom = 9

---@class UnityEngine.UI.InputField.LineType
local InputLineType = {}
InputLineType.SingleLine = 0
InputLineType.MultiLineSubmit = 1
InputLineType.MultiLineNewline = 2

---@class UnityEngine.UI.InputField.OnChangeEvent: UnityEngine.Events.UnityEvent
local OnChangeEvent = {}

---@class UnityEngine.UI.InputField.SubmitEvent: UnityEngine.Events.UnityEvent
local SubmitEvent = {}

---@class UnityEngine.UI.InputField: UnityEngine.UI.Selectable
---@field text string
---@field textComponent UnityEngine.UI.Text
---@field placeholder UnityEngine.UI.Graphic
---@field characterLimit int
---@field contentType UnityEngine.UI.InputField.ContentType
---@field lineType UnityEngine.UI.InputField.LineType
---@field readOnly boolean
---@field isFocused boolean
---@field caretBlinkRate number
---@field caretWidth number
---@field onValueChanged UnityEngine.UI.InputField.OnChangeEvent
---@field onEndEdit UnityEngine.UI.InputField.SubmitEvent
local InputField = {}

function InputField:ActivateInputField() end
function InputField:DeactivateInputField() end
function InputField:Select() end

---@param value string
function InputField:SetTextWithoutNotify(value) end

---@class UnityEngine.UI.Dropdown.DropdownEvent: UnityEngine.Events.UnityEvent
local DropdownEvent = {}

---@class UnityEngine.UI.Dropdown: UnityEngine.UI.Selectable
---@field value int
---@field captionText UnityEngine.UI.Text
---@field itemText UnityEngine.UI.Text
---@field template UnityEngine.RectTransform
---@field onValueChanged UnityEngine.UI.Dropdown.DropdownEvent
local Dropdown = {}

---@param value int
function Dropdown:SetValueWithoutNotify(value) end

function Dropdown:RefreshShownValue() end

-- =====================================================================
-- 遮罩 / 布局
-- =====================================================================

---@class UnityEngine.UI.Mask: UnityEngine.EventSystems.UIBehaviour
---@field showMaskGraphic boolean
---@field graphic UnityEngine.UI.Graphic
local Mask = {}

---@class UnityEngine.UI.RectMask2D: UnityEngine.EventSystems.UIBehaviour
---@field padding UnityEngine.Vector4
local RectMask2D = {}

---@class UnityEngine.UI.LayoutGroup: UnityEngine.EventSystems.UIBehaviour
---@field padding UnityEngine.RectOffset
---@field childAlignment UnityEngine.TextAnchor
local LayoutGroup = {}

---@class UnityEngine.UI.HorizontalOrVerticalLayoutGroup: UnityEngine.UI.LayoutGroup
---@field spacing number
---@field childForceExpandWidth boolean
---@field childForceExpandHeight boolean
---@field childControlWidth boolean
---@field childControlHeight boolean
---@field childScaleWidth boolean
---@field childScaleHeight boolean
---@field reverseArrangement boolean
local HorizontalOrVerticalLayoutGroup = {}

---@class UnityEngine.UI.HorizontalLayoutGroup: UnityEngine.UI.HorizontalOrVerticalLayoutGroup
local HorizontalLayoutGroup = {}

---@class UnityEngine.UI.VerticalLayoutGroup: UnityEngine.UI.HorizontalOrVerticalLayoutGroup
local VerticalLayoutGroup = {}

---@class UnityEngine.UI.GridLayoutGroup.Constraint
local GridConstraint = {}
GridConstraint.Flexible = 0
GridConstraint.FixedColumnCount = 1
GridConstraint.FixedRowCount = 2

---@class UnityEngine.UI.GridLayoutGroup.Corner
local GridCorner = {}
GridCorner.UpperLeft = 0
GridCorner.UpperRight = 1
GridCorner.LowerLeft = 2
GridCorner.LowerRight = 3

---@class UnityEngine.UI.GridLayoutGroup.Axis
local GridAxis = {}
GridAxis.Horizontal = 0
GridAxis.Vertical = 1

---@class UnityEngine.UI.GridLayoutGroup: UnityEngine.UI.LayoutGroup
---@field cellSize UnityEngine.Vector2
---@field spacing UnityEngine.Vector2
---@field startCorner UnityEngine.UI.GridLayoutGroup.Corner
---@field startAxis UnityEngine.UI.GridLayoutGroup.Axis
---@field constraint UnityEngine.UI.GridLayoutGroup.Constraint
---@field constraintCount int
local GridLayoutGroup = {}

---@class UnityEngine.UI.ContentSizeFitter.FitMode
local ContentSizeFitterFitMode = {}
ContentSizeFitterFitMode.Unconstrained = 0
ContentSizeFitterFitMode.MinSize = 1
ContentSizeFitterFitMode.PreferredSize = 2

---@class UnityEngine.UI.ContentSizeFitter: UnityEngine.EventSystems.UIBehaviour
---@field horizontalFit UnityEngine.UI.ContentSizeFitter.FitMode
---@field verticalFit UnityEngine.UI.ContentSizeFitter.FitMode
local ContentSizeFitter = {}

---@class UnityEngine.UI.LayoutElement: UnityEngine.EventSystems.UIBehaviour
---@field minWidth number
---@field minHeight number
---@field preferredWidth number
---@field preferredHeight number
---@field flexibleWidth number
---@field flexibleHeight number
---@field ignoreLayout boolean
---@field layoutPriority int
local LayoutElement = {}

---@class UnityEngine.UI.LayoutRebuilder
local LayoutRebuilder = {}

-- =====================================================================
-- Canvas 相关
-- =====================================================================

---@class UnityEngine.UI.CanvasScaler.ScaleMode
local ScaleMode = {}
ScaleMode.ConstantPixelSize = 0
ScaleMode.ScaleWithScreenSize = 1
ScaleMode.ConstantPhysicalSize = 2

---@class UnityEngine.UI.CanvasScaler.ScreenMatchMode
local ScreenMatchMode = {}
ScreenMatchMode.MatchWidthOrHeight = 0
ScreenMatchMode.Expand = 1
ScreenMatchMode.Shrink = 2

---@class UnityEngine.UI.CanvasScaler: UnityEngine.EventSystems.UIBehaviour
---@field uiScaleMode UnityEngine.UI.CanvasScaler.ScaleMode
---@field referenceResolution UnityEngine.Vector2
---@field screenMatchMode UnityEngine.UI.CanvasScaler.ScreenMatchMode
---@field matchWidthOrHeight number
---@field scaleFactor number
---@field referencePixelsPerUnit number
local CanvasScaler = {}

---@class UnityEngine.UI.GraphicRaycaster: UnityEngine.EventSystems.UIBehaviour
---@field ignoreReversedGraphics boolean
---@field blockingObjects int
---@field blockingMask any
local GraphicRaycaster = {}

---@class UnityEngine.UI.Outline: UnityEngine.UI.Shadow
local Outline = {}

---@class UnityEngine.UI.Shadow: UnityEngine.EventSystems.UIBehaviour
---@field effectColor UnityEngine.Color
---@field effectDistance UnityEngine.Vector2
---@field useGraphicAlpha boolean
local Shadow = {}

---@class UnityEngine.UI.AspectRatioFitter.AspectMode
local AspectMode = {}
AspectMode.None = 0
AspectMode.WidthControlsHeight = 1
AspectMode.HeightControlsWidth = 2
AspectMode.FitInParent = 3
AspectMode.EnvelopeParent = 4

---@class UnityEngine.UI.AspectRatioFitter: UnityEngine.EventSystems.UIBehaviour
---@field aspectMode UnityEngine.UI.AspectRatioFitter.AspectMode
---@field aspectRatio number
local AspectRatioFitter = {}

---@class UnityEngine.RectOffset
---@field left int
---@field right int
---@field top int
---@field bottom int
local RectOffset = {}
