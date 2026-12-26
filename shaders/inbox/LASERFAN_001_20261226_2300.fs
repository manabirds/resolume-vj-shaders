/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pristine beams of coherent light fan outward from floor emitters, casting sharp razor lines into vast upper negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = uv;
    p.y += 0.5; // Origin at bottom
    float ang = atan(p.x, p.y);
    float dist = length(p);
    
    float beamSum = 0.0;
    const int MAX_EMITTERS = 4;
    for(int i=0; i<MAX_EMITTERS; i++) {
        if (float(i) * 2.0 >= uEmitterCount) continue;
        float offset = (float(i) + 0.5) * 0.25;
        float fan = sin(ang * uBeamDensity + t + offset) * uFanSpread;
        beamSum += smoothstep(0.92, 0.98, abs(fan)) / (dist + 0.2);
    }
    
    beamSum *= (1.0 + high * 2.0);
    vec3 col = vec3(0.0, 1.0, 0.9) * beamSum;
    col += vec3(0.9, 0.2, 1.0) * beamSum * 0.5;
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
