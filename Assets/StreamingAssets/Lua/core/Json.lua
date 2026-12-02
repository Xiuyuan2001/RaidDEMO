-- 轻量纯 Lua JSON 编解码器（供 SaveService 持久化使用，避免引入第三方 C# JSON 插件）
local Json = {}

local escapeMap = {
    ['"'] = '\\"',
    ['\\'] = '\\\\',
    ['\b'] = '\\b',
    ['\f'] = '\\f',
    ['\n'] = '\\n',
    ['\r'] = '\\r',
    ['\t'] = '\\t',
}

local function escapeString(str)
    return '"' .. str:gsub('[%z\1-\31\\"]', function(c)
        return escapeMap[c] or string.format("\\u%04x", string.byte(c))
    end) .. '"'
end

local function isArray(tbl)
    local maxIdx = 0
    local count = 0
    for k, _ in pairs(tbl) do
        if type(k) ~= "number" or k <= 0 or math.floor(k) ~= k then
            return false, 0
        end
        if k > maxIdx then
            maxIdx = k
        end
        count = count + 1
    end
    return count > 0 and maxIdx == count, maxIdx
end

local function encodeValue(val)
    local t = type(val)
    if val == nil then
        return "null"
    elseif t == "boolean" then
        return val and "true" or "false"
    elseif t == "number" then
        if val ~= val or val == math.huge or val == -math.huge then
            error("[Json] 不支持序列化 NaN 或 Inf")
        end
        if math.type and math.type(val) == "integer" then
            return tostring(val)
        end
        return string.format("%.14g", val)
    elseif t == "string" then
        return escapeString(val)
    elseif t == "table" then
        local arrayFlag, len = isArray(val)
        local parts = {}
        if arrayFlag then
            for i = 1, len do
                parts[i] = encodeValue(val[i])
            end
            return "[" .. table.concat(parts, ",") .. "]"
        else
            local keys = {}
            for k, _ in pairs(val) do
                assert(type(k) == "string", "[Json] 对象键必须为字符串")
                keys[#keys + 1] = k
            end
            table.sort(keys)
            for i = 1, #keys do
                local k = keys[i]
                parts[i] = escapeString(k) .. ":" .. encodeValue(val[k])
            end
            return "{" .. table.concat(parts, ",") .. "}"
        end
    else
        error("[Json] 不支持的类型: " .. t)
    end
end

function Json.Encode(value)
    return encodeValue(value)
end

-- 解码器
local function decodeError(str, idx, msg)
    error(string.format("[Json] 解析错误 (位置 %d): %s", idx, msg), 2)
end

local function skipSpaces(str, idx)
    local nextIdx = str:find("[^ \t\r\n]", idx)
    return nextIdx or (#str + 1)
end

local parseValue

local function parseString(str, idx)
    idx = idx + 1
    local out = {}
    local len = #str
    while idx <= len do
        local ch = str:sub(idx, idx)
        if ch == '"' then
            return table.concat(out), idx + 1
        elseif ch == '\\' then
            idx = idx + 1
            local esc = str:sub(idx, idx)
            if esc == '"' or esc == '\\' or esc == '/' then
                out[#out + 1] = esc
            elseif esc == 'b' then
                out[#out + 1] = '\b'
            elseif esc == 'f' then
                out[#out + 1] = '\f'
            elseif esc == 'n' then
                out[#out + 1] = '\n'
            elseif esc == 'r' then
                out[#out + 1] = '\r'
            elseif esc == 't' then
                out[#out + 1] = '\t'
            elseif esc == 'u' then
                local hex = str:sub(idx + 1, idx + 4)
                local code = tonumber(hex, 16)
                if not code then
                    decodeError(str, idx, "无效的 \\u 转义")
                end
                out[#out + 1] = utf8.char(code)
                idx = idx + 4
            else
                decodeError(str, idx, "未知转义字符: " .. esc)
            end
        else
            out[#out + 1] = ch
        end
        idx = idx + 1
    end
    decodeError(str, idx, "字符串未闭合")
end

local function parseNumber(str, idx)
    local s, e = str:find("-?%d+%.?%d*[eE]?[+-]?%d*", idx)
    if s ~= idx then
        decodeError(str, idx, "无效数字")
    end
    local numStr = str:sub(s, e)
    local num = tonumber(numStr)
    if not num then
        decodeError(str, idx, "无效数字: " .. numStr)
    end
    return num, e + 1
end

local function parseArray(str, idx)
    idx = skipSpaces(str, idx + 1)
    local res = {}
    if str:sub(idx, idx) == ']' then
        return res, idx + 1
    end
    local n = 1
    while true do
        local val
        val, idx = parseValue(str, idx)
        res[n] = val
        n = n + 1
        idx = skipSpaces(str, idx)
        local ch = str:sub(idx, idx)
        if ch == ']' then
            return res, idx + 1
        elseif ch == ',' then
            idx = skipSpaces(str, idx + 1)
        else
            decodeError(str, idx, "数组中缺少 ',' 或 ']'")
        end
    end
end

local function parseObject(str, idx)
    idx = skipSpaces(str, idx + 1)
    local res = {}
    if str:sub(idx, idx) == '}' then
        return res, idx + 1
    end
    while true do
        if str:sub(idx, idx) ~= '"' then
            decodeError(str, idx, "对象键必须以引号开头")
        end
        local key
        key, idx = parseString(str, idx)
        idx = skipSpaces(str, idx)
        if str:sub(idx, idx) ~= ':' then
            decodeError(str, idx, "对象键值之间缺少 ':'")
        end
        idx = skipSpaces(str, idx + 1)
        local val
        val, idx = parseValue(str, idx)
        res[key] = val
        idx = skipSpaces(str, idx)
        local ch = str:sub(idx, idx)
        if ch == '}' then
            return res, idx + 1
        elseif ch == ',' then
            idx = skipSpaces(str, idx + 1)
        else
            decodeError(str, idx, "对象中缺少 ',' 或 '}'")
        end
    end
end

parseValue = function(str, idx)
    idx = skipSpaces(str, idx)
    local ch = str:sub(idx, idx)
    if ch == '"' then
        return parseString(str, idx)
    elseif ch == '{' then
        return parseObject(str, idx)
    elseif ch == '[' then
        return parseArray(str, idx)
    elseif ch == 't' and str:sub(idx, idx + 3) == "true" then
        return true, idx + 4
    elseif ch == 'f' and str:sub(idx, idx + 4) == "false" then
        return false, idx + 5
    elseif ch == 'n' and str:sub(idx, idx + 3) == "null" then
        return nil, idx + 4
    elseif ch:match("[-%d]") then
        return parseNumber(str, idx)
    else
        decodeError(str, idx, "非法字符: " .. ch)
    end
end

function Json.Decode(str)
    assert(type(str) == "string", "[Json] Decode 输入必须为字符串")
    local val, idx = parseValue(str, 1)
    idx = skipSpaces(str, idx)
    if idx <= #str then
        decodeError(str, idx, "JSON 尾部存在多余字符")
    end
    return val
end

return Json
