/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetrySlices", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "fractalDepth", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "coreZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= coreZoom;
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + audioBass * 0.6);

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float sector = 6.2831853 / symmetrySlices;
    a = mod(a, sector) - 0.5 * sector;
    a = abs(a);

    vec2 p = vec2(cos(a), sin(a)) * r;
    vec3 accColor = vec3(0.0);
    float scale = 1.0;

    for (int i = 0; i < 5; i++) {
        if (float(i) >= fractalDepth) break;
        p = abs(p) - vec2(0.28, 0.28) * (1.0 + beat * 0.15);
        float rotA = t * 0.25 + float(i) * 0.5;
        mat2 rot = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
        p = rot * p;
        scale *= 1.45;

        float dCircle = abs(length(p) - 0.25 / scale);
        float dSquare = abs(max(abs(p.x), abs(p.y)) - 0.2 / scale);
        float edge = min(dCircle, dSquare);

        vec3 colSlice = 0.5 + 0.5 * cos(hueShift * 6.2831853 + float(i) * 1.2 + vec3(0.0, 2.0, 4.0));
        accColor += smoothstep(0.015 / scale, 0.0, edge) * colSlice * (1.5 / float(i + 1));
    }

    float centerCore = smoothstep(0.12, 0.01, r);
    accColor += centerCore * vec3(1.0, 0.95, 0.8) * (1.5 + beat * 2.0);
    accColor *= wireGlow;

    float vignette = smoothstep(1.3, 0.4, r);
    accColor *= vignette;
    accColor = clamp(accColor / (1.0 + accColor * 0.2), 0.0, 1.0);

    gl_FragColor = vec4(accColor, 1.0);
}
