/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 palette(float t, vec3 c) {
    return c * (0.5 + 0.5 * cos(6.2831853 * (t + vec3(0.0, 0.33, 0.67) + hueShift)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    float sector = 6.2831853 / symmetry;
    float symA = mod(a + sin(t) * 0.2, sector) - 0.5 * sector;
    vec2 p = vec2(cos(symA), sin(symA)) * r;

    float logZ = -log(max(r, 0.001)) * tunnelDepth + t * 0.5;
    float ringIdx = floor(logZ * rings);
    float ringFrac = fract(logZ * rings) - 0.5;

    float dPoly = abs(p.x * 1.5 + abs(p.y) * 0.8) - 0.2 * (1.0 + beat * 0.4);
    float ringLine = abs(ringFrac) / (fwidth(logZ * rings) + 0.002);
    float pattern = smoothstep(1.5, 0.0, ringLine) + smoothstep(0.05, 0.0, abs(dPoly));

    vec3 col = palette(ringIdx * 0.08 + t * 0.1, primaryColor.rgb) * pattern;
    col += vec3(0.9, 0.5, 1.0) * exp(-r * 3.5) * (0.6 + beat * 0.5);
    col *= glowIntensity;
    col = (1.0 - exp(-col * 1.3));

    gl_FragColor = vec4(col, 1.0);
}
