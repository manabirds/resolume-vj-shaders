/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh interference LED overlay.", "CATEGORIES": ["WAVEGRID", "GEOMETRIC"], "CREDIT": "Expert VJ Shader Programmer", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed * 0.785398, 6.2831853);
    float beat = shapeAudio(uAudioMid);
    
    // 45 degree rotation
    vec2 rotuv = mat2(0.707, -0.707, 0.707, 0.707) * uv;
    
    float wave = 0.0;
    for(int i = 0; i < 4; i++) {
        float fi = float(i) + 1.0;
        wave += sin(rotuv.x * fi + t) * cos(rotuv.y * fi - t);
    }
    wave *= (uAmplitude + beat * 0.1);
    
    float grid = abs(sin(rotuv.x + wave) * cos(rotuv.y + wave));
    float d = grid / max(fwidth(grid), 0.0001);
    float line = smoothstep(uNodeSize, 0.0, d);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * (1.0 - line);
    col += vec3(0.8, 0.2, 1.0) * smoothstep(0.5, 0.0, grid);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
