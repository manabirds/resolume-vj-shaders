/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids laser projection on pure pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * uRotSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float audio = shapeAudio(uAudioLow);
    
    float circle1 = abs(r - 0.5 * uScale);
    float line1 = smoothstep(uLineWidth, 0.0, circle1);
    
    float polyAngle = atan(uv.y, uv.x) * 5.0;
    float star = abs(sin(polyAngle + t)) * 0.2 + 0.3;
    float polyEdge = abs(r - star * uScale * 0.5);
    float line2 = smoothstep(uLineWidth * 1.5, 0.0, polyEdge);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * line1 * uGlow;
    col += vec3(1.0, 0.2, 0.8) * line2 * uGlow * (1.0 + audio * 2.0);
    
    float flare = uVertexFlare * (0.1 / max(r, 0.05)) * smoothstep(0.6, 0.0, r);
    col += vec3(1.0) * flare * shapeAudio(uAudioHigh);
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
