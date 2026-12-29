/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric stage blinder strobe light bars", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioKick = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float angle = uBarAngle + fi * 0.3;
        mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
        vec2 rp = rot * (p - vec2(0.25 + fi * 0.1, 0.0));
        
        float cellId = floor(rp.y * uDotDensity);
        float cellHash = fract(sin(cellId * 12.9898 + fi * 78.233) * 43758.5453);
        
        float strobe = step(1.0 - uStrobeDuty, fract(t * 2.0 + cellHash));
        float active = strobe * (1.0 + audioKick * 2.0);
        
        float dist = abs(rp.x);
        float core = smoothstep(0.02, 0.0, dist);
        float glow = smoothstep(0.1, 0.0, dist);
        
        col += vec3(1.0, 0.9, 0.8) * core * active * uGlow;
        col += vec3(0.0, 0.6, 1.0) * glow * active * 0.5 * uGlow;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
