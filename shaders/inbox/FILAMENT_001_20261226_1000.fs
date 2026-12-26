/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching plasma filaments and electric arc discharge veins crackle across a pure pitch-black background with high-frequency turbulence.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(17.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridged(vec2 p) {
    return 1.0 - abs(noise(p) * 2.0 - 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float shimmer = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

    // Radial folding symmetry
    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    float sector = 6.2831853 / floor(uSymmetry + 0.5);
    angle = mod(angle + sector * 0.5, sector) - sector * 0.5;
    vec2 p = vec2(cos(angle), sin(angle)) * radius * uScale;

    // Multi-octave domain-warped ridged arcs
    vec2 warp = vec2(noise(p + vec2(t * 1.5, -t)), noise(p - vec2(t, t * 1.2)));
    p += warp * 0.4;

    float n1 = ridged(p * 2.0 + vec2(t * 2.0, 0.0));
    float n2 = ridged(p * 4.0 - vec2(0.0, t * 3.0)) * 0.5;
    float n3 = ridged(p * 8.0 + vec2(-t * 4.0, t * 2.0)) * 0.25;
    float field = n1 + n2 + n3;

    // Razor sharpness filament curve
    float arc = pow(field / 1.75, uTightness);
    float radialFalloff = exp(-radius * 3.2) * smoothstep(0.02, 0.12, radius);
    arc *= radialFalloff * (1.0 + shimmer * 3.0);

    // ACES tonemapped electric plasma colors (violet, hot cyan, blinding white core)
    vec3 col = vec3(arc * 0.4, arc * 0.8, arc * 1.4);
    col += vec3(arc * arc * 1.2, arc * arc * 1.4, arc * arc * 1.6);

    // Central spark flare
    float flare = exp(-radius * 18.0) * (0.6 + shimmer * 2.0);
    col += vec3(0.5, 0.8, 1.0) * flare;

    // ACES approximate
    col = clamp((col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14), 0.0, 1.0);

    // Black floor clipping
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
