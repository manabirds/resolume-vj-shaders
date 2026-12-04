/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core with 2.5D normal lighting and animated mechanical elements.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "gearDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "reticleSpin", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mapHeight(vec2 p, float t) {
    float r = length(p);
    float a = atan(p.y, p.x);
    
    // Base reactor shape
    float h = smoothstep(0.9, 0.0, r) * 0.2;
    
    // Outer Toothed Gear
    float gearA = sin(a * gearDensity + t * 0.5);
    float outerRing = smoothstep(0.75, 0.73, r) * smoothstep(0.55, 0.57, r);
    h += outerRing * (0.15 + 0.1 * smoothstep(-0.2, 0.2, gearA));
    
    // Inner Counter-rotating Turbine
    float innerA = cos(a * (gearDensity * 0.75) - t * 0.8);
    float innerRing = smoothstep(0.52, 0.50, r) * smoothstep(0.32, 0.34, r);
    h += innerRing * (0.12 + 0.08 * smoothstep(-0.1, 0.1, innerA));
    
    // Central Core Dome
    float core = smoothstep(coreRadius, 0.0, r);
    h += core * 0.35;
    
    return h;
}

vec3 calcNormal(vec2 p, float t) {
    vec2 eps = vec2(0.003, 0.0);
    float h = mapHeight(p, t);
    vec3 n = vec3(
        mapHeight(p + eps.xy, t) - h,
        mapHeight(p + eps.yx, t) - h,
        -eps.x * 2.0
    );
    return normalize(-n);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    float r = length(st);
    float a = atan(st.y, st.x);

    // Heightfield Normal calculation
    vec3 N = calcNormal(st, t);
    
    // Dynamic Light Pos (Orbiting)
    vec3 lightPos = vec3(cos(t * 1.5) * 0.6, sin(t * 1.5) * 0.6, 0.8);
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 L = normalize(lightPos - vec3(st, mapHeight(st, t)));
    vec3 H = normalize(L + V);

    // Diffuse & Specular Lighting
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 32.0) * metallic;
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);

    // Base Palette
    vec3 baseColor = hsv2rgb(vec3(fract(0.55 + hueShift), 0.7, 0.15));
    vec3 neonColor = hsv2rgb(vec3(fract(0.05 + hueShift), 0.95, 1.0));
    vec3 coreColor = hsv2rgb(vec3(fract(0.12 + hueShift), 0.85, 1.0));

    // Shading composite
    vec3 col = baseColor * (diff * 0.8 + 0.2) + vec3(spec);
    col += neonColor * rim * 0.6;

    // Glowing Plasma Reactor Core
    float pulse = sin(t * pulseFreq) * 0.5 + 0.5;
    float coreGlow = smoothstep(coreRadius * 0.8, 0.0, r) * (0.8 + 0.4 * pulse);
    col += coreColor * coreGlow * glowIntensity * 1.5;

    // Laser Lock-on Reticles
    float reticleA = a + t * reticleSpin;
    float reticleLines = smoothstep(0.01, 0.0, abs(sin(reticleA * 4.0)));
    float reticleRing = smoothstep(0.005, 0.0, abs(r - 0.38)) + smoothstep(0.005, 0.0, abs(r - 0.78));
    vec3 reticleCol = hsv2rgb(vec3(fract(0.33 + hueShift), 0.9, 1.0));
    col += reticleCol * (reticleLines * reticleRing) * glowIntensity;

    // Energy Surge Pulses
    float wave = sin(r * 25.0 - t * 6.0);
    float surge = smoothstep(0.9, 1.0, wave) * smoothstep(0.8, 0.0, r);
    col += neonColor * surge * glowIntensity;

    // Vignette & Contrast
    col *= smoothstep(1.0, 0.3, r);
    col = clamp(col, 0.0, 1.0);

    gl_FragColor = vec4(col, 1.0);
}