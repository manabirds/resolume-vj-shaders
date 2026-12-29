/*{ "ISFVSN": "2.0", "CATEGORIES": [ "SILKMARBLE" ], "DESCRIPTION": "[Layer4 / Main Visual] Flowing silk and opal marble textures via two-stage domain warping.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x * 10.0 + sin(p.y * 12.0)) * cos(p.y * 10.0 - cos(p.x * 12.0));
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 4; i++) {
        f += w * noise(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
    
    // Two-stage domain warping
    vec2 q = vec2(fbm(p), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2)), fbm(p + uWarpDepth * q + vec2(8.3, 2.8)));
    float f = fbm(p + r);
    
    // Cosine palette mapping (Midnight indigo, royal violet, cyan, pearl rose)
    vec3 a = vec3(0.5, 0.4, 0.6);
    vec3 b = vec3(0.5, 0.4, 0.4);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67);
    
    vec3 col = a + b * cos(6.28318 * (c * f + d));
    
    // Gradient-based pseudo-specular sheen
    float sheen = pow(clamp(f, 0.0, 1.0), 2.0) * uSheen * (1.0 + audioPulse);
    col += vec3(0.8, 0.9, 1.0) * sheen;
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
