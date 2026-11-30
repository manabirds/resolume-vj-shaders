/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Flashy neon starburst visual overlay for pop festivals.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "starDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "starSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "burstRadius", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twinkleSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 5.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdStar4(in vec2 p, in float r, in float rf) {
    p = abs(p);
    float d = (p.x + p.y) * 0.70710678;
    return max(d - r, (max(p.x, p.y) - r * rf));
}

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    vec3 finalColor = vec3(0.0);
    
    float angle = atan(st.y, st.x);
    float dist = length(st);
    
    float sector = floor((angle + PI) / (2.0 * PI) * starDensity);
    float sectorAngle = (sector + 0.5) * (2.0 * PI / starDensity) - PI;
    
    for (float i = 0.0; i < 3.0; i++) {
        float seed = sector + i * 17.13;
        float rnd = hash21(vec2(seed, 1.0));
        float rnd2 = hash21(vec2(seed, 2.0));
        
        float spawnDist = fract(t * (0.2 + 0.3 * rnd) + rnd2) * burstRadius;
        vec2 starPos = vec2(cos(sectorAngle), sin(sectorAngle)) * spawnDist;
        
        vec2 dPos = st - starPos;
        
        // Rotate individual stars slightly
        float rot = t * (1.0 + rnd) + rnd2 * 6.28;
        mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
        dPos = m * dPos;
        
        float size = starSize * (0.05 + 0.08 * sin(t * twinkleSpeed + rnd2 * 6.28) + 0.05);
        float d = sdStar4(dPos, size, 0.25);
        
        float core = smoothstep(0.003, 0.0, d);
        float glow = exp(-max(0.0, d) * 35.0) * glowIntensity;
        
        float hue = fract(hueShift + rnd * 0.4 + dist * 0.3 + t * 0.1);
        vec3 col = hsv2rgb(vec3(hue, 0.85, 1.0));
        
        float fade = smoothstep(burstRadius, burstRadius * 0.5, spawnDist) * smoothstep(0.0, 0.2, spawnDist);
        finalColor += (col * core + col * glow * 0.6) * fade;
    }
    
    // Tone mapping to prevent over-exposure
    finalColor = finalColor / (1.0 + finalColor);
    
    // Layer 3 format (Luma alpha for Add/Screen blending)
    float alpha = clamp(max(max(finalColor.r, finalColor.g), finalColor.b), 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}