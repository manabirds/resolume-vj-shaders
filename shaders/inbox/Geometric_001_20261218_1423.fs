/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "petals", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float n = petals;
    float sector = 6.2831853 / n;
    a = mod(a + t * 0.5, sector) - 0.5 * sector;
    vec2 p = vec2(cos(a), sin(a)) * r;

    float lines = 0.0;
    for(int i = 1; i <= 6; i++) {
        if (float(i) > ringCount) break;
        float fi = float(i);
        float radBase = fi * 0.08 + sin(t + fi) * 0.02;
        float circleD = abs(r - radBase);
        lines += smoothstep(wireWidth, 0.0, circleD);

        vec2 pt = p - vec2(radBase * 0.7, 0.0);
        float petalD = abs(length(pt) - radBase * 0.5);
        lines += smoothstep(wireWidth, 0.0, petalD) * 0.8;
    }

    float rayD = abs(p.y);
    lines += smoothstep(wireWidth * 1.2, 0.0, rayD) * step(r, 0.55);

    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.6;
    lines *= (1.0 + beat + audioBass * 0.8);

    vec3 col = hsv2rgb(vec3(fract(r * 1.5 - t * 0.2 + hueShift), 0.85, 1.0)) * lines * glowIntensity;
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
