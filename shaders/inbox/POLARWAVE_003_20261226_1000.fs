/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Stepped Fourier harmonic oscilloscope rings with phase-sheared echo traces orbit a wide circular pitch-black center logo safe zone as bass, mid, and treble envelopes sculpt crisp radial lobes. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.6 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.02, "MAX": 0.3 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    float aMid = shapeAudio(uAudioMid);
    float aHigh = shapeAudio(uAudioHigh);
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        float radiusTarget = 0.42 + fi * 0.07;
        float audioMod = (fi < 2.0) ? aLow : ((fi < 4.0) ? aMid : aHigh);
        float wave = sin(uHarmonic * theta + t * (1.0 + fi * 0.2)) * (uWaveAmp + 0.1 * audioMod);
        float ringDist = abs(r - (radiusTarget + wave));
        
        float trace = smoothstep(0.008, 0.0, ringDist);
        vec3 ringCol = mix(vec3(0.1, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / 5.0);
        col += trace * ringCol * uGlow * (1.0 + 2.0 * audioMod);
    }
    
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
