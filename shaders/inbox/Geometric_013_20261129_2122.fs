/*{
  "DESCRIPTION": "Glowing kaleidoscopic sacred geometry mandala tunnel.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mandalaSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "wireThickness", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    float r = length(st);
    float a = atan(st.y, st.x);

    // Kaleidoscope fold
    float N = max(3.0, floor(mandalaSides));
    float tau = 6.28318530718;
    float seg = tau / N;
    a = abs(mod(a + t * rotationSpeed * 0.2, seg) - seg * 0.5);

    // Dynamic scale pulse
    float pPulse = 1.0 + pulse * 0.2 * sin(t * 4.0);
    vec2 p = vec2(cos(a), sin(a)) * r * pPulse;

    // Geometric perspective distortion
    float z = (1.0 / (r + 0.08)) * tunnelDepth + t;
    vec2 uv = vec2(p.x * z * 2.0, z);

    // Pattern repetition (hexagonal & square wireframes)
    vec2 grid = abs(fract(uv) - 0.5);
    float d1 = min(grid.x, grid.y);
    float d2 = abs(length(grid) - 0.35);
    float dist = min(d1, d2);

    // Concentric ring pulses
    float ring = abs(sin(r * 18.0 - t * 3.0 + pulse * 3.14159));
    dist = min(dist, ring * 0.15);

    // Sharp edge line & luminous halo
    float line = smoothstep(wireThickness, 0.0, dist);
    float halo = (wireThickness * 0.5) / (dist + 0.008) * glowIntensity;

    // Dynamic color gradient along depth and radius
    float hue = fract(hueShift + z * 0.08 + r * 0.3);
    vec3 col = hsv2rgb(vec3(hue, 0.85, 1.0)) * (line + halo);

    // Depth fading and center vignette
    col *= smoothstep(0.02, 0.25, r) * exp(-r * 0.6);

    // Output luminance to alpha channel for layering
    float luma = max(col.r, max(col.g, col.b));
    gl_FragColor = vec4(col, clamp(luma, 0.0, 1.0));
}