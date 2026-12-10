/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

mat2 rotate2D(float angle) {
    float s = sin(angle), c = cos(angle);
    return mat2(c, -s, s, c);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    // Beat & Audio pulses
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioBoost = 1.0 + audioBass * 0.8 + audioVolume * 0.4;
    float t = TIME * speed * 0.4 + (phase * 0.1);
    
    // Dynamic polar domain warping
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Twist distortion
    a += twist / (r + 0.2) * sin(t * 0.5);
    uv = vec2(cos(a), sin(a)) * r;
    uv *= rotate2D(t * 0.2 + beatPulse * 0.1);
    uv *= zoom;
    
    vec3 finalColor = vec3(0.0);
    vec2 p = uv;
    
    // Multilayered swirling domain warping
    for (float i = 0.0; i < 4.0; i++) {
        if (i >= complexity * 2.0 + 1.0) break;
        
        vec2 prevP = p;
        p.x += sin(p.y * 3.0 + t + i * 1.5) * 0.4;
        p.y += cos(p.x * 3.0 - t * 1.2 + i * 2.0) * 0.4;
        p *= rotate2D(0.5 + i * 0.3);
        
        float dist = length(p);
        float ribbon = abs(sin(dist * 6.0 - t * 2.0 + i)) * 0.15 + 0.02;
        float intensity = 0.01 / (abs(length(prevP - p) - ribbon) + 0.015);
        
        // Vibrant Palette blending with inputs
        float colorGrad = dist * 0.4 + hueShift + i * 0.25 + t * 0.1;
        vec3 col = mix(primaryColor.rgb, secondaryColor.rgb, sin(colorGrad * PI) * 0.5 + 0.5);
        col += palette(colorGrad, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
        
        finalColor += col * intensity * (1.0 / (i + 1.0));
    }
    
    // Audio glow enhancement
    finalColor *= glowIntensity * audioBoost;
    finalColor += vec3(0.05, 0.1, 0.2) * beatPulse * 0.3;
    
    // Vignette & Soft Highlight Compression
    float vignette = smoothstep(1.5, 0.2, r);
    finalColor *= vignette;
    finalColor = finalColor / (1.0 + finalColor * 0.4); // Soft tone mapping to prevent whiteout
    
    gl_FragColor = vec4(finalColor, 1.0);
}