/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed EDM Mainstage Perspective Hex-Gate Tunnel Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorMode", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    // 3D Perspective forward projection
    float z = 1.0 / (r + 0.04);
    float travel = (t / 6.2831853) * 8.0 * 2.0;
    float zWarped = z + travel;
    float cellZ = floor(zWarped);
    float fracZ = fract(zWarped);

    float twist = sin(t + z * 0.15) * twistAmount;
    float rotA = a + twist;
    vec2 projUV = vec2(cos(rotA), sin(rotA)) * (1.0 / z);

    // Hexagonal Gates
    float hexDist = abs(sdHexagon(projUV * z, 1.25)) - 0.04;
    float gateRing = smoothstep(0.12, 0.0, hexDist) * (1.0 - fracZ);

    // Tunnel longitudinal beams & floor grid
    float beams = pow(abs(sin(rotA * 3.0)), 12.0) * 1.5;
    float laserRays = pow(abs(cos(rotA * 6.0 + t)), 24.0) * 2.0;
    float floorGrid = smoothstep(0.8, 1.0, sin(zWarped * 3.1415926)) * step(0.0, -uv.y);

    // High-impact neon EDM palette
    vec3 c1 = vec3(0.0, 0.95, 1.0); // Cyan
    vec3 c2 = vec3(1.0, 0.05, 0.65); // Hot Magenta
    if (colorMode > 0.5 && colorMode < 1.5) {
        c1 = vec3(1.0, 0.15, 0.05); c2 = vec3(0.1, 0.4, 1.0); // Red & Blue
    } else if (colorMode >= 1.5) {
        c1 = vec3(0.4, 1.0, 0.0); c2 = vec3(0.7, 0.05, 1.0); // Lime & Violet
    }

    vec3 gateColor = mix(c1, c2, sin(cellZ * 0.8 + loopCirc.x * 2.0) * 0.5 + 0.5);
    vec3 beamColor = mix(c2, c1, cos(z * 0.4 + t) * 0.5 + 0.5);

    vec3 col = gateColor * gateRing * (1.5 + beat * 1.2) * glowIntensity;
    col += beamColor * (beams + laserRays * (0.8 + 0.6 * audioHigh)) * (1.0 / (r * 1.8 + 0.2)) * 0.18;
    col += c1 * floorGrid * 0.45 * (1.0 / (r * 2.0 + 0.1));

    // Center speed flare
    float centerFlare = (0.015 + 0.01 * beat) / (r + 0.015);
    col += mix(c1, vec3(1.0), 0.7) * centerFlare * 0.25;

    if (hueShift > 0.001) {
        col = fract(col + hueShift);
    }
    col = col / (1.0 + col * 0.35);

    gl_FragColor = vec4(col, 1.0);
}
