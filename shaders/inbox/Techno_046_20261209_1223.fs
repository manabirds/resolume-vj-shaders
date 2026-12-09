/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Industrial Brutalist Blast Gate Overlay with 2.5D specular lighting.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.25, 1.0] },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 6.28318 },
    { "NAME": "circuitDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/

float boxSDF(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float industrialScene(vec2 p, float t, float beat) {
    float d = 100.0;
    vec2 ap = abs(p);
    
    // Sliding blast gates driven by BPM & audioBass
    float slide = (gateOpening * 0.4 + beat * 0.1 + audioBass * 0.15);
    vec2 gateP = vec2(ap.x - slide - 0.7, p.y);
    float gate = boxSDF(gateP, vec2(0.45, 0.95));
    
    // Gate mechanical cutouts
    float cuts = boxSDF(vec2(gateP.x + 0.1, mod(gateP.y + 0.2, 0.4) - 0.2), vec2(0.2, 0.06));
    gate = max(gate, -cuts);
    d = min(d, gate);
    
    // Heavy structural corner truss clamps
    vec2 trussP = ap - vec2(1.1, 0.75);
    float truss = max(boxSDF(trussP, vec2(0.4, 0.35)), -boxSDF(trussP, vec2(0.25, 0.2)));
    d = min(d, truss);
    
    // Center targeting aperture framing (leaves central core safe)
    float centerRing = abs(length(p) - 0.5) - 0.02;
    float spokes = min(abs(p.x), abs(p.y)) - 0.025;
    float reticle = max(centerRing, -spokes);
    d = min(d, reticle);
    
    return d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    // 2.5D SDF Normal Estimation
    float eps = 0.004;
    float d = industrialScene(uv, t, beat);
    vec2 grad = vec2(
        industrialScene(uv + vec2(eps, 0.0), t, beat) - industrialScene(uv - vec2(eps, 0.0), t, beat),
        industrialScene(uv + vec2(0.0, eps), t, beat) - industrialScene(uv - vec2(0.0, eps), t, beat)
    ) / (2.0 * eps);
    
    vec3 N = normalize(vec3(grad, 0.2));
    
    // Orbiting 3D Point Light
    float lAng = lightAngle + t * 0.5;
    vec3 lightPos = vec3(cos(lAng) * 0.8, sin(lAng) * 0.8, 0.5 + 0.2 * sin(t));
    vec3 P = vec3(uv, -d);
    vec3 L = normalize(lightPos - P);
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    
    // Material base & Lighting
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 24.0) * specularGlow;
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);
    
    // Gunmetal Brutalist Surface Texture
    vec3 gunmetal = vec3(0.12, 0.14, 0.16) * (0.8 + 0.4 * sin(uv.y * 120.0 * circuitDensity));
    vec3 surface = (gunmetal * (diff + 0.25) + vec3(0.85, 0.9, 0.95) * spec);
    
    // Neon Rims & Laser Accents
    float edge = smoothstep(0.015, 0.0, abs(d));
    float glow = exp(-max(d, 0.0) * 12.0) * 0.5;
    
    vec3 edgeCol = mix(accentColor.rgb, laserColor.rgb, step(0.65, abs(uv.x) + 0.2 * sin(uv.y * 6.0)));
    vec3 finalGlow = edgeCol * (edge * 1.6 + glow * (0.8 + audioMed * 0.5));
    
    // Composite with background mask (black outside elements)
    vec3 col = vec3(0.0);
    if (d < 0.0) {
        col = surface + edgeCol * rim * 0.6;
    }
    col += finalGlow;
    
    // Subtle central warning laser crosshair pulse
    float cross = max(1.0 - abs(uv.x) * 45.0, 0.0) * step(abs(uv.y), 0.3) +
                  max(1.0 - abs(uv.y) * 45.0, 0.0) * step(abs(uv.x), 0.3);
    col += laserColor.rgb * cross * (0.5 + beat * 0.5 + audioHigh * 0.8);
    
    // Layer 3 Add/Screen Alpha convention
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}