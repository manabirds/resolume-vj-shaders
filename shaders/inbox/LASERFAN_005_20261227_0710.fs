/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans from bottom-edge emitters with hyperbolic circle-inversion geodesic arcs and audio-high flashes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 hyperbolicFold(vec2 p, float foldScale) {
    float d2 = max(dot(p, p), 1e-4);
    vec2 inv = p / d2;
    return mix(p, inv * foldScale, 0.22);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 symUV = vec2(abs(uv.x), uv.y);

    float hiFlash = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);
    float bassPulse = pow(clamp(audioBass, 0.0, 1.0), 2.5);

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed + 0.5));
    float tAnim = loop8 * speedMul;

    vec3 col = vec3(0.0);
    float upwardMask = smoothstep(-0.50, -0.44, uv.y);

    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 < uEmitterCount) {
            float fi = float(i);
            float emitX = 0.14 + fi * 0.19;
            vec2 origin = vec2(emitX, -0.49);
            vec2 rel = symUV - origin;
            float dist = max(length(rel), 1e-4);

            vec2 geoRel = hyperbolicFold(rel, 0.42);
            float rawAngle = atan(rel.x, max(rel.y, 1e-4));
            float geoCurvature = 0.14 * sin(dot(geoRel, geoRel) * 3.2 - tAnim + fi * 1.1);
            float swing = 0.34 * sin(tAnim * (1.0 + mod(fi, 2.0)) + fi * 1.5707963);
            float fanAngle = (rawAngle + geoCurvature - swing) / max(uFanSpread, 0.15);

            float coneEnv = exp(-pow(fanAngle * 1.35, 2.0));
            float rayArg = fanAngle * uBeamDensity * 3.14159265;
            float raySharp = pow(max(0.0, cos(rayArg)), 26.0 + 18.0 * hiFlash);
            float rayHalo = pow(max(0.0, cos(rayArg)), 6.0) * 0.18;

            float axialFade = exp(-dist * 1.15) * (1.0 + 0.45 * bassPulse);
            float emitterHot = exp(-dist * 32.0) * 1.4;

            vec3 beamCol = mix(vec3(0.04, 0.88, 1.0), vec3(0.10, 1.0, 0.62), mod(fi, 2.0) * 0.75);
            beamCol = mix(beamCol, vec3(0.94, 0.99, 1.0), clamp(raySharp * 0.7 + hiFlash * 0.65, 0.0, 1.0));

            float energy = (raySharp * 1.45 + rayHalo) * coneEnv * axialFade * (1.0 + hiFlash * 1.85);
            col += beamCol * (energy + emitterHot) * upwardMask;
        }
    }

    float rOuter = length(uv - vec2(0.0, -0.52));
    float geoArc = exp(-pow((rOuter - (0.78 + 0.04 * sin(tAnim * 2.0))) * 46.0, 2.0));
    float arcShimmer = 0.5 + 0.5 * cos(atan(uv.y + 0.52, uv.x) * 24.0 + tAnim * 2.0);
    col += vec3(0.18, 0.95, 0.85) * geoArc * arcShimmer * (0.25 + 0.85 * hiFlash) * upwardMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }

    gl_FragColor = vec4(col, alpha);
}
