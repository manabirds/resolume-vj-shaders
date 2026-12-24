/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh and LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (3.14159 / 4.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    mat2 rot = mat2(0.7071, -0.7071, 0.7071, 0.7071);
    vec2 uvRot = rot * uv * uScale;
    
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float wave = 0.0;
    
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        wave += sin(uvRot.x * (0.5 + fi * 0.2) + t * (1.0 + fi * 0.1) + tCircle.x);
        wave += cos(uvRot.y * (0.5 + fi * 0.2) - t * (1.0 + fi * 0.1) + tCircle.y);
    }
    wave = wave * (uAmplitude + audio * 0.1) / 3.0;
    
    vec2 gv = fract(uvRot) - 0.5;
    float crosshair = min(abs(gv.x), abs(gv.y));
    float node = smoothstep(uNodeSize, 0.0, crosshair);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * abs(wave) * 2.0;
    col += vec3(1.0) * node * (0.5 + audio * 0.5);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
