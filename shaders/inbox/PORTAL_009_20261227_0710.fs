/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal with multi-octave trigonometric domain warping, iso-contour filaments, and twist rotation","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":0.6,"MIN":0.0,"MAX":3.0},{"NAME":"uSides","TYPE":"float","DEFAULT":8.0,"MIN":4.0,"MAX":10.0},{"NAME":"uTwist","TYPE":"float","DEFAULT":0.35,"MIN":-1.5,"MAX":1.5},{"NAME":"uFrameWidth","TYPE":"float","DEFAULT":0.015,"MIN":0.005,"MAX":0.04},{"NAME":"uAudioLow","TYPE":"float","DEFAULT":0.0,"MIN":0.0,"MAX":1.0},{"NAME":"uAlphaMode","TYPE":"bool","DEFAULT":true}]}*/
float sdPolygonPortal(vec2 p, float sides, float radius) {
    float n = max(sides, 3.0);
    float ang = atan(p.y, p.x) + 1.5707963;
    float sector = 6.28318530718 / n;
    float d = cos(floor(0.5 + ang / sector) * sector - ang) * length(p);
    return d - radius;
}

vec2 warpPortalDomain(vec2 p, float tau8, float breath) {
    vec2 w = p;
    float amp = 0.018 * (0.6 + 0.4 * breath);
    for (int o = 0; o < 3; o++) {
        float fo = float(o);
        float freq = 3.2 + fo * 2.1;
        w += amp * vec2(sin(w.y * freq + tau8 * (1.0 + fo)), cos(w.x * freq - tau8 * (1.0 + fo)));
        amp *= 0.48;
    }
    return w;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lowPulse = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float tau8 = TIME * 0.78539816339;
    float breath = 0.5 + 0.5 * sin(tau8);

    vec2 baseUv = warpPortalDomain(uv, tau8, breath);
    vec3 col = vec3(0.0);
    float depthSpan = 3.4;

    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float phaseProg = fract(fi / 12.0 - TIME * uSpeed * 0.125);
        float scale = exp(-phaseProg * depthSpan) * (1.0 + 0.15 * lowPulse);
        float twistAng = uTwist * (phaseProg * 2.5 + 0.35 * sin(tau8));
        float ct = cos(twistAng);
        float st = sin(twistAng);
        vec2 rp = vec2(ct * baseUv.x - st * baseUv.y, st * baseUv.x + ct * baseUv.y);

        float polyDist = sdPolygonPortal(rp, uSides, 0.58 * scale);
        float edgeDist = abs(polyDist);
        float fw = max(fwidth(polyDist), 0.0008);

        float tubeCore = 1.0 - smoothstep(uFrameWidth * 0.3, uFrameWidth + fw * 1.4, edgeDist);
        float tubeHalo = exp(-edgeDist / max(uFrameWidth * 2.2, 0.008));

        float isoPhase = polyDist * 24.0 / max(scale, 0.12);
        float isoGrad = max(length(vec2(dFdx(isoPhase), dFdy(isoPhase))), 0.001);
        float isoLine = 1.0 - smoothstep(0.4, 1.5, abs(fract(isoPhase + 0.5) - 0.5) / isoGrad);

        float fade = smoothstep(0.0, 0.18, phaseProg) * smoothstep(1.0, 0.72, phaseProg);
        vec3 cyanTone = vec3(0.06, 0.88, 1.0);
        vec3 violetTone = vec3(0.58, 0.24, 1.0);
        vec3 frameTint = mix(cyanTone, violetTone, phaseProg);

        float flash = 1.0 + 1.5 * lowPulse;
        col += (vec3(0.95, 0.99, 1.0) * tubeCore * 0.85 + frameTint * (tubeHalo * 0.55 + isoLine * 0.14)) * fade * flash;
    }

    col *= smoothstep(0.04, 0.14, length(uv));
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
