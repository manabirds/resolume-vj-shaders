/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hollow axonometric wireframe cubes drift across an oblique diagonal wave over open pitch blackness, pulsing along razor-fine edges as staggered swell ripples pass through the lattice.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed * uDirection;
    vec2 gridUV = uv * uCellDensity;
    vec2 id = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;
    float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    vec3 col = vec3(0.0);
    if (hash > uFillDropout) {
        float boxEdge = max(abs(f.x), abs(f.y));
        float wire = smoothstep(0.45, 0.48, boxEdge);
        float wave = sin((id.x + id.y) * 0.5 + t * 2.0);
        float audioBump = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
        float waveMask = smoothstep(1.0 - uWaveWidth, 1.0, abs(wave + audioBump * 0.5));
        vec3 baseCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.2, 1.0), hash);
        col += baseCol * wire * (waveMask + 0.2) * uGlow;
    }
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
