--[[
    EmmyLua 类型存根：UnityEngine.Events。
    仅用于 IDE 补全，不参与运行。
]]

---@class UnityEngine.Events.UnityEventBase
local UnityEventBase = {}

function UnityEventBase:RemoveAllListeners() end

---@return int
function UnityEventBase:GetPersistentEventCount() end

---@param index int
---@return any
function UnityEventBase:GetPersistentTarget(index) end

---@param index int
---@return string
function UnityEventBase:GetPersistentMethodName(index) end

---@class UnityEngine.Events.UnityEvent: UnityEngine.Events.UnityEventBase
local UnityEvent = {}

---@param call function
function UnityEvent:AddListener(call) end

---@param call function
function UnityEvent:RemoveListener(call) end

function UnityEvent:Invoke() end
