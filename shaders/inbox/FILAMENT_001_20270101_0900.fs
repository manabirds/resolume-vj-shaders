/*{
"ISFVSN": "2.0",
"CATEGORIES": ["FILAMENT"],
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged branching plasma dendrites crackle between perimeter arc terminals using multi-octave ridged warping, flashing razor spark cores wrapped in diffuse ion halos.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0},
{"NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0},
{"NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0},
{"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a = mod(a, 6.28318 / uSymmetry);
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    float f = 0.0;
    vec2 q = p + t * 0.2;
    for(int i=0; i<3; i++) {
        f += abs(1.0 - abs(sin(q.x) * cos(q.y)));
        q *= 1.5;
    }
    
    float arc = pow(clamp(1.0 - abs(f - 1.5), 0.0, 1.0), uTightness);
    arc *= (1.0 + 2.0 * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));
    
    vec3 col = vec3(0.5, 0.2, 1.0) * arc + vec3(0.8, 0.9, 1.0) * smoothstep(0.7, 1.0, arc);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
