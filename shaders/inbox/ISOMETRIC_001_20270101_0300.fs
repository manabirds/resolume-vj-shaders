/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A floating field of hollow isometric wireframe cubes undulates in a diagonal wave matrix, emitting sharp blue light pulses along every projected edge.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 15.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.001, "MAX": 0.05 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 1.0 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 isoCoord = vec2(uv.x * 1.1547 + uv.y * 0.5773, uv.y * 1.1547) * uCellDensity;
    vec2 grid = fract(isoCoord) - 0.5;
    vec2 fw = fwidth(isoCoord);
    vec2 edgeDist = smoothstep(vec2(0.0), fw * 1.5, abs(grid));
    float wire = 1.0 - min(edgeDist.x, edgeDist.y);
    
    vec2 cellId = floor(isoCoord);
    float hash = fract(sin(dot(cellId, vec2(12.9898, 78.233))) * 43758.5453);
    if (hash < uFillDropout) wire = 0.0;
    
    float wavePos = sin(isoCoord.x * uDirection + isoCoord.y - t * 2.0 + bass * 3.0);
    float wave = smoothstep(1.0 - uWaveWidth, 1.0, abs(wavePos));
    
    vec3 col = vec3(0.1, 0.6, 1.0) * wire * (wave + 0.3 * bass);
    col += vec3(0.8, 0.9, 1.0) * wire * wave * 1.5;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    col = col / (1.0 + col);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
