/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Discrete digital data blocks cascade downward through wide negative vertical space on a pitch-black background optimized for logo overlays.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioSh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float colIndex = floor((uv.x + 0.5) * uColumns);
    float colHash = fract(sin(colIndex * 12.9898) * 43758.5453);
    float speedMult = 0.8 + colHash * 1.5;
    float fall = fract(uv.y * 0.5 - t * speedMult * 0.5 + colHash);
    float dropMask = step(1.0 - uDensity, colHash);
    float head = smoothstep(uTailLength, 0.0, fall);
    float tail = smoothstep(1.0, 0.0, fall) * dropMask;
    vec3 col = vec3(0.0, 0.9, 0.7) * head + vec3(0.0, 0.3, 0.6) * tail * (1.0 + audioSh);
    if (fall < 0.05) col += vec3(1.0) * (0.8 + audioSh);
    col *= dropMask;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
