/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Three distinct bass, mid, and treble polar oscilloscope standing-wave rings oscillate radially around a strictly dark circular center logo safe zone. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.02, "MAX": 0.3 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec3 col = vec3(0.0);
    if (r > uCenterGap) {
        for(int i = 0; i < 3; i++) {
            float fi = float(i);
            float radiusOffset = 0.45 + fi * 0.15;
            float audioVal = (i == 0) ? uAudioLow : ((i == 1) ? uAudioMid : uAudioHigh);
            float wave = radiusOffset + uWaveAmp * sin(uHarmonic * theta + t * (fi + 1.0)) * (1.0 + audioVal);
            float ring = smoothstep(0.015, 0.0, abs(r - wave));
            vec3 ringColor = mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fi * 0.5);
            col += ringColor * ring * uGlow;
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
