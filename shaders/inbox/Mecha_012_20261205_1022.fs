/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core with 2.5D normal mapping and dynamic lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "coreScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "lightOrbitSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "specularStrength", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "plasmaPulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.55, 0.20, 0.85) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

float sdGear(vec2 p, float r, float teeth, float toothH, float tSpeed) {
    float a = atan(p.y, p.x) + TIME * tSpeed;
    float d = length(p) - r;
    float tooth = sin(a * teeth) * toothH;
    return d - tooth;
}

float reactorSDF(vec2 p) {
    p /= max(coreScale, 0.01);
    float r = length(p);
    
    // Outer toothed gear
    float g1 = abs(sdGear(p, 0.78, floor(24.0 * gearComplexity), 0.035, speed * 0.4)) - 0.03;
    
    // Middle counter-rotating turbine ring
    float g2 = abs(sdGear(p, 0.54, floor(16.0 * gearComplexity), 0.025, -speed * 0.6)) - 0.025;
    
    // Inner lock notched ring
    float g3 = abs(sdGear(p, 0.32, floor(8.0 * gearComplexity), 0.02, speed * 0.9)) - 0.02;
    
    // Radial struts
    float a = atan(p.y, p.x) + TIME * speed * 0.15;
    float struts = abs(sin(a * 4.0)) * r - 0.015;
    struts = max(struts, r - 0.82);
    struts = max(struts, 0.28 - r);
    
    float d = min(min(g1, g2), min(g3, struts));
    return d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float ang = atan(uv.y, uv.x);

    // 2.5D Normal estimation
    vec2 eps = vec2(0.003, 0.0);
    float h = reactorSDF(uv);
    vec3 N = normalize(vec3(
        reactorSDF(uv + eps.xy) - reactorSDF(uv - eps.xy),
        reactorSDF(uv + eps.yx) - reactorSDF(uv - eps.yx),
        0.045
    ));

    // Orbiting 3D light
    float lA = TIME * lightOrbitSpeed;
    vec3 lightPos = vec3(cos(lA) * 0.65, sin(lA) * 0.65, 0.35);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);

    // Shading on mecha surface
    float diff = max(dot(N, lightDir), 0.0);
    float spec = pow(max(dot(N, halfVec), 0.0), 24.0) * specularStrength;
    float rim = pow(1.0 - max(dot(N, viewDir), 0.0), 3.0) * 0.8;

    // Base mecha color & mask
    float mechaMask = smoothstep(0.005, -0.005, h);
    vec3 armorColor = vec3(0.08, 0.10, 0.13);
    vec3 litMecha = (armorColor * (0.3 + 0.7 * diff) + spec * vec3(0.9, 0.95, 1.0) + rim * palette(0.2)) * mechaMask;

    // Plasma Rings & Core Energy
    float pulse = sin(TIME * speed * 4.0) * 0.5 + 0.5;
    float ring1 = 0.008 / (abs(r - 0.43 * coreScale) + 0.005);
    float ring2 = 0.006 / (abs(r - 0.66 * coreScale) + 0.006);
    float coreGlow = (0.015 / (r + 0.04)) * (1.0 + plasmaPulse * pulse);
    
    // Sweeping radar / lock-on laser line
    float sweepAng = mod(ang - TIME * speed * 2.0, 6.28318);
    float sweep = smoothstep(0.12, 0.0, sweepAng) * exp(-r * 2.5) * 1.4;

    // Color compositions
    vec3 energyColor = palette(r * 0.8 - TIME * 0.15);
    vec3 laserColor = palette(0.55);
    
    vec3 plasma = (ring1 * 0.7 + ring2 * 0.5 + coreGlow) * energyColor;
    vec3 reticle = sweep * laserColor;
    
    // Hex/cross ticks on outer reactor rim
    float ticks = smoothstep(0.02, 0.0, abs(sin(ang * 16.0))) * smoothstep(0.015, 0.0, abs(r - 0.88 * coreScale));
    plasma += ticks * palette(0.8) * 1.2;

    // Combine mecha structural elements + luminous energy
    vec3 col = litMecha + (plasma + reticle) * glowIntensity;

    // Vignette & Contrast tonemapping (prevent blown-out whiteout)
    col *= smoothstep(1.3, 0.3, r);
    col = col / (1.0 + col * 0.45);

    gl_FragColor = vec4(col, 1.0);
}