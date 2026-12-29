/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Retro-futuristic perspective wireframe terrain with dual-layer Z-parallax optical interference planes, RGB chromatic dispersion, and horizon bloom","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":1.2,"MIN":0.0,"MAX":5.0},{"NAME":"uGridDensity","TYPE":"float","DEFAULT":1.0,"MIN":0.4,"MAX":3.0},{"NAME":"uMountainHeight","TYPE":"float","DEFAULT":0.6,"MIN":0.0,"MAX":1.5},{"NAME":"uHorizonGlow","TYPE":"float","DEFAULT":1.0,"MIN":0.2,"MAX":2.5},{"NAME":"uAudioLow","TYPE":"float","DEFAULT":0.0,"MIN":0.0,"MAX":1.0},{"NAME":"uAlphaMode","TYPE":"bool","DEFAULT":true}]}*/
float wireTerrainHeight(vec2 p, float mHeight) {
    float valley = smoothstep(0.45, 2.2, abs(p.x));
    float h = 0.0;
    float amp = 0.55;
    float freq = 0.75;
    for (int i = 0; i < 3; i++) {
        h += amp * (0.5 + 0.5 * sin(p.x * freq + cos(p.y * freq * 0.85)));
        amp *= 0.5;
        freq *= 1.95;
    }
    return h * valley * mHeight;
}

float evalWireLayer(vec2 p, float density, float elev) {
    vec2 gp = vec2(p.x, p.y - elev * 0.45) * density;
    vec2 cell = abs(fract(gp - 0.5) - 0.5);
    vec2 fw = max(fwidth(gp), vec2(0.002));
    vec2 lines = 1.0 - smoothstep(vec2(0.0), fw * 1.65, cell);
    return max(lines.x, lines.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lowPulse = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float tau8 = TIME * 0.78539816339;
    float horizonY = 0.06;

    vec3 col = vec3(0.0);
    float belowMask = step(uv.y, horizonY - 0.002);
    float denom = max(horizonY - uv.y, 0.001);

    vec2 p1 = vec2(uv.x, 1.0) / denom;
    p1.y -= TIME * uSpeed;
    vec2 p2 = vec2(uv.x, 1.0) / max(horizonY - uv.y + 0.16, 0.001);
    p2.y -= TIME * uSpeed * 0.62;

    float elev1 = wireTerrainHeight(p1, uMountainHeight);
    float elev2 = wireTerrainHeight(p2 + vec2(1.4, 0.0), uMountainHeight * 0.5);

    float disp = 0.014 * (1.0 + 0.6 * sin(tau8));
    float l1R = evalWireLayer(p1 + vec2(disp, 0.0), uGridDensity, elev1);
    float l1G = evalWireLayer(p1, uGridDensity, elev1);
    float l1B = evalWireLayer(p1 - vec2(disp, 0.0), uGridDensity, elev1);

    float l2R = evalWireLayer(p2 + vec2(disp * 0.7, 0.0), uGridDensity * 0.72, elev2);
    float l2G = evalWireLayer(p2, uGridDensity * 0.72, elev2);
    float l2B = evalWireLayer(p2 - vec2(disp * 0.7, 0.0), uGridDensity * 0.72, elev2);

    float depthFog = exp(-p1.y * 0.015) * smoothstep(0.0, 0.08, horizonY - uv.y);
    float pulseWave = pow(0.5 + 0.5 * sin(p1.y * 0.55 - tau8 * 2.0), 4.0) * (0.35 + 1.45 * lowPulse);

    vec3 wireTint = mix(vec3(0.08, 0.85, 1.0), vec3(0.92, 0.98, 1.0), clamp(elev1 * 0.85 + pulseWave * 0.5, 0.0, 1.0));
    vec3 layer1 = vec3(l1R, l1G, l1B) * wireTint * (0.8 + pulseWave);
    vec3 layer2 = vec3(l2R, l2G, l2B) * vec3(0.28, 0.62, 1.0) * 0.42;

    col += (layer1 + layer2) * clamp(depthFog, 0.0, 1.0) * belowMask;

    float horizonDist = abs(uv.y - horizonY);
    float horizonBloom = exp(-horizonDist * (28.0 - 8.0 * lowPulse)) * uHorizonGlow;
    col += mix(vec3(0.12, 0.78, 1.0), vec3(0.95, 0.99, 1.0), exp(-horizonDist * 90.0)) * horizonBloom * 0.65;
    col *= smoothstep(1.12, 0.35, abs(uv.x)) * smoothstep(0.75, 0.15, abs(uv.y));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
