/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float ringWave = sin(r * uRingFreq - t * 4.0);
    float rings = pow(max(ringWave, 0.0), 8.0) * (1.0 + audioBoost * 3.0);
    
    float beams = pow(abs(cos((theta - t * 0.5) * uBeamCount)), uBeamTightness);
    
    float core = 0.05 / (r + 0.01) * (1.0 + audioBoost * 5.0);
    
    vec3 col = vec3(0.0);
    vec3 baseCol = vec3(0.2, 0.8, 1.0) + vec3(sin(hueShift * 6.28), cos(hueShift * 6.28), 0.0);
    
    col += baseCol * rings * 2.0;
    col += vec3(1.0, 0.9, 0.6) * beams * smoothstep(0.8, 0.0, r);
    col += vec3(1.0) * core;
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
