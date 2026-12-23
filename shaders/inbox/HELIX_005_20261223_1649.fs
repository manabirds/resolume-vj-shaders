/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing double-helix strand structure with pseudo-3D bridges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    mat2 rot = mat2(0.707, -0.707, 0.707, 0.707);
    vec2 p = rot * uv;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    float y1 = sin(p.x * uTwist + t);
    float y2 = -y1;
    float depth1 = cos(p.x * uTwist + t);
    float depth2 = cos(p.x * uTwist + t + 3.14159);
    float d1 = abs(p.y - y1 * 0.3);
    float d2 = abs(p.y - y2 * 0.3);
    float s1 = uGlow / (d1 + 0.001) * (0.6 + 0.4 * depth1);
    float s2 = uGlow / (d2 + 0.001) * (0.6 + 0.4 * depth2);
    col += vec3(0.0, 0.9, 1.0) * s1;
    col += vec3(0.0, 1.0, 0.5) * s2;
    float rungCheck = abs(fract(p.x * uRungFreq + t * 0.5) - 0.5);
    if (rungCheck < 0.1 && p.y > min(y1, y2) * 0.3 && p.y < max(y1, y2) * 0.3) {
        float rungD = abs(p.y - mix(y1, y2) * 0.15);
        float rung = 0.005 / (rungD + 0.001);
        col += vec3(1.0, 1.0, 1.0) * rung * (1.0 + audioMod);
    }
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
