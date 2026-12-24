/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sharp topographic elevation contour lines on pure pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float heightField(vec2 p, vec2 tCircle) {
    return sin(p.x + tCircle.x) * cos(p.y + tCircle.y) + 0.5 * sin(p.x * 2.0 - tCircle.y) * cos(p.y * 2.0 + tCircle.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.y += uv.x * uTilt;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    float h = heightField(uv * uScale, tCircle) * 0.5 + 0.5;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    h = clamp(h + audioBoost * 0.1, 0.0, 1.0);
    float val = h * uLevels;
    float contour = abs(fract(val) - 0.5) / max(fwidth(val), 1e-4);
    float line = smoothstep(0.8, 0.1, contour);
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.2), h) * line * (1.2 + audioBoost);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
