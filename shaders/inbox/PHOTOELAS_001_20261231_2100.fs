/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric stress-optic fringe contours bloom outward from perimeter shear zones while preserving a deep black center aperture.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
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
    float audioMod = shapedFft(audioBass, TIME, 1.5) * uAudioGain;
    
    vec2 p1 = vec2(0.5 * cos(t), 0.5 * sin(t));
    vec2 p2 = vec2(-0.5 * sin(t), 0.5 * cos(t));
    vec2 p3 = vec2(0.4 * cos(t * 1.5), -0.4 * sin(t * 1.5));
    vec2 p4 = vec2(-0.4 * sin(t * 0.7), -0.4 * cos(t * 0.7));
    
    float stress = 1.0 / (length(uv - p1) + 0.1) + 1.0 / (length(uv - p2) + 0.1) + 1.0 / (length(uv - p3) + 0.1) + 1.0 / (length(uv - p4) + 0.1);
    stress *= (1.0 + 0.5 * audioMod);
    
    float fringeOrder = stress * uFringeFreq + theta * 2.0;
    vec3 col = 0.5 + 0.5 * cos(fringeOrder + vec3(0.0, 1.05, 2.1) + vec3(1.0, 1.15, 1.32));
    
    float highGlint = pow(clamp(sin(fringeOrder * 3.0 + t * 4.0), 0.0, 1.0), 4.0) * shapedFft(audioHigh, TIME, 6.0);
    col += vec3(0.2, 0.6, 1.0) * highGlint * uGlow;
    
    float edgeFade = smoothstep(uCenterGap, uCenterGap + 0.15, r);
    col *= edgeFade;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
