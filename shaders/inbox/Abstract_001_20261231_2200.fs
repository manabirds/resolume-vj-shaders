/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vibrant chromatic liquid ribbons twist through a high-saturation domain-warped whirlpool of electric pinks and deep cyan hues.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "warpDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }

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
        p = p * 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.25, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    // Complex logarithmic spiral coordinates
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec2 p = vec2(log(r + 0.1) - t * 0.5, theta + r * 1.5 + tCircle.x);
    
    // Multi-octave domain warped noise
    vec2 q = vec2(fbm(p * scale + tCircle), fbm(p * scale - tCircle));
    vec2 r_warp = vec2(fbm(p + warpDepth * q + tCircle), fbm(p + warpDepth * q - tCircle));
    float f = fbm(p + r_warp);
    
    vec3 col = palette(f * 2.5 + r * 1.2 + hueShift);
    col += 0.2 * vec3(audioBass, audioMed, audioHigh);
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
