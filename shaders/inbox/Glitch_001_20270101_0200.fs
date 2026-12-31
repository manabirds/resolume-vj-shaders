/*{ "ISFVSN": "2.0", "DESCRIPTION": "Neon data streams fracture across frantic horizontal slice displacements.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 }, { "NAME": "uGlitchFreq", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float high = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    float bass = pow(clamp(audioBass + uAudioBass, 0.0, 1.0), 2.5);
    
    float slice = floor(uv.y * 30.0 + t * 10.0);
    float sliceNoise = fract(sin(slice * 14.23) * 43758.5453);
    
    if (sliceNoise < uGlitchFreq) {
        uv.x += (sliceNoise - 0.5) * 0.2 * (1.0 + bass);
    }
    
    vec2 gridUV = uv * uDensity;
    gridUV.y -= t * 4.0;
    
    vec2 cell = floor(gridUV);
    vec2 f = fract(gridUV);
    
    float cellHash = fract(sin(dot(cell, vec2(12.9898, 78.233))) * 43758.5453);
    
    float bar = step(0.3, f.x) * step(f.x, 0.7) * step(0.1, f.y) * step(f.y, 0.9);
    bar *= step(0.4, cellHash);
    
    vec3 col = vec3(0.0);
    vec3 cCyan = vec3(0.0, 0.9, 1.0);
    vec3 cMagenta = vec3(1.0, 0.1, 0.7);
    
    col += mix(cCyan, cMagenta, cellHash) * bar * (1.0 + high * 2.0);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
