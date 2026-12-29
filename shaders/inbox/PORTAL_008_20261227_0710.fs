/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal with hyperbolic geodesic arc folding and cumulative twist recession",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float sdRegularPoly(vec2 p, float sides, float radius) {
    float a = atan(p.y, p.x) + 3.14159265;
    float r = 6.28318530 / max(sides, 3.0);
    float d = cos(floor(0.5 + a / r) * r - a) * length(p);
    return d - radius;
}

vec2 hyperbolicLens(vec2 p) {
    float dd = max(dot(p, p), 0.001);
    return p / (1.0 + 0.18 * dd);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float cyc = mod(TIME, 8.0) * 0.125 * uSpeed;

    float bassIn = max(audioBass, uAudioLow);
    float bass = (bassIn > 0.0001) ? pow(clamp(bassIn, 0.0, 1.0), 2.5) : 0.0;

    vec2 baseUv = hyperbolicLens(uv) * (1.0 - 0.12 * bass);
    float sidesFloor = floor(uSides);
    float sidesFrac = fract(uSides);
    float depth = 3.2;

    vec3 col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        float z = fract(float(i) / 12.0 - cyc);
        float sc = exp(-z * depth);
        vec2 p = rot2(uTwist * z * 4.0 + cyc * 6.2831853) * baseUv;

        float dA = sdRegularPoly(p, sidesFloor, 0.52 * sc);
        float dB = sdRegularPoly(p, min(sidesFloor + 1.0, 10.0), 0.52 * sc);
        float d = mix(dA, dB, sidesFrac);

        float fw = max(fwidth(d), 0.0005);
        float core = 1.0 - smoothstep(0.0, fw * 1.5 + uFrameWidth * 0.28 * sc, abs(d));
        float halo = exp(-abs(d) / max(uFrameWidth * sc * 1.8, 0.001)) * 0.55;

        float fade = smoothstep(0.0, 0.18, z) * smoothstep(1.0, 0.45, z);
        vec3 frameTint = mix(vec3(0.12, 0.92, 1.15), vec3(0.68, 0.32, 1.15), z);
        frameTint = mix(frameTint, vec3(0.95, 0.98, 1.05), core * 0.65);

        col += frameTint * (core * 1.2 + halo) * fade * (0.85 + bass * 1.35);
    }

    float voidMask = smoothstep(0.04, 0.16, length(uv));
    float periArc = exp(-abs(length(uv) - 0.66) * 42.0) * (0.4 + 0.6 * sin(atan(uv.y, uv.x) * sidesFloor + cyc * 12.56637));
    col = col * voidMask + vec3(0.25, 0.88, 1.15) * periArc * (0.35 + bass * 0.9);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
