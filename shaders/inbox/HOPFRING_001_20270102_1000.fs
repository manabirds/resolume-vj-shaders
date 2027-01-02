/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stereographically projected 4D Hopf fibration great circles weave into a suspended torus halo over pure black, precessing smoothly around a guaranteed pitch-black central medallion with delicate glowing intersections.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.01);
    float r = length(uv);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.5) * uAudioGain;
    float med = shapedFft(audioMed, TIME, 2.0) * uAudioGain;
    float high = shapedFft(audioHigh, TIME, 3.0) * uAudioGain;
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 16; i++) {
        float fi = float(i);
        float phaseOffset = fi * 0.392699;
        float ringRadius = 0.25 + 0.35 * (fi / 16.0) + bass * 0.08;
        float angle = atan(uv.y, uv.x) + t * (1.0 + fi * 0.05) + phaseOffset;
        float dist = abs(r - ringRadius + 0.05 * sin(angle * 3.0 + t + med));
        
        float aa = max(fwidth(dist), 0.002);
        float intensity = smoothstep(aa * 2.0, 0.0, dist) * uGlow;
        
        vec3 tint = 0.5 + 0.5 * cos(6.2831853 * (fi / 16.0 + vec3(0.0, 0.33, 0.67) + high * 0.2));
        col += tint * intensity * (1.0 / (1.0 + fi * 0.1));
    }
    
    col = acesApprox(col);
    float alpha = smoothstep(0.02, 0.08, dot(col, vec3(0.2126, 0.7152, 0.0722)));
    gl_FragColor = vec4(col * alpha, alpha);
}
