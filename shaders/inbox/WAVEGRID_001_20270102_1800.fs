/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A 45-degree isometric acoustic wave mesh ripples with intersecting dual-source sine waves and luminous nodes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    mat2 rot = mat2(0.707, -0.707, 0.707, 0.707);
    vec2 p = rot * uv * uScale;
    float t = mod(TIME * uSpeed, 8.0);
    float wave = sin(p.x + t) * cos(p.y - t) * (uAmplitude + pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.2);
    vec2 grid = abs(fract(p + wave) - 0.5);
    float node = smoothstep(uNodeSize, 0.0, min(grid.x, grid.y));
    vec3 col = vec3(0.0, 0.75, 1.0) * node + vec3(0.8, 0.9, 1.0) * smoothstep(0.05, 0.0, abs(wave));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
