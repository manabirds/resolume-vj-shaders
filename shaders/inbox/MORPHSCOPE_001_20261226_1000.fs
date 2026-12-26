/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An envelope-triggered vector oscilloscope trace smoothly morphs between a pure circle and a curved multipoint star around a guaranteed pitch-black center safe zone with lingering CRT phosphor persistence.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioEnv = shapedFft(audioBass + audioMed, TIME, 1.5) * uAudioGain;
    float morphVal = clamp(uMorph + audioEnv * 0.3, 0.0, 1.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float n = floor(uPoints);
    float starWave = cos(n * theta + t) * 0.25;
    float circleShape = 0.35;
    float targetRadius = mix(circleShape, circleShape + starWave, morphVal);
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 4; i++) {
        float offset = float(i) * 0.015;
        float d = abs(r - (targetRadius - offset));
        float persistence = 1.0 - float(i) * 0.22;
        float lineIntensity = 0.003 / max(d, 0.0005);
        
        vec3 phosphorColor = mix(vec3(1.0, 0.7, 0.28), vec3(0.13, 0.83, 0.93), float(i) / 3.0);
        col += phosphorColor * lineIntensity * uGlow * persistence;
    }
    
    float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
    col *= safeMask;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum);
    gl_FragColor = vec4(col, alpha);
}
