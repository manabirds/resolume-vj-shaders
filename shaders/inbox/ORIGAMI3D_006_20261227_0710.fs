/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori tessellated origami wall with hyperbolic geodesic fold distortion, analytical facet normals, and glowing neon creases",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

vec2 geodesicOrigamiWarp(vec2 p) {
    float r2 = max(dot(p, p), 0.001);
    float factor = 1.0 / (1.0 + 0.24 * r2);
    return p * factor;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float cyc = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float bass = (audioBass > 0.0001) ? pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float mid = (audioMed > 0.0001) ? pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float high = (audioHigh > 0.0001) ? pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain : 0.0;

    vec2 p = geodesicOrigamiWarp(uv) * uCellScale;
    float row = floor(p.y);
    float parity = mod(row, 2.0) * 2.0 - 1.0;

    float wave = sin(p.x * 0.55 + p.y * 0.35 - cyc * 2.0);
    float foldAmp = uFoldDepth * (0.75 + 0.35 * wave + bass * 0.9);

    vec2 q = vec2(p.x + parity * (fract(p.y) - 0.5) * 0.42 * (0.6 + 0.4 * foldAmp), p.y);
    vec2 cellId = floor(q);
    vec2 f = fract(q) - 0.5;

    float sx = (f.x >= 0.0) ? 1.0 : -1.0;
    float sy = (f.y >= 0.0) ? 1.0 : -1.0;
    float tiltX = sx * foldAmp * (0.85 + 0.15 * cos(cellId.x + cyc));
    float tiltY = sy * parity * foldAmp * 0.55;
    vec3 facetN = normalize(vec3(tiltX, tiltY, 1.0));

    float lightAngle = cyc + mid * 2.2;
    vec3 keyDir = normalize(vec3(cos(lightAngle) * 0.75, sin(lightAngle) * 0.65, 0.85));
    vec3 rimDir = normalize(vec3(-cos(lightAngle), -sin(lightAngle), 0.35));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(keyDir + viewDir);

    float diff = max(dot(facetN, keyDir), 0.0);
    float spec = pow(max(dot(facetN, halfVec), 0.0001), 28.0);
    float rim = pow(max(1.0 - max(dot(facetN, viewDir), 0.0), 0.0001), 2.5) * max(dot(facetN, rimDir), 0.0);

    vec3 baseAlloy = mix(vec3(0.04, 0.055, 0.085), vec3(0.14, 0.19, 0.28), diff);
    vec3 litFacet = baseAlloy + vec3(0.32, 0.52, 0.78) * spec * 0.9 + vec3(0.55, 0.25, 0.72) * rim * 0.65;

    float dx = abs(f.x);
    float dy = abs(f.y);
    float dDiag = abs(abs(f.x) - abs(f.y));
    float fwX = max(fwidth(f.x), 0.001);
    float fwY = max(fwidth(f.y), 0.001);
    float fwD = max(fwidth(dDiag), 0.001);

    float mCrease = 1.0 - smoothstep(0.0, 1.8 * fwX + 0.02, dx);
    float vCrease = 1.0 - smoothstep(0.0, 1.8 * fwY + 0.02, dy);
    float dCrease = 1.0 - smoothstep(0.0, 1.6 * fwD + 0.018, dDiag);

    float rOuter = length(uv);
    float periArc = exp(-abs(rOuter - 0.68) * 32.0) * (0.4 + 0.6 * sin(atan(uv.y, uv.x) * 10.0 - cyc * 3.0));

    vec3 mountainCol = vec3(0.15, 0.95, 1.15) * mCrease;
    vec3 valleyCol = vec3(0.95, 0.28, 0.88) * vCrease;
    vec3 diagCol = vec3(0.35, 0.75, 1.1) * dCrease * 0.55;
    float pulse = 0.65 + uCreaseGlow * 0.8 + high * 1.15;

    vec3 col = litFacet + (mountainCol + valleyCol + diagCol) * pulse + vec3(0.35, 0.9, 1.1) * periArc * pulse * 0.5;
    col = (1.0 - exp(-col * 1.3));

    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
