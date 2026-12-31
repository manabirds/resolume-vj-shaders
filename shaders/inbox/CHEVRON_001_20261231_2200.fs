/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked razor-sharp chevron angles descend in unison along both lateral flanks, leaving a pristine black sanctuary in the middle.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.6 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed * uDirection, 8.0);
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float chevron = abs(p.y - uSlope * abs(p.x) + t);
    float pattern = sin(chevron * uScale);
    float lineMask = smoothstep(0.85, 1.0, pattern);
    
    if (p.x < uCenterGap && abs(uv.y) < uCenterGap) lineMask = 0.0;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * lineMask * uGlow * (1.0 + audioKick * 2.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
