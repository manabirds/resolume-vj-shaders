/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Cascading columns of discrete digital pixel blocks stream downward at varying speeds against a stark pitch-black backdrop.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 grid = vec2(uv.x * uColumns, uv.y * 2.5);
    float colId = floor(grid.x);
    float hash = fract(sin(colId * 127.1) * 43758.5453);
    
    float speedMult = 0.8 + 1.2 * hash;
    float dropY = fract(grid.y * 0.1 - t * speedMult * 0.5 + hash * 6.283);
    
    float head = smoothstep(uTailLength, 0.0, dropY);
    float body = smoothstep(0.9, 0.0, dropY) * (1.0 - head);
    
    float sparsity = step(1.0 - uDensity, fract(hash * 47.3));
    float dotPattern = step(0.3, fract(grid.y));
    
    vec3 col = vec3(0.0);
    if (sparsity > 0.5) {
        vec3 headCol = vec3(1.0, 1.0, 1.2) * (1.5 + 2.0 * audioFlash);
        vec3 tailCol = mix(vec3(0.0, 0.9, 0.5), vec3(0.0, 0.5, 1.0), hash);
        col = (headCol * head + tailCol * body) * dotPattern * 1.5;
    }
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
