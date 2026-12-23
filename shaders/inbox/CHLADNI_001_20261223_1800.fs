/*{
"ISFVSN": "2.0",
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments on pure black.",
"TYPE": "ISSUE",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0},
{"NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0},
{"NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0},
{"NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1},
{"NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float pi = 3.14159265;
    float x = uv.x;
    float y = uv.y;
    
    float f = sin(uModeN * pi * x) * sin(uModeM * pi * y) + sin(uModeM * pi * x) * sin(uModeN * pi * y);
    float d = abs(f) / 0.5;
    
    float line = smoothstep(uLineWidth, 0.0, d);
    float audioBoost = shapeAudio(uAudioSub);
    vec3 col = vec3(0.2, 0.9, 1.0) * line * (1.0 + audioBoost);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
