/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Two-stage domain-warped silk and opal marble [Layer 4 / Main Visual Loop]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

mat2 rot(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 m = rot(0.37);
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = m * p * 2.02;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float angle = loopProgress * 6.2831853;
    vec2 tCirc = vec2(cos(angle), sin(angle)) * 0.8;
    
    // Two-stage Inigo Quilez Domain Warping
    vec2 q = vec2(fbm(p + tCirc), fbm(p + vec2(5.2, 1.3) + tCirc.yx));
    vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + 0.5 * tCirc),
                  fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - 0.5 * tCirc));
    float f = fbm(p + r);
    
    // Cosine Palette (Indigo, Violet, Cyan, Pearl Rose)
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (f * vec3(1.0, 1.0, 1.0) + vec3(0.65, 0.55, 0.25)));
    col = mix(col, vec3(0.05, 0.02, 0.15), length(q) * 0.6);
    col = mix(col, vec3(0.2, 0.8, 0.9), length(r) * 0.45);
    col += vec3(0.9, 0.6, 0.7) * smoothstep(0.4, 0.7, f) * 0.4;
    
    // Pseudo-specular silk sheen
    float eps = 0.015;
    float fX = fbm(p + r + vec2(eps, 0.0));
    float fY = fbm(p + r + vec2(0.0, eps));
    vec3 norm = normalize(vec3((fX - f) / eps, (fY - f) / eps, 0.15));
    float sheen = pow(max(dot(norm, normalize(vec3(0.5, 0.8, 1.0))), 0.0), 12.0) * uSheen;
    col += vec3(0.95, 0.98, 1.0) * sheen;
    col *= (1.0 + shapeAudio(uAudioLow) * 0.8);
    
    gl_FragColor = vec4(col, 1.0);
}
