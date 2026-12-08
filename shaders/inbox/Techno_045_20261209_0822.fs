/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 rotateHue(vec3 col, float shift) {
    float angle = shift * 6.2831853;
    vec3 k = vec3(0.57735, 0.57735, 0.57735);
    return col * cos(angle) + cross(k, col) * sin(angle) + k * dot(k, col) * (1.0 - cos(angle));
}

float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.8;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);
    
    // Industrial Gate Motion
    float openOffset = (gateOpening * 0.4 + beat * 0.25) * (0.7 + 0.3 * audioMed);
    vec2 p = uv;
    vec2 pGate = abs(p);
    
    // Outer heavy blast frame & cross-truss SDF
    float dFrame = abs(sdBox(pGate - vec2(0.35 + openOffset, 0.0), vec2(0.22, 0.75))) - 0.02;
    float dCore = sdBox(pGate - vec2(0.32 + openOffset, 0.0), vec2(0.18, 0.65));
    float gateSDF = max(dFrame, -dCore);
    
    // Internal interlocking circuit / teeth cuts
    float teeth = cos(pGate.y * gridDensity * 3.14159) * 0.04;
    float teethMask = step(0.0, pGate.x - (0.13 + openOffset + teeth));
    gateSDF = max(gateSDF, -teethMask * 0.03);

    // Central high-tech targeting rail (stays centered for composition depth)
    float dRail = abs(length(p) - 0.18) - 0.01;
    float dSpokes = min(abs(p.x), abs(p.y)) - 0.003;
    float centerReticle = max(dRail, dSpokes);

    // Combined normal estimation via 2.5D gradients
    vec2 eps = vec2(0.003, 0.0);
    float h = min(gateSDF, centerReticle);
    vec2 grad = vec2(
        min(max(abs(sdBox(abs(p + eps.xy) - vec2(0.35 + openOffset, 0.0), vec2(0.22, 0.75))) - 0.02, -sdBox(abs(p + eps.xy) - vec2(0.32 + openOffset, 0.0), vec2(0.18, 0.65))), min(abs(length(p + eps.xy) - 0.18) - 0.01, min(abs((p+eps.xy).x), abs((p+eps.xy).y)) - 0.003)),
        min(max(abs(sdBox(abs(p + eps.yx) - vec2(0.35 + openOffset, 0.0), vec2(0.22, 0.75))) - 0.02, -sdBox(abs(p + eps.yx) - vec2(0.32 + openOffset, 0.0), vec2(0.18, 0.65))), min(abs(length(p + eps.yx) - 0.18) - 0.01, min(abs((p+eps.yx).x), abs((p+eps.yx).y)) - 0.003))
    ) - h;
    vec3 n = normalize(vec3(-grad / eps.x, 0.06));

    // Orbiting 3D point light for gunmetal shading
    vec3 lightPos = vec3(cos(t * 1.5) * 0.7, sin(t * 1.2) * 0.7, 0.45);
    vec3 lightDir = normalize(lightPos - vec3(p, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);
    
    float diff = clamp(dot(n, lightDir), 0.0, 1.0);
    float spec = pow(clamp(dot(n, halfVec), 0.0, 1.0), 32.0 * specularPower);
    float rim = pow(1.0 - clamp(dot(n, viewDir), 0.0, 1.0), 2.5);

    // Heavy Gunmetal base material
    vec3 baseColor = vec3(0.12, 0.14, 0.16) * (diff + 0.1) + vec3(0.7, 0.75, 0.8) * spec * 1.2;
    
    // Accents & Laser Edges
    vec3 accent = rotateHue(accentColor.rgb, hueShift);
    float gateEdgeGlow = exp(-max(gateSDF, 0.0) * 45.0) * laserGlow * (0.8 + 0.4 * audioHigh);
    float reticleGlow = exp(-max(centerReticle, 0.0) * 75.0) * (1.2 + 0.8 * beat);
    
    // Composite with strict Pure Black negative space for Overlay mode
    float shapeMask = smoothstep(0.005, -0.005, gateSDF);
    float reticleMask = smoothstep(0.003, -0.003, centerReticle);
    
    vec3 finalCol = vec3(0.0);
    finalCol += shapeMask * (baseColor + accent * rim * 1.4);
    finalCol += reticleMask * (vec3(0.9) + accent * 0.8);
    finalCol += gateEdgeGlow * accent * 0.65;
    finalCol += reticleGlow * accent * 1.1;
    
    // Beam laser cut in center slit
    float centerLaser = exp(-abs(p.x) * 120.0) * step(pGate.x, 0.13 + openOffset) * (0.6 + 0.5 * beat);
    finalCol += centerLaser * accent * 1.5;

    // Tone mapping highlight protection
    finalCol = finalCol / (1.0 + finalCol * 0.35);

    // Layer 3 strict alpha mapping
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}