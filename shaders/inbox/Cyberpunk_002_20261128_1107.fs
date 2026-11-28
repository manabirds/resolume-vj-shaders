/*{
  "DESCRIPTION": "Cyberpunk Holographic HUD Scanner Grid",
  "CREDIT": "VJ Shader Expert",
  "ISFVSN": "2.0",
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "gridDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0},
    {"NAME": "ringRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8},
    {"NAME": "scanIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0},
    {"NAME": "glitchPulse", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": -2.0, "MAX": 2.0}
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    if (glitchPulse > 0.01) {
        float g = sin(st.y * 45.0 + t * 18.0);
        if (g > 0.94) {
            st.x += (fract(sin(floor(t * 12.0) * 12.9898) * 43758.5453) - 0.5) * 0.07 * glitchPulse;
        }
    }

    vec2 rotSt = rot(t * rotationSpeed) * st;
    float dist = length(st);
    float angle = atan(rotSt.y, rotSt.x);

    float rings = smoothstep(0.02, 0.0, abs(sin(dist * gridDensity * 3.14159 - t * 2.0) - 0.5) - 0.45);
    rings *= smoothstep(ringRadius + 0.25, ringRadius, dist) * smoothstep(0.03, 0.08, dist);

    float spokes = smoothstep(0.02, 0.0, abs(sin(angle * 6.0)) - 0.97);
    float scanAngle = mod(atan(st.y, st.x) - t * 3.0, 6.283185);
    float sweep = smoothstep(1.8, 0.0, scanAngle) * 0.7;

    float crossH = smoothstep(0.0025, 0.0, abs(st.y)) * step(dist, ringRadius + 0.15);
    float crossV = smoothstep(0.0025, 0.0, abs(st.x)) * step(dist, ringRadius + 0.15);

    float pattern = (rings * 1.2 + spokes * 0.5 + sweep * 0.8 + (crossH + crossV) * 1.6) * scanIntensity;

    float baseHue = mod(0.52 + hueShift + dist * 0.25, 1.0);
    vec3 color = hsv2rgb(vec3(baseHue, 0.85, pattern));
    color += vec3(0.3, 0.85, 1.0) * (crossH + crossV) * scanIntensity;

    float alpha = clamp(max(max(color.r, color.g), color.b), 0.0, 1.0);
    gl_FragColor = vec4(color, alpha);
}