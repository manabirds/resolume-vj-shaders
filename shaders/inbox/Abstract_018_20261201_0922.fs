/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant swirling neon plasma vortex with rich color contrast",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "detail", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 6.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 p) {
    return sin(p.x) * sin(p.y);
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 6; i++) {
        if (float(i) >= detail) break;
        f += w * noise(p);
        p = p * 2.02 + vec2(1.7, 9.2);
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;
    
    float r = length(st);
    float a = atan(st.y, st.x);
    
    // Swirling distortion
    vec2 p = st * vortexScale;
    p += vec2(cos(t + r * 3.0), sin(t - r * 3.0)) * warpStrength;
    
    // Domain Warping
    vec2 q = vec2(0.0);
    q.x = fbm(p + vec2(0.0, 0.0) + t * 0.5);
    q.y = fbm(p + vec2(5.2, 1.3) + t * 0.3);
    
    vec2 r_warp = vec2(0.0);
    r_warp.x = fbm(p + 4.0 * q + vec2(1.7, 9.2) + t * 0.4);
    r_warp.y = fbm(p + 4.0 * q + vec2(8.3, 2.8) + t * 0.2);
    
    float f = fbm(p + 4.0 * r_warp);
    
    // Color generation based on warping and radius
    float h = fract(hueShift + f * 0.8 + r * 0.3 + t * 0.1);
    float s = clamp(colorSaturation, 0.0, 1.0);
    float v = pow(clamp(f * 1.5, 0.0, 1.0), 1.5);
    
    vec3 color = hsv2rgb(vec3(h, s, v));
    
    // High intensity neon accents
    vec3 accent = hsv2rgb(vec3(fract(h + 0.33), 0.9, 1.0));
    color += accent * pow(clamp(r_warp.x * r_warp.y * 3.0, 0.0, 1.0), 2.0) * glowIntensity;
    
    // Soft vignette background compression
    float vignette = smoothstep(1.2, 0.2, r);
    color *= vignette;
    
    // Tone mapping / highlight compression
    color = color / (1.0 + color * 0.4);
    color *= glowIntensity * 1.2;
    
    gl_FragColor = vec4(color, 1.0);
}