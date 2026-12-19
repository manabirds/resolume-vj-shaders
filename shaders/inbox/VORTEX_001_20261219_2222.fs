/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    p = fract(p * vec2(433.13, 237.42));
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
    for (int i = 0; i < 3; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms - t;
    vec2 p = vec2(cos(spiralCoord), sin(spiralCoord)) + uv * 2.0;
    
    float n = fbm(p);
    float plasma = pow(1.0 - abs(n), 2.5) * uGlow;
    
    vec3 cCyan = vec3(0.0, 0.8, 1.0);
    vec3 cSapphire = vec3(0.0, 0.2, 0.8);
    vec3 cViolet = vec3(0.5, 0.0, 0.9);
    vec3 cGold = vec3(1.0, 0.8, 0.2);
    
    vec3 col = vec3(0.01, 0.0, 0.03);
    col = mix(col, cSapphire, plasma);
    col = mix(col, cViolet, plasma * plasma);
    col += cCyan * pow(plasma, 3.0);
    col += cGold * pow(plasma, 5.0);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 1.5);
    col *= smoothstep(1.2, 0.1, r);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
