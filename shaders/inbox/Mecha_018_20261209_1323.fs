/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha & Plasma Reactor Core with 2.5D lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "metalSpecular", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.0, 1.0] }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float mapHeight(vec2 p, float t, float beat) {
    float r = length(p);
    float a = atan(p.y, p.x);
    
    // Base reactor shape
    float h = smoothstep(1.8, 0.2, r) * 0.2;
    
    // Outer Gear
    float gearN = floor(gearComplexity);
    float gearA = floor(a / (2.0 * PI / gearN) + 0.5) * (2.0 * PI / gearN);
    float gearDiff = cos((a - gearA) * gearN);
    if (r > 1.2 * coreSize && r < 1.5 * coreSize) {
        h += smoothstep(0.0, 0.5, gearDiff) * 0.15;
    }
    
    // Inner Counter-Rotating Gear
    float a2 = a + t * 0.5;
    float gearA2 = floor(a2 / (2.0 * PI / 8.0) + 0.5) * (2.0 * PI / 8.0);
    if (r > 0.6 * coreSize && r < 0.9 * coreSize) {
        h += smoothstep(0.2, 0.8, cos((a2 - gearA2) * 8.0)) * 0.25;
    }
    
    // Central Ring Rim
    float ring = abs(r - 0.4 * coreSize);
    h += smoothstep(0.08, 0.0, ring) * 0.3;
    
    return h;
}

vec3 getNormal(vec2 p, float t, float beat) {
    vec2 e = vec2(0.005, 0.0);
    float h = mapHeight(p, t, beat);
    vec3 n = vec3(
        mapHeight(p + e.xy, t, beat) - mapHeight(p - e.xy, t, beat),
        mapHeight(p + e.yx, t, beat) - mapHeight(p - e.yx, t, beat),
        -e.x * 2.0
    );
    return normalize(-n);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 0.5);
    
    vec2 p = uv * 3.5;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    // Height Map & Normals
    float h = mapHeight(p, t, beat);
    vec3 N = getNormal(p, t, beat);
    
    // Orbiting Light Source
    vec3 lightPos = vec3(cos(t * 1.5) * 2.0, sin(t * 1.5) * 2.0, 2.0);
    vec3 L = normalize(lightPos - vec3(p, h));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    
    // Diffuse & Specular
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 32.0) * metalSpecular;
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);
    
    // Color mixing
    vec3 colPrimary = primaryColor.rgb;
    vec3 colSecondary = secondaryColor.rgb;
    
    // Hue shift algorithm
    if (hueShift > 0.001) {
        vec3 p = vec3(0.55735) * dot(vec3(0.55735), colPrimary);
        colPrimary = p + (colPrimary - p) * cos(2.0 * PI * hueShift) + cross(vec3(0.55735), colPrimary) * sin(2.0 * PI * hueShift);
    }
    
    // Metallic Surface Shading
    vec3 baseColor = mix(vec3(0.05, 0.07, 0.1), vec3(0.3, 0.35, 0.4), h * 2.5);
    vec3 metallic = baseColor * (diff * 0.8 + 0.2) + vec3(spec);
    
    // Plasma Core Glow
    float plasmaR = abs(r - (0.35 + beat * 0.05) * coreSize);
    float plasma = smoothstep(0.12, 0.0, plasmaR);
    plasma += smoothstep(0.4, 0.0, r) * 1.5;
    vec3 plasmaCol = mix(colPrimary, colSecondary, sin(a * 3.0 + t * 2.0) * 0.5 + 0.5);
    
    // Laser Reticle Overlay
    vec2 rotP = rot(t * -0.3) * p;
    float crosshair = smoothstep(0.015, 0.0, abs(rotP.x)) + smoothstep(0.015, 0.0, abs(rotP.y));0;
    crosshair *= step(0.5, r) * step(r, 1.6);
    
    // Final Composition
    vec3 finalCol = metallic;
    finalCol += plasma * plasmaCol * glowIntensity * (1.0 + audioHigh);
    finalCol += rim * colPrimary * 0.6;
    finalCol += crosshair * colSecondary * 0.8;
    
    // Audio surge pulse
    finalCol += colPrimary * (beat * 0.25) * smoothstep(1.5, 0.0, r);
    
    // Dark background mask
    finalCol *= smoothstep(1.85, 1.2, r);
    
    gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}