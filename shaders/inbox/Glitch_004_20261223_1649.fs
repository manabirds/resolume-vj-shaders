/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic RGB chromatic split waves and cyber data streams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 30.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float high = shapeAudio(uAudioHigh);
    float bass = shapeAudio(uAudioBass);
    
    float slice = floor(uv.y * uDensity + t * 5.0);
    float shift = sin(slice * 43.12 + t) * (0.05 + high * 0.1);
    
    vec2 gluv = uv + vec2(shift, 0.0);
    
    float lineDist = abs(fract(gluv.y * uDensity - t * 2.0) - 0.5) / max(fwidth(gluv.y), 1e-4);
    float linePattern = smoothstep(0.3, 0.0, lineDist);
    
    vec3 col = vec3(0.0);
    col += vec3(1.0, 0.1, 0.5) * linePattern * (1.0 + bass);
    col += vec3(0.0, 0.9, 1.0) * linePattern * 0.8 * (1.0 + high);
    col += vec3(0.1, 1.0, 0.4) * smoothstep(0.8, 0.0, abs(gluv.x)) * 0.2;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
