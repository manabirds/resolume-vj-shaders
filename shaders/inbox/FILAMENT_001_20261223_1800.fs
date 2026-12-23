/*{
"ISFVSN": "2.0",
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching plasma filaments and electric arc discharge veins.",
"TYPE": "ISSUE",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0},
{"NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0},
{"NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0},
{"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv) * uScale;
    float a = atan(uv.y, uv.x);
    a = mod(a, 6.28318 / uSymmetry);
    
    float wave = sin(r * uTightness - t * 5.0 + a);
    float line = 0.02 / abs(wave);
    
    vec3 col = vec3(0.5, 0.2, 1.0) * line;
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
