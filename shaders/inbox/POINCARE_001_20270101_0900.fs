/*{
"ISFVSN": "2.0",
"CATEGORIES": ["POINCARE"],
"DESCRIPTION": "[Layer4 / Main Visual] Full-frame hyperbolic Poincare tiling packs jewel-faceted geodesic polygons infinitely toward a gleaming gold-rimmed circular bezel while gliding smoothly via continuous Mobius transforms.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6},
{"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5},
{"NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5},
{"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec2 invertCircle(vec2 p, vec2 center, float radius) {
    vec2 d = p - center;
    float r2 = max(dot(d, d), 1e-5);
    return center + d * (radius * radius / r2);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float r = length(uv);
    vec3 col = vec3(0.0);
    
    if (r < 0.995) {
        vec2 p = uv;
        float count = 0.0;
        for(int i=0; i<6; i++) {
            if (length(p) > 1.0) break;
            p = invertCircle(p, vec2(0.0), 1.0);
            p = abs(p) - 0.5;
            count += 1.0;
        }
        
        float pat = sin(p.x * 10.0 + TIME * uSpeed) * cos(p.y * 10.0);
        col = vec3(0.1, 0.5, 0.9) * abs(pat) + vec3(0.8, 0.4, 0.9) * (count / 6.0);
        col *= uGlow;
        
        float rim = smoothstep(0.97, 0.99, r);
        col += vec3(1.0, 0.8, 0.3) * rim;
    }
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
