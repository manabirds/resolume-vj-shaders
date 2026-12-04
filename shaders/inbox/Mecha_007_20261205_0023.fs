/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core with 2.5D SDF lighting and rotating gear elements.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "gearDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseFreq", "TYPE": "float", "DEFAULT": 4.0, "MIN": 0.5, "MAX": 10.0 }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mapHeight(vec2 uv, float t) {
    uv *= 2.0;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Outer Ring with Teeth
    float gearAngle = floor(a * gearDensity / (2.0 * PI)) * (2.0 * PI / gearDensity);
    float gearDiff = sin(a * gearDensity) * 0.04;
    float ring1 = smoothstep(0.8 + gearDiff, 0.82 + gearDiff, r) - smoothstep(0.92, 0.94, r);
    
    // Inner Counter-Rotating Turbine
    vec2 uv2 = rot(-t * 0.7) * uv;
    float a2 = atan(uv2.y, uv2.x);
    float blades = sin(a2 * (gearDensity * 0.5)) * 0.05;
    float ring2 = smoothstep(0.5 + blades, 0.53 + blades, r) - smoothstep(0.68, 0.7, r);
    
    // Central Plasma Core border
    float core = smoothstep(coreRadius * 0.35, coreRadius * 0.4, r) - smoothstep(coreRadius * 0.42, coreRadius * 0.45, r);
    
    return max(max(ring1 * 0.8, ring2 * 0.6), core);
}

vec3 calculateNormal(vec2 uv, float t) {
    vec2 eps = vec2(0.003, 0.0);
    float h = mapHeight(uv, t);
    float hx = mapHeight(uv + eps.xy, t) - h;
    float hy = mapHeight(uv + eps.yx, t) - h;
    return normalize(vec3(-hx, -hy, 0.05));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    // Rotated domain for animated mechanical elements
    vec2 rotUv = rot(t * 0.3) * uv;
    float r = length(uv);
    
    // Height & Normal Estimation for 2.5D SDF Metallic Shader
    float h = mapHeight(rotUv, t);
    vec3 N = calculateNormal(rotUv, t);
    
    // Orbiting 3D light sources
    vec3 lightPos = vec3(cos(t * 1.5) * 0.6, sin(t * 1.5) * 0.6, 0.5);
    vec3 L = normalize(lightPos - vec3(uv, 0.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    
    // Diffuse & Specular
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 32.0) * metallic;
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);
    
    // Color Palette based on HueShift
    vec3 baseColor = hsv2rgb(vec3(hueShift + 0.55, 0.7, 0.9));
    vec3 coreColor = hsv2rgb(vec3(hueShift + 0.1, 0.85, 1.0));
    
    // Core Plasma Glow
    float pulse = sin(t * pulseFreq) * 0.15 + 0.85;
    float coreGlow = smoothstep(coreRadius * 0.45, 0.0, r) * pulse;
    
    // Reticle Sweep & Beams
    float sweep = smoothstep(0.0, 0.15, abs(sin(atan(uv.y, uv.x) * 2.0 + t * 2.0)));
    float reticle = (smoothstep(0.003, 0.0, abs(uv.x)) + smoothstep(0.003, 0.0, abs(uv.y))) * step(r, 0.95);
    
    // Final Shading Assembly
    vec3 finalCol = vec3(0.0);
    
    // Metallic Mechanical Geometry
    finalCol += (diff * baseColor + spec * vec3(1.0) + rim * coreColor) * h;
    
    // Core & Glowing Accent Rings
    finalCol += coreColor * coreGlow * glowIntensity * 1.5;
    finalCol += baseColor * sweep * (1.0 - smoothstep(0.4, 0.85, r)) * 0.4;
    finalCol += vec3(0.8, 0.95, 1.0) * reticle * glowIntensity;
    
    // Tone mapping to prevent severe whiteout
    finalCol = finalCol / (1.0 + finalCol * 0.5);
    
    // Alpha calculation for Layer 3 Overlay (pure dark backdrop threshold)
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalCol, alpha);
}