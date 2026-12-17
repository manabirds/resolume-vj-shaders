/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.8, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float sym = floor(symmetry);
    float sector = 6.2831853 / sym;
    float repA = abs(mod(a + t * 0.5, sector) - sector * 0.5);
    vec2 p = vec2(cos(repA), sin(repA)) * r;

    float rings = 0.0;
    float maxR = floor(ringCount);
    for (float i = 1.0; i <= 8.0; i += 1.0) {
        if (i > maxR) break;
        float rad = i * 0.09;
        float dCirc = abs(r - rad) - 0.003;
        rings += 0.003 / (abs(dCirc) + 0.004);
        vec2 spokeP = p - vec2(rad * cos(t + i), rad * sin(t + i)) * 0.5;
        float dSpoke = abs(spokeP.y) - 0.002;
        rings += 0.002 / (abs(dSpoke) + 0.005);
    }

    float hexD = max(abs(p.x) * 0.866025 + abs(p.y) * 0.5, abs(p.y)) - 0.35;
    rings += 0.004 / (abs(hexD) + 0.006);

    float beat = pow(sin(t * 2.0) * 0.5 + 0.5, 6.0) * (0.3 + audioBass * 0.7);
    rings *= (1.0 + beat);

    vec3 col = mix(primaryColor.rgb, accentColor.rgb, sin(r * 12.0 - t * 2.0 + hueShift * 6.28) * 0.5 + 0.5);
    col *= rings * glowIntensity;

    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
