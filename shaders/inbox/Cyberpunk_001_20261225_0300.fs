/*{ "ISFVSN": "2.0", "DESCRIPTION": "Mainstage EDM Festival Cyberpunk Neon Gate Loop", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float z = fract(0.25 * t + length(uv) * 0.1);
    vec3 col = vec3(0.0);
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        float d = abs(max(abs(uv.x), abs(uv.y)) - (0.1 + fi * 0.15 + z * 0.1));
        float intensity = smoothstep(0.02, 0.002, d) * (1.0 - fi * 0.15);
        col += vec3(0.0, 0.8, 1.0) * intensity * glow;
    }
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
