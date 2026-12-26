/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Expanding concentric energy shockwaves carry intense chromatic dispersion spikes outward from the center while leaving wide negative perimeter space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 4; i++) {
        if(float(i) >= uWaves) continue;
        float phaseOffset = float(i) * 0.75;
        float wavePos = fract(t * 0.3 + phaseOffset);
        float radius = wavePos * 0.8 + audioMod * 0.1;
        
        float jagged = sin(a * 12.0 + t * 2.0) * uJaggedness;
        float dR = abs(r - (radius + jagged));
        float dG = abs(r - (radius + jagged + uDispersion));
        float dB = abs(r - (radius + jagged - uDispersion));
        
        float intR = smoothstep(0.04, 0.0, dR);
        float intG = smoothstep(0.04, 0.0, dG);
        float intB = smoothstep(0.04, 0.0, dB);
        
        float atten = 1.0 - wavePos;
        col += vec3(intR, intG, intB) * atten * (1.5 + audioMod);
    }
    
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
