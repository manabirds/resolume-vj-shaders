/*{
  "DESCRIPTION": "Infinite sacred geometry mandala tunnel for Layer 3 overlays.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 25.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "morphing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#ifndef PI
#define PI 3.14159265359
#endif

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    st *= zoom;

    float t = TIME * speed;
    float r = length(st);
    float a = atan(st.y, st.x) + t * rotationSpeed * 0.2;

    float N = max(3.0, floor(symmetry));
    float segment = 2.0 * PI / N;
    a = mod(a, segment) - segment * 0.5;
    a = abs(a);

    vec2 uv = vec2(cos(a), sin(a)) * r;
    float tunnel = log(r + 0.001) * 0.5 - t * 0.5;
    
    float d1 = abs(sin(tunnel * ringDensity + uv.x * 5.0 * morphing));
    float d2 = abs(cos(uv.y * ringDensity * 0.8 + t));
    float pattern = min(d1, d2);
    pattern = smoothstep(0.02, 0.08, pattern);

    float lineGlow = 0.015 / (pattern + 0.005) * glowIntensity;
    lineGlow *= smoothstep(0.0, 0.15, r);

    float colorHue = fract(hueShift + tunnel * 0.1 + r * 0.2);
    vec3 col = hsv2rgb(vec3(colorHue, 0.85, 1.0)) * lineGlow;
    col *= smoothstep(1.5, 0.3, r);

    float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(col, luma);
}