/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "12-Fold Sacred Geometry Mandala and Polygonal Fractal",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "layerRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.75, 0.2, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    // N-Fold Kaleidoscopic Folding
    float sym = floor(symmetry);
    float sector = 6.2831853 / sym;
    a = mod(a + t * 0.25, sector);
    a = abs(a - sector * 0.5);
    vec2 p = vec2(cos(a), sin(a)) * r;

    // Sacred Geometry Rings & Hexagram Intersections
    float ringsAcc = 0.0;
    for (float i = 1.0; i <= 6.0; i += 1.0) {
        if (i > layerRings) break;
        float rad = i * 0.08 + sin(t + i * 0.8) * 0.015;
        float ringDist = abs(r - rad) - 0.002;
        ringsAcc += smoothstep(0.006 * glowWidth, 0.0, ringDist);

        // Overlapping Petal circles
        vec2 cCenter = vec2(rad, 0.0);
        float petalDist = abs(length(p - cCenter) - rad) - 0.002;
        ringsAcc += smoothstep(0.005 * glowWidth, 0.0, petalDist) * 0.8;
    }

    // Outer Star Points
    float starDist = abs(p.x * 0.866025 + p.y * 0.5 - 0.42) - 0.003;
    float starGlow = smoothstep(0.008 * glowWidth, 0.0, starDist);

    // Central Pulsing Lotus
    float centerCore = (0.015 + 0.01 * beat) / (r + 0.02);

    vec3 baseCol = primaryColor.rgb;
    if (hueShift > 0.001) {
        baseCol = fract(baseCol + hueShift);
    }
    vec3 accentCol = vec3(baseCol.b, baseCol.r, baseCol.g);

    vec3 col = baseCol * (ringsAcc + starGlow) * (1.0 + beat * 0.8);
    col += mix(baseCol, accentCol, sin(r * 12.0 - t * 2.0) * 0.5 + 0.5) * centerCore * 0.4;

    col = clamp(col, 0.0, 1.2);
    col = col / (1.0 + col * 0.35);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
