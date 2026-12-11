/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mechanical Reactor Core with 2.5D Lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdGear(vec2 p, float r1, float r2, float teeth, float rot) {
    float a = atan(p.y, p.x) + rot;
    float d = length(p);
    float tooth = sin(a * teeth) * 0.025;
    float outer = d - (r2 + tooth);
    float inner = (r1 - 0.015) - d;
    return max(outer, inner);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    float d = length(uv);
    float ang = atan(uv.y, uv.x);

    // 2.5D Normal and Orbiting Point Light
    vec3 lightPos = vec3(loopCirc.x * 0.8, loopCirc.y * 0.8, 0.7);
    vec3 surfaceNormal = normalize(vec3(-uv * 1.5, 0.75));
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);

    float diff = max(dot(surfaceNormal, lightDir), 0.0);
    float spec = pow(max(dot(surfaceNormal, halfVec), 0.0), 32.0 / metallicRoughness);

    // Gear layers
    float g1 = sdGear(uv, coreRadius * 0.65, coreRadius * 0.8, gearTeeth, t);
    float g2 = sdGear(uv, coreRadius * 0.9, coreRadius * 1.05, gearTeeth * 1.5, -t * 1.25);
    float gearEdge = smoothstep(0.008, 0.0, abs(g1)) + smoothstep(0.008, 0.0, abs(g2));
    float gearFill = (1.0 - smoothstep(0.0, 0.01, g1)) * 0.35 + (1.0 - smoothstep(0.0, 0.01, g2)) * 0.35;

    // Plasma Rings and Reticle
    float ring1 = abs(d - coreRadius * 0.45) - 0.008;
    float ring2 = abs(d - coreRadius * 1.2) - 0.006;
    float rings = smoothstep(0.01, 0.0, ring1) + smoothstep(0.01, 0.0, ring2);
    float reticle = (abs(uv.x) < 0.003 && d < coreRadius * 1.3 && d > coreRadius * 0.2 ? 1.0 : 0.0) +
                    (abs(uv.y) < 0.003 && d < coreRadius * 1.3 && d > coreRadius * 0.2 ? 1.0 : 0.0);

    // Reactor Core Glow
    float corePulse = (0.04 + 0.03 * beat) / (abs(d - 0.08) + 0.02);
    float radialBeams = pow(max(0.0, sin(ang * 8.0 + t * 2.0)), 6.0) * smoothstep(coreRadius * 1.3, 0.0, d);

    vec3 baseColor = neonColor.rgb;
    if (hueShift > 0.001) {
        baseColor = fract(baseColor + hueShift);
    }
    vec3 metalCol = vec3(0.55, 0.65, 0.75) * (diff * 0.7 + 0.3) + vec3(spec * 0.85);
    vec3 glowCol = baseColor * (corePulse + radialBeams * 1.5 + rings * 1.8 + gearEdge * 1.2) * plasmaGlow;

    vec3 col = metalCol * gearFill + glowCol + baseColor * reticle * 0.9;
    col = clamp(col, 0.0, 1.2);
    col = col / (1.0 + col * 0.4); // Soft highlight compression

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
