/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Laser Fan Overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    vec2 p = uv - vec2(0.0, -0.5);
    float r = length(p);
    float a = atan(p.y, p.x);
    
    const int MAX_EMITTERS = 4;
    for(int i = 0; i < MAX_EMITTERS; ++i) {
        if (float(i) * 2.0 >= uEmitterCount) continue;
        float angleOffset = (float(i) - 1.5) * 0.3 + tCircle.x * 0.1;
        float beam = abs(sin(a * uBeamDensity + angleOffset * 3.0 + tCircle.y));
        beam = pow(beam, 20.0) / (r + 0.1);
        col += vec3(0.0, 1.0, 0.8) * beam * uFanSpread;
    }
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
