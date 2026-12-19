/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 34.45);
    return fract(p.x * p.y);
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

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t)) * 0.2;
    
    uv *= uScale;
    vec2 q = uv + tCircle;
    
    float n1 = fbm(q);
    float n2 = fbm(q + vec2(n1) + tCircle);
    
    float f = pow(1.0 - abs(n2), 3.0) * uDensity;
    
    float stars = 0.0;
    vec2 stGrid = fract(uv * 15.0 + tCircle * 2.0) - 0.5;
    float starHash = hash(floor(uv * 15.0));
    if (starHash > 0.92) {
        float dStar = length(stGrid);
        stars = smoothstep(0.15, 0.0, dStar) * starHash * uStarfield;
    }
    
    vec3 col = vec3(0.02, 0.01, 0.06);
    vec3 cIndigo = vec3(0.1, 0.05, 0.3);
    vec3 cViolet = vec3(0.4, 0.1, 0.6);
    vec3 cCyan = vec3(0.0, 0.6, 0.9);
    vec3 cGold = vec3(0.9, 0.7, 0.2);
    
    col = mix(col, cIndigo, f);
    col = mix(col, cViolet, f * f);
    col += cCyan * pow(f, 4.0);
    col += cGold * pow(f, 6.0) * (1.0 + clamp(uAudioLow, 0.0, 1.0) * 2.5);
    col += vec3(stars);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 0.8);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
