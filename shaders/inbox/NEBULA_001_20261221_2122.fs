/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Deep space nebula with ionized gas filaments and stardust", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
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
    mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
    for(int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = rot * p * 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 16.0) / 16.0 * 6.28318;
    vec2 tCircle = vec2(cos(t), sin(t)) * 0.2;
    
    vec2 p = uv * uScale + tCircle;
    float n1 = fbm(p);
    float n2 = fbm(p * 1.5 - tCircle);
    
    float filaments = pow(1.0 - abs(n1 * 2.0 - 1.0), 3.0);
    filaments *= uDensity;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.8;
    
    vec3 col = cosinePalette(n2 + audioBoost, 
        vec3(0.5, 0.4, 0.6), 
        vec3(0.5, 0.4, 0.4), 
        vec3(1.0, 1.0, 1.0), 
        vec3(0.0, 0.33, 0.67)
    );
    
    col *= filaments;
    col += vec3(0.1, 0.2, 0.4) * n2 * audioBoost;
    
    // Stardust
    vec2 stUV = gl_FragCoord.xy * 0.1;
    float star = step(0.97, hash(floor(stUV))) * hash(floor(stUV) + 42.0);
    col += vec3(0.9, 0.95, 1.0) * star * uStarfield * (0.5 + 0.5 * sin(t + hash(floor(stUV)) * 10.0));
    
    // Tone mapping
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
