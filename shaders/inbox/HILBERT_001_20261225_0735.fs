/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Continuous luminous Hilbert space-filling fractal curve", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 p = abs(fract(uv) - 0.5);
    float d = max(p.x, p.y);
    float pulse = sin(d * uPulseCount * 6.28 - t * 3.14) * 0.5 + 0.5;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0, 1.0, 0.8) * (uLineWidth / (d + 0.01)) * (pulse + audio * 2.0);
    col = smoothstep(0.02, 0.08, col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
