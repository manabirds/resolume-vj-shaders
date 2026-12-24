/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Magnetic dipole flux lines with traveling electric pulses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(uAudioLow);
    
    vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
    vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
    
    vec2 r1 = uv - p1;
    vec2 r2 = uv - p2;
    float d1 = length(r1);
    float d2 = length(r2);
    
    float pot = (r1.y / (d1 * d1)) - (r2.y / (d2 * d2));
    float fieldVal = sin(pot * uFieldDensity + t * uPulseRate);
    
    float lineDist = abs(fract(pot * uFieldDensity * 0.1 - t * 0.5) - 0.5) / max(fwidth(pot), 1e-4);
    float linePattern = smoothstep(0.4, 0.0, lineDist);
    
    float glow = uGlow * (1.0 + bass * 1.5);
    float intensity = abs(fieldVal) * linePattern * glow * (1.0 / (d1 * d2 + 0.2));
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.7, 1.0) * intensity * 0.8;
    col += vec3(0.5, 0.1, 0.9) * linePattern * 0.5;
    col += vec3(1.0) * pow(intensity, 2.0) * (0.5 + bass * 0.5);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
