/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy Brutalist Industrial Reactor Vault",
  "CREDIT": "Resolume Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateSpread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "trussDetail", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "accentGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cameraTilt", "TYPE": "float", "DEFAULT": 0.15, "MIN": -0.5, "MAX": 0.5 }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float h) {
    return vec3(0.5) + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + h));
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, out float isLaser) {
    isLaser = 0.0;
    float zSp = 3.5 / max(gridDensity, 0.1);
    float zCell = floor((p.z + zSp * 0.5) / zSp);
    vec3 q = p;
    q.z = mod(q.z + zSp * 0.5, zSp) - zSp * 0.5;

    // Heavy brutalist pillars & blast gates (Empty central corridor safe: x > 1.1)
    float shift = sin(zCell * 1.3 + TIME * speed * 2.0) * 0.45 * gateSpread;
    vec3 pLeft = q - vec3(-1.85 - shift, 0.0, 0.0);
    vec3 pRight = q - vec3(1.85 + shift, 0.0, 0.0);

    float monoliths = min(sdBox(pLeft, vec3(0.65, 3.2, 1.2)), sdBox(pRight, vec3(0.65, 3.2, 1.2)));

    // Horizontal interlocking support beams
    vec3 pBeam = q;
    pBeam.y = abs(pBeam.y) - 1.8;
    float beams = sdBox(pBeam, vec3(3.2, 0.25, 0.4 * trussDetail));
    monoliths = min(monoliths, beams);

    // Industrial floor/ceiling segmented ribs
    vec3 pRib = q;
    pRib.y = abs(pRib.y) - 2.6;
    float ribs = sdBox(pRib, vec3(2.5, 0.15, 0.25));
    monoliths = min(monoliths, ribs);

    // Sharp high-voltage neon conduit edges running along the monolith rims
    vec3 pNeonL = q - vec3(-1.2 - shift, 0.0, 0.0);
    vec3 pNeonR = q - vec3(1.2 + shift, 0.0, 0.0);
    float neonRims = min(sdBox(pNeonL, vec3(0.04, 3.0, 0.04)), sdBox(pNeonR, vec3(0.04, 3.0, 0.04)));

    if (neonRims < monoliths) {
        isLaser = 1.0;
        return neonRims;
    }
    return monoliths;
}

vec3 calcNormal(vec3 p) {
    float dummy;
    vec2 e = vec2(0.002, 0.0);
    return normalize(vec3(
        map(p + e.xyy, dummy) - map(p - e.xyy, dummy),
        map(p + e.yxy, dummy) - map(p - e.yxy, dummy),
        map(p + e.yyx, dummy) - map(p - e.yyx, dummy)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    // Safe camera strictly keeping central tunnel (radius < 1.0) empty
    vec3 ro = vec3(0.0, 0.0, t * 4.0);
    vec3 rd = normalize(vec3(uv, 1.15));
    rd.yz = rot(cameraTilt + sin(t * 0.4) * 0.08) * rd.yz;
    rd.xz = rot(sin(t * 0.3) * 0.05) * rd.xz;

    float depth = 0.2;
    float isLaser = 0.0;
    float hitLaser = 0.0;
    int hitIndex = -1;

    for (int i = 0; i < 38; i++) {
        vec3 p = ro + rd * depth;
        float d = map(p, isLaser);
        if (d < 0.005) {
            hitIndex = i;
            hitLaser = isLaser;
            break;
        }
        depth += d * 0.85;
        if (depth > 26.0) break;
    }

    vec3 col = vec3(0.02, 0.025, 0.03); // Deep industrial gunmetal background

    if (hitIndex >= 0) {
        vec3 hitPos = ro + rd * depth;
        vec3 n = calcNormal(hitPos);
        
        // Dynamic industrial mobile point light
        vec3 lightPos = ro + vec3(sin(t * 1.5) * 0.6, cos(t * 1.2) * 0.8, 4.0);
        vec3 lDir = normalize(lightPos - hitPos);
        vec3 vDir = -rd;
        vec3 hDir = normalize(lDir + vDir);

        float diff = max(dot(n, lDir), 0.0);
        float spec = pow(max(dot(n, hDir), 0.0), 32.0) * specularPower;
        float rim = pow(1.0 - max(dot(n, vDir), 0.0), 3.0);

        // Metallic structural plating
        vec3 baseMetal = vec3(0.18, 0.2, 0.24) + vec3(0.1) * fract(sin(floor(hitPos.z * 1.2)) * 43.0);
        vec3 lit = baseMetal * (diff * 0.85 + 0.15) + vec3(0.8, 0.85, 0.95) * spec * 1.2;
        lit += vec3(0.2, 0.25, 0.35) * rim;

        // Accent color (Techno Red to Cyan shift)
        vec3 accentCol = palette(hueShift + 0.02);
        if (hitLaser > 0.5) {
            lit = accentCol * 2.8 * accentGlow;
        }

        // Atmospheric depth falloff
        float fog = exp(-depth * 0.08);
        col = mix(vec3(0.015, 0.02, 0.03), lit, fog);
    }

    // Center volumetric corridor laser beam glow
    float beamLine = length(uv.x);
    vec3 neonBeam = palette(hueShift) * (0.015 / (beamLine + 0.05)) * accentGlow;
    col += neonBeam * 0.6;

    // Tone mapping and contrast crunch
    col = col / (col + vec3(0.75));
    col = pow(col, vec3(1.15));

    gl_FragColor = vec4(col, 1.0);
}