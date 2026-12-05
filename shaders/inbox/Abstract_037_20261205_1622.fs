/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic psychedelic neon plasma vortex with iridescent ribbons and volumetric depth.",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.0, "MAX": 6.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreContrast", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.05, 0.35, 0.65) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

mat2 rot2D(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;

    float r = length(uv);
    float angle = atan(uv.y, uv.x);

    // Twist vortex coordinate space
    float spiral = angle + twist / (r + 0.22) - t * 0.4;
    vec2 p = vec2(cos(spiral), sin(spiral)) * r * zoom;

    // Multi-octave domain warping
    vec2 q = p;
    for(int i = 1; i <= 3; i++) {
        float fi = float(i);
        q += vec2(
            sin(fi * q.y + t * 0.7 + fi * 0.5),
            cos(fi * q.x - t * 0.8 + fi * 0.8)
        ) * (0.45 / fi);
        q *= rot2D(0.55);
    }

    // High-contrast plasma ribbon fields
    float wave1 = sin(q.x * complexity * 3.0 + t);
    float wave2 = cos(q.y * complexity * 2.5 - t * 1.2);
    float plasma = sin((wave1 + wave2) * 2.2 + length(q) * 2.0);

    // Ribbon thickness and sharp luminous edges
    float ribbon = abs(plasma);
    ribbon = 0.035 / (ribbon + 0.035);
    ribbon = pow(ribbon, coreContrast);

    // Color generation with depth gradient
    float colIndex = length(q) * 0.25 + r * 0.5 + t * 0.15;
    vec3 baseCol = palette(colIndex);
    vec3 secondaryCol = palette(colIndex + 0.35);

    // Core emission and edge specular highlights
    vec3 col = mix(baseCol, secondaryCol, sin(t * pulseSpeed + r * 4.0) * 0.5 + 0.5);
    col *= ribbon * glowIntensity * 1.5;

    // Subtle 2.5D pseudo-surface specular sheen
    vec2 eps = vec2(0.015, 0.0);
    float dX = sin((q.x + eps.x) * complexity * 3.0 + t) - wave1;
    float dY = cos((q.y + eps.x) * complexity * 2.5 - t * 1.2) - wave2;
    vec3 n = normalize(vec3(dX, dY, 0.08));
    vec3 l = normalize(vec3(cos(t * 1.5), sin(t * 1.5), 0.7));
    float spec = pow(max(dot(reflect(-l, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    col += spec * vec3(1.0, 0.9, 0.95) * 0.65 * glowIntensity;

    // Vignette to guarantee pristine deep black background & prevent edge clipping
    float vignette = smoothstep(1.4, 0.2, r);
    col *= vignette;

    // Soft cinematic tonemapping to avoid whiteout blown-outs
    col = col / (1.0 + col * 0.45);

    gl_FragColor = vec4(col, 1.0);
}