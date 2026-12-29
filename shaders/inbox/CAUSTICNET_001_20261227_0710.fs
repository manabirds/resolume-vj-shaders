/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep Sea Dual-Layer Optical Caustics Network with Volumetric Depth Fog, Polar Spiral Drift, and RGB Prism Dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5, "LABEL": "Current Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0, "LABEL": "Caustic Scale" },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8, "LABEL": "Ridge Focus" },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12, "LABEL": "Prism Dispersion" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0, "LABEL": "Audio Gain" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

float evalCausticPlane(vec2 p, float t, float ripplePhase, float focusPow) {
    const int WAVES = 7;
    float sumVal = 0.0;
    vec2 q = p;

    for (int i = 0; i < WAVES; i++) {
        float fi = float(i);
        float ang = fi * 0.8975979 + 0.22 * sin(t + fi);
        vec2 dir = vec2(cos(ang), sin(ang));
        float wave = sin(dot(q, dir) * (1.2 + 0.18 * fi) + t * (1.0 + 0.15 * fi) + ripplePhase);
        sumVal += wave / (1.0 + fi * 0.25);
        q += vec2(-dir.y, dir.x) * 0.32 * cos(wave);
    }

    float ridge = sumVal * 0.32;
    return pow(1.0 / (abs(ridge) + 0.04), focusPow) * 0.038;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float theta = atan(uv.y, uv.x + 1e-6);
    float logR = log(max(r, 1e-3));

    float beatRipple = 0.65 * bass * sin(10.0 * r - loopT * 2.0);
    float spiralDrift = 0.35 * logR + 0.45 * med;
    float counterInterf = 0.5 + 0.5 * cos(4.0 * (theta - 0.3 * logR) - loopT);

    vec2 pNear = vec2(uv.x, uv.y) / (0.85 + 0.32 * uv.y);
    vec2 pFar = vec2(uv.x, uv.y) / (1.55 + 0.45 * uv.y);

    pNear = pNear * uScale + vec2(cos(spiralDrift), sin(spiralDrift)) * 0.4;
    pFar = pFar * (uScale * 1.35) - vec2(sin(spiralDrift), cos(spiralDrift)) * 0.35;

    float tAnim = loopT * floor(uSpeed * 2.0 + 0.5) * 0.5 + med * 0.8;
    float disp = uDispersion * (1.0 + 1.4 * high);

    vec3 nearRGB;
    nearRGB.r = evalCausticPlane(pNear + vec2(disp, 0.0), tAnim, beatRipple, uFocus);
    nearRGB.g = evalCausticPlane(pNear, tAnim, beatRipple, uFocus);
    nearRGB.b = evalCausticPlane(pNear - vec2(disp, 0.0), tAnim, beatRipple, uFocus);

    vec3 farRGB;
    farRGB.r = evalCausticPlane(pFar - vec2(0.0, disp), -tAnim * 0.5, -beatRipple, uFocus * 0.85);
    farRGB.g = evalCausticPlane(pFar, -tAnim * 0.5, -beatRipple, uFocus * 0.85);
    farRGB.b = evalCausticPlane(pFar + vec2(0.0, disp), -tAnim * 0.5, -beatRipple, uFocus * 0.85);

    float depthFog = smoothstep(-0.85, 0.95, uv.y);
    vec3 abyssBg = mix(vec3(0.01, 0.04, 0.11), vec3(0.03, 0.15, 0.28), depthFog);
    float lightShaft = exp(-abs(uv.x * 1.8 - 0.18 * sin(loopT + uv.y * 2.0)) * 2.4) * depthFog;

    vec3 nearTint = vec3(0.32, 0.92, 1.00);
    vec3 farTint = vec3(0.14, 0.52, 0.92);
    vec3 causticCol = nearRGB * nearTint * (1.0 + 0.65 * bass) + farRGB * farTint * (0.75 + 0.45 * counterInterf);

    float edgeAA = clamp(1.0 - fwidth(length(causticCol)) * 0.15, 0.35, 1.0);
    vec3 col = abyssBg + vec3(0.05, 0.24, 0.36) * lightShaft * (0.8 + 0.4 * bass);
    col += causticCol * uGlow * edgeAA * (0.65 + 0.45 * depthFog);

    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
