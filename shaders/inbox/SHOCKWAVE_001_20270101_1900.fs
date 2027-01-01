/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Expanding concentric energy shockwaves carry heavy chromatic dispersion spikes across the void. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    
    float loopProgress = mod(TIME * speed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float bass = shapedFft(uAudioLow, TIME, 1.5);
    
    float wavePos = fract(t * 0.5);
    float d = abs(r - wavePos * 1.5);
    float shock = smoothstep(0.05, 0.0, d);
    
    vec3 col = vec3(0.1, 0.7, 1.0) * shock * (1.0 + bass * 2.0);
    col = col / (1.0 + col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
