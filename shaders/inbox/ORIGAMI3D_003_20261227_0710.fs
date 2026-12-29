/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori tessellated origami architectural wall with analytical 2.5D facet normals, orbiting 3D specular light, Fresnel rim highlights, and neon crease edges.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLightOrbit", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 miuraColorPalette(float t) {
    vec3 a = vec3(0.05, 0.08, 0.14);
    vec3 b = vec3(0.11, 0.16, 0.25);
    vec3 c = vec3(0.18, 0.26, 0.38);
    return mix(a, mix(b, c, smoothstep(0.3, 0.9, t)), smoothstep(0.0, 0.6, t));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float t8 = TIME * (6.28318530718 / 8.0);
    float animT = t8 + TIME * uSpeed * 0.45;

    vec2 p = uv * uCellScale;
    float wave = 0.65 + 0.35 * sin(p.x * 0.36 - p.y * 0.24 + animT) + bass * 0.55;
    float amp = uFoldDepth * wave;

    float rowPhase = p.y * 0.5;
    float rowFrac = fract(rowPhase);
    float sY = (rowFrac < 0.5) ? 1.0 : -1.0;
    float zy = 4.0 * abs(rowFrac - 0.5) - 1.0;

    float shear = 0.42 * amp;
    float colPhase = (p.x + zy * shear) * 0.5;
    float colFrac = fract(colPhase);
    float sX = (colFrac < 0.5) ? 1.0 : -1.0;
    float zx = 4.0 * abs(colFrac - 0.5) - 1.0;

    float height = (zx * 0.55 + zy * 0.25) * amp;
    float dhdx = (-2.0 * sX) * 0.55 * amp;
    float dhdy = (4.0 * sX * sY * shear) * 0.55 * amp + (-2.0 * sY) * 0.25 * amp;
    vec3 N = normalize(vec3(-dhdx, -dhdy, 1.0));

    float orbitAng = t8 + TIME * uLightOrbit * 0.35 + mid * 1.9;
    vec3 lightPos = vec3(cos(orbitAng) * 1.55, sin(orbitAng) * 1.15, 1.3 + 0.25 * sin(t8 * 2.0));
    vec3 fragPos = vec3(uv, height * 0.08);
    vec3 L = normalize(lightPos - fragPos);
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    float distL = length(lightPos - fragPos);
    float atten = 1.0 / (1.0 + 0.22 * distL * distL);
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), mix(16.0, 72.0, uMetallic));
    float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.2);

    float facetShade = 0.5 + 0.5 * sX * sY;
    vec3 albedo = miuraColorPalette(facetShade);
    vec3 keyCol = mix(vec3(0.22, 0.78, 1.0), vec3(1.0, 0.42, 0.75), 0.5 + 0.5 * sin(t8 + sX * 0.9));

    vec3 col = albedo * (0.22 + 1.45 * diff * atten);
    col += keyCol * (spec * (0.45 + 0.85 * uMetallic) * atten + fresnel * 0.55);

    float dMountX = 0.5 - abs(colFrac - 0.5);
    float dValleyX = abs(colFrac - 0.5);
    float dMountY = 0.5 - abs(rowFrac - 0.5);
    float dValleyY = abs(rowFrac - 0.5);

    float fwX = max(fwidth(colPhase), 1e-4);
    float fwY = max(fwidth(rowPhase), 1e-4);

    float mEdge = max(1.0 - smoothstep(0.0, 1.8 * fwX, dMountX), 1.0 - smoothstep(0.0, 1.8 * fwY, dMountY));
    float vEdge = max(1.0 - smoothstep(0.0, 1.8 * fwX, dValleyX), 1.0 - smoothstep(0.0, 1.8 * fwY, dValleyY));
    float mHalo = exp(-min(dMountX / fwX, dMountY / fwY) * 0.32);
    float vHalo = exp(-min(dValleyX / fwX, dValleyY / fwY) * 0.32);

    float pulse = 1.0 + high * 1.65;
    col += vec3(0.14, 0.94, 1.0) * (mEdge * 1.35 + mHalo * 0.25) * uCreaseGlow * pulse;
    col += vec3(1.0, 0.24, 0.72) * (vEdge * 1.15 + vHalo * 0.22) * uCreaseGlow * pulse;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
