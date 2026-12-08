--[[
    EmmyLua 类型存根：UnityEngine 核心类型。

    这些文件只用于 IDE 补全/跳转，不会参与游戏运行。
    Lua 侧拿到的仍然是 xLua 的 C# userdata，可以直接 . 字段、: 方法。
    注意：运行时属性用 . 访问，方法用 : 调用。
]]

-- =====================================================================
-- Object / Component / Behaviour
-- =====================================================================

---@class UnityEngine.Object
---@field name string
---@field hideFlags int
local Object = {}

---@return int
function Object:GetInstanceID() end

---@return string
function Object:ToString() end

---@return boolean
function Object:Equals(other) end

-- =====================================================================
-- GameObject / Component / Transform
-- =====================================================================

---@class UnityEngine.SceneManagement.Scene
---@field name string
---@field path string
---@field buildIndex int
---@field isLoaded boolean
---@field isDirty boolean
local Scene = {}

---@class UnityEngine.GameObject: UnityEngine.Object
---@field transform UnityEngine.Transform
---@field activeSelf boolean
---@field activeInHierarchy boolean
---@field isStatic boolean
---@field layer int
---@field tag string
---@field scene UnityEngine.SceneManagement.Scene
local GameObject = {}

---@param value boolean
function GameObject:SetActive(value) end

---@param type any
---@return UnityEngine.Component
function GameObject:GetComponent(type) end

---@param type any
---@return UnityEngine.Component
function GameObject:GetComponentInChildren(type) end

---@param type any
---@return UnityEngine.Component
function GameObject:GetComponentInParent(type) end

---@param type any
---@return UnityEngine.Component[]
function GameObject:GetComponents(type) end

---@param type any
---@return UnityEngine.Component[]
function GameObject:GetComponentsInChildren(type) end

---@param type any
---@return boolean
function GameObject:TryGetComponent(type) end

---@param layerName string
function GameObject:SetLayer(layerName) end

---@class UnityEngine.Component: UnityEngine.Object
---@field gameObject UnityEngine.GameObject
---@field transform UnityEngine.Transform
---@field tag string
local Component = {}

---@param type any
---@return UnityEngine.Component
function Component:GetComponent(type) end

---@param type any
---@return UnityEngine.Component
function Component:GetComponentInChildren(type) end

---@param type any
---@return UnityEngine.Component
function Component:GetComponentInParent(type) end

---@param type any
---@return UnityEngine.Component[]
function Component:GetComponents(type) end

---@param type any
---@return UnityEngine.Component[]
function Component:GetComponentsInChildren(type) end

---@class UnityEngine.Behaviour: UnityEngine.Component
---@field enabled boolean
---@field isActiveAndEnabled boolean
local Behaviour = {}

---@class UnityEngine.MonoBehaviour: UnityEngine.Behaviour
local MonoBehaviour = {}

---@param routine any
---@return any
function MonoBehaviour:StartCoroutine(routine) end

---@param routine any
function MonoBehaviour:StopCoroutine(routine) end

function MonoBehaviour:StopAllCoroutines() end

---@class UnityEngine.Transform: UnityEngine.Component
---@field position UnityEngine.Vector3
---@field localPosition UnityEngine.Vector3
---@field eulerAngles UnityEngine.Vector3
---@field localEulerAngles UnityEngine.Vector3
---@field rotation UnityEngine.Quaternion
---@field localRotation UnityEngine.Quaternion
---@field localScale UnityEngine.Vector3
---@field lossyScale UnityEngine.Vector3
---@field parent UnityEngine.Transform
---@field root UnityEngine.Transform
---@field childCount int
---@field forward UnityEngine.Vector3
---@field up UnityEngine.Vector3
---@field right UnityEngine.Vector3
---@field hasChanged boolean
local Transform = {}

---@param path string
---@return UnityEngine.Transform
function Transform:Find(path) end

---@param index int
---@return UnityEngine.Transform
function Transform:GetChild(index) end

---@param parent UnityEngine.Transform
---@param worldPositionStays boolean
function Transform:SetParent(parent, worldPositionStays) end

---@return int
function Transform:GetSiblingIndex() end

---@param index int
function Transform:SetSiblingIndex(index) end

function Transform:SetAsFirstSibling() end

function Transform:SetAsLastSibling() end

---@param translation UnityEngine.Vector3
---@param relativeTo any
function Transform:Translate(translation, relativeTo) end

---@param eulers UnityEngine.Vector3
---@param relativeTo any
function Transform:Rotate(eulers, relativeTo) end

---@param target UnityEngine.Transform
function Transform:LookAt(target) end

---@param position UnityEngine.Vector3
---@return UnityEngine.Vector3
function Transform:TransformPoint(position) end

---@param position UnityEngine.Vector3
---@return UnityEngine.Vector3
function Transform:InverseTransformPoint(position) end

---@param child UnityEngine.Transform
---@return boolean
function Transform:IsChildOf(child) end

---@class UnityEngine.RectTransform: UnityEngine.Transform
---@field anchorMin UnityEngine.Vector2
---@field anchorMax UnityEngine.Vector2
---@field anchoredPosition UnityEngine.Vector2
---@field anchoredPosition3D UnityEngine.Vector3
---@field sizeDelta UnityEngine.Vector2
---@field pivot UnityEngine.Vector2
---@field offsetMin UnityEngine.Vector2
---@field offsetMax UnityEngine.Vector2
---@field rect UnityEngine.Rect
local RectTransform = {}

---@param edge int
---@param inset number
---@param size number
function RectTransform:SetInsetAndSizeFromParentEdge(edge, inset, size) end

---@param axis int
---@param size number
function RectTransform:SetSizeWithCurrentAnchors(axis, size) end

---@return UnityEngine.Vector3[]
function RectTransform:GetWorldCorners() end

function RectTransform:ForceUpdateRectTransforms() end

-- =====================================================================
-- 值类型
-- =====================================================================

---@class UnityEngine.Vector2
---@field x number
---@field y number
---@field magnitude number
---@field sqrMagnitude number
---@field normalized UnityEngine.Vector2
local Vector2 = {}

---@param x number
---@param y number
function Vector2:Set(x, y) end

---@class UnityEngine.Vector3
---@field x number
---@field y number
---@field z number
---@field magnitude number
---@field sqrMagnitude number
---@field normalized UnityEngine.Vector3
local Vector3 = {}

---@param x number
---@param y number
---@param z number
function Vector3:Set(x, y, z) end

---@class UnityEngine.Vector4
---@field x number
---@field y number
---@field z number
---@field w number
local Vector4 = {}

---@class UnityEngine.Quaternion
---@field x number
---@field y number
---@field z number
---@field w number
---@field eulerAngles UnityEngine.Vector3
---@field normalized UnityEngine.Quaternion
local Quaternion = {}

---@class UnityEngine.Color
---@field r number
---@field g number
---@field b number
---@field a number
---@field grayscale number
---@field linear UnityEngine.Color
local Color = {}

---@class UnityEngine.Color32
---@field r int
---@field g int
---@field b int
---@field a int
local Color32 = {}

---@class UnityEngine.Rect
---@field x number
---@field y number
---@field width number
---@field height number
---@field position UnityEngine.Vector2
---@field size UnityEngine.Vector2
---@field center UnityEngine.Vector2
---@field xMin number
---@field yMin number
---@field xMax number
---@field yMax number
local Rect = {}

---@class UnityEngine.Bounds
---@field center UnityEngine.Vector3
---@field size UnityEngine.Vector3
---@field extents UnityEngine.Vector3
---@field min UnityEngine.Vector3
---@field max UnityEngine.Vector3
local Bounds = {}

-- =====================================================================
-- 资源
-- =====================================================================

---@class UnityEngine.Texture: UnityEngine.Object
---@field width int
---@field height int
---@field filterMode int
---@field wrapMode int
local Texture = {}

---@class UnityEngine.Texture2D: UnityEngine.Texture
local Texture2D = {}

---@class UnityEngine.Sprite: UnityEngine.Object
---@field texture UnityEngine.Texture2D
---@field rect UnityEngine.Rect
---@field pivot UnityEngine.Vector2
---@field border UnityEngine.Vector4
---@field pixelsPerUnit number
---@field packed boolean
local Sprite = {}

---@class UnityEngine.Material: UnityEngine.Object
---@field color UnityEngine.Color
---@field mainTexture UnityEngine.Texture
---@field shader any
local Material = {}

---@param name string
---@param value number
function Material:SetFloat(name, value) end

---@param name string
---@param value UnityEngine.Color
function Material:SetColor(name, value) end

---@param name string
---@param value UnityEngine.Texture
function Material:SetTexture(name, value) end

---@param name string
---@param value int
function Material:SetInt(name, value) end

---@param keyword string
function Material:EnableKeyword(keyword) end

---@param keyword string
function Material:DisableKeyword(keyword) end

---@class UnityEngine.Font: UnityEngine.Object
---@field fontSize int
---@field dynamic boolean
---@field material UnityEngine.Material
local Font = {}

-- =====================================================================
-- Canvas / 渲染
-- =====================================================================

---@class UnityEngine.Canvas: UnityEngine.Behaviour
---@field renderMode UnityEngine.RenderMode
---@field sortingOrder int
---@field sortingLayerName string
---@field sortingLayerID int
---@field overrideSorting boolean
---@field pixelPerfect boolean
---@field scaleFactor number
---@field referencePixelsPerUnit number
---@field worldCamera UnityEngine.Camera
---@field rootCanvas UnityEngine.Canvas
local Canvas = {}

---@class UnityEngine.CanvasGroup: UnityEngine.Behaviour
---@field alpha number
---@field interactable boolean
---@field blocksRaycasts boolean
---@field ignoreParentGroups boolean
local CanvasGroup = {}

---@class UnityEngine.CanvasRenderer: UnityEngine.Component
---@field cull boolean
---@field materialCount int
---@field absoluteDepth int
---@field hasMoved boolean
local CanvasRenderer = {}

---@class UnityEngine.Camera: UnityEngine.Behaviour
---@field orthographic boolean
---@field orthographicSize number
---@field fieldOfView number
---@field nearClipPlane number
---@field farClipPlane number
---@field depth number
---@field clearFlags int
---@field backgroundColor UnityEngine.Color
local Camera = {}

---@class UnityEngine.Animator: UnityEngine.Behaviour
---@field speed number
---@field runtimeAnimatorController any
local Animator = {}

---@param name string
function Animator:SetTrigger(name) end

---@param name string
---@param value boolean
function Animator:SetBool(name, value) end

---@param name string
---@param value number
function Animator:SetFloat(name, value) end

---@param name string
---@param value int
function Animator:SetInteger(name, value) end

---@param stateName string
function Animator:Play(stateName) end

---@class UnityEngine.ParticleSystem: UnityEngine.Component
---@field isPlaying boolean
function ParticleSystem:Play() end
function ParticleSystem:Stop() end
function ParticleSystem:Clear() end

-- =====================================================================
-- 事件系统基类
-- =====================================================================

---@class UnityEngine.EventSystems.UIBehaviour: UnityEngine.MonoBehaviour
local UIBehaviour = {}

---@class UnityEngine.EventSystems.EventSystem: UnityEngine.EventSystems.UIBehaviour
---@field currentSelectedGameObject UnityEngine.GameObject
local EventSystem = {}

---@class UnityEngine.EventSystems.EventTrigger: UnityEngine.MonoBehaviour
local EventTrigger = {}

---@class UnityEngine.EventSystems.BaseEventData
local BaseEventData = {}

---@class UnityEngine.EventSystems.PointerEventData: UnityEngine.EventSystems.BaseEventData
---@field position UnityEngine.Vector2
---@field delta UnityEngine.Vector2
---@field clickCount int
---@field button int
local PointerEventData = {}

-- =====================================================================
-- 枚举
-- =====================================================================

---@class UnityEngine.RenderMode
local RenderMode = {}
RenderMode.ScreenSpaceOverlay = 0
RenderMode.ScreenSpaceCamera = 1
RenderMode.WorldSpace = 2

---@class UnityEngine.TextAnchor
local TextAnchor = {}
TextAnchor.UpperLeft = 0
TextAnchor.UpperCenter = 1
TextAnchor.UpperRight = 2
TextAnchor.MiddleLeft = 3
TextAnchor.MiddleCenter = 4
TextAnchor.MiddleRight = 5
TextAnchor.LowerLeft = 6
TextAnchor.LowerCenter = 7
TextAnchor.LowerRight = 8

---@class UnityEngine.FontStyle
local FontStyle = {}
FontStyle.Normal = 0
FontStyle.Bold = 1
FontStyle.Italic = 2
FontStyle.BoldAndItalic = 3

---@class UnityEngine.HorizontalWrapMode
local HorizontalWrapMode = {}
HorizontalWrapMode.Wrap = 0
HorizontalWrapMode.Overflow = 1

---@class UnityEngine.VerticalWrapMode
local VerticalWrapMode = {}
VerticalWrapMode.Truncate = 0
VerticalWrapMode.Overflow = 1
