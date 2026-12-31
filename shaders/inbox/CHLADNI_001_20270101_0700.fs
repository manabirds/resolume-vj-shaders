/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precise Chladni acoustic resonance nodal lines form intricate geometric particle traps across a flat plate with clean outer framing.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y) * uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float sub = shapeAudio(audioSub);
    
    float x = uv.x + 0.5;
    float y = uv.y + 0.5;
    float n = uModeN + sin(t) * sub;
    float m = uModeM + cos(t) * sub;
    
    float chladni = cos(n * 3.14159 * x) * cos(m * 3.14159 * y) - cos(m * 3.14159 * x) * cos(n * 3.14159 * y);
    float line = smoothstep(uLineWidth, 0.0, abs(chladni));
    
    vec3 col = vec3(0.9, 0.3, 1.0) * line * (1.0 + sub);
    col = acesApprox(col);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
