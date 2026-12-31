/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Linked great circles project from four-dimensional space to form an interlocking glowing torus ring structure.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapedFft(audioBass, TIME, 2.0) * uAudioGain;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 15; i++) {
        float fi = float(i);
        float ringRadius = 0.35 + 0.02 * fi + 0.05 * audioMod;
        float warp = sin(theta * 4.0 + t + fi * 0.4) * 0.04;
        float dist = abs(r - (ringRadius + warp));
        
        float fiber = 0.002 / (dist + 0.001) * uGlow;
        vec3 fiberCol = mix(vec3(0.1, 0.9, 1.0), vec3(1.0, 0.2, 0.8), fi / 15.0);
        col += fiberCol * fiber;
    }
    
    float edgeFade = smoothstep(uCenterGap, uCenterGap + 0.15, r);
    col *= edgeFade;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
