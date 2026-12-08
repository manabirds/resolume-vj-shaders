/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vivid swirling neon plasma vortex with rich dynamic domain warping.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

mat2 rotate2D(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

float fbm(vec2 p, float t) {
    float value = 0.0;
    float amplitude = 0.5;
    float frequency = 1.0;
    for (int i = 0; i < 4; i++) {
        value += amplitude * sin(p.x * frequency + t) * cos(p.y * frequency + t);
        p = rotate2D(0.5) * p * 2.1;
        amplitude *= 0.5;
    }
    return value;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    // Motion & Audio setup
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float t = TIME * speed * 0.4 + beat * 0.1;
    float audioBoost = audioVolume * 0.5 + audioBass * 0.5;
    
    // Twist & Radial scale
    float len = length(st);
    float ang = atan(st.y, st.x);
    ang += sin(len * twist - t * 2.0) * (1.0 + audioBass);
    
    vec2 p = vec2(cos(ang), sin(ang)) * len * zoom;
    
    // Domain Warping
    vec2 q = vec2(0.0);
    q.x = fbm(p + vec2(0.0, t), t);
    q.y = fbm(p + vec2(1.0, 0.5 * t), t);
    
    vec2 r = vec2(0.0);
    r.x = fbm(p + 1.0 * q + vec2(1.7, 9.2) + 0.15 * t, t);
    r.y = fbm(p + 1.0 * q + vec2(8.3, 2.8) + 0.126 * t, t);
    
    float f = fbm(p + r * (complexity + audioMed), t);
    
    // Color synthesis
    vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, clamp(length(q), 0.0, 1.0));
    vec3 palCol = palette(f + hueShift + t * 0.1, vec3(0.5), vec3(0.5), vec3(1.0, 1.0, 1.0), vec3(0.0, 0.33, 0.67));
    
    vec3 finalCol = mix(baseCol, palCol, 0.6);
    
    // Add dynamic glowing ribbons
    float ribbon = abs(sin(f * 6.28318 + t * 3.0));
    ribbon = pow(0.02 / max(ribbon, 0.001), 1.2);
    
    finalCol += palCol * ribbon * glowIntensity * (1.0 + audioHigh * 0.8);
    
    // Contrast & Vignette darkness for depth
    finalCol = smoothstep(0.05, 1.1, finalCol);
    finalCol *= clamp(1.2 - len * 0.8, 0.0, 1.0);
    
    // Layer 4 Main Visual: Alpha set to 1.0
    gl_FragColor = vec4(finalCol, 1.0);
}