/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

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
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = rot * p * 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    float r = length(st);
    float angle = atan(st.y, st.x);
    
    // Polar domain warp
    vec2 p = vec2(angle * 1.5, r * vortexScale);
    p.x += sin(r * 4.0 - t) * warpIntensity;
    
    // Domain warping noise layers
    vec2 q = vec2(fbm(p + vec2(0.0, t * 0.2)), fbm(p + vec2(t * 0.3, 0.0)));
    vec2 r_warp = vec2(fbm(p + 3.0 * q + vec2(1.7, 9.2) + 0.15 * t), fbm(p + 3.0 * q + vec2(8.3, 2.8) + 0.126 * t));
    
    float f = fbm(p + 4.0 * r_warp);
    
    // High contrast neon palette generation
    float hue = fract(hueShift + f * 0.8 + r * 0.3 + t * 0.05);
    float sat = clamp(colorSaturation, 0.0, 1.0);
    float val = pow(f * 1.4, 1.5) * glowIntensity;
    
    vec3 col = hsv2rgb(vec3(hue, sat, val));
    
    // Inner vortex core glow & outer vignette attenuation
    col += hsv2rgb(vec3(fract(hue + 0.3), 0.8, 1.0)) * (0.15 / (r + 0.1)) * glowIntensity;
    col *= smoothstep(1.2, 0.1, r);
    
    // Soft compression to prevent clipping
    col = col / (1.0 + col * 0.5);
    
    gl_FragColor = vec4(col, 1.0);
}