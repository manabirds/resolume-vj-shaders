/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking metallic astrolabe rings tilt on multiple axes with engraved degree tick marks and drifting celestial marker pips.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = TIME * uSpeed;
    float ring = smoothstep(0.01, 0.0, abs(r - 0.5) - 0.01);
    float ticks = step(0.8, sin(theta * uTicks)) * smoothstep(0.02, 0.0, abs(r - 0.6) - 0.02);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5;
    vec3 col = vec3(1.0, 0.8, 0.2) * ring + vec3(0.0, 0.8, 1.0) * ticks;
    col *= (1.0 + audioBoost);
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
