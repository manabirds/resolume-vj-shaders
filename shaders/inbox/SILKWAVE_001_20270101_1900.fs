/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An elegant horizontal bundle of razor-thin platinum and sapphire silk threads flows smoothly across the screen. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * speed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float mid = shapedFft(uAudioMid, TIME, 2.0);
    
    float wave = abs(uv.y - uWaveAmp * sin(uv.x * uTwist + t * 2.0));
    float thread = smoothstep(uGlow, 0.0, wave);
    
    vec3 col = vec3(0.7, 0.9, 1.0) * thread * (1.0 + mid);
    col = col / (1.0 + col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, lum) * smoothstep(1.15, 0.85, abs(uv.x));
    
    gl_FragColor = vec4(col, alpha);
}
