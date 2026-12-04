/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic swirling neon plasma vortex with rich color contrast and 3D depth.",
  "CREDIT": "ISF Shader Artist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "detail", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "vignette", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t, float h) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.00, 0.33, 0.67) + h;
    return a + b * cos(6.28318 * (c * t + d));
}

float fbm(vec2 p) {
    float v = 0.0;
    float amp = 0.5;
    for(int i = 0; i < 4; i++) {
        v += amp * sin(p.x) * cos(p.y);
        p = rot(1.2) * p * 2.02 + vec2(1.7, 9.2);
        amp *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = TIME * speed;

    uv *= rot(t * 0.2 + r * twist);
    vec2 p = uv * scale;

    // Multi-stage domain warping for organic liquid ribbons
    vec2 q = vec2(
        fbm(p + vec2(0.0, 0.0) + t * 0.3),
        fbm(p + vec2(5.2, 1.3) + t * 0.25)
    );

    vec2 r_warp = vec2(
        fbm(p + warpStrength * q + vec2(1.7, 9.2) + 0.15 * t),
        fbm(p + warpStrength * q + vec2(8.3, 2.8) + 0.126 * t)
    );

    float f = fbm(p + warpStrength * r_warp * detail);

    // High dynamic range neon bands
    float beam1 = 0.015 / (abs(sin(6.28318 * (f + t * 0.15))) + 0.02);
    float beam2 = 0.020 / (abs(cos(6.28318 * (r_warp.x * 0.8 - t * 0.1))) + 0.03);
    float core = smoothstep(0.1, 0.9, f * 0.5 + 0.5);

    vec3 colA = palette(f + t * 0.1, hueShift);
    vec3 colB = palette(r_warp.y * 1.5 + 0.5, hueShift + 0.35);
    vec3 colC = palette(beam1 * 0.2, hueShift + 0.7);

    // Blend layers with sharp high-contrast highlights
    vec3 finalCol = colA * (beam1 * glowIntensity * 0.75);
    finalCol += colB * (beam2 * glowIntensity * 0.65);
    finalCol += colC * pow(core, 3.0) * 0.8;

    // Deep space contrast & 3D rim shading
    float edge = length(q) * 1.5;
    finalCol *= smoothstep(0.2, 1.2, edge);

    // Vignette for depth
    float vig = 1.0 - smoothstep(0.5, 1.4, r * vignette);
    finalCol *= vig;

    // Soft highlight compression & anti-whiteout
    finalCol = finalCol / (1.0 + finalCol * 0.4);

    gl_FragColor = vec4(finalCol, 1.0);
}