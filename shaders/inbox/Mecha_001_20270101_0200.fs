/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Interlocking metallic gear rings rotate around a pulsing central energy core with metallic specular normal mapping and neon rim glow.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioSh = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    float gear1 = sin(theta * 12.0 + t) * 0.05 + 0.5;
    float gear2 = sin(theta * 16.0 - t * 1.5) * 0.04 + 0.35;
    float core = 0.15 + audioSh * 0.05;
    vec3 col = vec3(0.05, 0.08, 0.12);
    if (r < gear1 && r > gear1 - 0.08) {
        col = vec3(0.3, 0.4, 0.5) * uMetallic;
    } else if (r < gear2 && r > gear2 - 0.06) {
        col = vec3(0.2, 0.3, 0.4) * uMetallic;
    } else if (r < core) {
        col = vec3(0.0, 0.9, 1.0) * (2.0 + audioSh * 3.0);
    }
    float rim = smoothstep(core, core + 0.05, r) * (1.0 - smoothstep(core + 0.05, core + 0.15, r));
    col += vec3(0.8, 0.2, 1.0) * rim;
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
