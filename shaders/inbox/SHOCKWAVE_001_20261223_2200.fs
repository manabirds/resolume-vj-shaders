/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-blast Shockwave", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 4; i++) {
        if (float(i) >= uWaves) continue;
        float phaseOffset = float(i) * 1.5;
        float wavePos = mod(t * 1.5 - phaseOffset, 4.0);
        float dist = abs(r - wavePos + sin(theta * 8.0) * uJaggedness);
        float intensity = smoothstep(0.1, 0.0, dist) / (wavePos + 0.2);
        
        col.r += intensity * (1.0 + uDispersion);
        col.g += intensity;
        col.b += intensity * (1.0 - uDispersion);
    }
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 2.5);
    
    float luma = dot(col, vec2(0.3, 0.59, 0.11));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
