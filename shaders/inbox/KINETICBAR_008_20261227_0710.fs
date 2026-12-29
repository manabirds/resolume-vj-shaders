/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Kinetic symmetric stage lighting bar rig with N-fold kaleidoscopic angular sector folding, center logo safe zone, and ACES highlight rolloff","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":1.1,"MIN":0.0,"MAX":4.0},{"NAME":"uBarCount","TYPE":"float","DEFAULT":8.0,"MIN":4.0,"MAX":12.0},{"NAME":"uSpread","TYPE":"float","DEFAULT":0.8,"MIN":0.3,"MAX":1.4},{"NAME":"uStrobe","TYPE":"float","DEFAULT":0.5,"MIN":0.0,"MAX":1.0},{"NAME":"uCenterGap","TYPE":"float","DEFAULT":0.4,"MIN":0.35,"MAX":0.72},{"NAME":"uAudioHigh","TYPE":"float","DEFAULT":0.0,"MIN":0.0,"MAX":1.0},{"NAME":"uAlphaMode","TYPE":"bool","DEFAULT":true}]}*/
float barCapsuleSdf(vec2 p, vec2 a, vec2 b, float r) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h) - r;
}

vec2 kaleidoSector(vec2 p, float sectors) {
    float r = length(p);
    float ang = atan(p.y, max(p.x, 1e-5));
    float sectorSpan = 6.28318530718 / sectors;
    float folded = abs(mod(ang + 0.5 * sectorSpan, sectorSpan) - 0.5 * sectorSpan);
    return vec2(cos(folded), sin(folded)) * r;
}

vec3 acesLite(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 10.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float highPulse = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);
    float tau8 = TIME * 0.78539816339;
    float animT = TIME * uSpeed;

    float safeMask = smoothstep(uCenterGap - 0.03, uCenterGap + 0.07, length(uv));
    vec2 mirrorUv = vec2(abs(uv.x), uv.y);
    vec2 kUv = kaleidoSector(mirrorUv, 6.0);

    vec3 col = vec3(0.0);
    vec3 cyanHalo = vec3(0.08, 0.85, 1.0);
    vec3 amberHalo = vec3(1.0, 0.68, 0.18);

    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        if (fi < uBarCount) {
            float normIdx = fi / max(uBarCount - 1.0, 1.0);
            float radialPos = uCenterGap + 0.06 + normIdx * uSpread * 0.45;
            float slide = 0.14 * sin(animT * 1.5707963 + fi * 0.65);
            float tilt = 0.28 * sin(tau8 + fi * 0.52);

            vec2 center = vec2(radialPos, slide);
            vec2 dir = vec2(cos(tilt), sin(tilt)) * (0.12 + 0.05 * cos(fi + tau8));
            float dist = barCapsuleSdf(kUv, center - dir, center + dir, 0.004);

            float chase = fract(normIdx - animT * 0.5);
            float duty = mix(1.0, step(0.45, fract(chase * 2.0 + sin(tau8 * 2.0) * 0.15)), uStrobe);
            float flashBoost = 1.0 + 2.2 * highPulse;

            float fw = max(fwidth(dist), 0.0015);
            float core = 1.0 - smoothstep(0.0, fw * 1.8, dist);
            float halo = exp(-max(dist, 0.0) * 34.0);
            vec3 barTint = mix(cyanHalo, amberHalo, 0.5 + 0.5 * sin(fi * 0.9 + tau8));

            col += (vec3(1.0, 0.98, 0.95) * core * 0.95 + barTint * halo * 0.55) * (0.25 + 0.95 * duty) * flashBoost;
        }
    }

    col *= safeMask * smoothstep(1.05, 0.45, length(uv));
    col = acesLite(col * 0.85);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
