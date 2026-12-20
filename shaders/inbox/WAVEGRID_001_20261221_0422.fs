/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh with intersection node markers.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // 45 degree rotation
    float c = 0.70710678, s = 0.70710678;
    mat2 rot45 = mat2(c, -s, s, c);
    vec2 p = rot45 * uv * uScale;
    
    vec3 col = vec3(0.0);
    float amp = uAmplitude + audioBoost * 0.1;
    
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float wave = sin(p.x * 0.5 + t + fi * 0.523) * cos(p.y * 0.5 - t * 0.7 + fi * 0.3) * amp;
        float dist = abs(fract(p.y + wave) - 0.5);
        float lineGlow = smoothstep(0.08, 0.0, dist);
        
        vec3 tint = mix(vec3(0.0, 1.0, 0.8), vec3(0.9, 0.9, 1.0), sin(fi * 0.3 + t) * 0.5 + 0.5);
        col += tint * lineGlow * (1.0 / (fi * 0.15 + 1.0));
    }
    
    vec2 gv = fract(p) - 0.5;
    float nodeDist = length(gv);
    float nodeGlow = smoothstep(uNodeSize, 0.0, nodeDist);
    col += vec3(0.8, 0.95, 1.0) * nodeGlow * 1.5;
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
