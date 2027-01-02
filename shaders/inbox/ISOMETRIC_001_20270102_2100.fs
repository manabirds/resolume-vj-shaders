/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An architectural field of hollow floating isometric wireframe cubes ripples in a slanted wave pattern, casting subtle linear illumination over a black void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 0.8 },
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
    uv *= uScale;
    float t = TIME * uSpeed * uDirection + phase * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 gridUV = uv * uCellDensity;
    vec2 id = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;
    
    float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    vec3 col = vec3(0.0);
    
    if (hash > uFillDropout) {
        float d = max(abs(f.x), abs(f.y));
        float wire = smoothstep(0.45, 0.48, d);
        
        float wave = sin(id.x * 0.5 + id.y * 0.5 - t * 2.0);
        float waveMask = smoothstep(1.0 - uWaveWidth, 1.0, wave * 0.5 + 0.5);
        
        vec3 cubeCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.8, 0.2, 1.0), hash);
        col = cubeCol * wire * (waveMask + 0.2) * uGlow * (1.0 + aLow * 1.5);
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
