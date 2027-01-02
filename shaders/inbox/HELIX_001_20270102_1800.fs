/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Two intertwining glowing strands rotate in a pseudo-3D double helix, connected by pulsating transverse energy ladder rungs.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float y1 = sin(uv.x * uTwist + t);
    float y2 = -y1;
    float d1 = abs(uv.y - y1 * 0.3);
    float d2 = abs(uv.y - y2 * 0.3);
    float strand = smoothstep(uGlow, 0.0, d1) + smoothstep(uGlow, 0.0, d2);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5;
    vec3 col = vec3(0.0, 0.9, 1.0) * strand * (1.0 + audioBoost);
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
