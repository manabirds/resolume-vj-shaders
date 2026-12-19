/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0,0.0)), hash(i + vec2(1.0,0.0)), u.x),
               mix(hash(i + vec2(0.0,1.0)), hash(i + vec2(1.0,1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = rot * p * 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.1, 0.33, 0.67); // Indigo, Violet, Cyan, Pearl Rose
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float ang = loopProgress * 6.2831853;
    vec2 tMod = vec2(cos(ang), sin(ang));
    
    vec2 p = uv * uScale;
    
    // 2-stage Inigo Quilez domain warping
    vec2 q = vec2(fbm(p), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + uWarpDepth * q + tMod), fbm(p + uWarpDepth * q + tMod.yx + vec2(8.3, 2.8)));
    float f = fbm(p + r);
    
    // Cosine palette color mapping
    float val = length(q) * 0.4 + length(r) * 0.4 + f * 0.5;
    vec3 col = palette(val);
    
    // Pseudo-specular silk sheen
    vec2 eps = vec2(0.01, 0.0);
    float dfdx = (fbm(p + r + eps.xy) - fbm(p + r - eps.xy)) / 0.02;
    float dfdy = (fbm(p + r + eps.yx) - fbm(p + r - eps.yx)) / 0.02;
    vec3 normal = normalize(vec3(-dfdx, -dfdy, 1.0));
    vec3 lightDir = normalize(vec3(tMod, 0.8));
    float spec = pow(max(dot(normal, lightDir), 0.0), 16.0) * uSheen;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.5;
    col += vec3(spec) + audioBoost * vec3(0.8, 0.6, 1.0);
    
    if (hueShift > 0.01) {
        col = mix(col, col.brg, hueShift);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
