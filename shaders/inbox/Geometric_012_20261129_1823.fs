/*{
  "DESCRIPTION": "Infinite sacred geometry mandala tunnel for Layer 3 overlays",
  "ISFVSN": "2",
  "CREDIT": "Resolume VJ Generator",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0},
    {"NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0},
    {"NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5},
    {"NAME": "twist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5}
  ]
}*/

mat2 rot2d(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = TIME * speed * 0.45;
    float breath = 1.0 + 0.14 * pulse * (0.5 + 0.5 * sin(TIME * 2.0));
    uv /= breath;

    float sides = floor(symmetry + 0.5);
    float seg = 6.2831853 / sides;
    vec3 col = vec3(0.0);

    for (int i = 0; i < 7; i++) {
        float fi = float(i);
        float z = fract(fi / 7.0 - t);
        float fade = smoothstep(1.0, 0.72, z) * smoothstep(0.0, 0.22, z);
        float scale = mix(0.22, 5.2 * tunnelDepth, z * z);

        vec2 p = uv * scale;
        p = rot2d(z * twist * 3.1415926 + t * 0.35) * p;

        float a = atan(p.y, p.x);
        a = abs(mod(a, seg) - 0.5 * seg);
        vec2 kp = length(p) * vec2(cos(a), sin(a));

        float dPoly = abs(kp.x - 0.85);
        float dStar = abs(kp.x * 0.7071068 + kp.y * 0.7071068 - 0.62);
        float dRing = abs(length(kp) - 0.52);
        vec2 vtx = vec2(0.85, 0.85 * tan(0.5 * seg));
        float dNode = max(length(kp - vtx) - 0.035, 0.0);

        float d = min(min(dPoly, dStar), dRing);
        float wire = exp(-d * 46.0) + 0.45 * exp(-d * 14.0) * smoothstep(0.35, 0.0, d);
        float nodeGlow = exp(-dNode * 52.0) * 1.15;

        float energy = (wire + nodeGlow) * fade * glowIntensity * (0.85 + 0.55 * pulse);
        vec3 layerCol = palette(hueShift + z * 0.55 + fi * 0.07 + t * 0.15);
        col += layerCol * energy * 0.55;
    }

    float centerMask = smoothstep(1.15, 0.22, r);
    col *= centerMask;
    col = pow(max(col, vec3(0.0)), vec3(1.15));
    float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(col, luma);
}
