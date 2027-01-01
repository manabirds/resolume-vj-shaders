/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Complex mathematical standing-wave resonance lines form intricate geometric filament patterns that morph seamlessly as acoustic frequencies sweep upward. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 p = uv * uScale * 3.14159265;
    float n = uModeN + sin(t) * 1.0;
    float m = uModeM + cos(t) * 1.0;
    float f = sin(n * p.x) * sin(m * p.y) + sin(m * p.x) * sin(n * p.y);
    float line = smoothstep(uLineWidth, 0.0, abs(f));
    line *= (1.0 + 2.5 * pow(clamp(uAudioSub, 0.0, 1.0), 2.5));
    vec3 col = vec3(0.1, 0.8, 1.0) * line;
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * alpha, alpha);
}
