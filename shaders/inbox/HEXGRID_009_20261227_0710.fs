/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Regular hexagonal grid with hyperbolic circle-inversion geodesic folding, propagating cyan-magenta energy waves, and perimeter shimmer","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":1.0,"MIN":0.0,"MAX":4.0},{"NAME":"uScale","TYPE":"float","DEFAULT":7.0,"MIN":3.0,"MAX":18.0},{"NAME":"uEdgeWidth","TYPE":"float","DEFAULT":0.04,"MIN":0.01,"MAX":0.12},{"NAME":"uWaveMode","TYPE":"float","DEFAULT":0.5,"MIN":0.0,"MAX":1.0},{"NAME":"uAudioMid","TYPE":"float","DEFAULT":0.0,"MIN":0.0,"MAX":1.0},{"NAME":"uAlphaMode","TYPE":"bool","DEFAULT":true}]}*/
vec2 hyperbolicCircleFold(vec2 uv, float amount) {
    float r2 = max(dot(uv, uv), 0.04);
    vec2 invUv = uv / r2;
    return mix(uv, invUv * 0.42, amount);
}

vec4 hexCoordsO1(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    bool useA = dot(a, a) < dot(b, b);
    vec2 gv = useA ? a : b;
    vec2 id = uv - gv;
    return vec4(gv.x, gv.y, id.x, id.y);
}

float hexBevelSdf(vec2 p) {
    vec2 ap = abs(p);
    return max(dot(ap, normalize(vec2(1.0, 1.7320508))), ap.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float midPulse = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float tau8 = TIME * 0.78539816339;
    float animT = TIME * uSpeed;

    float hyperMix = 0.22 + 0.14 * sin(tau8);
    vec2 geoUv = hyperbolicCircleFold(uv, hyperMix);
    vec4 hc = hexCoordsO1(geoUv * uScale);

    vec2 localP = hc.xy;
    vec2 cellId = hc.zw;
    float hSdf = hexBevelSdf(localP);
    float borderDist = abs(0.5 - hSdf);

    float fw = max(fwidth(hSdf), 0.002);
    float borderLine = 1.0 - smoothstep(uEdgeWidth * 0.35, uEdgeWidth + fw * 1.4, borderDist);
    float borderHalo = exp(-borderDist / max(uEdgeWidth * 1.4, 0.015));

    float cellAng = atan(localP.y, localP.x);
    float perimShimmer = 0.5 + 0.5 * sin(cellAng * 6.0 + animT * 2.35619 + dot(cellId, vec2(0.7, 1.1)));
    float geoArc = exp(-abs(length(localP) - 0.36) * 28.0) * (0.35 + 0.65 * perimShimmer);

    float radialWave = 0.5 + 0.5 * sin(length(cellId) * 0.75 - animT * 1.5707963);
    float diagWave = 0.5 + 0.5 * sin((cellId.x * 0.6 + cellId.y * 0.8) - animT * 1.5707963);
    float energyWave = mix(radialWave, diagWave, uWaveMode);
    energyWave = pow(energyWave, 2.2);

    float cellFlash = fract(sin(dot(cellId, vec2(12.9898, 78.233))) * 43758.5453);
    float audioFlash = smoothstep(0.35, 0.95, cellFlash) * midPulse * smoothstep(0.48, 0.12, hSdf);

    vec3 cyanCol = vec3(0.06, 0.88, 1.0);
    vec3 iceCol = vec3(0.48, 0.82, 1.0);
    vec3 magentaCol = vec3(1.0, 0.18, 0.78);

    vec3 waveHue = mix(mix(cyanCol, iceCol, perimShimmer), magentaCol, energyWave * 0.75);
    vec3 col = waveHue * (borderLine * (0.45 + 1.15 * energyWave) + borderHalo * 0.32 + geoArc * 0.45);
    col += mix(iceCol, magentaCol, cellFlash) * audioFlash * 1.15;
    col *= smoothstep(1.05, 0.42, length(uv));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
