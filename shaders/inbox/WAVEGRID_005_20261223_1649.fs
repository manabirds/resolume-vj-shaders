/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    // Rotate 45 degrees
    mat2 rot45 = mat2(0.707, -0.707, 0.707, 0.707);
    vec2 p = rot45 * uv * uScale;
    
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float amp = uAmplitude * (1.0 + audioMod * 1.5);
    
    float wave = sin(p.x + t) * cos(p.y - t) * amp;
    vec2 grid = abs(fract(p + wave) - 0.5);
    
    float line = min(grid.x, grid.y);
    float node = length(fract(p) - 0.5);
    
    vec3 col = vec3(0.0);
    float luma = smoothstep(0.15, 0.0, line);
    float nodeGlow = smoothstep(uNodeSize, 0.0, node);
    
    col += vec3(0.1, 0.7, 1.0) * luma;
    col += vec3(0.8, 0.9, 1.0) * nodeGlow;
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
