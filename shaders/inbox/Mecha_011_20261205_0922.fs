/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail sci-fi mecha reactor core with 2.5D normal lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulsePower", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reticleAlpha", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(float t, float shift) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + shift;
    return a + b * cos(6.28318 * (c * t + d));
}

float mapGear(vec2 p, float t, float teeth, float r1, float r2) {
    float a = atan(p.y, p.x) + t;
    float r = length(p);
    float tooth = sin(a * teeth) * 0.035 * gearComplexity;
    float ring1 = abs(r - (r1 + tooth)) - 0.025;
    float ring2 = abs(r - r2) - 0.015;
    return min(ring1, ring2);
}

float mapTurbine(vec2 p, float t, float blades, float rInner, float rOuter) {
    float r = length(p);
    if (r < rInner || r > rOuter) return 1.0;
    float a = atan(p.y, p.x) + t + r * 1.5;
    float b = sin(a * blades);
    return abs(b) * 0.06;
}

float sceneSDF(vec2 p, float t) {
    float g1 = mapGear(p, t * 0.6, 16.0, 0.75, 0.88);
    float g2 = mapGear(p, -t * 0.9, 24.0, 0.52, 0.42);
    float tb = mapTurbine(p, t * 1.5, 8.0, 0.22, 0.40);
    float bolt = abs(length(p) - 0.64) - 0.005;
    float boltDots = length(mod(atan(p.y, p.x) + 0.196, 0.392) - 0.196) * length(p) - 0.015;
    float rings = min(g1, min(g2, min(tb, max(bolt, boltDots))));
    return rings;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= coreScale;

    float t = TIME * speed;
    float pulse = sin(t * 4.0) * 0.5 + 0.5;
    float r = length(uv);
    float ang = atan(uv.y, uv.x);

    // 2.5D Heightfield / Normal estimation
    vec2 eps = vec2(0.003, 0.0);
    float d = sceneSDF(uv, t);
    vec3 n = normalize(vec3(
        sceneSDF(uv + eps.xy, t) - sceneSDF(uv - eps.xy, t),
        sceneSDF(uv + eps.yx, t) - sceneSDF(uv - eps.yx, t),
        0.04
    ));

    // Moving 3D Point Light
    float lA = lightAngle * 6.28318 + t * 0.7;
    vec3 lightPos = vec3(cos(lA) * 0.65, sin(lA) * 0.65, 0.45);
    vec3 p3 = vec3(uv, -clamp(d * 0.5, 0.0, 0.15));
    vec3 lDir = normalize(lightPos - p3);
    vec3 vDir = vec3(0.0, 0.0, 1.0);
    vec3 hDir = normalize(lDir + vDir);

    // Lighting calculation
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 24.0) * specularGlow;
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 3.0);

    // Base Mech Tone & Reactor Glow
    vec3 baseColor = palette(r * 0.8 - t * 0.1, hueShift);
    vec3 mechColor = vec3(0.12, 0.14, 0.18) * (diff + 0.2) + baseColor * (spec * 1.5 + rim * 0.8);
    
    // Distance field edge sharpness
    float mechaMask = smoothstep(0.02, 0.0, d);
    vec3 col = mechColor * mechaMask;

    // Core Plasma energy ball
    float coreR = 0.20 + pulse * 0.03 * pulsePower;
    float coreEdge = abs(r - coreR);
    float corePlasma = 0.025 / (coreEdge + 0.015);
    float coreInside = smoothstep(coreR, 0.0, r) * (1.2 + pulse * 0.8);
    vec3 coreColor = palette(t * 0.5, hueShift + 0.25);
    col += coreColor * (corePlasma * 0.6 + coreInside * 1.2);

    // Sci-Fi Reticle & Laser Sweep
    float sweep = clamp(sin(ang - t * 3.0), 0.0, 1.0);
    sweep = pow(sweep, 32.0) * smoothstep(0.95, 0.2, r) * reticleAlpha;
    float reticleRing = smoothstep(0.005, 0.0, abs(r - 0.95)) + smoothstep(0.004, 0.0, abs(r - 0.64));
    float crosshair = (smoothstep(0.003, 0.0, abs(uv.x)) + smoothstep(0.003, 0.0, abs(uv.y))) * step(0.15, r) * step(r, 0.98);
    col += vec3(0.4, 0.9, 1.0) * (sweep * 1.2 + (reticleRing + crosshair * 0.7) * reticleAlpha);

    // Background Energy Field & Depth Vignette
    float bgHole = smoothstep(0.0, 0.9, r);
    col += palette(r * 2.0 - t * 0.2, hueShift - 0.15) * (0.07 / (d + 0.08)) * bgHole;
    col *= smoothstep(1.3, 0.3, r); // outer vignette

    // Soft Highlight Compression (Anti-Whiteout)
    col = col / (1.0 + col * 0.35);

    gl_FragColor = vec4(col, 1.0);
}