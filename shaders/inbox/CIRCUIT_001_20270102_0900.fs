/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp octagonal PCB circuit traces and circular vias spread symmetrically from opposing frame borders across pure black as synchronized clock pulses race between junction nodes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = abs(uv) * uScale * uTraceDensity * 4.0;
    vec2 f = fract(p) - 0.5;
    vec2 id = floor(p);
    
    float d = min(abs(f.x), abs(f.y));
    float via = length(f) - 0.2;
    float trace = smoothstep(0.04, 0.01, min(d, abs(via)));
    
    float cellHash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    float t = mod(TIME * uSpeed * uPacketRate, 8.0) / 8.0;
    float packet = smoothstep(0.1, 0.0, abs(fract(cellHash + t * 2.0) - 0.5));
    packet *= pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 2.0 + 0.5;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * trace * uGlow + vec3(1.0, 0.2, 0.8) * packet * uGlow;
    col *= smoothstep(0.2, 0.5, length(uv)) * (1.0 - uCenterDim * 0.5);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
