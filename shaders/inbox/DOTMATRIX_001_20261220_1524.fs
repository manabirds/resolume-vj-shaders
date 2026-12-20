/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Anti-Aliased LED Dot-Matrix Wave [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    vec2 gv = uv * uGridScale;
    vec2 cellId = floor(gv);
    vec2 cellF = fract(gv) - 0.5;
    
    vec2 normPos = cellId / uGridScale;
    float dOrigin = length(normPos);
    float wave = sin(dOrigin * uWaveFreq * 6.28318 - t * 3.0);
    float wave2 = cos((normPos.x + normPos.y) * 4.0 + t * 2.0);
    float amp = clamp((wave * 0.5 + 0.5) * 0.7 + (wave2 * 0.5 + 0.5) * 0.3 + bass * 0.5, 0.0, 1.0);
    
    float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
    float dist = length(cellF);
    float dotMask = smoothstep(radius, radius - 0.08, dist);
    
    vec3 cCyan = vec3(0.0, 0.85, 1.0);
    vec3 cMagenta = vec3(1.0, 0.1, 0.8);
    vec3 col = mix(cCyan, cMagenta, amp) * dotMask * (0.8 + 1.2 * amp);
    col += vec3(1.0) * pow(amp, 3.0) * dotMask;
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
