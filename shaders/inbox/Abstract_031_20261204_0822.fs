/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic vibrant neon plasma vortex layer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

float fbm(vec2 p) {
    float total = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++) {
        total += amp * (sin(p.x) * cos(p.y));
        p = rot(0.7) * p * 2.05;
        amp *= 0.5;
    }
    return total;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    float dist = length(st);
    float angle = atan(st.y, st.x);
    
    // Twist distortion
    angle += sin(dist * 8.0 - t * pulseSpeed) * twist;
    vec2 uv = vec2(cos(angle), sin(angle)) * dist * scale;
    
    // Domain Warping
    vec2 q = vec2(fbm(uv + vec2(0.0, t * 0.2)), fbm(uv + vec2(1.7, t * 0.3)));
    vec2 r = vec2(fbm(uv + q * 3.0 + vec2(t * 0.4, 0.5)), fbm(uv + q * 2.5 - vec2(0.3, t * 0.5)));
    
    float pattern = fbm(uv + r * complexity * 4.0);
    pattern = pow(abs(pattern), 0.8) * 1.5;
    
    // Color generation with vibrant neon hue shifts
    float h = hueShift + pattern * 0.4 + t * 0.05 + dist * 0.3;
    vec3 baseCol = hsv2rgb(vec3(fract(h), 0.85, 1.0));
    
    // Glow and contrast adjustments
    vec3 col = baseCol * (pattern * glowIntensity);
    col += vec3(pow(pattern, 3.0)) * 0.4; // Highlight accent
    
    // Soft vignette/center vignette to protect centered logos
    col *= smoothstep(0.05, 0.35, dist) * smoothstep(1.5, 0.5, dist);
    
    // Soft compression
    col = col / (1.0 + col * 0.3);
    
    gl_FragColor = vec4(col, 1.0);
}