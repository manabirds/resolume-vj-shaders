/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing double helix strand overlay on pure black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = vec2(uv.x + uv.y, uv.x - uv.y) * 0.7071;
    float y1 = sin(p.x * uTwist + t);
    float y2 = -y1;
    float d1 = abs(p.y - y1 * 0.3);
    float d2 = abs(p.y - y2 * 0.3);
    float depth1 = cos(p.x * uTwist + t);
    float depth2 = -depth1;
    float rungs = abs(fract(p.x * uRungFreq * 0.1 + t * 0.5) - 0.5);
    float rungMask = smoothstep(0.05, 0.0, rungs) * step(abs(p.y), 0.3);
    float audio = shapeAudio(uAudioMid);
    vec3 col = vec3(0.0);
    float w1 = uGlow / (d1 + 0.005) * max(0.5, depth1 + 1.0);
    float w2 = uGlow / (d2 + 0.005) * max(0.5, depth2 + 1.0);
    float wr = uGlow * 1.5 / (rungMask + 0.01) * (1.0 + audio * 2.0);
    col += vec3(0.0, 0.9, 1.0) * w1;
    col += vec3(0.0, 1.0, 0.4) * w2;
    col += vec3(0.9, 0.9, 1.0) * rungMask * wr * 0.1;
    float edgeFade = smoothstep(1.15, 0.75, abs(uv.x));
    col *= edgeFade;
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
