/*{
  "DESCRIPTION": "Glowing Sacred Geometry Mandala Tunnel",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "wireframeWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float r = length(st);
    float a = atan(st.y, st.x);

    float sym = max(3.0, floor(symmetry));
    float segment = 2.0 * PI / sym;
    a = mod(a, segment) - segment * 0.5;

    float t = TIME * speed;
    float z = (1.0 / (r + 0.05)) * zoom + t;
    
    vec2 gridUv = vec2(z, a * sym / (2.0 * PI) + twist * sin(z * 0.5));
    vec2 stGrid = fract(gridUv * 2.0) - 0.5;
    
    float d1 = abs(length(stGrid) - 0.35);
    float d2 = abs(abs(stGrid.x) - abs(stGrid.y)) * 0.7071;
    float d3 = min(abs(stGrid.x), abs(stGrid.y));
    float d = min(d1, min(d2, d3));

    float line = (wireframeWidth * (1.0 + pulse * 0.5)) / (d + 0.001);
    line = pow(line, 1.2);

    vec3 colorPalette = palette(
        r * 0.5 + hueShift + t * 0.1,
        vec3(0.5, 0.5, 0.5),
        vec3(0.5, 0.5, 0.5),
        vec3(1.0, 1.0, 1.0),
        vec3(0.0, 0.33, 0.67)
    );

    vec3 col = colorPalette * line * glowIntensity;
    col += vec3(0.8, 0.9, 1.0) * (0.01 / (r + 0.01)) * (1.0 + pulse * 2.0);

    float edgeFade = smoothstep(0.0, 0.05, r);
    col *= edgeFade;

    float luma = max(col.r, max(col.g, col.b));
    gl_FragColor = vec4(col, clamp(luma, 0.0, 1.0));
}