/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3-band audio-reactive polar oscilloscope standing-wave rings in 3D perspective wireframe with rotating camera matrix and vertex dwell hotspots",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.005, "MAX": 0.14 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int NUM_RINGS = 6;

mat3 rotY(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat3(c, 0.0, s, 0.0, 1.0, 0.0, -s, 0.0, c);
}

mat3 rotX(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat3(1.0, 0.0, 0.0, 0.0, c, -s, 0.0, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loopAngle = (TIME / 8.0) * TAU;
    float rScreen = length(uv);
    float safeMask = smoothstep(uCenterGap - 0.018, uCenterGap + 0.038, rScreen);

    // 3D perspective projection camera matrix
    float tiltX = 0.28 * sin(loopAngle) + 0.14 * midBand;
    float tiltY = 0.26 * cos(loopAngle * 0.5 + TIME * uSpeed * 0.25);
    mat3 camMat = rotX(tiltX) * rotY(tiltY);

    vec3 ray = normalize(vec3(uv * uScale, 1.85));
    vec3 camOrigin = vec3(0.0, 0.0, -1.85);
    vec3 rayW = camMat * ray;
    vec3 oriW = camMat * camOrigin;

    float harm = floor(uHarmonic + 0.5);
    vec3 col = vec3(0.0);

    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float bandT = fi / float(NUM_RINGS - 1);

        float bandDrive = (i < 2) ? lowBand : ((i < 4) ? midBand : highBand);
        float zPlane = -0.18 + bandT * 0.36;
        float tHit = (zPlane - oriW.z) / (sign(rayW.z) * max(abs(rayW.z), 1e-4));
        vec2 p3 = (oriW + rayW * tHit).xy;

        float r = length(p3);
        float theta = atan(p3.y, p3.x);
        float depthAtten = exp(-abs(tHit - 1.85) * 1.15);

        float r0 = (uCenterGap + 0.04) + fi * 0.068;
        float ph = TIME * uSpeed * (1.2 + fi * 0.22) + fi * 0.85;
        float amp = uWaveAmp * (0.55 + 1.35 * bandDrive);

        float waveMain = sin(harm * theta + ph) * amp;
        float waveEcho = sin(harm * theta - ph * 0.7 + 1.1) * amp * 0.55;

        float dMain = abs(r - (r0 + waveMain));
        float dEcho = abs(r - (r0 + waveEcho));
        float aa = max(fwidth(dMain), 0.0014);

        float railCore = 1.0 - smoothstep(0.0025, 0.0025 + aa * 1.6, dMain);
        float railEcho = (1.0 - smoothstep(0.0018, 0.0018 + aa * 1.5, dEcho)) * 0.42;
        float railHalo = exp(-dMain * 55.0) * 0.55 * uGlow;

        // Vertex dwell hotspots at standing-wave crests
        float crest = pow(abs(sin(harm * theta + ph)), 10.0);
        float hotspot = exp(-dMain * 90.0) * crest * (0.5 + 1.6 * bandDrive);

        vec3 ringCol = mix(vec3(0.10, 0.86, 1.0), vec3(0.18, 0.42, 1.0), smoothstep(0.0, 0.55, bandT));
        ringCol = mix(ringCol, vec3(0.84, 0.28, 0.98), smoothstep(0.55, 1.0, bandT));
        vec3 coreWhite = vec3(0.96, 0.99, 1.0);

        vec3 contrib = ringCol * (railCore * 1.1 + railEcho + railHalo);
        contrib += coreWhite * (railCore * 0.45 + hotspot);
        col += contrib * depthAtten * (0.65 + 0.95 * bandDrive);
    }

    col *= safeMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
