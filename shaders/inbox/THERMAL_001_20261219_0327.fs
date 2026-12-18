/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 inferno(float t) {
    t = clamp(t, 0.0, 1.0);
    vec3 c0 = vec3(0.0, 0.02, 0.15);
    vec3 c1 = vec3(0.4, 0.05, 0.5);
    vec3 c2 = vec3(0.85, 0.2, 0.2);
    vec3 c3 = vec3(0.98, 0.6, 0.0);
    vec3 c4 = vec3(1.0, 0.98, 0.6);
    
    float s0 = 0.25, s1 = 0.5, s2 = 0.75;
    if (t < s0) return mix(c0, c1, t / s0);
    if (t < s1) return mix(c1, c2, (t - s0) / (s1 - s0));
    if (t < s2) return mix(c2, c3, (t - s1) / (s2 - s1));
    return mix(c3, c4, (t - s2) / (1.0 - s2));
}

float noise(vec2 p) {
    return sin(p.x) * cos(p.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    vec2 shift = vec2(100.0);
    mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
    for (int i = 0; i < 4; ++i) {
        v += a * noise(p);
        p = rot * p * 2.0 + shift;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float progress = mod(TIME * uSpeed, 8.0) / 8.0;
    float tSec = progress * 6.2831853;
    vec2 cTime = vec2(cos(tSec), sin(tSec));
    
    vec2 st = uv * uScale;
    vec2 q = vec2(fbm(st + cTime), fbm(st + vec2(1.7, 9.2) + cTime.yx));
    vec2 r = vec2(fbm(st + 4.0 * q + vec2(8.3, 2.8) + cTime.x * 2.0), fbm(st + 4.0 * q + vec2(3.1, 5.4) - cTime.y * 2.0));
    
    float T = fbm(st + 4.0 * r);
    T = 0.5 + 0.5 * T + uHeatBias;
    
    float audioShape = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    T += audioShape * 0.3 * exp(-length(uv) * 2.0);
    T = clamp(T, 0.0, 1.0);
    
    float contour = abs(sin(T * 31.4159));
    contour = smoothstep(0.2, 0.0, contour) * uContourBoost;
    
    T = fract(T + hueShift);
    vec3 col = inferno(T);
    col += vec3(contour);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
