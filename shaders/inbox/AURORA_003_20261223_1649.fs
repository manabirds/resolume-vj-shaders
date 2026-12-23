/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Anisotropic Aurora Curtains for Layer 4", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 3; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318530718 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

    vec2 st = vec2(uv.x * uScale + tCircle.x * 0.5, uv.y * 0.2 + t * 0.2);
    float n = fbm(st);
    
    float curtain = smoothstep(uHeight - 0.2, uHeight + 0.1, uv.y + n * 0.4);
    curtain *= smoothstep(0.8, -0.5, uv.y);
    curtain *= (1.0 + audioBoost * 1.5);

    vec3 auroraColor = cosinePalette(n + t * 0.1, vec3(0.5, 0.5, 0.5), vec3(0.5, 0.5, 0.5), vec3(1.0, 1.0, 1.0), vec3(0.0, 0.33, 0.67));
    vec3 col = auroraColor * curtain * uIntensity;

    float bgVig = length(uv);
    col += vec3(0.01, 0.02, 0.05) * (1.0 - bgVig * 0.5);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
