/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An architectural field of hollow floating isometric wireframe cubes undulates in an oblique wave pattern. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.05, "MAX": 1.0 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.9 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 p = uv * uScale;
    float isoh = p.x * 0.866025 + p.y * 0.5;
    float isov = p.y * 1.0;
    vec2 grid = fract(vec2(isoh, isov) * uCellDensity + vec2(t * uDirection, -t * 0.5)) - 0.5;
    vec2 fw = fwidth(grid);
    float wire = 1.0 - min(min(smoothstep(0.0, fw.x * 1.5, abs(grid.x)), smoothstep(0.0, fw.y * 1.5, abs(grid.y))), 1.0);
    
    float cellId = floor((isoh * 0.866025 - isov * 0.5) * uCellDensity);
    float hash = fract(sin(cellId * 14.12) * 43758.5453);
    if (hash < uFillDropout) wire = 0.0;
    
    float wave = sin(uv.x * 3.0 + uv.y * 4.0 - t * 2.0 + shapeAudio(uAudioLow) * 4.0);
    float waveMask = smoothstep(1.0 - uWaveWidth, 1.0, abs(wave));
    
    vec3 col = vec3(0.1, 0.7, 1.0) * wire * waveMask * uGlow;
    col += vec3(0.9, 0.9, 1.0) * wire * smoothstep(0.7, 0.9, wave);
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
