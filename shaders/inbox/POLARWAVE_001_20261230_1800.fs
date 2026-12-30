/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings orbit an inviolable pitch-black center logo safe zone with responsive frequency modulation.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 6; i++) {
        float fi = float(i);
        float r0 = uCenterGap + fi * 0.07;
        float audioBand = (i < 2) ? aLow : ((i < 4) ? aMid : aHigh);
        float wave = r0 + (uWaveAmp + audioBand * 0.05) * sin(uHarmonic * theta + t * (fi + 1.0));
        float ringDist = abs(r - wave);
        float intensity = 0.003 / max(ringDist, 0.0005);
        
        vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), fi / 5.0);
        col += ringCol * intensity * uGlow;
    }
    
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
