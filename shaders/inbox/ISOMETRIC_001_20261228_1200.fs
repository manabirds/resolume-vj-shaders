/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sparse floating hollow isometric wireframe cubes undulate in a synchronized diagonal wave across the dark frame.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 0.9 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 st = uv * uCellDensity * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    if (hash < uFillDropout) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float d = min(min(abs(abs(gv.x) - 0.4), abs(abs(gv.y) - 0.4)), length(gv));
    float line = smoothstep(0.06, 0.02, d);
    
    float waveCoord = (uv.x + uv.y * uDirection);
    float wave = sin(waveCoord * 4.0 - t * 4.0 + bass * 3.0);
    float waveMask = smoothstep(uWaveWidth, 0.0, abs(wave));
    
    vec3 col = mix(vec3(0.1, 0.4, 0.8), vec3(0.9, 0.95, 1.0), waveMask);
    col *= line * (uGlow + bass * 1.5);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
