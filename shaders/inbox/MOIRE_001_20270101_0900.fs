/*{
"ISFVSN": "2.0",
"CATEGORIES": ["MOIRE"],
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-fine polar rulings cross a rotating parallel line grating, producing high-contrast undulating beat-envelope fringes that glide across stark empty black margins.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0},
{"NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0},
{"NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = TIME * uSpeed;
    
    float cWave = sin(r * uDensity - t * 3.1415);
    
    float ang = t * 0.2;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    vec2 uvRot = rot * uv;
    float lWave = sin(uvRot.x * uDensity + t);
    
    float moire = abs(cWave * lWave);
    moire = pow(moire, uSharpness / 10.0);
    moire *= (1.0 + pow(clamp(uAudioFFT, 0.0, 1.0), 2.5));
    
    vec3 col = vec3(0.0, 0.9, 1.0) * moire;
    if (r < uOffset) col *= smoothstep(0.0, uOffset, r);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
