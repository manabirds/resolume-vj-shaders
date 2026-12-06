/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic swirling neon plasma vortex with rich color contrast and 3D depth.",
  "CREDIT": "Resolume Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": -3.0, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "vortexScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "depthPerspective", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.05, 0.35, 0.65) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.7;

    float r = length(uv) * vortexScale;
    float angle = atan(uv.y, uv.x);

    // 3D perspective warp / vortex spiral
    float z = mix(1.0, 1.0 / max(r, 0.08), depthPerspective * 0.7);
    vec2 p = uv * z;
    p *= rot(r * twist * 2.0 - t * 0.8);

    // Multi-octave domain warped ribbons
    vec2 q = p * complexity;
    float warp1 = sin(q.x * 2.0 + t) + cos(q.y * 2.5 - t * 1.1);
    float warp2 = cos(q.x * 1.8 - t * 0.6) + sin(q.y * 3.1 + warp1);
    
    vec2 flow = vec2(warp1, warp2);
    p += flow * 0.3;

    // Concentric plasma rings & twisted filaments
    float dist = length(p);
    float stripes = sin(dist * 7.0 - t * 2.2 + angle * 3.0);
    float filaments = sin((p.x + p.y * 1.5) * 5.0 + warp2 * 2.0);

    float wave = abs(stripes * filaments);
    float beam = 0.045 / (wave + 0.035);

    // Center core flare and vignetting for contrast depth
    float pulse = 1.0 + sin(t * 3.0) * 0.2 * corePulse;
    float core = 0.02 / (r * r + 0.02) * pulse;

    // Neon Coloring
    float colorPhase = dist * 0.4 + warp1 * 0.15 + t * 0.2;
    vec3 col = palette(colorPhase) * beam * glowIntensity;
    vec3 coreCol = palette(colorPhase + 0.5) * core * 0.7;
    col += coreCol;

    // Negative space masking (deep background blacks, no mud)
    float edgeFade = smoothstep(1.8, 0.2, r);
    float darkMask = smoothstep(0.08, 0.6, beam + core * 0.5);
    col *= edgeFade * darkMask;

    // Specular highlight gleam
    float spec = pow(clamp(beam * 0.3, 0.0, 1.0), 3.0);
    col += vec3(spec * 0.8);

    // Tone compression to avoid harsh overburn
    col = col / (1.0 + col * 0.65);

    // Output
    gl_FragColor = vec4(col, 1.0);
}