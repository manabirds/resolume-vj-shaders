/*{
"ISFVSN": "2.0",
"CATEGORIES": ["DIAMOND"],
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested razor-sharp diamond wireframe frames pulse outward beyond a protected dark center safe zone, igniting four-point starburst flares wherever vertex intersections align.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0},
{"NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8},
{"NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0},
{"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    
    float l1 = abs(uv.x) + abs(uv.y) * uAspectSkew;
    vec3 col = vec3(0.0);
    
    if (l1 > uCenterGap) {
        float d = abs(fract(l1 * uScale - t) - 0.5);
        float wire = smoothstep(0.05, 0.0, d);
        wire *= (1.0 + 2.0 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
        
        col = vec3(0.0, 0.8, 1.0) * wire;
        col += vec3(0.9, 0.2, 0.8) * smoothstep(0.48, 0.5, d);
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
