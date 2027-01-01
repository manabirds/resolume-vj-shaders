/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.05, "MAX": 0.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.2, "MAX": 0.6 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin stacks of razor-edged V-bracket laser guides march bidirectionally along the outer margins, flanking an unobstructed central corridor sized for clean logo placement." }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed * uDirection, 8.0) * 0.78539816;
    
    vec2 fuv = vec2(abs(uv.x) - uCenterGap, uv.y);
    float pattern = abs(mod(fuv.y + t + fuv.x * uSlope, uSpacing) - uSpacing * 0.5);
    float lineInt = smoothstep(0.02, 0.002, pattern);
    
    // Mask center gap
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, abs(uv.x));
    
    vec3 col = lineInt * centerMask * vec3(0.1, 0.8, 1.0) * uGlow * (1.0 + 2.0 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
