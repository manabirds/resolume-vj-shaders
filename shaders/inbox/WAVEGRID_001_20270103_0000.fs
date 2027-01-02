/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An isometric acoustic mesh ripples in a 45-degree diagonal wave pattern, casting linear light across an otherwise empty void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    mat2 rot = mat2(0.707, -0.707, 0.707, 0.707);
    vec2 p = rot * uv * uScale;
    
    float wave = sin(p.x + t * 2.0) * cos(p.y - t * 1.5) * uAmplitude;
    vec2 grid = abs(fract(p + wave) - 0.5);
    float line = min(grid.x, grid.y);
    
    float intensity = smoothstep(uNodeSize, 0.0, line);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.8;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * intensity * (1.0 + audioBoost);
    col += vec3(0.9, 0.9, 1.0) * smoothstep(uNodeSize * 0.5, 0.0, line);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
