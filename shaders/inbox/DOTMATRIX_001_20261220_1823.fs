/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field",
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
    
    vec2 gridUV = uv * uGridScale;
    vec2 cellId = floor(gridUV);
    vec2 cellF = fract(gridUV) - 0.5;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 cPos = cellId / uGridScale;
    
    float amp = sin(length(cPos) * uWaveFreq - t) * 0.5 + 0.5;
    amp += cos(cPos.x * 3.0 + t) * 0.25;
    amp += pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.4;
    amp = clamp(amp, 0.0, 1.0);
    
    float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
    float d = length(cellF);
    float dotMask = smoothstep(radius, radius - 0.05, d);
    
    vec3 cyanIce = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.95, 1.0), amp);
    vec3 magenta = vec3(1.0, 0.0, 0.6);
    vec3 col = mix(cyanIce, magenta, smoothstep(0.6, 1.0, amp)) * dotMask;
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col = smoothstep(0.02, 0.08, luma) * (col / max(luma, 0.001));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
