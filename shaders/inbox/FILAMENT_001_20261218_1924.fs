/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p, vec2 loopOffset) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 4; i++) {
        v += a * (1.0 - abs(noise(p + loopOffset) * 2.0 - 1.0));
        p = p * 2.02 + vec2(1.7, 9.2);
        loopOffset = loopOffset * 1.5 + vec2(0.3, 0.7);
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 loopCirc = vec2(cos(t), sin(t)) * 1.2;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float sym = max(1.0, floor(uSymmetry + 0.5));
    a = mod(a + 3.14159265 / sym, 6.2831853 / sym) - 3.14159265 / sym;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    vec2 warp = vec2(fbm(p + loopCirc, loopCirc * 0.5), fbm(p + vec2(5.2, 1.3) - loopCirc, loopCirc * 0.5));
    float arc = fbm(p + warp * 2.0, loopCirc);
    arc = pow(arc, uTightness * (1.0 - pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 0.4));
    
    float centerFalloff = smoothstep(1.3, 0.1, r);
    arc *= centerFalloff;
    
    vec3 cCyan = vec3(0.0, 0.85, 1.0);
    vec3 cPurple = vec3(0.9, 0.2, 1.0);
    vec3 cWhite = vec3(1.0, 1.0, 1.0);
    
    vec3 col = mix(cCyan, cPurple, sin(r * 8.0 - t * 2.0) * 0.5 + 0.5) * arc * 3.5;
    col += cWhite * pow(arc, 2.5) * 4.0;
    
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.1, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
