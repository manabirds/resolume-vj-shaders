/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing stage laser beams fired from symmetrical corner emitters.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.002, "MAX": 0.05 }, { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.2, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = abs(uv);
    float sweep1 = sin(t + p.x * uScale) * uSweepAmp;
    float sweep2 = cos(t - p.y * uScale) * uSweepAmp;
    
    float d1 = abs(p.y - sweep1 - uEmitterSpread * 0.2);
    float d2 = abs(p.x - sweep2 - uEmitterSpread * 0.2);
    
    float beam1 = uBeamWidth / (d1 + 0.001);
    float beam2 = uBeamWidth / (d2 + 0.001);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * beam1 + vec3(1.0, 0.1, 0.7) * beam2;
    col *= (1.0 + audioBoost * 3.0) * uGlow;
    col = (1.0 - exp(-col * 1.3));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(luma * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
