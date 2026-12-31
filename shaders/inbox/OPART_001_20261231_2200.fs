/*{
"ISFVSN": "2.0",
"TYPE": "SOURCE",
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hypnotic Op-Art optical illusion rings warp space with mesmerizing moiré interference patterns.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0},
{"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0},
{"NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8},
{"NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0},
{"NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8},
{"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = TIME * uSpeed + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.5;
    
    float bulgeFactor = 1.0 + uBulge * r * r;
    vec2 buv = uv * bulgeFactor;
    float br = length(buv);
    
    float arc = sin(br * uArcFreq - t * 4.0 + th * 3.0);
    float ringMask = smoothstep(0.1, 0.15, br) * (1.0 - smoothstep(0.8, 0.95, br));
    float pattern = abs(arc) / max(fwidth(arc), 1e-4);
    pattern = 1.0 / (1.0 + pattern * 0.5);
    
    vec3 col = vec3(0.0, 1.0, 0.95) * pattern * ringMask * uGlow;
    col += vec3(0.9, 0.95, 1.0) * smoothstep(0.8, 0.9, sin(br * uArcFreq * 2.0 - t * 8.0)) * 0.5;
    
    float centerMask = smoothstep(0.0, uCenterDim + 0.1, r);
    col *= mix(0.2, 1.0, centerMask);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
