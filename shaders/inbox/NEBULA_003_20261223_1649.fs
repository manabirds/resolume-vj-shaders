/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Deep Space Ionized Nebula and Stardust for Layer 4", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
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
    for (int i = 0; i < 4; i++) {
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
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale + tCircle * 0.2;
    float n1 = fbm(p);
    float n2 = fbm(p * 2.0 - tCircle * 0.5);
    
    float filaments = pow(1.0 - abs(n1 - n2), 3.0) * uDensity;
    filaments += audioBoost * 0.3;

    vec2 stCoord = gl_FragCoord.xy * 0.05;
    float stars = step(0.97, hash(floor(stCoord) + tCircle * 10.0)) * uStarfield;
    stars *= (0.5 + 0.5 * sin(TIME * 5.0 + hash(stCoord) * 6.28));

    vec3 col = cosinePalette(n1 * 0.5 + t * 0.05, vec3(0.5), vec3(0.5), vec3(1.0, 1.0, 1.0), vec3(0.0, 0.33, 0.67));
    col *= filaments;
    col += vec3(stars);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
