/*{
"ISFVSN": "2.0",
"CATEGORIES": ["HEXGRID"],
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding radial energy wavefronts briefly ignite razor hexagonal conduits and triple-junction relay nodes across an otherwise stealth-black geometric canopy.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0},
{"NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12},
{"NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapedFft(float rawFft) {
    return pow(clamp(rawFft, 0.0, 1.0), 2.5);
}

vec2 hexCoords(vec2 uv, out vec2 id) {
    vec2 r = vec2(1.0, 1.73205);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    vec2 g = dot(a, a) < dot(b, b) ? a : b;
    id = uv - g;
    return g;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = TIME * uSpeed;
    vec2 id;
    vec2 p = hexCoords(uv, id);
    
    float hexDist = max(dot(abs(p), normalize(vec2(1.0, 1.73205))), abs(p.x));
    float edge = smoothstep(uEdgeWidth, uEdgeWidth + 0.02, hexDist);
    
    float rDist = length(id);
    float wave = sin(rDist * 2.0 - t * 3.14159 * 2.0 + uWaveMode * 6.28);
    float pulse = smoothstep(0.7, 1.0, abs(wave)) * (1.0 + 2.0 * shapedFft(uAudioMid));
    
    vec3 col = vec3(0.0, 0.8, 1.0) * (1.0 - edge) * (0.5 + 0.5 * pulse);
    col += vec3(0.9, 0.1, 0.6) * (1.0 - smoothstep(0.0, 0.05, hexDist)) * pulse;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
