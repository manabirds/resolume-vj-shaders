/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Kinetic 3D Miura-ori tessellated origami wall with kaleidoscopic sector folding, analytical facet normals, specular lighting, and neon creases.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 }
  ]
}*/
#define TAU 6.28318530718

vec2 kaleidoSector(vec2 uv, float nFolds, float spin) {
    float r = length(uv);
    float a = atan(uv.y, uv.x + 1e-6) + spin;
    float sec = TAU / nFolds;
    a = abs(mod(a, sec) - 0.5 * sec);
    return r * vec2(cos(a), sin(a));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.07, r);

    // Kaleidoscopic 8-fold sector folding around dark center safe zone
    vec2 p = kaleidoSector(uv, 8.0, tLoop * 0.125) * uCellScale;

    // Miura-ori periodic zigzag parallelogram partitioning
    float triY = abs(fract(p.y * 0.5) * 2.0 - 1.0);
    float shearSign = (fract(p.y * 0.5) < 0.5) ? 1.0 : -1.0;
    vec2 miura = vec2(p.x + 0.42 * (triY - 0.5), p.y);

    vec2 cellId = floor(miura);
    vec2 f = fract(miura) - 0.5;
    float sx = (f.x < 0.0) ? -1.0 : 1.0;
    float sy = (f.y < 0.0) ? -1.0 : 1.0;

    // Traveling fold wave modulating facet tilt amplitude
    float foldWave = 0.65 + 0.35 * sin(cellId.x * 0.7 - cellId.y * 0.5 - tLoop * 2.0);
    float depth = uFoldDepth * foldWave * (1.0 + 0.65 * bass);

    // Analytical piecewise-planar facet normal
    vec3 N = normalize(vec3(sx * depth * 0.95, (sy * 0.75 + 0.3 * shearSign) * depth, 1.0));
    vec3 V = vec3(0.0, 0.0, 1.0);

    // Orbiting 3D key light + cool rim light
    float lightAng = tLoop + mid * 2.4;
    vec3 L = normalize(vec3(cos(lightAng) * 0.9, sin(lightAng) * 0.85, 0.72));
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 28.0);
    float fresnel = pow(clamp(1.0 - max(dot(N, V), 0.0), 0.0, 1.0), 3.0);

    vec3 facetBase = mix(vec3(0.04, 0.06, 0.11), vec3(0.10, 0.18, 0.28), 0.5 + 0.5 * sx * sy);
    vec3 keyCol = mix(vec3(0.22, 0.72, 1.0), vec3(0.96, 0.48, 0.28), 0.5 + 0.5 * sin(lightAng));
    vec3 shaded = facetBase * (0.35 + 1.15 * diff) + keyCol * spec * 0.85 + vec3(0.2, 0.55, 0.95) * fresnel * 0.45;

    // Razor-sharp fwidth-antialiased mountain & valley neon crease lines
    float dX = abs(f.x);
    float dY = abs(f.y);
    float fwX = max(fwidth(miura.x), 0.002);
    float fwY = max(fwidth(miura.y), 0.002);

    float mountainLine = 1.0 - smoothstep(0.0, fwX * 2.2, dX);
    float valleyLine = 1.0 - smoothstep(0.0, fwY * 2.2, dY);
    float borderLine = 1.0 - smoothstep(0.0, fwX * 2.0, abs(abs(f.x) - 0.5));
    float creaseMask = clamp(mountainLine + valleyLine + borderLine * 0.8, 0.0, 1.5);

    vec3 mountainCol = vec3(0.12, 0.95, 1.0);
    vec3 valleyCol = vec3(1.0, 0.24, 0.78);
    vec3 creaseCol = mix(mountainCol, valleyCol, clamp(valleyLine / max(creaseMask, 0.001), 0.0, 1.0));
    float creaseEnergy = uCreaseGlow * (0.65 + 1.5 * high + 0.6 * bass);

    // Subtle dark obsidian center logo pocket with luminous frame rim
    float rimGlow = exp(-abs(r - gap) * 42.0) * (0.5 + 0.9 * high);
    vec3 col = shaded * safeMask + creaseCol * creaseMask * creaseEnergy * safeMask;
    col += vec3(0.15, 0.85, 1.0) * rimGlow;
    col += vec3(0.012, 0.015, 0.025) * (1.0 - safeMask);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
