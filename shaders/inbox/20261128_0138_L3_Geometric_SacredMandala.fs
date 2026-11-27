/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "SUMMARY": "Sacred geometry glowing mandala overlay for Layer 3 visual performances.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "wireThickness", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#ifndef TWO_PI
#define TWO_PI 6.28318530718
#endif

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    st *= zoom;

    float t = TIME * speed * 0.4;

    float r = length(st);
    float a = atan(st.y, st.x);

    float N = max(1.0, floor(symmetry));
    float segment = TWO_PI / N;
    a = mod(a, segment) - segment * 0.5;
    a = abs(a);

    vec2 p = vec2(cos(a), sin(a)) * r;

    vec3 col = vec3(0.0);

    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        p = abs(p) - 0.15 * vec2(cos(t + fi), sin(t * 0.8 + fi));
        float d = length(p) - (0.05 + 0.02 * sin(t * 2.0 + fi * 1.5) * pulse);
        d = abs(d);

        float intensity = (wireThickness / (d + 0.001)) * (1.0 / (fi + 1.0));
        vec3 layerCol = hsv2rgb(vec3(hueShift + fi * 0.15 + r * 0.3 - t * 0.1, 0.8, 1.0));
        col += layerCol * intensity;
    }

    col *= glowIntensity;
    col *= smoothstep(1.5, 0.1, r);

    float alpha = clamp(max(max(col.r, col.g), col.b), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}